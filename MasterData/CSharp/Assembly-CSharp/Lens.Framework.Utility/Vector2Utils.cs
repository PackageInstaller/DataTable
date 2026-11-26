using System;
using UnityEngine;

namespace Lens.Framework.Utility;

public static class Vector2Utils
{
	public static void RotateClockWise90(this ref Vector2 vector2, int tm = 1)
	{
		int num = tm & 1;
		int num2 = (tm & 2) >> 1;
		float num3 = ((num == 1) ? vector2.x : vector2.y);
		float num4 = ((num == 1) ? vector2.y : vector2.x);
		vector2.Set(num3 * (float)(1 + num2 * -2), num4 * (float)(1 + (num ^ num2) * -2));
	}

	public static Vector2 rotate90(this Vector2 vec, int dir)
	{
		float x = vec.x;
		if (dir >= 0)
		{
			vec.x = 0f - vec.y;
			vec.y = x;
		}
		else
		{
			vec.x = vec.y;
			vec.y = 0f - x;
		}
		return vec;
	}

	public static Vector2 nor(this Vector2 vec)
	{
		float magnitude = vec.magnitude;
		if (magnitude != 0f)
		{
			vec.x /= magnitude;
			vec.y /= magnitude;
		}
		return vec;
	}

	public static Vector2 cpy(this Vector2 vec)
	{
		return new Vector2(vec.x, vec.y);
	}

	public static Vector2 xy(this Vector3 point)
	{
		return new Vector2(point.x, point.y);
	}

	public static Vector2 xz(this Vector3 point)
	{
		return new Vector2(point.x, point.z);
	}

	public static Vector2 yx(this Vector3 point)
	{
		return new Vector2(point.y, point.x);
	}

	public static Vector2 zx(this Vector3 point)
	{
		return new Vector2(point.z, point.x);
	}

	public static Vector2 yz(this Vector3 point)
	{
		return new Vector2(point.y, point.z);
	}

	public static Vector2 zy(this Vector3 point)
	{
		return new Vector2(point.z, point.y);
	}

	public static int CheckQuadrant(Vector2 v)
	{
		if (v.x > 0f)
		{
			if (v.y > 0f)
			{
				return 1;
			}
			if (!(v.y < 0f))
			{
				return 0;
			}
			return 4;
		}
		if (!(v.x < 0f))
		{
			return 0;
		}
		if (v.y > 0f)
		{
			return 2;
		}
		if (!(v.y < 0f))
		{
			return 0;
		}
		return 3;
	}

	public static Vector2Int ConvertToVector2IntFloor(Vector2 v2)
	{
		return new Vector2Int(Mathf.FloorToInt(v2.x), Mathf.FloorToInt(v2.y));
	}

	public static Vector2Int GetSignOne(Vector2Int v)
	{
		return new Vector2Int(GetSignOne(v.x), GetSignOne(v.y));
	}

	public static Vector2 GetSignOne(Vector2 v)
	{
		return new Vector2(GetSignOne(v.x), GetSignOne(v.y));
	}

	public static int GetSignOne(int i, int equalZero = 0)
	{
		int result = equalZero;
		if (i > 0)
		{
			result = 1;
		}
		if (i < 0)
		{
			result = -1;
		}
		return result;
	}

	public static float GetSignOne(float i, float equalZero = 0f)
	{
		float result = equalZero;
		if (i > 0f)
		{
			result = 1f;
		}
		if (i < 0f)
		{
			result = -1f;
		}
		return result;
	}

	[Obsolete("返回值错误，需要修改")]
	public static Vector2 Rotate(this Vector2 v, float degree)
	{
		float num = Mathf.Cos(degree * (MathF.PI / 180f));
		float num2 = Mathf.Sin(degree * (MathF.PI / 180f));
		v.x = v.x * num - v.y * num2;
		v.y = v.x * num2 + v.y * num;
		return v;
	}

	public static Vector2 Rotate90(this Vector2 v, bool inverse = false)
	{
		int num = ((!inverse) ? 1 : (-1));
		v.x = (0f - v.y) * (float)num;
		v.y = v.x * (float)num;
		return v;
	}
}
