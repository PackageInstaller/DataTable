using System;

namespace Dest.Math;

[Serializable]
public struct Vector4D
{
	public const double kEpsilon = 9.999999747378752E-06;

	public double x;

	public double y;

	public double z;

	public double w;

	public double this[int p1]
	{
		get
		{
			return p1 switch
			{
				0 => x, 
				1 => y, 
				2 => z, 
				3 => w, 
				_ => throw new IndexOutOfRangeException("Invalid Vector4D index!"), 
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
			case 2:
				z = value;
				break;
			case 3:
				w = value;
				break;
			default:
				throw new IndexOutOfRangeException("Invalid Vector4D index!");
			}
		}
	}

	public Vector4D normalized => Normalize(this);

	public double magnitude => System.Math.Sqrt(Dot(this, this));

	public double sqrMagnitude => Dot(this, this);

	public static Vector4D zero => new Vector4D(0.0, 0.0, 0.0, 0.0);

	public static Vector4D one => new Vector4D(1.0, 1.0, 1.0, 1.0);

	public Vector4D(double p1, double p2, double p3, double p4)
	{
		x = p1;
		y = p2;
		z = p3;
		w = p4;
	}

	public Vector4D(double p1, double p2, double p3)
	{
		x = p1;
		y = p2;
		z = p3;
		w = 0.0;
	}

	public Vector4D(double p1, double p2)
	{
		x = p1;
		y = p2;
		z = 0.0;
		w = 0.0;
	}

	public static implicit operator Vector4D(Vector3D p1)
	{
		return new Vector4D(p1.x, p1.y, p1.z, 0.0);
	}

	public static implicit operator Vector3D(Vector4D p1)
	{
		return new Vector3D(p1.x, p1.y, p1.z);
	}

	public static implicit operator Vector4D(Vector2D p1)
	{
		return new Vector4D(p1.x, p1.y, 0.0, 0.0);
	}

	public static implicit operator Vector2D(Vector4D p1)
	{
		return new Vector2D(p1.x, p1.y);
	}

	public static Vector4D operator +(Vector4D p1, Vector4D p2)
	{
		return new Vector4D(p1.x + p2.x, p1.y + p2.y, p1.z + p2.z, p1.w + p2.w);
	}

	public static Vector4D operator -(Vector4D p1, Vector4D p2)
	{
		return new Vector4D(p1.x - p2.x, p1.y - p2.y, p1.z - p2.z, p1.w - p2.w);
	}

	public static Vector4D operator -(Vector4D p1)
	{
		return new Vector4D(0.0 - p1.x, 0.0 - p1.y, 0.0 - p1.z, 0.0 - p1.w);
	}

	public static Vector4D operator *(Vector4D p1, double p2)
	{
		return new Vector4D(p1.x * p2, p1.y * p2, p1.z * p2, p1.w * p2);
	}

	public static Vector4D operator *(double p1, Vector4D p2)
	{
		return new Vector4D(p2.x * p1, p2.y * p1, p2.z * p1, p2.w * p1);
	}

	public static Vector4D operator /(Vector4D p1, double p2)
	{
		return new Vector4D(p1.x / p2, p1.y / p2, p1.z / p2, p1.w / p2);
	}

	public static bool operator ==(Vector4D p1, Vector4D p2)
	{
		return SqrMagnitude(p1 - p2) < 9.999999747378752E-06;
	}

	public static bool operator !=(Vector4D p1, Vector4D p2)
	{
		return SqrMagnitude(p1 - p2) >= 9.999999747378752E-06;
	}

	public void Set(double p1, double p2, double p3, double p4)
	{
		x = p1;
		y = p2;
		z = p3;
		w = p4;
	}

	public static Vector4D Lerp(Vector4D p1, Vector4D p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		return new Vector4D(p1.x + (p2.x - p1.x) * p3, p1.y + (p2.y - p1.y) * p3, p1.z + (p2.z - p1.z) * p3, p1.w + (p2.w - p1.w) * p3);
	}

	public static Vector4D MoveTowards(Vector4D p1, Vector4D p2, double p3)
	{
		Vector4D vector4D = p2 - p1;
		double num = vector4D.magnitude;
		if (num <= p3 || num == 0.0)
		{
			return p2;
		}
		return p1 + vector4D / num * p3;
	}

	public static Vector4D Scale(Vector4D p1, Vector4D p2)
	{
		return new Vector4D(p1.x * p2.x, p1.y * p2.y, p1.z * p2.z, p1.w * p2.w);
	}

	public void Scale(Vector4D p1)
	{
		x *= p1.x;
		y *= p1.y;
		z *= p1.z;
		w *= p1.w;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is Vector4D vector4D))
		{
			return false;
		}
		if (x.Equals(vector4D.x) && y.Equals(vector4D.y) && z.Equals(vector4D.z))
		{
			return w.Equals(vector4D.w);
		}
		return false;
	}

	public static Vector4D Normalize(Vector4D p1)
	{
		double num = Magnitude(p1);
		if (num > 9.99999974737875E-06)
		{
			return p1 / num;
		}
		return zero;
	}

	public void Normalize()
	{
		double num = Magnitude(this);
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
		object[] array = new object[4];
		int num = 0;
		string text = x.ToString(p1);
		array[num] = text;
		int num2 = 1;
		string text2 = y.ToString(p1);
		array[num2] = text2;
		int num3 = 2;
		string text3 = z.ToString(p1);
		array[num3] = text3;
		int num4 = 3;
		string text4 = w.ToString(p1);
		array[num4] = text4;
		return string.Format("({0}, {1}, {2}, {3})", array);
	}

	public static double Dot(Vector4D p1, Vector4D p2)
	{
		return p1.x * p2.x + p1.y * p2.y + p1.z * p2.z + p1.w * p2.w;
	}

	public static Vector4D Project(Vector4D p1, Vector4D p2)
	{
		return p2 * Dot(p1, p2) / Dot(p2, p2);
	}

	public static double Distance(Vector4D p1, Vector4D p2)
	{
		return Magnitude(p1 - p2);
	}

	public static double Magnitude(Vector4D p1)
	{
		return System.Math.Sqrt(Dot(p1, p1));
	}

	public static double SqrMagnitude(Vector4D p1)
	{
		return Dot(p1, p1);
	}

	public double SqrMagnitude()
	{
		return Dot(this, this);
	}

	public static Vector4D Min(Vector4D p1, Vector4D p2)
	{
		return new Vector4D(System.Math.Min(p1.x, p2.x), System.Math.Min(p1.y, p2.y), System.Math.Min(p1.z, p2.z), System.Math.Min(p1.w, p2.w));
	}

	public static Vector4D Max(Vector4D p1, Vector4D p2)
	{
		return new Vector4D(System.Math.Max(p1.x, p2.x), System.Math.Max(p1.y, p2.y), System.Math.Max(p1.z, p2.z), System.Math.Max(p1.w, p2.w));
	}
}
