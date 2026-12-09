using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using HT_Engine;
using HT_Engine.Core;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;

namespace GameUI
{
    public enum GameStateMode
    {
        LevelSelect,
        Playing,
        Paused,
        GameOver,
        Victory
    }

    public class MarioGameController
    {
        public HTWindow Window { get; private set; }
        private Scene2D scene;
        private PlayerEntity player;
        private GoalFlagEntity goalFlag;
        private BossEntity boss;

        private List<PlatformEntity> platforms = new List<PlatformEntity>();
        private List<QuestionBlockEntity> questionBlocks = new List<QuestionBlockEntity>();
        private List<CoinEntity> coins = new List<CoinEntity>();
        private List<EnemyEntity> enemies = new List<EnemyEntity>();
        private List<FireballEntity> fireballs = new List<FireballEntity>();
        private List<CloudEntity> clouds = new List<CloudEntity>();

        private Stopwatch frameTimer = new Stopwatch();
        private double lastTime = 0;

        public GameStateMode State { get; private set; } = GameStateMode.LevelSelect;
        public int Score { get; private set; } = 0;
        public int HighScore { get; private set; } = 0;
        public int Lives { get; private set; } = 3;
        public const int MaxLives = 5;
        public int CurrentLevel { get; private set; } = 1;
        public const int MaxLevels = 5;
        public string GameStatusMessage { get; private set; } = "Select Level";

        private bool pauseKeyWasDown = false;
        private bool muteKeyWasDown = false;
        private bool restartKeyWasDown = false;
        private bool levelMenuKeyWasDown = false;
        private bool mouseWasDown = false;

        private static readonly string HighScoreFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.txt");

        public Action<int, int, int, string> OnStatsUpdated;

