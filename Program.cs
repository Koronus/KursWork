using SFML.Graphics;
using SFML.Window;
using System.Numerics;
namespace My3DRenderer;



class MyClass
{
    static void Main(string[] args)
    {
        // ========== ТЕСТ ПАРСЕРА ==========
        var parser = new ObjParser();
        string path = Path.Combine("..", "..", "..", "models", "5.obj");
        parser.Parse(path);

        Console.WriteLine($"Вершин: {parser.Vertices.Count}");
        Console.WriteLine($"Нормалей: {parser.Normals.Count}");
        Console.WriteLine($"Треугольников: {parser.Triangles.Count}");

        for (int i = 0; i < parser.Triangles.Count; i++)
        {
            Console.WriteLine($"Треугольник {i+1}: {parser.Triangles[i]}");
        }
        // ==================================

     
        
        // ========== 2. НАСТРОЙКА ОКНА ==========
        uint width = 800;
        uint height = 600;
        var window = new RenderWindow(new VideoMode(width, height), "3D Renderer - Этап 3");
        window.Closed += (s, e) => window.Close();
        
        var image = new SFML.Graphics.Image(width, height);
        var texture = new Texture(width, height);
        var sprite = new Sprite(texture);

        // ========== 3. МАТРИЦЫ ==========
        // Ортогональная проекция
        Matrix4x4 projection = Matrix4x4.CreateOrthographic(5, 5, 0.1f, 20f);
                
        // Камера
        Vector3 cameraPos = new Vector3(0, 0, 10);
        Vector3 target = new Vector3(0, 0, 0);
        Vector3 up = new Vector3(0, 1, 0);
        Matrix4x4 view = Matrix4x4.CreateLookAt(cameraPos, target, up);
                
        // Общая матрица
        Matrix4x4 mvp = view * projection;
                
        // ========== 4. ГЛАВНЫЙ ЦИКЛ ==========
        while (window.IsOpen)
        {
            window.DispatchEvents();
                    
            // Очистка экрана (чёрный)
            for (uint x = 0; x < width; x++)
            for (uint y = 0; y < height; y++)
                image.SetPixel(x, y, Color.Black);
                    
            // Рисуем все вершины как точки
            foreach (var vertex in parser.Vertices)
            {
                // Преобразование 3D → 2D
                Vector4 v = new Vector4(vertex.X, vertex.Y, vertex.Z, 1);
                Vector4 transformed = Vector4.Transform(v, mvp);
                        
                // Перспективное деление
                float x = transformed.X / transformed.W;
                float y = transformed.Y / transformed.W;
                        
                // В экранные координаты
                int screenX = (int)((x + 1) * 0.5f * width);
                int screenY = (int)((1 - (y + 1) * 0.5f) * height);
                        
                // Рисуем точку
                if (screenX >= 0 && screenX < width && screenY >= 0 && screenY < height)
                {
                    image.SetPixel((uint)screenX, (uint)screenY, Color.White);
                }
            }
                    
            texture.Update(image);
            window.Draw(sprite);
            window.Display();
        }
    }
}


