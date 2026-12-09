using System;
using System.Drawing;
using OpenTK;
using OpenTK.Graphics.OpenGL;

namespace GameUI
{
    public static class GLShapes
    {
        // 1. دالة رسم مستطيل بتدرج لوني للرؤوس (Quads + Vertex Colors)
        public static void DrawGradientQuad(float x, float y, float width, float height, Color topColor, Color bottomColor)
        {
            GL.Begin(PrimitiveType.Quads);
            GL.Color3(bottomColor); GL.Vertex2(x, y);
            GL.Color3(bottomColor); GL.Vertex2(x + width, y);
            GL.Color3(topColor);    GL.Vertex2(x + width, y + height);
            GL.Color3(topColor);    GL.Vertex2(x, y + height);
            GL.End();
        }

        // 2. دالة رسم مثلث للعقبات (Triangles Primitive)
        public static void DrawTriangle(float x, float y, float width, float height, Color color)
        {
            GL.Begin(PrimitiveType.Triangles);
            GL.Color3(color);
            GL.Vertex2(x, y);
            GL.Vertex2(x + width, y);
            GL.Vertex2(x + width / 2f, y + height);
            GL.End();
        }

        // 3. دالة رسم خط (Lines Primitive) لسارية العلم والحدود
        public static void DrawLine(float x1, float y1, float x2, float y2, float lineWidth, Color color)
        {
            GL.LineWidth(lineWidth);
            GL.Begin(PrimitiveType.Lines);
            GL.Color3(color);
            GL.Vertex2(x1, y1);
            GL.Vertex2(x2, y2);
            GL.End();
        }

        // 4. دالة رسم دائرة أو شكل بيضاوي (Circle / Ellipse using TriangleFan)
        public static void DrawEllipse(float centerX, float centerY, float radiusX, float radiusY, Color centerColor, Color edgeColor, int segments = 32)
        {
            GL.Begin(PrimitiveType.TriangleFan);
            GL.Color3(centerColor);
            GL.Vertex2(centerX, centerY);

            GL.Color3(edgeColor);
            for (int i = 0; i <= segments; i++)
            {
                double angle = 2.0 * Math.PI * i / segments;
                float x = centerX + (float)(radiusX * Math.Cos(angle));
                float y = centerY + (float)(radiusY * Math.Sin(angle));
                GL.Vertex2(x, y);
            }
            GL.End();
        }
    }
}