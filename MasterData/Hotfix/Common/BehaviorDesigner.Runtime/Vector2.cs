using System;

namespace BehaviorDesigner.Runtime;

public struct Vector2(float x, float y)
{
	private static readonly Vector2 zeroVector = new Vector2(0f, 0f);

	public float x = x;

	public float y = y;

	public static Vector2 zero => zeroVector;

	public float magnitude => (float)Math.Sqrt((float)((double)x * (double)x + (double)y * (double)y));

	public float sqrMagnitude => (float)((double)x * (double)x + (double)y * (double)y);

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2);
	}

	public override bool Equals(object other)
	{
		if (other is Vector2 vector)
		{
			if (x.Equals(vector.x))
			{
				return y.Equals(vector.y);
			}
			return false;
		}
		return false;
	}

	public static Vector2 operator +(Vector2 a, Vector2 b)
	{
		return new Vector2(a.x + b.x, a.y + b.y);
	}

	public static Vector2 operator -(Vector2 a, Vector2 b)
	{
		return new Vector2(a.x - b.x, a.y - b.y);
	}

	public static Vector2 operator -(Vector2 a)
	{
		return new Vector2(0f - a.x, 0f - a.y);
	}

	public static Vector2 operator *(Vector2 a, float d)
	{
		return new Vector2(a.x * d, a.y * d);
	}

	public static Vector2 operator *(float d, Vector2 a)
	{
		return new Vector2(a.x * d, a.y * d);
	}

	public static Vector2 operator /(Vector2 a, float d)
	{
		return new Vector2(a.x / d, a.y / d);
	}

	public static bool operator ==(Vector2 lhs, Vector2 rhs)
	{
		return (double)(lhs - rhs).sqrMagnitude < 9.99999943962493E-11;
	}

	public static bool operator !=(Vector2 lhs, Vector2 rhs)
	{
		return !(lhs == rhs);
	}
}
