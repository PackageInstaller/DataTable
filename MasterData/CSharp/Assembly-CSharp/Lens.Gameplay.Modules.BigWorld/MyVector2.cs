using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct MyVector2 : IEquatable<MyVector2>
{
	private static MyVector2 zeroVector = new MyVector2(0, 0);

	private static MyVector2 oneVector = new MyVector2(1, 1);

	private static MyVector2 rightVector = new MyVector2(1, 0);

	private static MyVector2 leftVector = new MyVector2(-1, 0);

	private static MyVector2 upVector = new MyVector2(0, 1);

	private static MyVector2 downVector = new MyVector2(0, -1);

	public MyFloat x;

	public MyFloat y;

	public static MyVector2 zero => zeroVector;

	public static MyVector2 one => oneVector;

	public static MyVector2 right => rightVector;

	public static MyVector2 left => leftVector;

	public static MyVector2 up => upVector;

	public static MyVector2 down => downVector;

	public MyFloat magnitude
	{
		get
		{
			DistanceSquared(ref this, ref zeroVector, out var result);
			return MyFloat.Sqrt(result);
		}
	}

	public MyVector2 normalized
	{
		get
		{
			Normalize(ref this, out var result);
			return result;
		}
	}

	public MyVector2(MyFloat x, MyFloat y)
	{
		this.x = x;
		this.y = y;
	}

	public MyVector2(MyFloat value)
	{
		x = value;
		y = value;
	}

	public void Set(MyFloat x, MyFloat y)
	{
		this.x = x;
		this.y = y;
	}

	public static void Reflect(ref MyVector2 vector, ref MyVector2 normal, out MyVector2 result)
	{
		MyFloat myFloat = Dot(vector, normal);
		result.x = vector.x - 2 * myFloat * normal.x;
		result.y = vector.y - 2 * myFloat * normal.y;
	}

	public static MyVector2 Reflect(MyVector2 vector, MyVector2 normal)
	{
		Reflect(ref vector, ref normal, out var result);
		return result;
	}

	public static MyVector2 Add(MyVector2 value1, MyVector2 value2)
	{
		value1.x += value2.x;
		value1.y += value2.y;
		return value1;
	}

	public static void Add(ref MyVector2 value1, ref MyVector2 value2, out MyVector2 result)
	{
		result.x = value1.x + value2.x;
		result.y = value1.y + value2.y;
	}

	public static MyVector2 Barycentric(MyVector2 value1, MyVector2 value2, MyVector2 value3, MyFloat amount1, MyFloat amount2)
	{
		return new MyVector2(MyMath.Barycentric(value1.x, value2.x, value3.x, amount1, amount2), MyMath.Barycentric(value1.y, value2.y, value3.y, amount1, amount2));
	}

	public static void Barycentric(ref MyVector2 value1, ref MyVector2 value2, ref MyVector2 value3, MyFloat amount1, MyFloat amount2, out MyVector2 result)
	{
		result = new MyVector2(MyMath.Barycentric(value1.x, value2.x, value3.x, amount1, amount2), MyMath.Barycentric(value1.y, value2.y, value3.y, amount1, amount2));
	}

	public static MyVector2 CatmullRom(MyVector2 value1, MyVector2 value2, MyVector2 value3, MyVector2 value4, MyFloat amount)
	{
		return new MyVector2(MyMath.CatmullRom(value1.x, value2.x, value3.x, value4.x, amount), MyMath.CatmullRom(value1.y, value2.y, value3.y, value4.y, amount));
	}

	public static void CatmullRom(ref MyVector2 value1, ref MyVector2 value2, ref MyVector2 value3, ref MyVector2 value4, MyFloat amount, out MyVector2 result)
	{
		result = new MyVector2(MyMath.CatmullRom(value1.x, value2.x, value3.x, value4.x, amount), MyMath.CatmullRom(value1.y, value2.y, value3.y, value4.y, amount));
	}

	public static MyVector2 Clamp(MyVector2 value1, MyVector2 min, MyVector2 max)
	{
		return new MyVector2(MyMath.Clamp(value1.x, min.x, max.x), MyMath.Clamp(value1.y, min.y, max.y));
	}

	public static void Clamp(ref MyVector2 value1, ref MyVector2 min, ref MyVector2 max, out MyVector2 result)
	{
		result = new MyVector2(MyMath.Clamp(value1.x, min.x, max.x), MyMath.Clamp(value1.y, min.y, max.y));
	}

	public static MyFloat Distance(MyVector2 value1, MyVector2 value2)
	{
		DistanceSquared(ref value1, ref value2, out var result);
		return MyFloat.Sqrt(result);
	}

	public static void Distance(ref MyVector2 value1, ref MyVector2 value2, out MyFloat result)
	{
		DistanceSquared(ref value1, ref value2, out result);
		result = MyFloat.Sqrt(result);
	}

	public static MyFloat DistanceSquared(MyVector2 value1, MyVector2 value2)
	{
		DistanceSquared(ref value1, ref value2, out var result);
		return result;
	}

	public static void DistanceSquared(ref MyVector2 value1, ref MyVector2 value2, out MyFloat result)
	{
		result = (value1.x - value2.x) * (value1.x - value2.x) + (value1.y - value2.y) * (value1.y - value2.y);
	}

	public static MyVector2 Divide(MyVector2 value1, MyVector2 value2)
	{
		value1.x /= value2.x;
		value1.y /= value2.y;
		return value1;
	}

	public static void Divide(ref MyVector2 value1, ref MyVector2 value2, out MyVector2 result)
	{
		result.x = value1.x / value2.x;
		result.y = value1.y / value2.y;
	}

	public static MyVector2 Divide(MyVector2 value1, MyFloat divider)
	{
		MyFloat myFloat = 1 / divider;
		value1.x *= myFloat;
		value1.y *= myFloat;
		return value1;
	}

	public static void Divide(ref MyVector2 value1, MyFloat divider, out MyVector2 result)
	{
		MyFloat myFloat = 1 / divider;
		result.x = value1.x * myFloat;
		result.y = value1.y * myFloat;
	}

	public static MyFloat Dot(MyVector2 value1, MyVector2 value2)
	{
		return value1.x * value2.x + value1.y * value2.y;
	}

	public static MyFloat Cross(MyVector2 a, MyVector2 b)
	{
		return a.x * b.y - a.y * b.x;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is MyVector2))
		{
			return false;
		}
		return this == (MyVector2)obj;
	}

	public bool Equals(MyVector2 other)
	{
		return this == other;
	}

	public override int GetHashCode()
	{
		return x + y;
	}

	public static MyVector2 Hermite(MyVector2 value1, MyVector2 tangent1, MyVector2 value2, MyVector2 tangent2, MyFloat amount)
	{
		MyVector2 result = default;
		Hermite(ref value1, ref tangent1, ref value2, ref tangent2, amount, out result);
		return result;
	}

	public static void Hermite(ref MyVector2 value1, ref MyVector2 tangent1, ref MyVector2 value2, ref MyVector2 tangent2, MyFloat amount, out MyVector2 result)
	{
		result.x = MyMath.Hermite(value1.x, tangent1.x, value2.x, tangent2.x, amount);
		result.y = MyMath.Hermite(value1.y, tangent1.y, value2.y, tangent2.y, amount);
	}

	public static MyVector2 ClampMagnitude(MyVector2 vector, MyFloat maxLength)
	{
		return Normalize(vector) * maxLength;
	}

	public MyFloat LengthSquared()
	{
		DistanceSquared(ref this, ref zeroVector, out var result);
		return result;
	}

	public static MyVector2 Lerp(MyVector2 value1, MyVector2 value2, MyFloat amount)
	{
		amount = MyMath.Clamp(amount, 0, 1);
		return new MyVector2(MyMath.Lerp(value1.x, value2.x, amount), MyMath.Lerp(value1.y, value2.y, amount));
	}

	public static MyVector2 LerpUnclamped(MyVector2 value1, MyVector2 value2, MyFloat amount)
	{
		return new MyVector2(MyMath.Lerp(value1.x, value2.x, amount), MyMath.Lerp(value1.y, value2.y, amount));
	}

	public static void LerpUnclamped(ref MyVector2 value1, ref MyVector2 value2, MyFloat amount, out MyVector2 result)
	{
		result = new MyVector2(MyMath.Lerp(value1.x, value2.x, amount), MyMath.Lerp(value1.y, value2.y, amount));
	}

	public static MyVector2 Max(MyVector2 value1, MyVector2 value2)
	{
		return new MyVector2(MyMath.Max(value1.x, value2.x), MyMath.Max(value1.y, value2.y));
	}

	public static void Max(ref MyVector2 value1, ref MyVector2 value2, out MyVector2 result)
	{
		result.x = MyMath.Max(value1.x, value2.x);
		result.y = MyMath.Max(value1.y, value2.y);
	}

	public static MyVector2 Min(MyVector2 value1, MyVector2 value2)
	{
		return new MyVector2(MyMath.Min(value1.x, value2.x), MyMath.Min(value1.y, value2.y));
	}

	public static void Min(ref MyVector2 value1, ref MyVector2 value2, out MyVector2 result)
	{
		result.x = MyMath.Min(value1.x, value2.x);
		result.y = MyMath.Min(value1.y, value2.y);
	}

	public void Scale(MyVector2 other)
	{
		x *= other.x;
		y *= other.y;
	}

	public static MyVector2 Scale(MyVector2 value1, MyVector2 value2)
	{
		MyVector2 result = default;
		result.x = value1.x * value2.x;
		result.y = value1.y * value2.y;
		return result;
	}

	public static MyVector2 Multiply(MyVector2 value1, MyVector2 value2)
	{
		value1.x *= value2.x;
		value1.y *= value2.y;
		return value1;
	}

	public static MyVector2 Multiply(MyVector2 value1, MyFloat scaleFactor)
	{
		value1.x *= scaleFactor;
		value1.y *= scaleFactor;
		return value1;
	}

	public static void Multiply(ref MyVector2 value1, MyFloat scaleFactor, out MyVector2 result)
	{
		result.x = value1.x * scaleFactor;
		result.y = value1.y * scaleFactor;
	}

	public static void Multiply(ref MyVector2 value1, ref MyVector2 value2, out MyVector2 result)
	{
		result.x = value1.x * value2.x;
		result.y = value1.y * value2.y;
	}

	public static MyVector2 Negate(MyVector2 value)
	{
		value.x = -value.x;
		value.y = -value.y;
		return value;
	}

	public static void Negate(ref MyVector2 value, out MyVector2 result)
	{
		result.x = -value.x;
		result.y = -value.y;
	}

	public void Normalize()
	{
		Normalize(ref this, out this);
	}

	public static MyVector2 Normalize(MyVector2 value)
	{
		Normalize(ref value, out value);
		return value;
	}

	public static void Normalize(ref MyVector2 value, out MyVector2 result)
	{
		DistanceSquared(ref value, ref zeroVector, out var result2);
		result2 = 1 / MyFloat.Sqrt(result2);
		result.x = value.x * result2;
		result.y = value.y * result2;
	}

	public static MyVector2 SmoothStep(MyVector2 value1, MyVector2 value2, MyFloat amount)
	{
		return new MyVector2(MyMath.SmoothStep(value1.x, value2.x, amount), MyMath.SmoothStep(value1.y, value2.y, amount));
	}

	public static void SmoothStep(ref MyVector2 value1, ref MyVector2 value2, MyFloat amount, out MyVector2 result)
	{
		result = new MyVector2(MyMath.SmoothStep(value1.x, value2.x, amount), MyMath.SmoothStep(value1.y, value2.y, amount));
	}

	public static MyVector2 Subtract(MyVector2 value1, MyVector2 value2)
	{
		value1.x -= value2.x;
		value1.y -= value2.y;
		return value1;
	}

	public static void Subtract(ref MyVector2 value1, ref MyVector2 value2, out MyVector2 result)
	{
		result.x = value1.x - value2.x;
		result.y = value1.y - value2.y;
	}

	public static MyFloat Angle(MyVector2 a, MyVector2 b)
	{
		return MyFloat.Acos(a.normalized * b.normalized) * MyFloat.Rad2Deg;
	}

	public MyVector2 Rotate(MyFloat deg)
	{
		MyFloat radians = MyMath.Deg2Rad * deg;
		MyMath.SinCos(out var s, out var c, radians);
		return new MyVector2(x * c - y * s, x * s + y * c);
	}

	public MyVector3 ToMyVector3()
	{
		return new MyVector3(x, y, 0);
	}

	public override string ToString()
	{
		return $"({x.ToFloat():f1}, {y.ToFloat():f1})";
	}

	public static MyVector2 operator -(MyVector2 value)
	{
		value.x = -value.x;
		value.y = -value.y;
		return value;
	}

	public static bool operator ==(MyVector2 value1, MyVector2 value2)
	{
		if (value1.x == value2.x)
		{
			return value1.y == value2.y;
		}
		return false;
	}

	public static bool operator !=(MyVector2 value1, MyVector2 value2)
	{
		if (!(value1.x != value2.x))
		{
			return value1.y != value2.y;
		}
		return true;
	}

	public static MyVector2 operator +(MyVector2 value1, MyVector2 value2)
	{
		value1.x += value2.x;
		value1.y += value2.y;
		return value1;
	}

	public static MyVector2 operator -(MyVector2 value1, MyVector2 value2)
	{
		value1.x -= value2.x;
		value1.y -= value2.y;
		return value1;
	}

	public static MyFloat operator *(MyVector2 value1, MyVector2 value2)
	{
		return Dot(value1, value2);
	}

	public static MyVector2 operator *(MyVector2 value, MyFloat scaleFactor)
	{
		value.x *= scaleFactor;
		value.y *= scaleFactor;
		return value;
	}

	public static MyVector2 operator *(MyFloat scaleFactor, MyVector2 value)
	{
		value.x *= scaleFactor;
		value.y *= scaleFactor;
		return value;
	}

	public static MyVector2 operator /(MyVector2 value1, MyVector2 value2)
	{
		value1.x /= value2.x;
		value1.y /= value2.y;
		return value1;
	}

	public static MyVector2 operator /(MyVector2 value1, MyFloat divider)
	{
		MyFloat myFloat = 1 / divider;
		value1.x *= myFloat;
		value1.y *= myFloat;
		return value1;
	}

	public static implicit operator Vector2(MyVector2 value)
	{
		return new Vector2(value.x, value.y);
	}

	public static implicit operator MyVector2(Vector2 value)
	{
		return new MyVector2(value.x, value.y);
	}
}
