using System;
using UnityEngine;

namespace IQIGame.Onigao.Framework;

public struct BVHBounds2D
{
	public Vector2 min { get; private set; }

	public Vector2 max { get; private set; }

	public BVHBounds2D(Vector2 min, Vector2 max)
	{
		this.min = min;
		this.max = max;
	}

	public static BVHBounds2D FromRect(Rect rect)
	{
		return new BVHBounds2D(rect.min, rect.max);
	}

	public static BVHBounds2D FromPosSize(Vector2 pos, Vector2 size)
	{
		Vector2 vector = size / 2f;
		return new BVHBounds2D(pos - vector, pos + vector);
	}

	public static BVHBounds2D FromPosSize(Vector3 pos, Vector3 size)
	{
		Vector3 vector = size / 2f;
		Vector3 vector2 = pos - vector;
		Vector3 vector3 = pos + vector;
		return new BVHBounds2D(new Vector2(vector2.x, vector2.z), new Vector2(vector3.x, vector3.z));
	}

	public static BVHBounds2D FromPosSizeRotationY(Vector2 pos, Vector2 size, float yRotation)
	{
		double num = (double)yRotation * Math.PI / 180.0;
		Vector2 vector = size / 2f;
		Vector2 vector2 = new Vector2((float)Math.Cos(num), 0f - (float)Math.Sin(num));
		Vector2 vector3 = new Vector2(0f - vector2.y, vector2.x);
		Vector2 vector4 = vector2 * vector.x;
		Vector2 vector5 = vector3 * vector.y;
		Vector2 vector6 = new Vector2(Math.Abs(vector4.x) + Math.Abs(vector5.x), Math.Abs(vector4.y) + Math.Abs(vector5.y));
		return new BVHBounds2D(pos - vector6, pos + vector6);
	}

	public bool Intersects(BVHBounds2D other)
	{
		if (!(max.x < other.min.x) && !(min.x > other.max.x) && !(max.y < other.min.y))
		{
			return !(min.y > other.max.y);
		}
		return false;
	}

	public bool Contains(Vector2 point)
	{
		if (point.x >= min.x && point.x <= max.x && point.y >= min.y)
		{
			return point.y <= max.y;
		}
		return false;
	}

	public bool IsEqual(BVHBounds2D other)
	{
		if (min == other.min)
		{
			return max == other.max;
		}
		return false;
	}
}
