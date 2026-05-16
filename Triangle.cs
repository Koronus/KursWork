using System.Numerics;

namespace My3DRenderer;

public class Triangle
{
    public Vector3 V1 { get; set; }
    public Vector3 V2 { get; set; }
    public Vector3 V3 { get; set; }
    
    // Для отладки
    public override string ToString()
    {
        return $"({V1.X:F2}, {V1.Y:F2}, {V1.Z:F2}) | ({V2.X:F2}, {V2.Y:F2}, {V2.Z:F2}) | ({V3.X:F2}, {V3.Y:F2}, {V3.Z:F2})";
    }
}