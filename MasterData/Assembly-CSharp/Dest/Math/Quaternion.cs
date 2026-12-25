using System;

namespace Dest.Math;

[Serializable]
public struct Quaternion(double p1, double p2, double p3, double p4)
{
	public const double kEpsilon = 9.999999974752427E-07;

	private double _x = p1;

	private double _y = p2;

	private double _z = p3;

	private double _w = p4;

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
				_ => throw new IndexOutOfRangeException("Invalid Quaternion index!"), 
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

	public static Quaternion operator *(Quaternion p1, Quaternion p2)
	{
		return new Quaternion(p1.w * p2.x + p1.x * p2.w + p1.y * p2.z - p1.z * p2.y, p1.w * p2.y + p1.y * p2.w + p1.z * p2.x - p1.x * p2.z, p1.w * p2.z + p1.z * p2.w + p1.x * p2.y - p1.y * p2.x, p1.w * p2.w - p1.x * p2.x - p1.y * p2.y - p1.z * p2.z);
	}

	public static Vector3D operator *(Quaternion p1, Vector3D p2)
	{
		double num = p1.x * 2.0;
		double num2 = p1.y * 2.0;
		double num3 = p1.z * 2.0;
		double num4 = p1.x * num;
		double num5 = p1.y * num2;
		double num6 = p1.z * num3;
		double num7 = p1.x * num2;
		double num8 = p1.x * num3;
		double num9 = p1.y * num3;
		double num10 = p1.w * num;
		double num11 = p1.w * num2;
		double num12 = p1.w * num3;
		return new Vector3D
		{
			x = (1.0 - (num5 + num6)) * p2.x + (num7 - num12) * p2.y + (num8 + num11) * p2.z,
			y = (num7 + num12) * p2.x + (1.0 - (num4 + num6)) * p2.y + (num9 - num10) * p2.z,
			z = (num8 - num11) * p2.x + (num9 + num10) * p2.y + (1.0 - (num4 + num5)) * p2.z
		};
	}

	public static bool operator ==(Quaternion p1, Quaternion p2)
	{
		return Dot(p1, p2) > 0.999998986721039;
	}

	public static bool operator !=(Quaternion p1, Quaternion p2)
	{
		return Dot(p1, p2) <= 0.999998986721039;
	}

	public static Quaternion operator +(Quaternion p1, Quaternion p2)
	{
		return new Quaternion(p1.x + p2.x, p1.y + p2.y, p1.z + p2.z, p1.w + p2.w);
	}

	public static Quaternion operator -(Quaternion p1, Quaternion p2)
	{
		return new Quaternion(p1.x - p2.x, p1.y - p2.y, p1.z - p2.z, p1.w - p2.w);
	}

	public static Quaternion operator *(Quaternion p1, double p2)
	{
		return new Quaternion(p1.x * p2, p1.y * p2, p1.z * p2, p1.w * p2);
	}

	public static Quaternion operator /(Quaternion p1, double p2)
	{
		return new Quaternion(p1.x / p2, p1.y / p2, p1.z / p2, p1.w / p2);
	}

	public void Set(double p1, double p2, double p3, double p4)
	{
		x = p1;
		y = p2;
		z = p3;
		w = p4;
	}

	public static double Dot(Quaternion p1, Quaternion p2)
	{
		return p1.x * p2.x + p1.y * p2.y + p1.z * p2.z + p1.w * p2.w;
	}

	public static Quaternion AngleAxis(double p1, Vector3D p2)
	{
		return INTERNAL_CALL_AngleAxis(p1, ref p2);
	}

	private static Quaternion INTERNAL_CALL_AngleAxis(double p1, ref Vector3D p2)
	{
		p2.Normalize();
		double num = p1 * 0.017453299835324287 * 0.5;
		double num2 = System.Math.Sin(num);
		return new Quaternion(p2.x * num2, p2.y * num2, p2.z * num2, System.Math.Cos(num));
	}

	public void ToAngleAxis(out double p1, out Vector3D p2)
	{
		if (!m_angleAxisAxis.HasValue || !m_angleAxisAngle.HasValue)
		{
			Internal_ToAxisAngleRad(this, out p2, out p1);
			p1 *= 57.295780181884766;
			m_angleAxisAngle = p1;
			m_angleAxisAxis = p2;
		}
		else
		{
			p1 = m_angleAxisAngle.Value;
			p2 = m_angleAxisAxis.Value;
		}
	}

	public static Quaternion FromToRotation(Vector3D p1, Vector3D p2)
	{
		return INTERNAL_CALL_FromToRotation(ref p1, ref p2);
	}

	public static double Length(Quaternion p1)
	{
		return System.Math.Sqrt(p1.x * p1.x + p1.y * p1.y + p1.z * p1.z + p1.w * p1.w);
	}

	public static Quaternion Normalize(Quaternion p1)
	{
		double num = Length(p1);
		if (num <= 0.0)
		{
			return p1;
		}
		double num2 = 1.0 / num;
		p1.x *= num2;
		p1.y *= num2;
		p1.z *= num2;
		p1.w *= num2;
		return p1;
	}

	private static Quaternion INTERNAL_CALL_FromToRotation(ref Vector3D p1, ref Vector3D p2)
	{
		Vector3D vector3D = Vector3D.Cross(p1, p2);
		double p3 = Vector3D.Dot(p1, p2);
		Quaternion p4 = new Quaternion(vector3D.x, vector3D.y, vector3D.z, p3);
		p4.w += Length(p4);
		return Normalize(p4);
	}

	public void SetFromToRotation(Vector3D p1, Vector3D p2)
	{
		this = FromToRotation(p1, p2);
	}

