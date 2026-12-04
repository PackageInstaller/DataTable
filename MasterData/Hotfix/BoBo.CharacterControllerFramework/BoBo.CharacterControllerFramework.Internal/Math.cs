using System;
using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class Math
{
	public const float Epsilon = 1E-10f;

	public const float SmallNumber = 1E-08f;

	public const float KindaSmallNumber = 0.0001f;

	public const float PI = MathF.PI;

	public const float INV_PI = 1f / MathF.PI;

	public const float HALF_PI = MathF.PI / 2f;

	public static bool IsNearlyZero(float x)
	{
		if (-1E-10f < x)
		{
			return x < 1E-10f;
		}
		return false;
	}

	public static bool IsNearlyZero(Vector3 v)
	{
		if (-1E-10f < v.x && v.x < 1E-10f && -1E-10f < v.y && v.y < 1E-10f && -1E-10f < v.z)
		{
			return v.z < 1E-10f;
		}
		return false;
	}

	public static bool IsExactlyZero(Vector3 v)
	{
		return v.Equals(Vector3.zero);
	}

	public static bool IsNearlyEqual(float a, float b, float errorTolerance = 1E-08f)
	{
		return Mathf.Abs(a - b) <= errorTolerance;
	}

	public static float Dot(Vector3 v, Vector3 w)
	{
		return v.x * w.x + v.y * w.y + v.z * w.z;
	}

	public static Vector3 Cross(Vector3 v, Vector3 w)
	{
		return new Vector3(v.y * w.z - v.z * w.y, v.z * w.x - v.x * w.z, v.x * w.y - v.y * w.x);
	}

	public static float Magnitude(Vector3 v)
	{
		return (float)System.Math.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
	}

	public static Vector3 Normalized(Vector3 v)
	{
		float num = Magnitude(v);
		if (num < 1E-10f)
		{
			return Vector3.zero;
		}
		return new Vector3(v.x / num, v.y / num, v.z / num);
	}

	public static void GetVectorMagnitudeAndDirection(Vector3 v, out float magnitude, out Vector3 direction)
	{
		magnitude = Magnitude(v);
		direction = v.normalized;
	}

	public static void ClampMagnitude(ref Vector3 v, float maxLength)
	{
		float num = v.x * v.x + v.y * v.y + v.z * v.z;
		if (num > maxLength * maxLength)
		{
			float num2 = (float)System.Math.Sqrt(num);
			v = new Vector3(maxLength * v.x / num2, maxLength * v.y / num2, maxLength * v.z / num2);
		}
	}

	public static Vector3 GetClampedToMaxSize(this Vector3 v, float maxSize)
	{
		if (maxSize < 1E-08f)
		{
			return Vector3.zero;
		}
		float num = v.x * v.x + v.y * v.y + v.z * v.z;
		if (num > maxSize * maxSize)
		{
			float num2 = maxSize / (float)System.Math.Sqrt(num);
			return new Vector3(num2 * v.x, num2 * v.y, num2 * v.z);
		}
		return v;
	}

	public static Quaternion Conv_VectorToRotation(this Vector3 v)
	{
		if (v == Vector3.zero || Vector3.SqrMagnitude(v) < 0.01f)
		{
			return Quaternion.identity;
		}
		return Quaternion.LookRotation(v);
	}

	public static Vector3 GetSafeNormal2D(Vector3 v, float tolerance = 1E-08f)
	{
		float num = v.x * v.x + v.z * v.z;
		if (num == 1f)
		{
			if (v.y == 0f)
			{
				return v;
			}
			return new Vector3(v.x, 0f, v.z);
		}
		if (num < tolerance)
		{
			return Vector3.zero;
		}
		float num2 = 1f / (float)System.Math.Sqrt(num);
		return new Vector3(v.x * num2, 0f, v.z * num2);
	}

	public static Vector3 ProjectOnDirection(Vector3 v, Vector3 direction)
	{
		return Dot(v, direction) * direction;
	}

	public static Vector3 ProjectOnVector(Vector3 v, Vector3 w)
	{
		return Dot(v, w) / Dot(w, w) * w;
	}

	public static Vector3 ProjectOnPlane(Vector3 v, Vector3 normal)
	{
		return v - Dot(v, normal) * normal;
	}

	public static Vector3 ProjectOnPlane(Vector3 v, in Plane plane)
	{
		return v + (plane.d - Dot(v, plane.normal)) * plane.normal;
	}

	public static Vector3 ProjectOnPlane(Vector3 v, Vector3 normal, Vector3 direction)
	{
		return v - Dot(v, normal) / Dot(normal, direction) * direction;
	}

	public static Matrix4x4 GetNewBaseAxisMatrix4x4(Vector3 Forward, Vector3 Up)
	{
		Vector3 vector = Vector3.Cross(Up, Forward);
		return new Matrix4x4(Forward, Up, vector, new Vector4(0f, 0f, 0f, 1f));
	}

	public static float FInterpTo(float Current, float Target, float DeltaTime, float InterpSpeed)
	{
		if (InterpSpeed <= 0f)
		{
			return Target;
		}
		float num = Target - Current;
		if (num * num < 0f)
		{
			return Target;
		}
		float num2 = num * Mathf.Clamp(DeltaTime * InterpSpeed, 0f, 1f);
		return Current + num2;
	}

	public static Vector2 FInterpTo(Vector2 Current, Vector2 Target, float DeltaTime, float InterpSpeed)
	{
		float x = FInterpTo(Current.x, Target.x, DeltaTime, InterpSpeed);
		float y = FInterpTo(Current.y, Target.y, DeltaTime, InterpSpeed);
		return new Vector2(x, y);
	}

	public static Vector3 RotateAngleAxis(this Vector3 v, float AngleDeg, Vector3 Axis)
	{
		float ScalarSin = 0f;
		float ScalarCos = 0f;
		SinCos(ref ScalarSin, ref ScalarCos, DegreesToRadians(AngleDeg));
		float num = Axis.x * Axis.x;
		float num2 = Axis.y * Axis.y;
		float num3 = Axis.z * Axis.z;
		float num4 = Axis.x * Axis.y;
		float num5 = Axis.y * Axis.z;
		float num6 = Axis.z * Axis.x;
		float num7 = Axis.x * ScalarSin;
		float num8 = Axis.y * ScalarSin;
		float num9 = Axis.z * ScalarSin;
		float num10 = 1f - ScalarCos;
		return new Vector3((num10 * num + ScalarCos) * v.x + (num10 * num4 - num9) * v.y + (num10 * num6 + num8) * v.z, (num10 * num4 + num9) * v.x + (num10 * num2 + ScalarCos) * v.y + (num10 * num5 - num7) * v.z, (num10 * num6 - num8) * v.x + (num10 * num5 + num7) * v.y + (num10 * num3 + ScalarCos) * v.z);
	}

	public static void SinCos(ref float ScalarSin, ref float ScalarCos, float Value)
	{
		float num = 1f / (2f * MathF.PI) * Value;
		num = ((!(Value >= 0f)) ? ((float)(int)(num - 0.5f)) : ((float)(int)(num + 0.5f)));
		float num2 = Value - MathF.PI * 2f * num;
		float num3;
		if (num2 > MathF.PI / 2f)
		{
			num2 = MathF.PI - num2;
			num3 = -1f;
		}
		else if (num2 < -MathF.PI / 2f)
		{
			num2 = -MathF.PI - num2;
			num3 = -1f;
		}
		else
		{
			num3 = 1f;
		}
		float num4 = num2 * num2;
		ScalarSin = (((((-2.3889859E-08f * num4 + 2.7525562E-06f) * num4 - 0.00019840874f) * num4 + 0.008333331f) * num4 - 1f / 6f) * num4 + 1f) * num2;
		float num5 = ((((-2.6051615E-07f * num4 + 2.4760495E-05f) * num4 - 0.0013888378f) * num4 + 0.041666638f) * num4 - 0.5f) * num4 + 1f;
		ScalarCos = num3 * num5;
	}

	public static float DegreesToRadians(float DegVal)
	{
		return DegVal * (MathF.PI / 180f);
	}

	public static Vector3 GetAxisUp(this Quaternion q)
	{
		return q.RotateVector(Vector3.up);
	}

	public static Vector3 GetAxisRight(this Quaternion q)
	{
		return q.RotateVector(Vector3.right);
	}

	public static Vector3 RotateVector(this Quaternion q, Vector3 v)
	{
		return q * v;
	}

	public static float SizeSquared2D(this Vector3 v)
	{
		return v.x * v.x + v.z * v.z;
	}

	public static float GetMappedRangeValueClamped(Vector2 InputRange, Vector2 OutputRange, float Value)
	{
		float pct = Mathf.Clamp(GetRangePct(InputRange, Value), 0f, 1f);
		return GetRangeValue(OutputRange, pct);
	}

	public static float GetRangePct(Vector2 Range, float Value)
	{
		return GetRangePct(Range.x, Range.y, Value);
	}

	public static float GetRangePct(float MinValue, float MaxValue, float Value)
	{
		float num = MaxValue - MinValue;
		if (IsNearlyZero(num))
		{
			if (!(Value >= MaxValue))
			{
				return 0f;
			}
			return 1f;
		}
		return (Value - MinValue) / num;
	}

	public static float GetRangeValue(Vector2 Range, float Pct)
	{
		return Mathf.Lerp(Range.x, Range.y, Pct);
	}
}
