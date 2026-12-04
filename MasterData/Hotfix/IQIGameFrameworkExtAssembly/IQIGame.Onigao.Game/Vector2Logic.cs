using System;

namespace IQIGame.Onigao.Game;

public struct Vector2Logic : IEquatable<Vector2Logic>
{
	public float x;

	public float y;

	private static readonly Vector2Logic s_Zero = new Vector2Logic(0f, 0f);

	private static readonly Vector2Logic s_One = new Vector2Logic(1f, 1f);

	private static readonly Vector2Logic s_Up = new Vector2Logic(0f, 1f);

	private static readonly Vector2Logic s_Down = new Vector2Logic(0f, -1f);

	private static readonly Vector2Logic s_Left = new Vector2Logic(-1f, 0f);

	private static readonly Vector2Logic s_Right = new Vector2Logic(1f, 0f);

	public static Vector2Logic zero => s_Zero;

	public static Vector2Logic one => s_One;

	public static Vector2Logic up => s_Up;

	public static Vector2Logic down => s_Down;

	public static Vector2Logic left => s_Left;

	public static Vector2Logic right => s_Right;

	public float sqrMagnitude => x * x + y * y;

	public float magnitude => (float)Math.Sqrt(sqrMagnitude);

	public Vector2Logic normalized => Normalized(this);

	public Vector2Logic(float x, float y)
	{
		this.x = x;
		this.y = y;
	}

	public void Set(float x, float y)
	{
		this.x = x;
		this.y = y;
	}

	private static Vector2Logic Normalized(Vector2Logic v)
	{
		float num = v.magnitude;
		if (num > 1E-05f)
		{
			return v / num;
		}
		return zero;
	}

	public static Vector2Logic Min(Vector2Logic lhs, Vector2Logic rhs)
	{
		return new Vector2Logic(Math.Min(lhs.x, rhs.x), Math.Min(lhs.y, rhs.y));
	}

	public static Vector2Logic Max(Vector2Logic lhs, Vector2Logic rhs)
	{
		return new Vector2Logic(Math.Max(lhs.x, rhs.x), Math.Max(lhs.y, rhs.y));
	}

	public static Vector2Logic Scale(Vector2Logic a, Vector2Logic b)
	{
		return new Vector2Logic(a.x * b.x, a.y * b.y);
	}

	public void Scale(Vector2Logic scale)
	{
		x *= scale.x;
		y *= scale.y;
	}

	public void Clamp(Vector2Logic min, Vector2Logic max)
	{
		x = Math.Max(min.x, x);
		x = Math.Min(max.x, x);
		y = Math.Max(min.y, y);
		y = Math.Min(max.y, y);
	}

	public static float Dot(Vector2Logic lhs, Vector2Logic rhs)
	{
		return lhs.x * rhs.x + lhs.y * rhs.y;
	}

	public static implicit operator Vector3Logic(Vector2Logic v)
	{
		return new Vector3Logic(v.x, v.y, 0f);
	}

	public static implicit operator Vector2Logic(Vector3Logic v)
	{
		return new Vector2Logic(v.x, v.y);
	}

	public static Vector2Logic operator +(Vector2Logic a, Vector2Logic b)
	{
		return new Vector2Logic(a.x + b.x, a.y + b.y);
	}

	public static Vector2Logic operator -(Vector2Logic a, Vector2Logic b)
	{
		return new Vector2Logic(a.x - b.x, a.y - b.y);
	}

	public static Vector2Logic operator *(Vector2Logic a, Vector2Logic b)
	{
		return new Vector2Logic(a.x * b.x, a.y * b.y);
	}

	public static Vector2Logic operator -(Vector2Logic a)
	{
		return new Vector2Logic(0f - a.x, 0f - a.y);
	}

	public static Vector2Logic operator *(Vector2Logic a, float b)
	{
		return new Vector2Logic(a.x * b, a.y * b);
	}

	public static Vector2Logic operator *(float a, Vector2Logic b)
	{
		return new Vector2Logic(a * b.x, a * b.y);
	}

	public static Vector2Logic operator /(Vector2Logic a, float b)
	{
		return new Vector2Logic(a.x / b, a.y / b);
	}

	public static bool operator ==(Vector2Logic lhs, Vector2Logic rhs)
	{
		if (lhs.x == rhs.x)
		{
			return lhs.y == rhs.y;
		}
		return false;
	}

	public static bool operator !=(Vector2Logic lhs, Vector2Logic rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object other)
	{
		if (!(other is Vector2Logic))
		{
			return false;
		}
		return Equals((Vector2Logic)other);
	}

	public bool Equals(Vector2Logic other)
	{
		return this == other;
	}

	public override int GetHashCode()
	{
		int hashCode = y.GetHashCode();
		return x.GetHashCode() ^ (hashCode << 4) ^ (hashCode >> 28);
	}

	public override string ToString()
	{
		return $"[{x}, {y}]";
	}
}