        public MarioGameController()
        {
            LoadHighScore();

            Window = new HTWindow("Super Mario Inspired - HT Engine", 900, 600);
            scene = new Scene2D();
            Window.AddScene(scene);
            Window.SetCurrentScene(0);

            Window.gameWin.RenderFrame -= Window.Render;
            Window.gameWin.UpdateFrame += OnGameUpdate;
            Window.gameWin.RenderFrame += OnGameRender;
            Window.gameWin.Closing += (s, e) =>
            {
                SaveHighScore();
                SoundManager.StopBackground();
            };

            LoadLevel(1, startPlaying: false);
            frameTimer.Start();
            SoundManager.PlayBackground();
        }

        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(HighScoreFilePath))
                {
                    int.TryParse(File.ReadAllText(HighScoreFilePath).Trim(), out int saved);
                    HighScore = saved;
                }
            }
            catch { }
        }

        private void SaveHighScore()
        {
            try
            {
                if (Score > HighScore) HighScore = Score;
                File.WriteAllText(HighScoreFilePath, HighScore.ToString());
            }
            catch { }
        }

        public void StartNewRunFromLevel(int level)
        {
            Score = 0;
            Lives = 3;
            LoadLevel(level, startPlaying: true);
        }

        public void LoadLevel(int level, bool startPlaying = true)
        {
            CurrentLevel = level;
            State = startPlaying ? GameStateMode.Playing : GameStateMode.LevelSelect;
            GameStatusMessage = startPlaying ? "In Progress" : "Select Level";

            scene.GameObjects.Clear();
            platforms.Clear();
            questionBlocks.Clear();
            coins.Clear();
            enemies.Clear();
            fireballs.Clear();
            clouds.Clear();
            boss = null;

            clouds.Add(new CloudEntity(-0.7f, 0.72f, 0.08f));
            clouds.Add(new CloudEntity(0.1f, 0.82f, 0.05f));
            clouds.Add(new CloudEntity(0.6f, 0.68f, 0.07f));

            player = new PlayerEntity(-0.88f, -0.6f);

            if (level == 1)
            {
                platforms.Add(new PlatformEntity(-1.0f, -0.85f, 0.75f, 0.15f));
                platforms.Add(new PlatformEntity(-0.15f, -0.55f, 0.40f, 0.08f, moving: true, rangeX: 0.25f, speedX: 0.35f));
                platforms.Add(new PlatformEntity(0.45f, -0.35f, 0.55f, 0.12f));

                questionBlocks.Add(new QuestionBlockEntity(-0.62f, -0.45f, grantsExtraLife: false));
                questionBlocks.Add(new QuestionBlockEntity(0.58f, 0.02f, grantsExtraLife: true));

                coins.Add(new CoinEntity(-0.55f, -0.62f));
                coins.Add(new CoinEntity(0.05f, -0.38f));
                coins.Add(new CoinEntity(0.68f, -0.15f));

                enemies.Add(new EnemyEntity(-0.45f, -0.70f, 0.08f, 0.10f, spike: true));
                enemies.Add(new EnemyEntity(0.48f, -0.23f, 0.08f, 0.08f, spike: false, range: 0.28f, speed: 0.55f));

                goalFlag = new GoalFlagEntity(0.88f, -0.23f);
            }
            else if (level == 2)
            {
                platforms.Add(new PlatformEntity(-1.0f, -0.85f, 0.52f, 0.15f));
                platforms.Add(new PlatformEntity(-0.34f, -0.62f, 0.32f, 0.08f, moving: true, rangeX: 0f, speedX: 0f, rangeY: 0.42f, speedY: 0.38f));
                platforms.Add(new PlatformEntity(0.18f, -0.22f, 0.34f, 0.08f, moving: true, rangeX: 0.24f, speedX: 0.40f));
                platforms.Add(new PlatformEntity(0.65f, 0.05f, 0.35f, 0.10f));

                questionBlocks.Add(new QuestionBlockEntity(-0.78f, -0.45f, grantsExtraLife: false));

                coins.Add(new CoinEntity(-0.65f, -0.60f));
                coins.Add(new CoinEntity(-0.21f, -0.12f));
                coins.Add(new CoinEntity(0.35f, -0.02f));
                coins.Add(new CoinEntity(0.75f, 0.22f));

                enemies.Add(new EnemyEntity(-0.60f, -0.70f, 0.08f, 0.10f, spike: true));
                enemies.Add(new EnemyEntity(0.04f, -0.12f, 0.075f, 0.075f, spike: false, range: 0f, speed: 0f, flying: true, waveAmp: 0.22f, waveFrequency: 3.0f));
                enemies.Add(new EnemyEntity(0.65f, 0.15f, 0.08f, 0.08f, spike: false, range: 0.20f, speed: 0.70f));

                goalFlag = new GoalFlagEntity(0.92f, 0.15f);
            }
            else if (level == 3)
            {
                platforms.Add(new PlatformEntity(-1.0f, -0.85f, 0.42f, 0.15f));
                platforms.Add(new PlatformEntity(-0.42f, -0.60f, 0.36f, 0.10f));
                platforms.Add(new PlatformEntity(0.05f, -0.42f, 0.30f, 0.08f, moving: true, rangeX: 0.22f, speedX: 0.35f, rangeY: 0.32f, speedY: 0.35f));
                platforms.Add(new PlatformEntity(0.55f, -0.08f, 0.45f, 0.12f));

                questionBlocks.Add(new QuestionBlockEntity(-0.28f, -0.25f, grantsExtraLife: true));

                coins.Add(new CoinEntity(-0.72f, -0.58f));
                coins.Add(new CoinEntity(-0.25f, -0.40f));
                coins.Add(new CoinEntity(0.24f, -0.02f));
                coins.Add(new CoinEntity(0.70f, 0.14f));
                coins.Add(new CoinEntity(0.82f, 0.14f));

                enemies.Add(new EnemyEntity(-0.06f, -0.25f, 0.075f, 0.075f, spike: false, range: 0f, speed: 0f, flying: true, waveAmp: 0.24f, waveFrequency: 3.5f));
                enemies.Add(new EnemyEntity(0.60f, 0.04f, 0.08f, 0.10f, spike: true));
                enemies.Add(new EnemyEntity(0.72f, 0.04f, 0.08f, 0.08f, spike: false, range: 0.18f, speed: 0.75f));

                goalFlag = new GoalFlagEntity(0.92f, 0.04f);
            }
            else if (level == 4)
            {
                platforms.Add(new PlatformEntity(-1.0f, -0.85f, 0.38f, 0.15f));
                platforms.Add(new PlatformEntity(-0.50f, -0.65f, 0.28f, 0.08f, moving: true, rangeX: 0f, speedX: 0f, rangeY: 0.45f, speedY: 0.45f));
                platforms.Add(new PlatformEntity(-0.10f, -0.22f, 0.35f, 0.10f));
                platforms.Add(new PlatformEntity(0.32f, -0.10f, 0.28f, 0.08f, moving: true, rangeX: 0f, speedX: 0f, rangeY: 0.42f, speedY: 0.50f));
                platforms.Add(new PlatformEntity(0.70f, 0.30f, 0.30f, 0.10f));

                questionBlocks.Add(new QuestionBlockEntity(0.03f, 0.12f, grantsExtraLife: false));

                coins.Add(new CoinEntity(-0.75f, -0.55f));
                coins.Add(new CoinEntity(-0.38f, -0.12f));
                coins.Add(new CoinEntity(0.05f, -0.02f));
                coins.Add(new CoinEntity(0.44f, 0.38f));
                coins.Add(new CoinEntity(0.78f, 0.48f));

                enemies.Add(new EnemyEntity(-0.08f, -0.12f, 0.08f, 0.08f, spike: false, range: 0.22f, speed: 0.80f));
                enemies.Add(new EnemyEntity(0.24f, 0.12f, 0.075f, 0.075f, spike: false, range: 0f, speed: 0f, flying: true, waveAmp: 0.25f, waveFrequency: 3.8f));
                enemies.Add(new EnemyEntity(0.72f, 0.40f, 0.07f, 0.09f, spike: true));

                goalFlag = new GoalFlagEntity(0.92f, 0.40f);
            }
            else
            {
                // Level 5: ساحة القلعة ومواجهة الزعيم النهائي (Boss Fight)
                platforms.Add(new PlatformEntity(-1.0f, -0.85f, 0.30f, 0.15f));
                platforms.Add(new PlatformEntity(-0.60f, -0.62f, 0.24f, 0.08f, moving: true, rangeX: 0f, speedX: 0f, rangeY: 0.42f, speedY: 0.45f));
                platforms.Add(new PlatformEntity(-0.24f, -0.25f, 0.26f, 0.08f, moving: true, rangeX: 0.20f, speedX: 0.50f));
                // منصة ساحة الزعيم الواسعة في اليمين
                platforms.Add(new PlatformEntity(0.22f, -0.15f, 0.78f, 0.14f));

                questionBlocks.Add(new QuestionBlockEntity(-0.84f, -0.45f, grantsExtraLife: true));
                questionBlocks.Add(new QuestionBlockEntity(0.35f, 0.22f, grantsExtraLife: false));

                coins.Add(new CoinEntity(-0.48f, -0.12f));
                coins.Add(new CoinEntity(-0.10f, -0.05f));
                coins.Add(new CoinEntity(0.55f, 0.32f));

                enemies.Add(new EnemyEntity(0.05f, 0.02f, 0.075f, 0.075f, spike: false, range: 0f, speed: 0f, flying: true, waveAmp: 0.22f, waveFrequency: 3.6f));

                // الزعيم النهائي فوق ساحة القلعة
                boss = new BossEntity(0.45f, -0.01f, patrolRange: 0.34f);
                boss.OnShootFireball = (fx, fy) =>
                {
                    var fb = new FireballEntity(fx, fy, -0.65f);
                    fireballs.Add(fb);
                    scene.GameObjects.Add(fb);
                };

                // علم الفوز مخفي حتى يتم القضاء على الزعيم (3 ضربات)
                goalFlag = new GoalFlagEntity(0.93f, -0.01f);
                goalFlag.IsActive = false;
            }

            foreach (var c in clouds) scene.GameObjects.Add(c);
            foreach (var p in platforms) scene.GameObjects.Add(p);
            foreach (var qb in questionBlocks) scene.GameObjects.Add(qb);
            foreach (var coin in coins) scene.GameObjects.Add(coin);
            foreach (var enemy in enemies) scene.GameObjects.Add(enemy);
            if (boss != null) scene.GameObjects.Add(boss);
            scene.GameObjects.Add(goalFlag);
            scene.GameObjects.Add(player);

            UpdateTitleAndUI();
        }

        private void OnGameUpdate(object sender, OpenTK.FrameEventArgs e)
        {
            double currentTime = frameTimer.Elapsed.TotalSeconds;
            float dt = (float)(currentTime - lastTime);
            lastTime = currentTime;
            if (dt > 0.05f) dt = 0.05f;

            HandleSystemInput();

            if (State != GameStateMode.Playing)
            {
                foreach (var c in clouds) c.UpdateWithDelta(dt);
                return;
            }

            float[] prevPlatX = new float[platforms.Count];
            float[] prevPlatY = new float[platforms.Count];
            for (int i = 0; i < platforms.Count; i++)
            {
                prevPlatX[i] = platforms[i].X;
                prevPlatY[i] = platforms[i].Y;
            }

            // نمر على نسخة من القائمة لأن الزعيم قد يضيف كرات نار أثناء التحديث
            var snapshot = scene.GameObjects.ToArray();
            foreach (var obj in snapshot)
            {
                if (obj is GameEntity entity)
                    entity.UpdateWithDelta(dt);
            }

            HandlePlayerInputAndPhysics(dt);
            CheckCollisions(prevPlatX, prevPlatY);
        }

        private void HandleSystemInput()
        {
            var kb = Keyboard.GetState();
            var mouse = Mouse.GetCursorState();

            bool muteDown = kb.IsKeyDown(Key.M);
            if (muteDown && !muteKeyWasDown)
            {
                SoundManager.ToggleMute();
                UpdateTitleAndUI();
            }
            muteKeyWasDown = muteDown;

            bool lvlMenuDown = kb.IsKeyDown(Key.L);
            if (lvlMenuDown && !levelMenuKeyWasDown && State != GameStateMode.LevelSelect)
            {
                State = GameStateMode.LevelSelect;
                UpdateTitleAndUI();
            }
            levelMenuKeyWasDown = lvlMenuDown;

            if (State == GameStateMode.LevelSelect)
            {
                if (kb.IsKeyDown(Key.Number1) || kb.IsKeyDown(Key.Keypad1)) StartNewRunFromLevel(1);
                else if (kb.IsKeyDown(Key.Number2) || kb.IsKeyDown(Key.Keypad2)) StartNewRunFromLevel(2);
                else if (kb.IsKeyDown(Key.Number3) || kb.IsKeyDown(Key.Keypad3)) StartNewRunFromLevel(3);
                else if (kb.IsKeyDown(Key.Number4) || kb.IsKeyDown(Key.Keypad4)) StartNewRunFromLevel(4);
                else if (kb.IsKeyDown(Key.Number5) || kb.IsKeyDown(Key.Keypad5)) StartNewRunFromLevel(5);

                bool mouseDown = mouse.IsButtonDown(MouseButton.Left);
                if (mouseDown && !mouseWasDown && Window.gameWin.Focused)
                {
                    var clientPt = Window.gameWin.PointToClient(new Point(mouse.X, mouse.Y));
                    float glX = (clientPt.X / (float)Window.gameWin.Width) * 2f - 1f;
                    float glY = 1f - (clientPt.Y / (float)Window.gameWin.Height) * 2f;

                    for (int lvl = 1; lvl <= MaxLevels; lvl++)
                    {
                        float btnX = -0.58f + (lvl - 1) * 0.24f;
                        float btnY = -0.08f;
                        float btnW = 0.20f;
                        float btnH = 0.22f;
                        if (glX >= btnX && glX <= btnX + btnW && glY >= btnY && glY <= btnY + btnH)
                        {
                            StartNewRunFromLevel(lvl);
                            break;
                        }
                    }
                }
                mouseWasDown = mouseDown;
                return;
            }

            if (State == GameStateMode.GameOver || State == GameStateMode.Victory)
            {
                bool restartDown = kb.IsKeyDown(Key.R) || kb.IsKeyDown(Key.Enter) || kb.IsKeyDown(Key.Space);
                if (restartDown && !restartKeyWasDown)
                {
                    int targetLvl = (State == GameStateMode.GameOver) ? CurrentLevel : 1;
                    StartNewRunFromLevel(targetLvl);
                }
                restartKeyWasDown = restartDown;
                return;
            }

            bool pauseDown = kb.IsKeyDown(Key.P) || kb.IsKeyDown(Key.Escape);
            if (pauseDown && !pauseKeyWasDown)
            {
                State = (State == GameStateMode.Playing) ? GameStateMode.Paused : GameStateMode.Playing;
                UpdateTitleAndUI();
            }
            pauseKeyWasDown = pauseDown;

            bool rDown = kb.IsKeyDown(Key.R);
            if (rDown && !restartKeyWasDown)
            {
                LoadLevel(CurrentLevel, startPlaying: true);
            }
            restartKeyWasDown = rDown;
        }

        private void HandlePlayerInputAndPhysics(float dt)
        {
            var kb = Keyboard.GetState();

            if (kb.IsKeyDown(Key.A) || kb.IsKeyDown(Key.Left))
            {
                player.X -= player.SpeedX * dt;
                player.FacingRight = false;
                player.WalkAnimTimer += dt;
            }
            if (kb.IsKeyDown(Key.D) || kb.IsKeyDown(Key.Right))
            {
                player.X += player.SpeedX * dt;
                player.FacingRight = true;
                player.WalkAnimTimer += dt;
            }
            if ((kb.IsKeyDown(Key.W) || kb.IsKeyDown(Key.Space) || kb.IsKeyDown(Key.Up)) && player.IsGrounded)
            {
                player.VelocityY = 1.50f;
                player.IsGrounded = false;
                SoundManager.PlayJump();
            }
            if (kb.IsKeyDown(Key.S) || kb.IsKeyDown(Key.Down))
            {
                player.VelocityY -= 2.0f * dt;
            }

            player.VelocityY -= 3.2f * dt;
            player.Y += player.VelocityY * dt;
            player.IsGrounded = false;

            if (player.X < -1.0f) player.X = -1.0f;
            if (player.X + player.Width > 1.0f) player.X = 1.0f - player.Width;

            if (player.Y < -1.1f)
            {
                TakeDamage(fellInPit: true);
            }
        }

        private void CheckCollisions(float[] prevPlatX, float[] prevPlatY)
        {
            // 1. المنصات والمصاعد
            for (int i = 0; i < platforms.Count; i++)
            {
                var plat = platforms[i];
                float deltaX = plat.X - prevPlatX[i];

                bool wasAbove = (player.Y - player.VelocityY * 0.016f) >= (prevPlatY[i] + plat.Height - 0.04f);
                if (player.Intersects(plat) && player.VelocityY <= 0 && (player.Y >= plat.Y + plat.Height * 0.30f || wasAbove))
                {
                    player.Y = plat.Y + plat.Height;
                    player.VelocityY = 0;
                    player.IsGrounded = true;

                    if (plat.IsMoving)
                    {
                        player.X += deltaX;
                    }
                }
            }

            // 2. صناديق المفاجآت (?)
            foreach (var qb in questionBlocks)
            {
                if (!player.Intersects(qb)) continue;

                float playerTop = player.Y + player.Height;
                float playerBottom = player.Y;

                if (player.VelocityY > 0 && playerBottom < qb.Y && playerTop >= qb.Y)
                {
                    player.Y = qb.Y - player.Height;
                    player.VelocityY = -0.25f;

                    if (!qb.IsUsed)
                    {
                        qb.TriggerHit();
                        SoundManager.PlayCoin();
                        if (qb.GrantsExtraLife && Lives < MaxLives)
                        {
                            Lives++;
                            Score += 250;
                        }
                        else
                        {
                            Score += 150;
                        }
                        UpdateTitleAndUI();
                    }
                }
                else if (player.VelocityY <= 0 && playerBottom >= qb.Y + qb.Height * 0.45f)
                {
                    player.Y = qb.Y + qb.Height;
                    player.VelocityY = 0;
                    player.IsGrounded = true;
                }
            }

            // 3. العملات
            foreach (var coin in coins)
            {
                if (coin.IsActive && player.Intersects(coin))
                {
                    coin.IsActive = false;
                    Score += 100;
                    SoundManager.PlayCoin();
                    UpdateTitleAndUI();
                }
            }

            // 4. الأعداء العاديون والطائرون
            foreach (var enemy in enemies)
            {
                if (!enemy.IsActive) continue;

                if (player.Intersects(enemy))
                {
                    float playerCenterY = player.Y + player.Height * 0.5f;
                    float enemyCenterY = enemy.Y + enemy.Height * 0.5f;

                    if (!enemy.IsSpike && player.VelocityY < 0 && playerCenterY > enemyCenterY)
                    {
                        enemy.IsActive = false;
                        player.VelocityY = 1.05f;
                        Score += enemy.IsFlying ? 300 : 200;
                        SoundManager.PlayCoin();
                        UpdateTitleAndUI();
                    }
                    else if (!player.IsInvulnerable)
                    {
                        TakeDamage(fellInPit: false);
                        return;
                    }
                }
            }

            // 5. كرات النار الخاصة بالزعيم
            foreach (var fb in fireballs)
            {
                if (!fb.IsActive) continue;
                if (player.Intersects(fb))
                {
                    fb.IsActive = false;
                    if (!player.IsInvulnerable)
                    {
                        TakeDamage(fellInPit: false);
                        return;
                    }
                }
            }

            // 6. مواجهة الزعيم (Boss Fight)
            if (boss != null && boss.IsActive && player.Intersects(boss))
            {
                float playerBottom = player.Y;
                float bossUpperZone = boss.Y + boss.Height * 0.55f;

                if (player.VelocityY < 0 && playerBottom >= bossUpperZone)
                {
                    // القفز على رأس الزعيم
                    player.Y = boss.Y + boss.Height;
                    player.VelocityY = 1.25f;

                    if (!boss.IsHurt)
                    {
                        bool defeated = boss.TakeHit();
                        SoundManager.PlayCoin();
                        Score += defeated ? 1000 : 300;

                        if (defeated)
                        {
                            // إخفاء كرات النار المتبقية وفتح علم النهاية
                            foreach (var fb in fireballs) fb.IsActive = false;
                            goalFlag.IsActive = true;
                        }
                        UpdateTitleAndUI();
                    }
                }
                else if (!player.IsInvulnerable && !boss.IsHurt)
                {
                    // دفع اللاعب للخلف عند الاصطدام الجانبي بالزعيم
                    player.X = Math.Max(0.24f, player.X - 0.14f);
                    TakeDamage(fellInPit: false);
                    return;
                }
            }

            // 7. علم نهاية المرحلة (يعمل فقط إذا كان نشطاً بعد هزيمة الزعيم في Level 5)
            if (goalFlag.IsActive && player.Intersects(goalFlag))
            {
                SoundManager.PlayCoin();
                if (CurrentLevel < MaxLevels)
                {
                    Score += 500;
                    LoadLevel(CurrentLevel + 1, startPlaying: true);
                }
                else
                {
                    Score += 2000;
                    SaveHighScore();
                    State = GameStateMode.Victory;
                    GameStatusMessage = $"YOU WIN! Score: {Score} | Best: {HighScore}";
                    UpdateTitleAndUI();
                }
            }
        }

        private void TakeDamage(bool fellInPit)
        {
            Lives--;
            SoundManager.PlayDie();

            if (Lives > 0)
            {
                if (fellInPit)
                {
                    player.X = -0.88f;
                    player.Y = -0.5f;
                    player.VelocityY = 0;
                }
                else
                {
                    player.VelocityY = 0.75f;
                }
                player.InvulnerableTimer = 1.5f;
                UpdateTitleAndUI();
            }
            else
            {
                Lives = 0;
                SaveHighScore();
                State = GameStateMode.GameOver;
                GameStatusMessage = $"GAME OVER! Score: {Score} | Best: {HighScore}";
                UpdateTitleAndUI();
            }
        }

        private void UpdateTitleAndUI()
        {
            if (Score > HighScore) HighScore = Score;
            string muteTag = SoundManager.IsMuted ? " | MUTED (M)" : "";
            string bossTag = (boss != null && boss.IsActive) ? $" | BOSS HP: {boss.CurrentHP}/{boss.MaxHP}" : "";
            string stateTag =
                State == GameStateMode.LevelSelect ? " | [SELECT LEVEL 1-5]" :
                State == GameStateMode.Paused ? " | [PAUSED - P]" :
                State == GameStateMode.GameOver ? " | [GAME OVER - R to Retry, L for Levels]" :
                State == GameStateMode.Victory ? " | [VICTORY - R to Play Again, L for Levels]" : "";

            Window.gameWin.Title = $"Super Mario | Lvl {CurrentLevel}/{MaxLevels} | Lives: {Lives} | Score: {Score}{bossTag}{muteTag}{stateTag}";
            OnStatsUpdated?.Invoke(Score, Lives, CurrentLevel, GameStatusMessage);
        }

        private void OnGameRender(object sender, OpenTK.FrameEventArgs e)
        {
            GL.Disable(EnableCap.Texture2D);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);

            RenderLevelThemeBackground(CurrentLevel);

            foreach (var obj in scene.GameObjects)
            {
                obj.RenderObject();
            }

            RenderInGameHUD();
            RenderStateOverlays();

            Window.gameWin.SwapBuffers();
        }

        private void RenderLevelThemeBackground(int level)
        {
            if (level == 1)
            {
                GLShapes.DrawGradientQuad(-1f, -1f, 2f, 2f, Color.DodgerBlue, Color.LightSkyBlue);
                GLShapes.DrawEllipse(-0.78f, 0.74f, 0.12f, 0.16f, Color.Yellow, Color.Orange, 28);
                GLShapes.DrawEllipse(-0.55f, -0.85f, 0.50f, 0.38f, Color.SeaGreen, Color.DarkGreen, 28);
                GLShapes.DrawEllipse(0.05f, -0.90f, 0.40f, 0.28f, Color.MediumSeaGreen, Color.SeaGreen, 28);
                GLShapes.DrawEllipse(0.55f, -0.85f, 0.55f, 0.45f, Color.SeaGreen, Color.DarkGreen, 28);
            }
            else if (level == 2)
            {
                GLShapes.DrawGradientQuad(-1f, -1f, 2f, 2f, Color.DarkSlateBlue, Color.Coral);
                GLShapes.DrawEllipse(0.65f, 0.55f, 0.15f, 0.20f, Color.Gold, Color.OrangeRed, 28);
                GLShapes.DrawEllipse(-0.50f, -0.85f, 0.55f, 0.40f, Color.Indigo, Color.MidnightBlue, 28);
                GLShapes.DrawEllipse(0.45f, -0.85f, 0.60f, 0.44f, Color.Purple, Color.Indigo, 28);
            }
            else if (level == 3)
            {
                GLShapes.DrawGradientQuad(-1f, -1f, 2f, 2f, Color.FromArgb(10, 15, 45), Color.MidnightBlue);
                DrawStars(30);
                GLShapes.DrawEllipse(-0.72f, 0.72f, 0.11f, 0.14f, Color.LightYellow, Color.Gold, 28);
                GLShapes.DrawEllipse(-0.68f, 0.75f, 0.09f, 0.12f, Color.FromArgb(12, 18, 52), Color.FromArgb(12, 18, 52), 24);
                GLShapes.DrawEllipse(-0.45f, -0.88f, 0.55f, 0.36f, Color.DarkSlateGray, Color.Black, 28);
                GLShapes.DrawEllipse(0.50f, -0.88f, 0.60f, 0.42f, Color.DarkSlateGray, Color.Black, 28);
            }
            else if (level == 4)
            {
                GLShapes.DrawGradientQuad(-1f, -1f, 2f, 2f, Color.Peru, Color.NavajoWhite);
                GLShapes.DrawEllipse(0.0f, 0.68f, 0.13f, 0.17f, Color.White, Color.Gold, 28);
                GLShapes.DrawTriangle(-1.0f, -0.95f, 0.85f, 0.45f, Color.SandyBrown);
                GLShapes.DrawTriangle(-0.25f, -0.95f, 0.90f, 0.52f, Color.Goldenrod);
                GLShapes.DrawTriangle(0.35f, -0.95f, 0.85f, 0.42f, Color.Peru);
            }
            else
            {
                GLShapes.DrawGradientQuad(-1f, -1f, 2f, 2f, Color.FromArgb(25, 10, 45), Color.DarkMagenta);
                DrawStars(55);
                GLShapes.DrawGradientQuad(-0.90f, -0.95f, 1.80f, 0.25f, Color.FromArgb(35, 35, 55), Color.Black);
                GLShapes.DrawEllipse(-0.55f, -0.85f, 0.50f, 0.38f, Color.DarkOrchid, Color.Indigo, 28);
                GLShapes.DrawEllipse(0.55f, -0.85f, 0.55f, 0.45f, Color.DarkOrchid, Color.Indigo, 28);
            }
        }

        private void DrawStars(int seed)
        {
            Random rnd = new Random(seed);
            for (int i = 0; i < 28; i++)
            {
                float sx = (float)(rnd.NextDouble() * 1.9 - 0.95);
                float sy = (float)(rnd.NextDouble() * 0.85 + 0.05);
                GLShapes.DrawEllipse(sx, sy, 0.006f, 0.008f, Color.White, Color.LightYellow, 8);
            }
        }

        private void RenderInGameHUD()
        {
            GLShapes.DrawGradientQuad(-0.97f, 0.86f, 1.15f, 0.11f, Color.FromArgb(140, 15, 23, 42), Color.FromArgb(140, 30, 41, 59));

            for (int i = 0; i < MaxLives; i++)
            {
                float hx = -0.92f + i * 0.065f;
                float hy = 0.915f;
                DrawHeartIcon(hx, hy, 0.022f, i < Lives);
            }

            GLShapes.DrawEllipse(-0.53f, 0.915f, 0.018f, 0.024f, Color.Gold, Color.DarkGoldenrod, 18);
            DrawVectorNumber(Score, -0.49f, 0.893f, 0.022f, 0.044f, Color.White, 4);

            for (int lvl = 1; lvl <= MaxLevels; lvl++)
            {
                float lx = -0.14f + (lvl - 1) * 0.055f;
                Color c1 = lvl <= CurrentLevel ? Color.LimeGreen : Color.DimGray;
                Color c2 = lvl <= CurrentLevel ? Color.ForestGreen : Color.Black;
                GLShapes.DrawGradientQuad(lx, 0.895f, 0.042f, 0.040f, c1, c2);
            }

            // شريط صحة الزعيم في أعلى اليمين أثناء قتاله في Level 5
            if (boss != null && boss.IsActive)
            {
                GLShapes.DrawGradientQuad(0.45f, 0.87f, 0.28f, 0.09f, Color.FromArgb(170, 60, 10, 20), Color.Black);
                for (int hp = 0; hp < boss.MaxHP; hp++)
                {
                    float bx = 0.48f + hp * 0.08f;
                    Color bc1 = hp < boss.CurrentHP ? Color.Crimson : Color.DimGray;
                    Color bc2 = hp < boss.CurrentHP ? Color.DarkRed : Color.Black;
                    GLShapes.DrawGradientQuad(bx, 0.89f, 0.065f, 0.05f, bc1, bc2);
                }
            }

            if (SoundManager.IsMuted)
            {
                GLShapes.DrawGradientQuad(0.76f, 0.87f, 0.20f, 0.09f, Color.Crimson, Color.DarkRed);
                GLShapes.DrawLine(0.79f, 0.89f, 0.93f, 0.94f, 3f, Color.White);
                GLShapes.DrawLine(0.79f, 0.94f, 0.93f, 0.89f, 3f, Color.White);
            }
        }

        private void RenderStateOverlays()
        {
            if (State == GameStateMode.LevelSelect)
            {
                GLShapes.DrawGradientQuad(-0.68f, -0.28f, 1.36f, 0.58f, Color.FromArgb(220, 15, 23, 42), Color.FromArgb(220, 30, 41, 59));

                Color[] lvlTopColors = { Color.DodgerBlue, Color.Coral, Color.MidnightBlue, Color.Goldenrod, Color.DarkOrchid };
                for (int lvl = 1; lvl <= MaxLevels; lvl++)
                {
                    float btnX = -0.58f + (lvl - 1) * 0.24f;
                    float btnY = -0.08f;
                    float btnW = 0.20f;
                    float btnH = 0.22f;

                    GLShapes.DrawGradientQuad(btnX, btnY, btnW, btnH, lvlTopColors[lvl - 1], Color.Black);
                    DrawDigit(lvl, btnX + 0.075f, btnY + 0.055f, 0.050f, 0.11f, Color.White);
                }

                GLShapes.DrawEllipse(-0.18f, -0.20f, 0.020f, 0.026f, Color.Gold, Color.Orange, 16);
                DrawVectorNumber(HighScore, -0.13f, -0.225f, 0.026f, 0.052f, Color.Gold, 4);
            }
            else if (State == GameStateMode.Paused)
            {
                GLShapes.DrawGradientQuad(-0.32f, -0.15f, 0.64f, 0.30f, Color.FromArgb(215, 15, 23, 42), Color.FromArgb(215, 30, 41, 59));
                GLShapes.DrawGradientQuad(-0.06f, -0.05f, 0.035f, 0.12f, Color.Gold, Color.Orange);
                GLShapes.DrawGradientQuad(0.025f, -0.05f, 0.035f, 0.12f, Color.Gold, Color.Orange);
            }
            else if (State == GameStateMode.GameOver || State == GameStateMode.Victory)
            {
                bool won = (State == GameStateMode.Victory);
                Color headerTop = won ? Color.ForestGreen : Color.Crimson;
                Color headerBot = won ? Color.DarkGreen : Color.DarkRed;

                GLShapes.DrawGradientQuad(-0.48f, -0.34f, 0.96f, 0.68f, Color.FromArgb(230, 15, 23, 42), Color.FromArgb(230, 30, 41, 59));
                GLShapes.DrawGradientQuad(-0.48f, 0.18f, 0.96f, 0.16f, headerTop, headerBot);

                if (won)
                {
                    GLShapes.DrawTriangle(-0.08f, 0.21f, 0.16f, 0.10f, Color.Gold);
                }
                else
                {
                    GLShapes.DrawLine(-0.05f, 0.21f, 0.05f, 0.31f, 4f, Color.White);
                    GLShapes.DrawLine(-0.05f, 0.31f, 0.05f, 0.21f, 4f, Color.White);
                }

                GLShapes.DrawEllipse(-0.22f, 0.04f, 0.024f, 0.030f, Color.Gold, Color.Orange, 18);
                DrawVectorNumber(Score, -0.16f, 0.01f, 0.034f, 0.068f, Color.White, 4);

                DrawHeartIcon(-0.22f, -0.11f, 0.022f, true);
                DrawVectorNumber(HighScore, -0.16f, -0.135f, 0.026f, 0.052f, Color.Gold, 4);

                GLShapes.DrawGradientQuad(-0.18f, -0.29f, 0.36f, 0.11f, Color.LimeGreen, Color.ForestGreen);
                GL.Begin(PrimitiveType.Triangles);
                GL.Color3(Color.White);
                GL.Vertex2(-0.03f, -0.265f);
                GL.Vertex2(-0.03f, -0.205f);
                GL.Vertex2(0.04f, -0.235f);
                GL.End();
            }
        }

        private void DrawHeartIcon(float cx, float cy, float r, bool filled)
        {
            Color c1 = filled ? Color.Crimson : Color.FromArgb(90, 80, 80, 80);
            Color c2 = filled ? Color.DarkRed : Color.FromArgb(90, 40, 40, 40);
            GLShapes.DrawEllipse(cx - r * 0.45f, cy + r * 0.25f, r * 0.55f, r * 0.65f, c1, c2, 14);
            GLShapes.DrawEllipse(cx + r * 0.45f, cy + r * 0.25f, r * 0.55f, r * 0.65f, c1, c2, 14);
            GL.Begin(PrimitiveType.Triangles);
            GL.Color3(c1);
            GL.Vertex2(cx - r * 0.98f, cy + r * 0.10f);
            GL.Vertex2(cx + r * 0.98f, cy + r * 0.10f);
            GL.Color3(c2);
            GL.Vertex2(cx, cy - r * 1.05f);
            GL.End();
        }

        private void DrawVectorNumber(int number, float startX, float y, float digitW, float digitH, Color color, int minDigits)
        {
            string str = number.ToString("D" + minDigits);
            for (int i = 0; i < str.Length; i++)
            {
                DrawDigit(str[i] - '0', startX + i * (digitW + 0.014f), y, digitW, digitH, color);
            }
        }

        private void DrawDigit(int d, float x, float y, float w, float h, Color c)
        {
            bool[][] segs = new bool[][]
            {
                new[] { true,  true,  true,  true,  true,  true,  false }, // 0
                new[] { false, true,  true,  false, false, false, false }, // 1
                new[] { true,  true,  false, true,  true,  false, true  }, // 2
                new[] { true,  true,  true,  true,  false, false, true  }, // 3
                new[] { false, true,  true,  false, false, true,  true  }, // 4
                new[] { true,  false, true,  true,  false, true,  true  }, // 5
                new[] { true,  false, true,  true,  true,  true,  true  }, // 6
                new[] { true,  true,  true,  false, false, false, false }, // 7
                new[] { true,  true,  true,  true,  true,  true,  true  }, // 8
                new[] { true,  true,  true,  true,  false, true,  true  }  // 9
            };

            bool[] s = segs[d];
            float midY = y + h * 0.5f;
            float topY = y + h;
            float rightX = x + w;

            if (s[0]) GLShapes.DrawLine(x, topY, rightX, topY, 2.5f, c);
            if (s[1]) GLShapes.DrawLine(rightX, midY, rightX, topY, 2.5f, c);
            if (s[2]) GLShapes.DrawLine(rightX, y, rightX, midY, 2.5f, c);
            if (s[3]) GLShapes.DrawLine(x, y, rightX, y, 2.5f, c);
            if (s[4]) GLShapes.DrawLine(x, y, x, midY, 2.5f, c);
            if (s[5]) GLShapes.DrawLine(x, midY, x, topY, 2.5f, c);
            if (s[6]) GLShapes.DrawLine(x, midY, rightX, midY, 2.5f, c);
        }

        public void Run() => Window.Run();
    }
}