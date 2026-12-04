using System;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public struct FixedBVHBounds2D
{
	public Vector2Logic min { get; private set; }

	public Vector2Logic max { get; private set; }

	public FixedBVHBounds2D(Vector2Logic min, Vector2Logic max)
	{
		this.min = min;
		this.max = max;
	}

	public static FixedBVHBounds2D FromRect(RectLogic rect)
	{
		return new FixedBVHBounds2D(rect.min, rect.max);
	}

	public static FixedBVHBounds2D FromPosSize(Vector2Logic pos, Vector2Logic size)
	{
		Vector2Logic vector2Logic = size / 2f;
		Vector2Logic vector2Logic2 = pos - vector2Logic;
		Vector2Logic vector2Logic3 = pos + vector2Logic;
		return new FixedBVHBounds2D(vector2Logic2, vector2Logic3);
	}

	public static FixedBVHBounds2D FromPosSize(Vector3Logic pos, Vector3Logic size)
	{
		Vector3Logic vector3Logic = size / 2f;
		Vector3Logic vector3Logic2 = pos - vector3Logic;
		Vector3Logic vector3Logic3 = pos + vector3Logic;
		return new FixedBVHBounds2D(new Vector2Logic(vector3Logic2.x, vector3Logic2.z), new Vector2Logic(vector3Logic3.x, vector3Logic3.z));
	}

	public static FixedBVHBounds2D FromPosSizeRotationY(Vector2Logic pos, Vector2Logic size, float yRotation)
	{
		Vector2Logic vector2Logic = size / 2f;
		float num = yRotation * MathLogic.Deg2Rad;
		Vector2Logic vector2Logic2 = new Vector2Logic((float)Math.Cos(num), 0f - (float)Math.Sin(num));
		Vector2Logic vector2Logic3 = new Vector2Logic(0f - vector2Logic2.y, vector2Logic2.x);
		Vector2Logic vector2Logic4 = vector2Logic2 * vector2Logic.x;
		Vector2Logic vector2Logic5 = vector2Logic3 * vector2Logic.y;
		Vector2Logic lhs = pos - vector2Logic4 - vector2Logic5;
		Vector2Logic rhs = pos + vector2Logic4 + vector2Logic5;
		return new FixedBVHBounds2D(Vector2Logic.Min(lhs, rhs), Vector2Logic.Max(lhs, rhs));
	}

	public bool Intersects(FixedBVHBounds2D other)
	{
		if (!(max.x < other.min.x) && !(min.x > other.max.x) && !(max.y < other.min.y))
		{
			return !(min.y > other.max.y);
		}
		return false;
	}

	public bool Contains(Vector2Logic point)
	{
		if (point.x >= min.x && point.x <= max.x && point.y >= min.y)
		{
			return point.y <= max.y;
		}
		return false;
	}

	public bool IsEqual(FixedBVHBounds2D other)
	{
		if (min == other.min)
		{
			return max == other.max;
		}
		return false;
	}
}
