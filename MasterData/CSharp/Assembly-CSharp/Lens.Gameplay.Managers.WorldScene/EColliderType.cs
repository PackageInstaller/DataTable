namespace Lens.Gameplay.Managers.WorldScene;

public enum EColliderType : byte
{
	None = byte.MaxValue,
	Box = 0,
	Sphere = 1,
	Mesh = 2,
	Capsule = 3
}
