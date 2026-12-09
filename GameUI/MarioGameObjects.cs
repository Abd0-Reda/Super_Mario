using System;
using System.Drawing;
using HT_Engine.GameObjects.Actors;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace GameUI
{
    public abstract class GameEntity : IActor
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public float SpeedX { get; set; }
        public float SpeedY { get; set; }
        public bool IsActive { get; set; } = true;

        public bool CheckIfIsPlayer() => this is PlayerEntity;
        public void LoadActorTexture(string path) { }
        public void Move(Vector2 vec) { X += vec.X; Y += vec.Y; }

        public abstract void RenderObject();
        public virtual void UpdateObject() { }
        public virtual void UpdateWithDelta(float dt) { }

        public bool Intersects(GameEntity other)
        {
            if (!IsActive || !other.IsActive) return false;
            return X < other.X + other.Width &&
                   X + Width > other.X &&
                   Y < other.Y + other.Height &&
                   Y + Height > other.Y;
        }
    }

    // 1. شخصية اللاعب
    public class PlayerEntity : GameEntity
    {
        public float VelocityY { get; set; }
        public bool IsGrounded { get; set; }
        public bool FacingRight { get; set; } = true;
        public float WalkAnimTimer { get; set; }
        public float InvulnerableTimer { get; set; } = 0f;
        public bool IsInvulnerable => InvulnerableTimer > 0f;

        public PlayerEntity(float x, float y)
        {
            X = x; Y = y; Width = 0.09f; Height = 0.14f;
            SpeedX = 0.78f;
        }

        public override void UpdateWithDelta(float dt)
        {
            if (InvulnerableTimer > 0f)
            {
                InvulnerableTimer -= dt;
                if (InvulnerableTimer < 0f) InvulnerableTimer = 0f;
            }
        }

        public override void RenderObject()
        {
            if (IsInvulnerable && ((int)(InvulnerableTimer * 16f) % 2 == 0))
                return;

            GL.PushMatrix();
            float cx = X + Width / 2f;
            float cy = Y + Height / 2f;
            GL.Translate(cx, cy, 0);

            float reflectX = FacingRight ? 1f : -1f;
            float squashY = IsGrounded ? (1f + 0.04f * (float)Math.Sin(WalkAnimTimer * 15f)) : 1.08f;
            GL.Scale(reflectX, squashY, 1f);

            GLShapes.DrawGradientQuad(-Width * 0.45f, -Height / 2f, Width * 0.9f, Height * 0.12f, Color.SaddleBrown, Color.Maroon);
            GLShapes.DrawGradientQuad(-Width / 2f, -Height * 0.38f, Width, Height * 0.42f, Color.RoyalBlue, Color.MidnightBlue);
            GLShapes.DrawEllipse(-Width * 0.15f, -Height * 0.12f, 0.007f, 0.007f, Color.Gold, Color.Orange, 10);
            GLShapes.DrawEllipse(Width * 0.18f, -Height * 0.12f, 0.007f, 0.007f, Color.Gold, Color.Orange, 10);
            GLShapes.DrawGradientQuad(-Width / 2f, Height * 0.04f, Width, Height * 0.22f, Color.Red, Color.DarkRed);
            GLShapes.DrawGradientQuad(-Width * 0.42f, Height * 0.24f, Width * 0.85f, Height * 0.18f, Color.PeachPuff, Color.SandyBrown);
            GLShapes.DrawEllipse(Width * 0.22f, Height * 0.33f, 0.009f, 0.013f, Color.White, Color.Black, 12);
            GLShapes.DrawGradientQuad(-Width * 0.45f, Height * 0.40f, Width * 1.15f, Height * 0.11f, Color.Crimson, Color.DarkRed);

            GL.PopMatrix();
        }
    }

    // 2. المنصات (ثابتة + أفقية + رأسية + قطرية)
    public class PlatformEntity : GameEntity
    {
        public bool IsMoving { get; set; }
        public float MinX { get; set; }
        public float MaxX { get; set; }
        public float MinY { get; set; }
        public float MaxY { get; set; }

        public PlatformEntity(
            float x, float y, float w, float h,
            bool moving = false,
            float rangeX = 0.3f, float speedX = 0.35f,
            float rangeY = 0f, float speedY = 0f)
        {
            X = x; Y = y; Width = w; Height = h;
            IsMoving = moving;
            MinX = x; MaxX = x + rangeX;
            MinY = y; MaxY = y + rangeY;
            SpeedX = moving ? speedX : 0f;
            SpeedY = moving ? speedY : 0f;
        }

        public override void UpdateWithDelta(float dt)
        {
            if (!IsMoving) return;

            if (SpeedX != 0f)
            {
                X += SpeedX * dt;
                if (X > MaxX) { X = MaxX; SpeedX = -Math.Abs(SpeedX); }
                if (X < MinX) { X = MinX; SpeedX = Math.Abs(SpeedX); }
            }

            if (SpeedY != 0f)
            {
                Y += SpeedY * dt;
                if (Y > MaxY) { Y = MaxY; SpeedY = -Math.Abs(SpeedY); }
                if (Y < MinY) { Y = MinY; SpeedY = Math.Abs(SpeedY); }
            }
        }

        public override void RenderObject()
        {
            float grassHeight = Math.Min(0.028f, Height * 0.35f);
            GLShapes.DrawGradientQuad(X, Y, Width, Height - grassHeight, Color.Peru, Color.SaddleBrown);

            bool isElevator = IsMoving && SpeedY != 0f;
            Color topGrass = isElevator ? Color.Cyan : (IsMoving ? Color.Gold : Color.LimeGreen);
            Color botGrass = isElevator ? Color.Teal : (IsMoving ? Color.DarkOrange : Color.ForestGreen);

            GLShapes.DrawGradientQuad(X, Y + Height - grassHeight, Width, grassHeight, topGrass, botGrass);
            GLShapes.DrawLine(X, Y + Height - grassHeight, X + Width, Y + Height - grassHeight, 2f, Color.DarkSlateGray);
        }
    }

    // 3. صندوق المفاجآت (?)
    public class QuestionBlockEntity : GameEntity
    {
        public bool IsUsed { get; set; } = false;
        public bool GrantsExtraLife { get; set; }
        private float bounceOffset = 0f;
        private float bounceTimer = 0f;

        public QuestionBlockEntity(float x, float y, bool grantsExtraLife = false)
        {
            X = x; Y = y; Width = 0.085f; Height = 0.095f;
            GrantsExtraLife = grantsExtraLife;
        }

        public void TriggerHit()
        {
            if (IsUsed) return;
            IsUsed = true;
            bounceTimer = 0.22f;
        }

        public override void UpdateWithDelta(float dt)
        {
            if (bounceTimer > 0f)
            {
                bounceTimer -= dt;
                bounceOffset = (float)Math.Sin((bounceTimer / 0.22f) * Math.PI) * 0.035f;
                if (bounceTimer <= 0f) bounceOffset = 0f;
            }
        }

        public override void RenderObject()
        {
            float drawY = Y + bounceOffset;
            if (!IsUsed)
            {
                GLShapes.DrawGradientQuad(X, drawY, Width, Height, Color.Gold, Color.DarkOrange);
                float cx = X + Width * 0.5f;
                GLShapes.DrawLine(cx - 0.014f, drawY + Height * 0.72f, cx + 0.014f, drawY + Height * 0.72f, 3f, Color.White);
                GLShapes.DrawLine(cx + 0.014f, drawY + Height * 0.72f, cx + 0.014f, drawY + Height * 0.52f, 3f, Color.White);
                GLShapes.DrawLine(cx + 0.014f, drawY + Height * 0.52f, cx, drawY + Height * 0.48f, 3f, Color.White);
                GLShapes.DrawLine(cx, drawY + Height * 0.48f, cx, drawY + Height * 0.35f, 3f, Color.White);
                GLShapes.DrawEllipse(cx, drawY + Height * 0.20f, 0.005f, 0.005f, Color.White, Color.White, 8);
            }
            else
            {
                GLShapes.DrawGradientQuad(X, drawY, Width, Height, Color.Sienna, Color.DarkSlateGray);
            }
        }
    }

    // 4. العملات الذهبية
    public class CoinEntity : GameEntity
    {
        private float angle = 0f;
        private float pulseTime = 0f;

        public CoinEntity(float x, float y)
        {
            X = x; Y = y; Width = 0.06f; Height = 0.06f;
        }

        public override void UpdateWithDelta(float dt)
        {
            if (!IsActive) return;
            angle += 180f * dt;
            pulseTime += 5f * dt;
        }

        public override void RenderObject()
        {
            if (!IsActive) return;
            GL.PushMatrix();
            float cx = X + Width / 2f;
            float cy = Y + Height / 2f;
            GL.Translate(cx, cy, 0);
            GL.Rotate(angle, 0, 0, 1);
            float scale = 1f + 0.15f * (float)Math.Sin(pulseTime);
            GL.Scale(scale, scale, 1f);

            GLShapes.DrawEllipse(0, 0, Width / 2f, Height / 2f, Color.Yellow, Color.DarkGoldenrod, 24);
            GLShapes.DrawEllipse(0, 0, Width * 0.25f, Height * 0.25f, Color.LightYellow, Color.Gold, 16);
            GL.PopMatrix();
        }
    }

    // 5. الأعداء (أشواك + عدو أرضي + عدو طائر)
    public class EnemyEntity : GameEntity
    {
        public bool IsSpike { get; set; }
        public bool IsFlying { get; set; }
        private float minX, maxX;
        private float baseY, waveAmplitude, waveFreq, wavePhase;

        public EnemyEntity(
            float x, float y, float w, float h,
            bool spike, float range = 0.4f, float speed = 0.65f,
            bool flying = false, float waveAmp = 0.18f, float waveFrequency = 3.2f)
        {
            X = x; Y = y; Width = w; Height = h;
            IsSpike = spike;
            IsFlying = flying;
            minX = x; maxX = x + range;
            SpeedX = spike ? 0f : speed;

            baseY = y;
            waveAmplitude = waveAmp;
            waveFreq = waveFrequency;
        }

        public override void UpdateWithDelta(float dt)
        {
            if (!IsActive || IsSpike) return;

            if (SpeedX != 0f)
            {
                X += SpeedX * dt;
                if (X > maxX) { X = maxX; SpeedX = -Math.Abs(SpeedX); }
                if (X < minX) { X = minX; SpeedX = Math.Abs(SpeedX); }
            }

            if (IsFlying)
            {
                wavePhase += waveFreq * dt;
                Y = baseY + (float)Math.Sin(wavePhase) * waveAmplitude;
            }
        }

        public override void RenderObject()
        {
            if (!IsActive) return;

            if (IsSpike)
            {
                GLShapes.DrawTriangle(X, Y, Width, Height, Color.Crimson);
                GLShapes.DrawTriangle(X + Width * 0.2f, Y, Width * 0.6f, Height * 0.7f, Color.Silver);
            }
            else if (IsFlying)
            {
                float cx = X + Width / 2f;
                float cy = Y + Height / 2f;
                float flap = (float)Math.Sin(wavePhase * 3.5f) * 0.025f;

                GL.Begin(PrimitiveType.Triangles);
                GL.Color3(Color.White);
                GL.Vertex2(cx - Width * 0.25f, cy);
                GL.Vertex2(cx - Width * 0.85f, cy + 0.03f + flap);
                GL.Vertex2(cx - Width * 0.45f, cy - 0.02f);

                GL.Vertex2(cx + Width * 0.25f, cy);
                GL.Vertex2(cx + Width * 0.85f, cy + 0.03f + flap);
                GL.Vertex2(cx + Width * 0.45f, cy - 0.02f);
                GL.End();

                GLShapes.DrawEllipse(cx, cy, Width * 0.45f, Height * 0.45f, Color.OrangeRed, Color.DarkRed, 18);
                GLShapes.DrawEllipse(cx - Width * 0.14f, cy + Height * 0.10f, 0.008f, 0.011f, Color.Yellow, Color.Black, 10);
                GLShapes.DrawEllipse(cx + Width * 0.14f, cy + Height * 0.10f, 0.008f, 0.011f, Color.Yellow, Color.Black, 10);
            }
            else
            {
                float cx = X + Width / 2f;
                float cy = Y + Height / 2f;
                GLShapes.DrawGradientQuad(X + Width * 0.15f, Y, Width * 0.22f, Height * 0.25f, Color.Black, Color.DimGray);
                GLShapes.DrawGradientQuad(X + Width * 0.63f, Y, Width * 0.22f, Height * 0.25f, Color.Black, Color.DimGray);
                GLShapes.DrawEllipse(cx, cy + Height * 0.08f, Width / 2f, Height * 0.42f, Color.MediumPurple, Color.Indigo, 20);
                GLShapes.DrawEllipse(cx - Width * 0.16f, cy + Height * 0.15f, 0.009f, 0.012f, Color.White, Color.Black, 10);
                GLShapes.DrawEllipse(cx + Width * 0.16f, cy + Height * 0.15f, 0.009f, 0.012f, Color.White, Color.Black, 10);
            }
        }
    }

    // 6. كرات النار التي يطلقها الزعيم (Fireball)
    public class FireballEntity : GameEntity
    {
        private float spinAngle = 0f;

        public FireballEntity(float x, float y, float speedX)
        {
            X = x; Y = y; Width = 0.045f; Height = 0.045f;
            SpeedX = speedX;
        }

        public override void UpdateWithDelta(float dt)
        {
            if (!IsActive) return;
            X += SpeedX * dt;
            spinAngle += 360f * dt;
            if (X < -1.15f || X > 1.15f) IsActive = false;
        }

        public override void RenderObject()
        {
            if (!IsActive) return;
            GL.PushMatrix();
            float cx = X + Width * 0.5f;
            float cy = Y + Height * 0.5f;
            GL.Translate(cx, cy, 0);
            GL.Rotate(spinAngle, 0, 0, 1);
            GLShapes.DrawEllipse(0, 0, Width * 0.5f, Height * 0.5f, Color.OrangeRed, Color.DarkRed, 14);
            GLShapes.DrawEllipse(0, 0, Width * 0.25f, Height * 0.25f, Color.Yellow, Color.Gold, 10);
            GL.PopMatrix();
        }
    }

    // 7. زعيم المرحلة الخامسة (Boss Entity - Bowser Style)
    public class BossEntity : GameEntity
    {
        public int MaxHP { get; private set; } = 3;
        public int CurrentHP { get; private set; } = 3;
        public float HurtTimer { get; private set; } = 0f;
        public bool IsHurt => HurtTimer > 0f;

        private float minX, maxX;
        private float groundY;
        private float velocityY = 0f;
        private float jumpCooldown = 2.0f;
        private float shootCooldown = 2.4f;

        public Action<float, float> OnShootFireball;

        public BossEntity(float x, float y, float patrolRange = 0.28f)
        {
            X = x; Y = y;
            groundY = y;
            Width = 0.15f; Height = 0.21f;
            minX = x; maxX = x + patrolRange;
            SpeedX = -0.32f;
        }

        public bool TakeHit()
        {
            if (!IsActive || IsHurt) return false;
            CurrentHP--;
            HurtTimer = 0.9f;
            velocityY = 0.85f;
            // زيادة سرعة الزعيم مع كل ضربة
            SpeedX = (SpeedX >= 0 ? 1f : -1f) * (Math.Abs(SpeedX) + 0.14f);

            if (CurrentHP <= 0)
            {
                CurrentHP = 0;
                IsActive = false;
                return true; // تم القضاء على الزعيم
            }
            return false;
        }

        public override void UpdateWithDelta(float dt)
        {
            if (!IsActive) return;

            if (HurtTimer > 0f)
            {
                HurtTimer -= dt;
                if (HurtTimer < 0f) HurtTimer = 0f;
            }

            // الحركة الأفقية ضمن منصة القلعة
            X += SpeedX * dt;
            if (X > maxX) { X = maxX; SpeedX = -Math.Abs(SpeedX); }
            if (X < minX) { X = minX; SpeedX = Math.Abs(SpeedX); }

            // القفز الدوري للزعيم
            jumpCooldown -= dt;
            if (jumpCooldown <= 0f && Y <= groundY + 0.001f)
            {
                velocityY = 1.05f;
                jumpCooldown = 2.3f;
            }

            velocityY -= 2.8f * dt;
            Y += velocityY * dt;
            if (Y < groundY)
            {
                Y = groundY;
                velocityY = 0f;
            }

            // إطلاق كرات النار
            shootCooldown -= dt;
            if (shootCooldown <= 0f)
            {
                shootCooldown = 2.5f;
                OnShootFireball?.Invoke(X - 0.03f, Y + Height * 0.45f);
            }
        }

        public override void RenderObject()
        {
            if (!IsActive) return;

            // شريط صحة الزعيم فوق رأسه (3 خانات)
            float barW = Width * 1.1f;
            float barH = 0.022f;
            float barX = X - (barW - Width) * 0.5f;
            float barY = Y + Height + 0.03f;
            GLShapes.DrawGradientQuad(barX, barY, barW, barH, Color.FromArgb(180, 20, 20, 20), Color.Black);
            float hpRatio = (float)CurrentHP / MaxHP;
            GLShapes.DrawGradientQuad(barX + 0.004f, barY + 0.003f, (barW - 0.008f) * hpRatio, barH - 0.006f, Color.LimeGreen, Color.Crimson);

            // وميض عند تلقي ضربة
            if (IsHurt && ((int)(HurtTimer * 18f) % 2 == 0))
                return;

            float cx = X + Width * 0.5f;

            // الدرع الشائك الخلفي (Shell)
            GLShapes.DrawEllipse(cx + Width * 0.14f, Y + Height * 0.46f, Width * 0.46f, Height * 0.42f, Color.DarkGreen, Color.DarkSlateGray, 18);
            GLShapes.DrawTriangle(X + Width * 0.72f, Y + Height * 0.55f, 0.035f, 0.035f, Color.White);
            GLShapes.DrawTriangle(X + Width * 0.75f, Y + Height * 0.35f, 0.035f, 0.035f, Color.White);

            // الجسم والبطن الذهبي
            GLShapes.DrawGradientQuad(X + Width * 0.12f, Y + Height * 0.14f, Width * 0.58f, Height * 0.52f, Color.Gold, Color.DarkOrange);
            // الأرجل الضخمة
            GLShapes.DrawGradientQuad(X + Width * 0.10f, Y, Width * 0.26f, Height * 0.18f, Color.ForestGreen, Color.DarkGreen);
            GLShapes.DrawGradientQuad(X + Width * 0.48f, Y, Width * 0.26f, Height * 0.18f, Color.ForestGreen, Color.DarkGreen);

            // الرأس والقرون والتاج الأحمر
            GLShapes.DrawGradientQuad(X + Width * 0.04f, Y + Height * 0.62f, Width * 0.56f, Height * 0.30f, Color.ForestGreen, Color.DarkGreen);
            GLShapes.DrawTriangle(X + Width * 0.12f, Y + Height * 0.90f, 0.025f, 0.035f, Color.Ivory);
            GLShapes.DrawTriangle(X + Width * 0.36f, Y + Height * 0.90f, 0.025f, 0.035f, Color.Ivory);
            // شعر/عرف أحمر
            GLShapes.DrawEllipse(cx - Width * 0.06f, Y + Height * 0.92f, 0.026f, 0.020f, Color.Crimson, Color.DarkRed, 12);
            // عين غاضبة
            GLShapes.DrawEllipse(X + Width * 0.18f, Y + Height * 0.78f, 0.012f, 0.015f, Color.Yellow, Color.Red, 10);
        }
    }

    // 8. السحب في الخلفية
    public class CloudEntity : GameEntity
    {
        public CloudEntity(float x, float y, float speed = 0.08f)
        {
            X = x; Y = y; Width = 0.25f; Height = 0.1f; SpeedX = speed;
        }

        public override void UpdateWithDelta(float dt)
        {
            X += SpeedX * dt;
            if (X > 1.2f) X = -1.2f;
        }

        public override void RenderObject()
        {
            GLShapes.DrawEllipse(X, Y, 0.14f, 0.05f, Color.White, Color.LightSteelBlue, 24);
            GLShapes.DrawEllipse(X + 0.08f, Y + 0.02f, 0.1f, 0.04f, Color.White, Color.AliceBlue, 24);
            GLShapes.DrawEllipse(X - 0.07f, Y + 0.01f, 0.09f, 0.035f, Color.White, Color.AliceBlue, 24);
        }
    }

    // 9. علم نهاية المرحلة (يدعم الإخفاء حتى هزيمة الزعيم)
    public class GoalFlagEntity : GameEntity
    {
        public GoalFlagEntity(float x, float y)
        {
            X = x; Y = y; Width = 0.08f; Height = 0.28f;
        }

        public override void RenderObject()
        {
            if (!IsActive) return;
            GLShapes.DrawLine(X, Y, X, Y + Height, 4f, Color.White);
            GLShapes.DrawEllipse(X, Y + Height, 0.012f, 0.012f, Color.Gold, Color.Orange, 12);
            GLShapes.DrawTriangle(X, Y + Height - 0.09f, 0.1f, 0.09f, Color.Gold);
        }
    }
}