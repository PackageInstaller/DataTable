using System;

namespace Dest.Math;

[Serializable]
public struct Quaternion(double _1, double _1, double _1, double _1)
{
	public const double kEpsilon = 9.999999974752427E-07;

	private double _x = _1;

	private double _y = _1;

	private double _z = _1;

	private double _w = _1;

	private Vector3D? m_eulerAngles = null;

	private double? m_angleAxisAngle = null;

	private Vector3D? m_angleAxisAxis = null;

	public double x
	{
		get
		{
			return _x;
		}
		set
		{
			_x = value;
			SetDirty();
		}
	}

	public double y
	{
		get
		{
			return _y;
		}
		set
		{
			_y = value;
			SetDirty();
		}
	}

	public double z
	{
		get
		{
			return _z;
		}
		set
		{
			_z = value;
			SetDirty();
		}
	}

	public double w
	{
		get
		{
			return _w;
		}
		set
		{
			_w = value;
			SetDirty();
		}
	}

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
				_ => throw new IndexOutOfRangeException("Invalid Quaternion index!"), 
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
				throw new IndexOutOfRangeException("Invalid Quaternion index!");
			}
		}
	}

	public static Quaternion identity => new Quaternion(0.0, 0.0, 0.0, 1.0);

	public Vector3D eulerAngles
	{
		get
		{
			if (!m_eulerAngles.HasValue)
			{
				m_eulerAngles = Internal_ToEulerRad(this) * 57.295780181884766;
			}
			return m_eulerAngles.Value;
		}
	}

	private void SetDirty()
	{
		m_eulerAngles = null;
		m_angleAxisAngle = null;
		m_angleAxisAxis = null;
	}

	public static Quaternion operator *(Quaternion _1, Quaternion _1)
	{
		return new Quaternion(_1.w * _1.x + _1.x * _1.w + _1.y * _1.z - _1.z * _1.y, _1.w * _1.y + _1.y * _1.w + _1.z * _1.x - _1.x * _1.z, _1.w * _1.z + _1.z * _1.w + _1.x * _1.y - _1.y * _1.x, _1.w * _1.w - _1.x * _1.x - _1.y * _1.y - _1.z * _1.z);
	}

	public static Vector3D operator *(Quaternion _1, Vector3D _1)
	{
		double num = _1.x * 2.0;
		double num2 = _1.y * 2.0;
		double num3 = _1.z * 2.0;
		double num4 = _1.x * num;
		double num5 = _1.y * num2;
		double num6 = _1.z * num3;
		double num7 = _1.x * num2;
		double num8 = _1.x * num3;
		double num9 = _1.y * num3;
		double num10 = _1.w * num;
		double num11 = _1.w * num2;
		double num12 = _1.w * num3;
		return new Vector3D
		{
			x = (1.0 - (num5 + num6)) * _1.x + (num7 - num12) * _1.y + (num8 + num11) * _1.z,
			y = (num7 + num12) * _1.x + (1.0 - (num4 + num6)) * _1.y + (num9 - num10) * _1.z,
			z = (num8 - num11) * _1.x + (num9 + num10) * _1.y + (1.0 - (num4 + num5)) * _1.z
		};
	}

	public static bool operator ==(Quaternion _1, Quaternion _1)
	{
		return Dot(_1, _1) > 0.999998986721039;
	}

	public static bool operator !=(Quaternion _1, Quaternion _1)
	{
		return Dot(_1, _1) <= 0.999998986721039;
	}

	public static Quaternion operator +(Quaternion _1, Quaternion _1)
	{
		return new Quaternion(_1.x + _1.x, _1.y + _1.y, _1.z + _1.z, _1.w + _1.w);
	}

	public static Quaternion operator -(Quaternion _1, Quaternion _1)
	{
		return new Quaternion(_1.x - _1.x, _1.y - _1.y, _1.z - _1.z, _1.w - _1.w);
	}

	public static Quaternion operator *(Quaternion _1, double _1)
	{
		return new Quaternion(_1.x * _1, _1.y * _1, _1.z * _1, _1.w * _1);
	}

	public static Quaternion operator /(Quaternion _1, double _1)
	{
		return new Quaternion(_1.x / _1, _1.y / _1, _1.z / _1, _1.w / _1);
	}

	public void Set(double _1, double _1, double _1, double _1)
	{
		x = _1;
		y = _1;
		z = _1;
		w = _1;
	}

	public static double Dot(Quaternion _1, Quaternion _1)
	{
		return _1.x * _1.x + _1.y * _1.y + _1.z * _1.z + _1.w * _1.w;
	}

	public static Quaternion AngleAxis(double _1, Vector3D _1)
	{
		return INTERNAL_CALL_AngleAxis(_1, ref _1);
	}

	private static Quaternion INTERNAL_CALL_AngleAxis(double _1, ref Vector3D _1)
	{
		_1.Normalize();
		double num = _1 * 0.017453299835324287 * 0.5;
		double num2 = System.Math.Sin(num);
		return new Quaternion(_1.x * num2, _1.y * num2, _1.z * num2, System.Math.Cos(num));
	}

	public void ToAngleAxis(out double _1, out Vector3D _1)
	{
		if (!m_angleAxisAxis.HasValue || !m_angleAxisAngle.HasValue)
		{
			Internal_ToAxisAngleRad(this, out _1, out _1);
			_1 *= 57.295780181884766;
			m_angleAxisAngle = _1;
			m_angleAxisAxis = _1;
		}
		else
		{
			_1 = m_angleAxisAngle.Value;
			_1 = m_angleAxisAxis.Value;
		}
	}

	public static Quaternion FromToRotation(Vector3D _1, Vector3D _1)
	{
		return INTERNAL_CALL_FromToRotation(ref _1, ref _1);
	}

	public static double Length(Quaternion _1)
	{
		return System.Math.Sqrt(_1.x * _1.x + _1.y * _1.y + _1.z * _1.z + _1.w * _1.w);
	}

	public static Quaternion Normalize(Quaternion _1)
	{
		double num = Length(_1);
		if (num <= 0.0)
		{
			return _1;
		}
		double num2 = 1.0 / num;
		_1.x *= num2;
		_1.y *= num2;
		_1.z *= num2;
		_1.w *= num2;
		return _1;
	}

	private static Quaternion INTERNAL_CALL_FromToRotation(ref Vector3D _1, ref Vector3D _1)
	{
		Vector3D vector3D = Vector3D.Cross(_1, _1);
		double num = Vector3D.Dot(_1, _1);
		Quaternion quaternion = new Quaternion(vector3D.x, vector3D.y, vector3D.z, num);
		quaternion.w += Length(quaternion);
		return Normalize(quaternion);
	}

	public void SetFromToRotation(Vector3D _1, Vector3D _1)
	{
		this = FromToRotation(_1, _1);
	}

	public static Quaternion LookRotation(Vector3D _1, Vector3D _1)
	{
		return INTERNAL_CALL_LookRotation(ref _1, ref _1);
	}

	public static Quaternion LookRotation(Vector3D _1)
	{
		Vector3D _2 = Vector3D.up;
		return INTERNAL_CALL_LookRotation(ref _1, ref _2);
	}

	private static Quaternion INTERNAL_CALL_LookRotation(ref Vector3D _1, ref Vector3D _1)
	{
		Vector3D normalized = _1.normalized;
		Vector3D normalized2 = Vector3D.Cross(_1, normalized).normalized;
		Vector3D vector3D = Vector3D.Cross(normalized, normalized2);
		double num = normalized2.x;
		double num2 = normalized2.y;
		double num3 = normalized2.z;
		double num4 = vector3D.x;
		double num5 = vector3D.y;
		double num6 = vector3D.z;
		double num7 = normalized.x;
		double num8 = normalized.y;
		double num9 = normalized.z;
		Quaternion result = default;
		double num10 = num + num5 + num9;
		if (num10 > 0.0)
		{
			double num11 = System.Math.Sqrt(num10 + 1.0) * 2.0;
			result.w = 0.25 * num11;
			result.x = (num6 - num8) / num11;
			result.y = (num7 - num3) / num11;
			result.z = (num2 - num4) / num11;
		}
		else if ((num > num5) & (num > num9))
		{
			double num12 = System.Math.Sqrt(1.0 + num - num5 - num9) * 2.0;
			result.w = (num6 - num8) / num12;
			result.x = 0.25 * num12;
			result.y = (num4 + num2) / num12;
			result.z = (num7 + num3) / num12;
		}
		else if (num5 > num9)
		{
			double num13 = System.Math.Sqrt(1.0 + num5 - num - num9) * 2.0;
			result.w = (num7 - num3) / num13;
			result.x = (num4 + num2) / num13;
			result.y = 0.25 * num13;
			result.z = (num8 + num6) / num13;
		}
		else
		{
			double num14 = System.Math.Sqrt(1.0 + num9 - num - num5) * 2.0;
			result.w = (num2 - num4) / num14;
			result.x = (num7 + num3) / num14;
			result.y = (num8 + num6) / num14;
			result.z = 0.25 * num14;
		}
		return result;
	}

	public void SetLookRotation(Vector3D _1)
	{
		SetLookRotation(_1, Vector3D.up);
	}

	public void SetLookRotation(Vector3D _1, Vector3D _1)
	{
		this = LookRotation(_1, _1);
	}

	public static Quaternion Slerp(Quaternion _1, Quaternion _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		return SlerpUnclamped(_1, _1, _1);
	}

	public static Quaternion Lerp(Quaternion _1, Quaternion _1, double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		else if (_1 > 1.0)
		{
			_1 = 1.0;
		}
		if (Dot(_1, _1) < 0.0)
		{
			return Normalize(_1 - (_1 + _1) * _1);
		}
		return Normalize(_1 + (_1 - _1) * _1);
	}

	public static Quaternion RotateTowards(Quaternion _1, Quaternion _1, double _1)
	{
		double num = Angle(_1, _1);
		if (num == 0.0)
		{
			return _1;
		}
		double num2 = System.Math.Min(1.0, _1 / num);
		return SlerpUnclamped(_1, _1, num2);
	}

	public static Quaternion SlerpUnclamped(Quaternion _1, Quaternion _1, double _1)
	{
		double num = Dot(_1, _1);
		Quaternion quaternion;
		if (num < 0.0)
		{
			num = 0.0 - num;
			quaternion = new Quaternion(0.0 - _1.x, 0.0 - _1.y, 0.0 - _1.z, 0.0 - _1.w);
		}
		else
		{
			quaternion = _1;
		}
		if (System.Math.Abs(num) < 0.9990000128746033)
		{
			double num2 = System.Math.Sqrt(1.0 - num * num);
			double num3 = System.Math.Atan2(num2, num);
			double num4 = 1.0 / num2;
			double num5 = System.Math.Sin((1.0 - _1) * num3) * num4;
			double num6 = System.Math.Sin(_1 * num3) * num4;
			return _1 * num5 + quaternion * num6;
		}
		return Normalize(_1 * (1.0 - _1) + quaternion * _1);
	}

	public static Quaternion Inverse(Quaternion _1)
	{
		return new Quaternion(0.0 - _1.x, 0.0 - _1.y, 0.0 - _1.z, _1.w);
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

	public static double Angle(Quaternion _1, Quaternion _1)
	{
		return System.Math.Acos(System.Math.Min(System.Math.Abs(Dot(_1, _1)), 1.0)) * 2.0 * 57.2957801818848;
	}

	public static Quaternion Euler(double _1, double _1, double _1)
	{
		return Internal_FromEulerRad(new Vector3D(_1, _1, _1) * (System.Math.PI / 180.0));
	}

	public static Quaternion Euler(Vector3D _1)
	{
		return Internal_FromEulerRad(_1 * (System.Math.PI / 180.0));
	}

	private static Vector3D ThreeAxisRot(double _1, double _1, double _1, double _1, double _1)
	{
		_1 = System.Math.Min(1.0, _1);
		_1 = System.Math.Max(-1.0, _1);
		return new Vector3D(System.Math.Asin(_1), System.Math.Atan2(_1, _1), System.Math.Atan2(_1, _1));
	}

	private static Vector3D Internal_ToEulerRad(Quaternion _1)
	{
		Quaternion quaternion = Normalize(_1);
		return ThreeAxisRot(2.0 * (quaternion.x * quaternion.z + quaternion.w * quaternion.y), quaternion.w * quaternion.w - quaternion.x * quaternion.x - quaternion.y * quaternion.y + quaternion.z * quaternion.z, -2.0 * (quaternion.y * quaternion.z - quaternion.w * quaternion.x), 2.0 * (quaternion.x * quaternion.y + quaternion.w * quaternion.z), quaternion.w * quaternion.w - quaternion.x * quaternion.x + quaternion.y * quaternion.y - quaternion.z * quaternion.z);
	}

	private static Quaternion AngleAxis(double _1, double _1, double _1, double _1)
	{
		double num = _1 * 0.5;
		double num2 = System.Math.Sin(num);
		return new Quaternion(_1 * num2, _1 * num2, _1 * num2, System.Math.Cos(num));
	}

	private static Quaternion Internal_FromEulerRad(Vector3D _1)
	{
		return AngleAxis(_1.y, 0.0, 1.0, 0.0) * AngleAxis(_1.x, 1.0, 0.0, 0.0) * AngleAxis(_1.z, 0.0, 0.0, 1.0);
	}

	private static void Internal_ToAxisAngleRad(Quaternion _1, out Vector3D _1, out double _1)
	{
		double num = System.Math.Acos(_1.w);
		_1 = default;
		if (num > 0.0)
		{
			double num2 = System.Math.Sin(num);
			_1 = num * 2.0;
			_1.x /= num2;
			_1.y /= num2;
			_1.z /= num2;
		}
		else
		{
			_1 = 0.0;
			_1.x = 1.0;
			_1.y = 0.0;
			_1.z = 0.0;
		}
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is Quaternion quaternion))
		{
			return false;
		}
		if (x.Equals(quaternion.x) && y.Equals(quaternion.y) && z.Equals(quaternion.z))
		{
			return w.Equals(quaternion.w);
		}
		return false;
	}
}
