using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class MyVectorExtension
{
	public static MyVector2 ToVector2(this Vector2 vec)
	{
		return new MyVector2(vec.x.ToFloat(), vec.y.ToFloat());
	}

	public static MyVector3 ToVector3(this Vector3 vec)
	{
		return new MyVector3(vec.x.ToFloat(), vec.y.ToFloat(), vec.z.ToFloat());
	}

	public static MyVector2 ToVector2XZ(this MyVector3 vec)
	{
		return new MyVector2(vec.x, vec.z);
	}

	public static Vector2 ToVector2(this MyVector2 vec)
	{
		return new Vector2(vec.x.ToFloat(), vec.y.ToFloat());
	}

	public static Vector3 ToVector3(this MyVector2 vec)
	{
		return new Vector3(vec.x.ToFloat(), vec.y.ToFloat(), 0f);
	}

	public static MyVector3 ToVector3XZ(this MyVector2 vec)
	{
		return new MyVector3(vec.x, 0, vec.y);
	}

	public static Vector3 ToVector3(this MyVector3 vec)
	{
		return new Vector3(vec.x.ToFloat(), vec.y.ToFloat(), vec.z.ToFloat());
	}
}
