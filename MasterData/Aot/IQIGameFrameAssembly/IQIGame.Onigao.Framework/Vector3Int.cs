using System;

namespace IQIGame.Onigao.Framework;

public struct Vector3Int : IEquatable<Vector3Int>
{
	public int x;

	public int y;

	public int z;

	private static readonly Vector3Int s_Zero = new Vector3Int(0, 0, 0);

	private static readonly Vector3Int s_One = new Vector3Int(1, 1, 1);

	private static readonly Vector3Int s_Up = new Vector3Int(0, 1, 0);

	private static readonly Vector3Int s_Down = new Vector3Int(0, -1, 0);

	private static readonly Vector3Int s_Left = new Vector3Int(-1, 0, 0);

	private static readonly Vector3Int s_Right = new Vector3Int(1, 0, 0);

	private static readonly Vector3Int s_Forward = new Vector3Int(0, 0, 1);

	private static readonly Vector3Int s_Back = new Vector3Int(0, 0, -1);

	public static Vector3Int zero => s_Zero;

	public static Vector3Int one => s_One;

	public static Vector3Int up => s_Up;

	public static Vector3Int down => s_Down;

	public static Vector3Int left => s_Left;

	public static Vector3Int right => s_Right;

	public static Vector3Int forward => s_Forward;

	public static Vector3Int back => s_Back;

	public int sqrMagnitude => x * x + y * y + z * z;

	public int IntEulerAngles => ToIntEuler(this);

	public Vector3Int(int x, int y, int z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public void Set(int x, int y, int z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public static Vector3Int Min(Vector3Int lhs, Vector3Int rhs)
	{
		return new Vector3Int(Math.Min(lhs.x, rhs.x), Math.Min(lhs.y, rhs.y), Math.Min(lhs.z, rhs.z));
	}

	public static Vector3Int Max(Vector3Int lhs, Vector3Int rhs)
	{
		return new Vector3Int(Math.Max(lhs.x, rhs.x), Math.Max(lhs.y, rhs.y), Math.Max(lhs.z, rhs.z));
	}

	public static Vector3Int Scale(Vector3Int a, Vector3Int b)
	{
		return new Vector3Int(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	public void Scale(Vector3Int scale)
	{
		x *= scale.x;
		y *= scale.y;
		z *= scale.z;
	}

	public void Clamp(Vector3Int min, Vector3Int max)
	{
		x = Math.Max(min.x, x);
		x = Math.Min(max.x, x);
		y = Math.Max(min.y, y);
		y = Math.Min(max.y, y);
		z = Math.Max(min.z, z);
		z = Math.Min(max.z, z);
	}

	public static Vector3Int operator +(Vector3Int a, Vector3Int b)
	{
		return new Vector3Int(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	public static Vector3Int operator -(Vector3Int a, Vector3Int b)
	{
		return new Vector3Int(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	public static Vector3Int operator *(Vector3Int a, Vector3Int b)
	{
		return new Vector3Int(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	public static Vector3Int operator -(Vector3Int a)
	{
		return new Vector3Int(-a.x, -a.y, -a.z);
	}

	public static Vector3Int operator *(Vector3Int a, int b)
	{
		return new Vector3Int(a.x * b, a.y * b, a.z * b);
	}

	public static Vector3Int operator *(int a, Vector3Int b)
	{
		return new Vector3Int(a * b.x, a * b.y, a * b.z);
	}

	public static Vector3Int operator /(Vector3Int a, int b)
	{
		return new Vector3Int(a.x / b, a.y / b, a.z / b);
	}

	public static bool operator ==(Vector3Int lhs, Vector3Int rhs)
	{
		if (lhs.x == rhs.x && lhs.y == rhs.y)
		{
			return lhs.z == rhs.z;
		}
		return false;
	}

	public static bool operator !=(Vector3Int lhs, Vector3Int rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object other)
	{
		if (!(other is Vector3Int))
		{
			return false;
		}
		return Equals((Vector3Int)other);
	}

	public bool Equals(Vector3Int other)
	{
		return this == other;
	}

	public override int GetHashCode()
	{
		int hashCode = y.GetHashCode();
		int hashCode2 = z.GetHashCode();
		return x.GetHashCode() ^ (hashCode << 4) ^ (hashCode >> 28) ^ (hashCode2 >> 4) ^ (hashCode2 << 28);
	}

	public static Vector3Int FromIntEuler(int intEuler)
	{
		Vector3Int result = default;
		result.x = intEuler >> 18;
		result.y = (intEuler >> 9) & 0x1FF;
		result.z = intEuler & 0x1FF;
		return result;
	}

	public static int ToIntEuler(Vector3Int euler)
	{
		int num = WrapAngle(euler.x);
		int num2 = WrapAngle(euler.y);
		int num3 = WrapAngle(euler.z);
		return (num << 18) | (num2 << 9) | num3;
	}

	private static int WrapAngle(int angle)
	{
		angle %= 360;
		if (angle < 0)
		{
			angle += 360;
		}
		return angle;
	}

	public override string ToString()
	{
		return $"[{x}, {y}, {z}]";
	}
}
