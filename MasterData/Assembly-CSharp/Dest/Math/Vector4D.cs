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

	public double this[int _1]
	{
		get
		{
			return _1 switch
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
			switch (_1)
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

	public Vector4D(double _1, double _1, double _1, double _1)
	{
		x = _1;
		y = _1;
		z = _1;
		w = _1;
	}

	public Vector4D(double _1, double _1, double _1)
	{
		x = _1;
		y = _1;
		z = _1;
		w = 0.0;
	}

	public Vector4D(double _1, double _1)
	{
		x = _1;
		y = _1;
		z = 0.0;
		w = 0.0;
	}

	public static implicit operator Vector4D(Vector3D _1)
	{
		return new Vector4D(_1.x, _1.y, _1.z, 0.0);
	}

	public static implicit operator Vector3D(Vector4D _1)
	{
		return new Vector3D(_1.x, _1.y, _1.z);
	}

	public static implicit operator Vector4D(Vector2D _1)
	{
		return new Vector4D(_1.x, _1.y, 0.0, 0.0);
	}

	public static implicit operator Vector2D(Vector4D _1)
	{
		return new Vector2D(_1.x, _1.y);
	}

	public static Vector4D operator +(Vector4D _1, Vector4D _1)
	{
		return new Vector4D(_1.x + _1.x, _1.y + _1.y, _1.z + _1.z, _1.w + _1.w);
	}

	public static Vector4D operator -(Vector4D _1, Vector4D _1)
	{
		return new Vector4D(_1.x - _1.x, _1.y - _1.y, _1.z - _1.z, _1.w - _1.w);
	}

	public static Vector4D operator -(Vector4D _1)
	{
		return new Vector4D(0.0 - _1.x, 0.0 - _1.y, 0.0 - _1.z, 0.0 - _1.w);
	}

	public static Vector4D operator *(Vector4D _1, double _1)
	{
		return new Vector4D(_1.x * _1, _1.y * _1, _1.z * _1, _1.w * _1);
	}

	public static Vector4D operator *(double _1, Vector4D _1)
	{
		return new Vector4D(_1.x * _1, _1.y * _1, _1.z * _1, _1.w * _1);
	}

	public static Vector4D operator /(Vector4D _1, double _1)
	{
		return new Vector4D(_1.x / _1, _1.y / _1, _1.z / _1, _1.w / _1);
	}

	public static bool operator ==(Vector4D _1, Vector4D _1)
	{
		return SqrMagnitude(_1 - _1) < 9.999999747378752E-06;
	}

	public static bool operator !=(Vector4D _1, Vector4D _1)
	{
		return SqrMagnitude(_1 - _1) >= 9.999999747378752E-06;
	}

	public void Set(double _1, double _1, double _1, double _1)
	{
		x = _1;
		y = _1;
		z = _1;
		w = _1;
	}

	public static Vector4D Lerp(Vector4D _1, Vector4D _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		return new Vector4D(_1.x + (_1.x - _1.x) * _1, _1.y + (_1.y - _1.y) * _1, _1.z + (_1.z - _1.z) * _1, _1.w + (_1.w - _1.w) * _1);
	}

	public static Vector4D MoveTowards(Vector4D _1, Vector4D _1, double _1)
	{
		Vector4D vector4D = _1 - _1;
		double num = vector4D.magnitude;
		if (num <= _1 || num == 0.0)
		{
			return _1;
		}
		return _1 + vector4D / num * _1;
	}

	public static Vector4D Scale(Vector4D _1, Vector4D _1)
	{
		return new Vector4D(_1.x * _1.x, _1.y * _1.y, _1.z * _1.z, _1.w * _1.w);
	}

	public void Scale(Vector4D _1)
	{
		x *= _1.x;
		y *= _1.y;
		z *= _1.z;
		w *= _1.w;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is Vector4D vector4D))
		{
			return false;
		}
		if (x.Equals(vector4D.x) && y.Equals(vector4D.y) && z.Equals(vector4D.z))
		{
			return w.Equals(vector4D.w);
		}
		return false;
	}

	public static Vector4D Normalize(Vector4D _1)
	{
		double num = Magnitude(_1);
		if (num > 9.99999974737875E-06)
		{
			return _1 / num;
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

	public string ToString(string _1)
	{
		object[] array = new object[4];
		int num = 0;
		string text = x.ToString(_1);
		array[num] = text;
		int num2 = 1;
		string text2 = y.ToString(_1);
		array[num2] = text2;
		int num3 = 2;
		string text3 = z.ToString(_1);
		array[num3] = text3;
		int num4 = 3;
		string text4 = w.ToString(_1);
		array[num4] = text4;
		return string.Format("({0}, {1}, {2}, {3})", array);
	}

	public static double Dot(Vector4D _1, Vector4D _1)
	{
		return _1.x * _1.x + _1.y * _1.y + _1.z * _1.z + _1.w * _1.w;
	}

	public static Vector4D Project(Vector4D _1, Vector4D _1)
	{
		return _1 * Dot(_1, _1) / Dot(_1, _1);
	}

	public static double Distance(Vector4D _1, Vector4D _1)
	{
		return Magnitude(_1 - _1);
	}

	public static double Magnitude(Vector4D _1)
	{
		return System.Math.Sqrt(Dot(_1, _1));
	}

	public static double SqrMagnitude(Vector4D _1)
	{
		return Dot(_1, _1);
	}

	public double SqrMagnitude()
	{
		return Dot(this, this);
	}

	public static Vector4D Min(Vector4D _1, Vector4D _1)
	{
		return new Vector4D(System.Math.Min(_1.x, _1.x), System.Math.Min(_1.y, _1.y), System.Math.Min(_1.z, _1.z), System.Math.Min(_1.w, _1.w));
	}

	public static Vector4D Max(Vector4D _1, Vector4D _1)
	{
		return new Vector4D(System.Math.Max(_1.x, _1.x), System.Math.Max(_1.y, _1.y), System.Math.Max(_1.z, _1.z), System.Math.Max(_1.w, _1.w));
	}
}
