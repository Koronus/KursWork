using System.Numerics;

namespace My3DRenderer;

public class Camera
{
    public Vector3 Position { get; set; } = new Vector3(0, 0, 10);
    public Vector3 Target { get; set; } = Vector3.Zero;
    public Vector3 Up { get; set; } = Vector3.UnitY;
    
    public Matrix4x4 GetViewMatrix()
    {
        return Matrix4x4.CreateLookAt(Position, Target, Up);
    }
    
    public void MoveForward(float distance)
    {
        Vector3 forward = Vector3.Normalize(Target - Position);
        Position += forward * distance;
        Target += forward * distance;
    }
    
    public void MoveRight(float distance)
    {
        Vector3 forward = Vector3.Normalize(Target - Position);
        Vector3 right = Vector3.Normalize(Vector3.Cross(forward, Up));
        Position += right * distance;
        Target += right * distance;
    }
}