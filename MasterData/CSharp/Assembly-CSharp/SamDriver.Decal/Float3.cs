using Unity.Collections;
using UnityEngine;

namespace SamDriver.Decal;

internal struct Float3
{
	[ReadOnly]
	public readonly float x;

	[ReadOnly]
	public readonly float y;

	[ReadOnly]
	public readonly float z;

	private float? _magnitude;

	public float Magnitude
	{
		get
		{
			if (!_magnitude.HasValue)
			{
				_magnitude = Mathf.Sqrt(MagnitudeSquared);
			}
			return _magnitude.Value;
		}
	}

	public float MagnitudeSquared => x * x + y * y + z * z;

	public Vector3 AsVector3 => new Vector3(x, y, z);

	public Float3(float x_, float y_, float z_)
	{
		x = x_;
		y = y_;
		z = z_;
		_magnitude = null;
	}

	public Float3(Vector3 source)
		: this(source.x, source.y, source.z)
	{
	}

	public Float3(Float3 source)
		: this(source.x, source.y, source.z)
	{
	}

	public bool IsNearlyEqual(Float3 other, float fuzziness = 0.0001f)
	{
		if (Mathf.Abs(x - other.x) < fuzziness && Mathf.Abs(y - other.y) < fuzziness)
		{
			return Mathf.Abs(z - other.z) < fuzziness;
		}
		return false;
	}

	public float ComponentInDimension(Dimension dimension)
	{
		return dimension switch
		{
			Dimension.x => x, 
			Dimension.y => y, 
			_ => z, 
		};
	}

	public string ToString(string format)
	{
		string[] array = new string[5];
		float num = x;
		array[0] = num.ToString(format);
		array[1] = ", ";
		num = y;
		array[2] = num.ToString(format);
		array[3] = ", ";
		num = z;
		array[4] = num.ToString(format);
		return string.Concat(array);
	}

	public override string ToString()
	{
		return ToString("F2");
	}

	public static explicit operator Vector3(Float3 a)
	{
		return a.AsVector3;
	}

	public static Float3 operator +(Float3 a)
	{
		return a;
	}

	public static Float3 operator -(Float3 a)
	{
		return new Float3(0f - a.x, 0f - a.y, 0f - a.z);
	}

	public static Float3 operator +(Float3 a, Float3 b)
	{
		return new Float3(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	public static Float3 operator -(Float3 a, Float3 b)
	{
		return a + -b;
	}

	public static Float3 operator *(Float3 a, float b)
	{
		return new Float3(a.x * b, a.y * b, a.z * b);
	}

	public static Float3 operator *(float a, Float3 b)
	{
		return b * a;
	}

	public static Float3 operator /(Float3 a, float b)
	{
		return a * (1f / b);
	}

	public static Float3 operator *(Float3 a, Float3 b)
	{
		return new Float3(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	public static Float3 CrossProduct(Float3 a, Float3 b)
	{
		return new Float3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
	}

	public static float DotProduct(Float3 a, Float3 b)
	{
		return a.x * b.x + a.y * b.y + a.z * b.z;
	}

	public static Float3 Normalize(Float3 a)
	{
		if (!Mathf.Approximately(a.Magnitude, 1f))
		{
			return a / a.Magnitude;
		}
		return a;
	}

	public static Float3 Lerp(Float3 a, Float3 b, float t)
	{
		return new Float3(Mathf.Lerp(a.x, b.x, t), Mathf.Lerp(a.y, b.y, t), Mathf.Lerp(a.z, b.z, t));
	}

	public static Float3 SetXZero(Float3 a)
	{
		return new Float3(0f, a.y, a.z);
	}

	public static Float3 SetYZero(Float3 a)
	{
		return new Float3(a.x, 0f, a.z);
	}

	public static Float3 SetZZero(Float3 a)
	{
		return new Float3(a.x, a.y, 0f);
	}
}
