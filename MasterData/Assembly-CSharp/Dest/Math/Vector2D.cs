using System;

namespace Dest.Math;

public struct Vector2D
{
	public const double kEpsilon = 1E-05;

	public double x;

	public double y;

	public double this[int p1]
	{
		get
		{
			return p1 switch
			{
				0 => x, 
				1 => y, 
				_ => throw new IndexOutOfRangeException("Invalid Vector2D index!"), 
			};
		}
		set
		{
			switch (p1)
			{
			case 0:
				x = value;
				break;
			case 1:
				y = value;
				break;
			default:
				throw new IndexOutOfRangeException("Invalid Vector2D index!");
			}
		}
	}

	public Vector2D normalized
	{
		get
		{
			Vector2D result = new Vector2D(x, y);
			result.Normalize();
			return result;
		}
	}

	public double magnitude => System.Math.Sqrt(x * x + y * y);

	public double sqrMagnitude => x * x + y * y;

	public static Vector2D zero => new Vector2D(0.0, 0.0);

	public static Vector2D one => new Vector2D(1.0, 1.0);

	public static Vector2D up => new Vector2D(0.0, 1.0);

	public static Vector2D right => new Vector2D(1.0, 0.0);

	public Vector2D(double p1, double p2)
	{
		x = p1;
		y = p2;
	}

	public static implicit operator Vector2D(Vector3D p1)
	{
		return new Vector2D(p1.x, p1.y);
	}

	public static implicit operator Vector3D(Vector2D p1)
	{
		return new Vector3D(p1.x, p1.y, 0.0);
	}

	public static Vector2D operator +(Vector2D p1, Vector2D p2)
	{
		return new Vector2D(p1.x + p2.x, p1.y + p2.y);
	}

	public static Vector2D operator -(Vector2D p1, Vector2D p2)
	{
		return new Vector2D(p1.x - p2.x, p1.y - p2.y);
	}

	public static Vector2D operator -(Vector2D p1)
	{
		return new Vector2D(0.0 - p1.x, 0.0 - p1.y);
	}

	public static Vector2D operator *(Vector2D p1, double p2)
	{
		return new Vector2D(p1.x * p2, p1.y * p2);
	}

	public static Vector2D operator *(double p1, Vector2D p2)
	{
		return new Vector2D(p2.x * p1, p2.y * p1);
	}

	public static Vector2D operator /(Vector2D p1, double p2)
	{
		return new Vector2D(p1.x / p2, p1.y / p2);
	}

	public static bool operator ==(Vector2D p1, Vector2D p2)
	{
		return SqrMagnitude(p1 - p2) < 1E-05;
	}

	public static bool operator !=(Vector2D p1, Vector2D p2)
	{
		return SqrMagnitude(p1 - p2) >= 1E-05;
	}

	public void Set(double p1, double p2)
	{
		x = p1;
		y = p2;
	}

	public static Vector2D Lerp(Vector2D p1, Vector2D p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		return new Vector2D(p1.x + (p2.x - p1.x) * p3, p1.y + (p2.y - p1.y) * p3);
	}

	public static Vector2D MoveTowards(Vector2D p1, Vector2D p2, double p3)
	{
		Vector2D vector2D = p2 - p1;
		double num = vector2D.magnitude;
		if (num <= p3 || num == 0.0)
		{
			return p2;
		}
		return p1 + vector2D / num * p3;
	}

	public static Vector2D Scale(Vector2D p1, Vector2D p2)
	{
		return new Vector2D(p1.x * p2.x, p1.y * p2.y);
	}

	public void Scale(Vector2D p1)
	{
		x *= p1.x;
		y *= p1.y;
	}

	public void Normalize()
	{
		double num = magnitude;
		if (num > 9.99999974737875E-06)
		{
			this /= num;
		}
		else
		{
			this = zero;
		}
	}

	public override string ToString()
	{
		string text = "F1";
		return ToString(text);
	}

	public string ToString(string p1)
	{
		object[] array = new object[2];
		int num = 0;
		string text = x.ToString(p1);
		array[num] = text;
		int num2 = 1;
		string text2 = y.ToString(p1);
		array[num2] = text2;
		return string.Format("({0}, {1})", array);
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2);
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is Vector2D vector2D))
		{
			return false;
		}
		if (x.Equals(vector2D.x))
		{
			return y.Equals(vector2D.y);
		}
		return false;
	}

	public static double Dot(Vector2D p1, Vector2D p2)
	{
		return p1.x * p2.x + p1.y * p2.y;
	}

	public static double Angle(Vector2D p1, Vector2D p2)
	{
		double num = Dot(p1.normalized, p2.normalized);
		if (num < -1.0)
		{
			num = -1.0;
		}
		else if (num > 1.0)
		{
			num = 1.0;
		}
		return System.Math.Acos(num) * 57.29578;
	}

	public static double Distance(Vector2D p1, Vector2D p2)
	{
		return (p1 - p2).magnitude;
	}

	public static double DistancePow(Vector2D p1, Vector2D p2)
	{
		return (p1 - p2).SqrMagnitude();
	}

	public static Vector2D ClampMagnitude(Vector2D p1, double p2)
	{
		if (p1.sqrMagnitude > p2 * p2)
		{
			return p1.normalized * p2;
		}
		return p1;
	}

	public static double SqrMagnitude(Vector2D p1)
	{
		return p1.x * p1.x + p1.y * p1.y;
	}

	public double SqrMagnitude()
	{
		return x * x + y * y;
	}

	public static Vector2D Min(Vector2D p1, Vector2D p2)
	{
		return new Vector2D(System.Math.Min(p1.x, p2.x), System.Math.Min(p1.y, p2.y));
	}

	public static Vector2D Max(Vector2D p1, Vector2D p2)
	{
		return new Vector2D(System.Math.Max(p1.x, p2.x), System.Math.Max(p1.y, p2.y));
	}
}
