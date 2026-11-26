using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class VectorExtension
{
	public static Vector2 ToVector2XZ(this Vector3 vec)
	{
		return new Vector2(vec.x, vec.z);
	}

	public static Vector2 ToVector2XZ(this Vector3 vec, float range)
	{
		return new Vector2(vec.x + range, vec.z + range);
	}

	public static Vector2 ToVector2XZ(this Vector3 vec, Vector2 extend)
	{
		return new Vector2(vec.x + extend.x, vec.z + extend.y);
	}

	public static Vector3 ToVector3(this Vector2 vec)
	{
		return new Vector3(vec.x, vec.y, 0f);
	}

	public static Vector3 ToVector3XZ(this Vector2 vec)
	{
		return new Vector3(vec.x, 0f, vec.y);
	}

	public static Vector3 toXZ(this Vector3 vec)
	{
		return new Vector3(vec.x, 0f, vec.z);
	}

	public static bool IsInfinityOrNaN(this Vector3 pos)
	{
		if (float.IsNaN(pos.x) || float.IsNaN(pos.y) || float.IsNaN(pos.z))
		{
			return true;
		}
		if (float.IsInfinity(pos.x) || float.IsInfinity(pos.y) || float.IsInfinity(pos.z))
		{
			return true;
		}
		return false;
	}
}
