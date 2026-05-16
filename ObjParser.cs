using System.Globalization;
using System.Numerics;
using My3DRenderer;

public class ObjParser
{
    public List<Vector3> Vertices { get; } = new();
    public List<Triangle> Triangles { get; } = new();
    public List<Vector3> Normals { get; } = new();
    
    public void Parse(string path)
    {
        foreach (var line in File.ReadLines(path))
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) continue;
            
            switch (parts[0])
            {
                case "v": // Вершина: v x y z
                    Vertices.Add(new Vector3(
                        ParseFloat(parts[1]),
                        ParseFloat(parts[2]),
                        ParseFloat(parts[3])
                    ));
                    break;
                    
                case "vn": // Нормаль: vn nx ny nz
                    Normals.Add(new Vector3(
                        ParseFloat(parts[1]),
                        ParseFloat(parts[2]),
                        ParseFloat(parts[3])
                    ));
                    break;
                    
                case "f": // Грань: f v1/vt1/vn1 v2/vt2/vn2 v3/vt3/vn3
                    if (parts.Length >= 4)
                    {
                        // Извлекаем индексы из формата v/vt/vn
                        var v1 = ParseFaceVertex(parts[1]);
                        var v2 = ParseFaceVertex(parts[2]);
                        var v3 = ParseFaceVertex(parts[3]);
                        
                        Triangles.Add(new Triangle
                        {
                            V1 = Vertices[v1.vertexIndex],
                            V2 = Vertices[v2.vertexIndex],
                            V3 = Vertices[v3.vertexIndex]
                        });
                    }
                    break;
            }
        }
    }
    
    private float ParseFloat(string value)
    {
        // Заменяем запятую на точку, если есть
        value = value.Replace(',', '.');
        return float.Parse(value, CultureInfo.InvariantCulture);
    }
    
    private (int vertexIndex, int texIndex, int normalIndex) ParseFaceVertex(string token)
    {
        var indices = token.Split('/');
        int vIdx = int.Parse(indices[0]) - 1; // OBJ с 1, C# с 0
        int vtIdx = indices.Length > 1 && !string.IsNullOrEmpty(indices[1]) ? int.Parse(indices[1]) - 1 : -1;
        int vnIdx = indices.Length > 2 && !string.IsNullOrEmpty(indices[2]) ? int.Parse(indices[2]) - 1 : -1;
        
        return (vIdx, vtIdx, vnIdx);
    }
}