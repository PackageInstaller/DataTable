using System;

namespace Azur.Gameplay.World.Object;

[Flags]
public enum EPropertyValueType
{
	None = 0,
	Int = 1,
	Float = 2,
	Bool = 4,
	String = 8,
	Vector2 = 0x10,
	Vector3 = 0x20
}
