using System;

namespace Lens.Gameplay.Modules.BigWorld;

public struct MyVector2Int(int x, int y) : IEquatable<MyVector2Int>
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

	private static readonly MyVector2Int s_Zero = new MyVector2Int(0, 0);

	private static readonly MyVector2Int s_One = new MyVector2Int(1, 1);

	private static readonly MyVector2Int s_Up = new MyVector2Int(0, 1);

	private static readonly MyVector2Int s_Down = new MyVector2Int(0, -1);

	private static readonly MyVector2Int s_Left = new MyVector2Int(-1, 0);

	private static readonly MyVector2Int s_Right = new MyVector2Int(1, 0);

	private int m_X = x;

	private int m_Y = y;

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

	public int this[int index]
	{
		get
		{
			return index switch
			{
				0 => x, 
				1 => y, 
				_ => throw new IndexOutOfRangeException($"Invalid Vector2Int index addressed: {index}!"), 
			};
		}
		set
		{
			switch (index)
			{
			default:
				throw new IndexOutOfRangeException($"Invalid Vector2Int index addressed: {index}!");
			case 1:
				y = value;
				break;
			case 0:
				x = value;
				break;
			}
		}
	}

	public MyFloat magnitude => Mathf.Sqrt(new MyFloat(x * x + y * y));

	public int sqrMagnitude => x * x + y * y;

	public static MyVector2Int zero => s_Zero;

	public static MyVector2Int one => s_One;

	public static MyVector2Int up => s_Up;

	public static MyVector2Int down => s_Down;

	public static MyVector2Int left => s_Left;

	public static MyVector2Int right => s_Right;

	public void Set(int x, int y)
	{
		m_X = x;
		m_Y = y;
	}

	public static MyFloat Distance(MyVector2Int a, MyVector2Int b)
	{
		int num = a.x - b.x;
		int num2 = a.y - b.y;
		return Mathf.Sqrt(new MyFloat(num * num + num2 * num2));
	}

	public static MyVector2Int Min(MyVector2Int lhs, MyVector2Int rhs)
	{
		return new MyVector2Int(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y));
	}

	public static MyVector2Int Max(MyVector2Int lhs, MyVector2Int rhs)
	{
		return new MyVector2Int(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y));
	}

	public static MyVector2Int Scale(MyVector2Int a, MyVector2Int b)
	{
		return new MyVector2Int(a.x * b.x, a.y * b.y);
	}

	public void Scale(MyVector2Int scale)
	{
		x *= scale.x;
		y *= scale.y;
	}

	public void Clamp(MyVector2Int min, MyVector2Int max)
	{
		x = MyMath.Max(min.x, x);
		x = MyMath.Min(max.x, x);
		y = MyMath.Max(min.y, y);
		y = MyMath.Min(max.y, y);
	}

	public static explicit operator MyVector3Int(MyVector2Int v)
	{
		return new MyVector3Int(v.x, v.y, 0);
	}

	public static MyVector2Int operator +(MyVector2Int a, MyVector2Int b)
	{
		return new MyVector2Int(a.x + b.x, a.y + b.y);
	}

	public static MyVector2Int operator -(MyVector2Int a, MyVector2Int b)
	{
		return new MyVector2Int(a.x - b.x, a.y - b.y);
	}

	public static MyVector2Int operator *(MyVector2Int a, MyVector2Int b)
	{
		return new MyVector2Int(a.x * b.x, a.y * b.y);
	}

	public static MyVector2Int operator *(MyVector2Int a, int b)
	{
		return new MyVector2Int(a.x * b, a.y * b);
	}

	public static bool operator ==(MyVector2Int lhs, MyVector2Int rhs)
	{
		if (lhs.x == rhs.x)
		{
			return lhs.y == rhs.y;
		}
		return false;
	}

	public static bool operator !=(MyVector2Int lhs, MyVector2Int rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object other)
	{
		if (!(other is MyVector2Int))
		{
			return false;
		}
		return Equals((MyVector2Int)other);
	}

	public bool Equals(MyVector2Int other)
	{
		if (x.Equals(other.x))
		{
			return y.Equals(other.y);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2);
	}

	public override string ToString()
	{
		return $"({x}, {y})";
	}
}
