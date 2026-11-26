using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct MyVector3Int(int x, int y, int z) : IEquatable<MyVector3Int>
{
	public class Mathf
	{
		public static int Min(int a, int b)
		{
			if (a < b)
			{
				return a;
			}
			return b;
		}

		public static int Max(int a, int b)
		{
			if (a > b)
			{
				return a;
			}
			return b;
		}

		public static MyFloat Sqrt(MyFloat val)
		{
			return MyMath.Sqrt(val);
		}
	}

	private static readonly MyVector3Int s_Zero = new MyVector3Int(0, 0, 0);

	private static readonly MyVector3Int s_One = new MyVector3Int(1, 1, 1);

	private static readonly MyVector3Int s_Up = new MyVector3Int(0, 1, 0);

	private static readonly MyVector3Int s_Down = new MyVector3Int(0, -1, 0);

	private static readonly MyVector3Int s_Left = new MyVector3Int(-1, 0, 0);

	private static readonly MyVector3Int s_Right = new MyVector3Int(1, 0, 0);

	private int m_X = x;

	private int m_Y = y;

	private int m_Z = z;

	public int x
	{
		get
		{
			return m_X;
		}
		set
		{
			m_X = value;
		}
	}

	public int y
	{
		get
		{
			return m_Y;
		}
		set
		{
			m_Y = value;
		}
	}

	public int z
	{
		get
		{
			return m_Z;
		}
		set
		{
			m_Z = value;
		}
	}

	public int this[int index]
	{
		get
		{
			return index switch
			{
				0 => x, 
				1 => y, 
				2 => z, 
				_ => throw new IndexOutOfRangeException($"Invalid Vector3Int index addressed: {index}!"), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				x = value;
				break;
			case 1:
				y = value;
				break;
			case 2:
				z = value;
				break;
			default:
				throw new IndexOutOfRangeException($"Invalid Vector3Int index addressed: {index}!");
			}
		}
	}

	public MyFloat magnitude => Mathf.Sqrt(new MyFloat(x * x + y * y + z * z));

	public int sqrMagnitude => x * x + y * y + z * z;

	public static MyVector3Int zero => s_Zero;

	public static MyVector3Int one => s_One;

	public static MyVector3Int up => s_Up;

	public static MyVector3Int down => s_Down;

	public static MyVector3Int left => s_Left;

	public static MyVector3Int right => s_Right;

	public void Set(int x, int y, int z)
	{
		m_X = x;
		m_Y = y;
		m_Z = z;
	}

	public static MyFloat Distance(MyVector3Int a, MyVector3Int b)
	{
		return (a - b).magnitude;
	}

	public static MyVector3Int Min(MyVector3Int lhs, MyVector3Int rhs)
	{
		return new MyVector3Int(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y), Mathf.Min(lhs.z, rhs.z));
	}

	public static MyVector3Int Max(MyVector3Int lhs, MyVector3Int rhs)
	{
		return new MyVector3Int(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y), Mathf.Max(lhs.z, rhs.z));
	}

	public static MyVector3Int Scale(MyVector3Int a, MyVector3Int b)
	{
		return new MyVector3Int(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	public void Scale(MyVector3Int scale)
	{
		x *= scale.x;
		y *= scale.y;
		z *= scale.z;
	}

	public void Clamp(MyVector3Int min, MyVector3Int max)
	{
		x = MyMath.Max(min.x, x);
		x = MyMath.Min(max.x, x);
		y = MyMath.Max(min.y, y);
		y = MyMath.Min(max.y, y);
		z = MyMath.Max(min.z, z);
		z = MyMath.Min(max.z, z);
	}

	public static explicit operator MyVector2Int(MyVector3Int v)
	{
		return new MyVector2Int(v.x, v.y);
	}

	public static MyVector3Int operator +(MyVector3Int a, MyVector3Int b)
	{
		return new MyVector3Int(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	public static MyVector3Int operator -(MyVector3Int a, MyVector3Int b)
	{
		return new MyVector3Int(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	public static MyVector3Int operator *(MyVector3Int a, MyVector3Int b)
	{
		return new MyVector3Int(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	public static MyVector3Int operator *(MyVector3Int a, int b)
	{
		return new MyVector3Int(a.x * b, a.y * b, a.z * b);
	}

	public static bool operator ==(MyVector3Int lhs, MyVector3Int rhs)
	{
		if (lhs.x == rhs.x && lhs.y == rhs.y)
		{
			return lhs.z == rhs.z;
		}
		return false;
	}

	public static bool operator !=(MyVector3Int lhs, MyVector3Int rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object other)
	{
		if (!(other is MyVector3Int))
		{
			return false;
		}
		return Equals((MyVector3Int)other);
	}

	public bool Equals(MyVector3Int other)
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
		return $"({x}, {y}, {z})";
	}

	public string ToString(string format)
	{
		return $"({x.ToString(format)}, {y.ToString(format)}, {z.ToString(format)})";
	}
}
