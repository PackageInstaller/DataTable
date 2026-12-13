using System;

namespace Dest.Math;

[Serializable]
public struct Vector3D
{
	public const double kEpsilon = 1E-05;

	public double x;

	public double y;

	public double z;

	public double this[int _1]
	{
		get
		{
			return _1 switch
			{
				0 => x, 
				1 => y, 
				2 => z, 
				_ => throw new IndexOutOfRangeException("Invalid Vector3D index!"), 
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
			default:
				throw new IndexOutOfRangeException("Invalid Vector3D index!");
			}
		}
	}

	public Vector3D normalized => Normalize(this);

	public double magnitude => System.Math.Sqrt(x * x + y * y + z * z);

	public double sqrMagnitude => x * x + y * y + z * z;

	public static Vector3D zero => new Vector3D(0.0, 0.0, 0.0);

	public static Vector3D one => new Vector3D(1.0, 1.0, 1.0);

	public static Vector3D forward => new Vector3D(0.0, 0.0, 1.0);

	public static Vector3D back => new Vector3D(0.0, 0.0, -1.0);

	public static Vector3D up => new Vector3D(0.0, 1.0, 0.0);

	public static Vector3D down => new Vector3D(0.0, -1.0, 0.0);

	public static Vector3D left => new Vector3D(-1.0, 0.0, 0.0);

	public static Vector3D right => new Vector3D(1.0, 0.0, 0.0);

	public Vector3D(double _1, double _1, double _1)
	{
		x = _1;
		y = _1;
		z = _1;
	}

	public Vector3D(double _1, double _1)
	{
		x = _1;
		y = _1;
		z = 0.0;
	}

	public static Vector3D operator +(Vector3D _1, Vector3D _1)
	{
		return new Vector3D(_1.x + _1.x, _1.y + _1.y, _1.z + _1.z);
	}

	public static Vector3D operator -(Vector3D _1, Vector3D _1)
	{
		return new Vector3D(_1.x - _1.x, _1.y - _1.y, _1.z - _1.z);
	}

	public static Vector3D operator -(Vector3D _1)
	{
		return new Vector3D(0.0 - _1.x, 0.0 - _1.y, 0.0 - _1.z);
	}

	public static Vector3D operator *(Vector3D _1, double _1)
	{
		return new Vector3D(_1.x * _1, _1.y * _1, _1.z * _1);
	}

	public static Vector3D operator *(double _1, Vector3D _1)
	{
		return new Vector3D(_1.x * _1, _1.y * _1, _1.z * _1);
	}

	public static Vector3D operator /(Vector3D _1, double _1)
	{
		return new Vector3D(_1.x / _1, _1.y / _1, _1.z / _1);
	}

	public static bool operator ==(Vector3D _1, Vector3D _1)
	{
		return SqrMagnitude(_1 - _1) < 1E-05;
	}

	public static bool operator !=(Vector3D _1, Vector3D _1)
	{
		return SqrMagnitude(_1 - _1) >= 1E-05;
	}

	public static Vector3D Lerp(Vector3D _1, Vector3D _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		return new Vector3D(_1.x + (_1.x - _1.x) * _1, _1.y + (_1.y - _1.y) * _1, _1.z + (_1.z - _1.z) * _1);
	}

	public static Vector3D MoveTowards(Vector3D _1, Vector3D _1, double _1)
	{
		Vector3D vector3D = _1 - _1;
		double num = vector3D.magnitude;
		if (num <= _1 || num == 0.0)
		{
			return _1;
		}
		return _1 + vector3D / num * _1;
	}

	public void Set(double _1, double _1, double _1)
	{
		x = _1;
		y = _1;
		z = _1;
	}

	public static Vector3D Scale(Vector3D _1, Vector3D _1)
	{
		return new Vector3D(_1.x * _1.x, _1.y * _1.y, _1.z * _1.z);
	}

	public void Scale(Vector3D _1)
	{
		x *= _1.x;
		y *= _1.y;
		z *= _1.z;
	}