	public static Quaternion LookRotation(Vector3D p1, Vector3D p2)
	{
		return INTERNAL_CALL_LookRotation(ref p1, ref p2);
	}

	public static Quaternion LookRotation(Vector3D p1)
	{
		Vector3D p2 = Vector3D.up;
		return INTERNAL_CALL_LookRotation(ref p1, ref p2);
	}

	private static Quaternion INTERNAL_CALL_LookRotation(ref Vector3D p1, ref Vector3D p2)
	{
		Vector3D normalized = p1.normalized;
		Vector3D normalized2 = Vector3D.Cross(p2, normalized).normalized;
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

	public void SetLookRotation(Vector3D p1)
	{
		SetLookRotation(p1, Vector3D.up);
	}

	public void SetLookRotation(Vector3D p1, Vector3D p2)
	{
		this = LookRotation(p1, p2);
	}

	public static Quaternion Slerp(Quaternion p1, Quaternion p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		return SlerpUnclamped(p1, p2, p3);
	}

	public static Quaternion Lerp(Quaternion p1, Quaternion p2, double p3)
	{
		if (p3 < 0.0)
		{
			p3 = 0.0;
		}
		else if (p3 > 1.0)
		{
			p3 = 1.0;
		}
		if (Dot(p1, p2) < 0.0)
		{
			return Normalize(p1 - (p2 + p1) * p3);
		}
		return Normalize(p1 + (p2 - p1) * p3);
	}

	public static Quaternion RotateTowards(Quaternion p1, Quaternion p2, double p3)
	{
		double num = Angle(p1, p2);
		if (num == 0.0)
		{
			return p2;
		}
		double p4 = System.Math.Min(1.0, p3 / num);
		return SlerpUnclamped(p1, p2, p4);
	}

	public static Quaternion SlerpUnclamped(Quaternion p1, Quaternion p2, double p3)
	{
		double num = Dot(p1, p2);
		Quaternion quaternion;
		if (num < 0.0)
		{
			num = 0.0 - num;
			quaternion = new Quaternion(0.0 - p2.x, 0.0 - p2.y, 0.0 - p2.z, 0.0 - p2.w);
		}
		else
		{
			quaternion = p2;
		}
		if (System.Math.Abs(num) < 0.9990000128746033)
		{
			double num2 = System.Math.Sqrt(1.0 - num * num);
			double num3 = System.Math.Atan2(num2, num);
			double num4 = 1.0 / num2;
			double num5 = System.Math.Sin((1.0 - p3) * num3) * num4;
			double num6 = System.Math.Sin(p3 * num3) * num4;
			return p1 * num5 + quaternion * num6;
		}
		return Normalize(p1 * (1.0 - p3) + quaternion * p3);
	}

	public static Quaternion Inverse(Quaternion p1)
	{
		return new Quaternion(0.0 - p1.x, 0.0 - p1.y, 0.0 - p1.z, p1.w);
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

	public static double Angle(Quaternion p1, Quaternion p2)
	{
		return System.Math.Acos(System.Math.Min(System.Math.Abs(Dot(p1, p2)), 1.0)) * 2.0 * 57.2957801818848;
	}

	public static Quaternion Euler(double p1, double p2, double p3)
	{
		return Internal_FromEulerRad(new Vector3D(p1, p2, p3) * (System.Math.PI / 180.0));
	}

	public static Quaternion Euler(Vector3D p1)
	{
		return Internal_FromEulerRad(p1 * (System.Math.PI / 180.0));
	}

	private static Vector3D ThreeAxisRot(double p1, double p2, double p3, double p4, double p5)
	{
		p3 = System.Math.Min(1.0, p3);
		p3 = System.Math.Max(-1.0, p3);
		return new Vector3D(System.Math.Asin(p3), System.Math.Atan2(p1, p2), System.Math.Atan2(p4, p5));
	}

	private static Vector3D Internal_ToEulerRad(Quaternion p1)
	{
		Quaternion quaternion = Normalize(p1);
		return ThreeAxisRot(2.0 * (quaternion.x * quaternion.z + quaternion.w * quaternion.y), quaternion.w * quaternion.w - quaternion.x * quaternion.x - quaternion.y * quaternion.y + quaternion.z * quaternion.z, -2.0 * (quaternion.y * quaternion.z - quaternion.w * quaternion.x), 2.0 * (quaternion.x * quaternion.y + quaternion.w * quaternion.z), quaternion.w * quaternion.w - quaternion.x * quaternion.x + quaternion.y * quaternion.y - quaternion.z * quaternion.z);
	}

	private static Quaternion AngleAxis(double p1, double p2, double p3, double p4)
	{
		double num = p1 * 0.5;
		double num2 = System.Math.Sin(num);
		return new Quaternion(p2 * num2, p3 * num2, p4 * num2, System.Math.Cos(num));
	}

	private static Quaternion Internal_FromEulerRad(Vector3D p1)
	{
		return AngleAxis(p1.y, 0.0, 1.0, 0.0) * AngleAxis(p1.x, 1.0, 0.0, 0.0) * AngleAxis(p1.z, 0.0, 0.0, 1.0);
	}

	private static void Internal_ToAxisAngleRad(Quaternion p1, out Vector3D p2, out double p3)
	{
		double num = System.Math.Acos(p1.w);
		p2 = default;
		if (num > 0.0)
		{
			double num2 = System.Math.Sin(num);
			p3 = num * 2.0;
			p2.x = p1.x / num2;
			p2.y = p1.y / num2;
			p2.z = p1.z / num2;
		}
		else
		{
			p3 = 0.0;
			p2.x = 1.0;
			p2.y = 0.0;
			p2.z = 0.0;
		}
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2) ^ (z.GetHashCode() >> 2) ^ (w.GetHashCode() >> 1);
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is Quaternion quaternion))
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
