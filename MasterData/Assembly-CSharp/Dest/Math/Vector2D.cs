using System;

namespace Dest.Math;

public struct Vector2D
{
	public const double kEpsilon = 1E-05;

	public double x;

	public double y;

	public double this[int _1]
	{
		get
		{
			return _1 switch
			{
				0 => x, 
				1 => y, 
				_ => throw new IndexOutOfRangeException("Invalid Vector2D index!"), 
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

	public Vector2D(double _1, double _1)
	{
		x = _1;
		y = _1;
	}

	public static implicit operator Vector2D(Vector3D _1)
	{
		return new Vector2D(_1.x, _1.y);
	}

	public static implicit operator Vector3D(Vector2D _1)
	{
		return new Vector3D(_1.x, _1.y, 0.0);
	}

	public static Vector2D operator +(Vector2D _1, Vector2D _1)
	{
		return new Vector2D(_1.x + _1.x, _1.y + _1.y);
	}

	public static Vector2D operator -(Vector2D _1, Vector2D _1)
	{
		return new Vector2D(_1.x - _1.x, _1.y - _1.y);
	}

	public static Vector2D operator -(Vector2D _1)
	{
		return new Vector2D(0.0 - _1.x, 0.0 - _1.y);
	}

	public static Vector2D operator *(Vector2D _1, double _1)
	{
		return new Vector2D(_1.x * _1, _1.y * _1);
	}

	public static Vector2D operator *(double _1, Vector2D _1)
	{
		return new Vector2D(_1.x * _1, _1.y * _1);
	}

	public static Vector2D operator /(Vector2D _1, double _1)
	{
		return new Vector2D(_1.x / _1, _1.y / _1);
	}

	public static bool operator ==(Vector2D _1, Vector2D _1)
	{
		return SqrMagnitude(_1 - _1) < 1E-05;
	}

	public static bool operator !=(Vector2D _1, Vector2D _1)
	{
		return SqrMagnitude(_1 - _1) >= 1E-05;
	}

	public void Set(double _1, double _1)
	{
		x = _1;
		y = _1;
	}

	public static Vector2D Lerp(Vector2D _1, Vector2D _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		return new Vector2D(_1.x + (_1.x - _1.x) * _1, _1.y + (_1.y - _1.y) * _1);
	}

	public static Vector2D MoveTowards(Vector2D _1, Vector2D _1, double _1)
	{
		Vector2D vector2D = _1 - _1;
		double num = vector2D.magnitude;
		if (num <= _1 || num == 0.0)
		{
			return _1;
		}
		return _1 + vector2D / num * _1;
	}

	public static Vector2D Scale(Vector2D _1, Vector2D _1)
	{
		return new Vector2D(_1.x * _1.x, _1.y * _1.y);
	}

	public void Scale(Vector2D _1)
	{
		x *= _1.x;
		y *= _1.y;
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

	public string ToString(string _1)
	{
		object[] array = new object[2];
		int num = 0;
		string text = x.ToString(_1);
		array[num] = text;
		int num2 = 1;
		string text2 = y.ToString(_1);
		array[num2] = text2;
		return string.Format("({0}, {1})", array);
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2);
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is Vector2D vector2D))
		{
			return false;
		}
		if (x.Equals(vector2D.x))
		{
			return y.Equals(vector2D.y);
		}
		return false;
	}

	public static double Dot(Vector2D _1, Vector2D _1)
	{
		return _1.x * _1.x + _1.y * _1.y;
	}

	public static double Angle(Vector2D _1, Vector2D _1)
	{
		double num = Dot(_1.normalized, _1.normalized);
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

	public static double Distance(Vector2D _1, Vector2D _1)
	{
		return (_1 - _1).magnitude;
	}

	public static double DistancePow(Vector2D _1, Vector2D _1)
	{
		return (_1 - _1).SqrMagnitude();
	}

	public static Vector2D ClampMagnitude(Vector2D _1, double _1)
	{
		if (_1.sqrMagnitude > _1 * _1)
		{
			return _1.normalized * _1;
		}
		return _1;
	}

	public static double SqrMagnitude(Vector2D _1)
	{
		return _1.x * _1.x + _1.y * _1.y;
	}

	public double SqrMagnitude()
	{
		return x * x + y * y;
	}

	public static Vector2D Min(Vector2D _1, Vector2D _1)
	{
		return new Vector2D(System.Math.Min(_1.x, _1.x), System.Math.Min(_1.y, _1.y));
	}

	public static Vector2D Max(Vector2D _1, Vector2D _1)
	{
		return new Vector2D(System.Math.Max(_1.x, _1.x), System.Math.Max(_1.y, _1.y));
	}
}