	public static Vector3D Cross(Vector3D _1, Vector3D _1)
	{
		return new Vector3D(_1.y * _1.z - _1.z * _1.y, _1.z * _1.x - _1.x * _1.z, _1.x * _1.y - _1.y * _1.x);
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2);
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is Vector3D vector3D))
		{
			return false;
		}
		if (x.Equals(vector3D.x) && y.Equals(vector3D.y))
		{
			return z.Equals(vector3D.z);
		}
		return false;
	}

	public static Vector3D Reflect(Vector3D _1, Vector3D _1)
	{
		return -2.0 * Dot(_1, _1) * _1 + _1;
	}

	public static Vector3D Normalize(Vector3D _1)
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
		object[] array = new object[3];
		int num = 0;
		string text = x.ToString(_1);
		array[num] = text;
		int num2 = 1;
		string text2 = y.ToString(_1);
		array[num2] = text2;
		int num3 = 2;
		string text3 = z.ToString(_1);
		array[num3] = text3;
		return string.Format("({0}, {1}, {2})", array);
	}

	public static double Dot(Vector3D _1, Vector3D _1)
	{
		return _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
	}

	public static Vector3D Project(Vector3D _1, Vector3D _1)
	{
		double num = Dot(_1, _1);
		if (num < 1.40129846432482E-45)
		{
			return zero;
		}
		return _1 * Dot(_1, _1) / num;
	}

	public static Vector3D Exclude(Vector3D _1, Vector3D _1)
	{
		return _1 - Project(_1, _1);
	}

	public static double Angle(Vector3D _1, Vector3D _1)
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

	public static double AngleForRad(Vector3D _1, Vector3D _1)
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
		return System.Math.Acos(num);
	}

	public static double Distance(Vector3D _1, Vector3D _1)
	{
		Vector3D vector3D = new Vector3D(_1.x - _1.x, _1.y - _1.y, _1.z - _1.z);
		return System.Math.Sqrt(vector3D.x * vector3D.x + vector3D.y * vector3D.y + vector3D.z * vector3D.z);
	}

	public static double DistancePow(Vector3D _1, Vector3D _1)
	{
		return (_1.x - _1.x) * (_1.x - _1.x) + (_1.y - _1.y) * (_1.y - _1.y) + (_1.z - _1.z) * (_1.z - _1.z);
	}

	public static double DistanceEx(Vector3D _1, Vector3D _1)
	{
		double num = System.Math.Abs(_1.x - _1.x);
		double num2 = System.Math.Abs(_1.y - _1.y);
		double num3 = System.Math.Abs(_1.z - _1.z);
		if (num == 0.0 && num2 == 0.0 && num3 == 0.0)
		{
			return 0.0;
		}
		if (num == 0.0 && num2 == 0.0)
		{
			return num3;
		}
		if (num == 0.0 && num3 == 0.0)
		{
			return num2;
		}
		if (num2 == 0.0 && num3 == 0.0)
		{
			return num;
		}
		if (num == 0.0)
		{
			double a = System.Math.Atan(num3 / num2);
			return num3 / System.Math.Sin(a);
		}
		if (num2 == 0.0)
		{
			double a2 = System.Math.Atan(num3 / num);
			return num3 / System.Math.Sin(a2);
		}
		if (num3 == 0.0)
		{
			double a3 = System.Math.Atan(num2 / num);
			return num2 / System.Math.Sin(a3);
		}
		double a4 = System.Math.Atan(num2 / num);
		double num4 = num2 / System.Math.Sin(a4);
		double a5 = System.Math.Atan(num4 / num3);
		return num4 / System.Math.Sin(a5);
	}

	public static Vector3D ClampMagnitude(Vector3D _1, double _1)
	{
		if (_1.sqrMagnitude > _1 * _1)
		{
			return _1.normalized * _1;
		}
		return _1;
	}

	public static double Magnitude(Vector3D _1)
	{
		return System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y + _1.z * _1.z);
	}

	public static double SqrMagnitude(Vector3D _1)
	{
		return _1.x * _1.x + _1.y * _1.y + _1.z * _1.z;
	}

	public static Vector3D Min(Vector3D _1, Vector3D _1)
	{
		return new Vector3D(System.Math.Min(_1.x, _1.x), System.Math.Min(_1.y, _1.y), System.Math.Min(_1.z, _1.z));
	}

	public static Vector3D Max(Vector3D _1, Vector3D _1)
	{
		return new Vector3D(System.Math.Max(_1.x, _1.x), System.Math.Max(_1.y, _1.y), System.Math.Max(_1.z, _1.z));
	}

	public static bool IsSameDirection(Vector3D _1, Vector3D _1)
	{
		return _1.normalized == _1.normalized;
	}

	public static bool IsInRangeSimilar(Vector3D _1, Vector3D _1, double _1)
	{
		if (_1.x <= _1.x + _1 && _1.x >= _1.x - _1 && _1.y <= _1.y + _1 && _1.y >= _1.y - _1 && _1.z <= _1.z + _1)
		{
			return _1.z >= _1.z - _1;
		}
		return false;
	}

	public static Vector3D GetNormalizedVerticalVector(Vector3D _1)
	{
		if (_1 == zero)
		{
			return zero;
		}
		Vector3D vector3D = zero;
		double num = 0.0;
		if (_1.x != 0.0)
		{
			num = _1.y + _1.z;
			vector3D.x = (0.0 - num) / _1.x;
			vector3D.y = (vector3D.z = 1.0);
		}
		else if (_1.y != 0.0)
		{
			num = _1.z;
			vector3D.y = (0.0 - num) / _1.y;
			vector3D.x = (vector3D.z = 1.0);
		}
		else if (_1.z != 0.0)
		{
			num = 0.0;
			vector3D.z = (0.0 - num) / _1.z;
			vector3D.x = (vector3D.y = 1.0);
		}
		return vector3D.normalized;
	}
}
