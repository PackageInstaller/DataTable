using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public struct Vector3Logic
{
	public float x;

	public float y;

	public float z;

	private static readonly Vector3Logic s_Zero = new Vector3Logic(0f, 0f, 0f);

	private static readonly Vector3Logic s_One = new Vector3Logic(1f, 1f, 1f);

	private static readonly Vector3Logic s_Up = new Vector3Logic(0f, 1f, 0f);

	private static readonly Vector3Logic s_Down = new Vector3Logic(0f, -1f, 0f);

	private static readonly Vector3Logic s_Left = new Vector3Logic(-1f, 0f, 0f);

	private static readonly Vector3Logic s_Right = new Vector3Logic(1f, 0f, 0f);

	private static readonly Vector3Logic s_Forward = new Vector3Logic(0f, 0f, 1f);

	private static readonly Vector3Logic s_Back = new Vector3Logic(0f, 0f, -1f);

	public static Vector3Logic zero => s_Zero;

	public static Vector3Logic one => s_One;

	public static Vector3Logic up => s_Up;

	public static Vector3Logic down => s_Down;

	public static Vector3Logic left => s_Left;

	public static Vector3Logic right => s_Right;

	public static Vector3Logic forward => s_Forward;

	public static Vector3Logic back => s_Back;

	public float sqrMagnitude => x * x + y * y + z * z;

	public float magnitude => (float)Math.Sqrt(sqrMagnitude);

	public Vector3Logic normalized => Normalized(this);

	public Vector3Logic(float x, float y)
	{
		this.x = x;
		this.y = y;
		z = 0f;
	}

	public Vector3Logic(float x, float y, float z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public void Set(float x, float y, float z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	private static Vector3Logic Normalized(Vector3Logic v)
	{
		float num = v.magnitude;
		if (num > 1E-05f)
		{
			return v / num;
		}
		return zero;
	}

	public static Vector3Logic Min(Vector3Logic lhs, Vector3Logic rhs)
	{
		return new Vector3Logic(Math.Min(lhs.x, rhs.x), Math.Min(lhs.y, rhs.y), Math.Min(lhs.z, rhs.z));
	}

	public static Vector3Logic Max(Vector3Logic lhs, Vector3Logic rhs)
	{
		return new Vector3Logic(Math.Max(lhs.x, rhs.x), Math.Max(lhs.y, rhs.y), Math.Max(lhs.z, rhs.z));
	}

	public static Vector3Logic Scale(Vector3Logic a, Vector3Logic b)
	{
		return new Vector3Logic(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	public void Scale(Vector3Logic scale)
	{
		x *= scale.x;
		y *= scale.y;
		z *= scale.z;
	}

	public void Clamp(Vector3Logic min, Vector3Logic max)
	{
		x = Math.Max(min.x, x);
		x = Math.Min(max.x, x);
		y = Math.Max(min.y, y);
		y = Math.Min(max.y, y);
		z = Math.Max(min.z, z);
		z = Math.Min(max.z, z);
	}

	public static Vector3Logic EulerXyToDirection(Vector3Logic euler, bool requireNormalized = true)
	{
		float num = euler.x * MathLogic.Deg2Rad;
		float num2 = euler.y * MathLogic.Deg2Rad;
		double num3 = Math.Cos(num);
		double num4 = num3 * Math.Sin(num2);
		double num5 = 0.0 - Math.Sin(num);
		num3 *= Math.Cos(num2);
		Vector3Logic result = new Vector3Logic((float)num4, (float)num5, (float)num3);
		if (requireNormalized)
		{
			return result.normalized;
		}
		return result;
	}

	public static Vector3Logic DirectionToEulerXy(Vector3Logic direction)
	{
		double num = Math.Atan2(direction.x, direction.z) * (double)MathLogic.Rad2Deg;
		double num2 = (0.0 - Math.Acos(Math.Sqrt(1f - direction.y * direction.y))) * (double)MathLogic.Rad2Deg;
		if (direction.y < 0f)
		{
			num2 = 0.0 - num2;
		}
		num2 = (num2 + 360.0) % 360.0;
		return new Vector3Logic((float)num2, (float)num, 0f);
	}

	public static Vector3Logic Lerp(Vector3Logic a, Vector3Logic b, float t)
	{
		t = MathLogic.Clamp01(t);
		return new Vector3Logic(a.x + (b.x - a.x) * t, a.y + (b.y - a.y) * t, a.z + (b.z - a.z) * t);
	}

	public static float Dot(Vector3Logic lhs, Vector3Logic rhs)
	{
		return lhs.x * rhs.x + lhs.y * rhs.y + lhs.z * rhs.z;
	}

	public static implicit operator Vector3Int(Vector3Logic v)
	{
		return new Vector3Int((int)v.x, (int)v.y, (int)v.z);
	}

	public static implicit operator Vector3Logic(Vector3Int v)
	{
		return new Vector3Logic(v.x, v.y, v.z);
	}

	public static Vector3Logic operator +(Vector3Logic a, Vector3Logic b)
	{
		return new Vector3Logic(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	public static Vector3Logic operator -(Vector3Logic a, Vector3Logic b)
	{
		return new Vector3Logic(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	public static Vector3Logic operator *(Vector3Logic a, Vector3Logic b)
	{
		return new Vector3Logic(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	public static Vector3Logic operator -(Vector3Logic a)
	{
		return new Vector3Logic(0f - a.x, 0f - a.y, 0f - a.z);
	}

	public static Vector3Logic operator *(Vector3Logic a, float b)
	{
		return new Vector3Logic(a.x * b, a.y * b, a.z * b);
	}

	public static Vector3Logic operator *(float a, Vector3Logic b)
	{
		return new Vector3Logic(a * b.x, a * b.y, a * b.z);
	}

	public static Vector3Logic operator /(Vector3Logic a, float b)
	{
		return new Vector3Logic(a.x / b, a.y / b, a.z / b);
	}

	public static bool operator ==(Vector3Logic lhs, Vector3Logic rhs)
	{
		if (lhs.x == rhs.x && lhs.y == rhs.y)
		{
			return lhs.z == rhs.z;
		}
		return false;
	}

	public static bool operator !=(Vector3Logic lhs, Vector3Logic rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object other)
	{
		if (!(other is Vector3Logic))
		{
			return false;
		}
		return Equals((Vector3Logic)other);
	}

	public bool Equals(Vector3Logic other)
	{
		return this == other;
	}

	public override int GetHashCode()
	{
		int hashCode = y.GetHashCode();
		int hashCode2 = z.GetHashCode();
		return x.GetHashCode() ^ (hashCode << 4) ^ (hashCode >> 28) ^ (hashCode2 >> 4) ^ (hashCode2 << 28);
	}

	public override string ToString()
	{
		return $"[{x}, {y}, {z}]";
	}
}
