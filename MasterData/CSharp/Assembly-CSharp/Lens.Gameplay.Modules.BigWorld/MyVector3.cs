using System;
using System.Runtime.Serialization;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct MyVector3 : ISerializable
{
	private static MyFloat ZeroEpsilonSq;

	internal static MyVector3 InternalZero;

	internal static MyVector3 Arbitrary;

	public MyFloat x;

	public MyFloat y;

	public MyFloat z;

	public static readonly MyVector3 zero;

	public static readonly MyVector3 left;

	public static readonly MyVector3 right;

	public static readonly MyVector3 up;

	public static readonly MyVector3 down;

	public static readonly MyVector3 back;

	public static readonly MyVector3 forward;

	public static readonly MyVector3 one;

	public static readonly MyVector3 MinValue;

	public static readonly MyVector3 MaxValue;

	public MyFloat sqrMagnitude => x * x + y * y + z * z;

	public MyFloat magnitude => MyFloat.Sqrt(x * x + y * y + z * z);

	public MyVector3 normalized
	{
		get
		{
			MyVector3 result = new MyVector3(x, y, z);
			result.Normalize();
			return result;
		}
	}

	public MyVector3(SerializationInfo info, StreamingContext ctxt)
	{
		SerializationInfoEnumerator enumerator = info.GetEnumerator();
		x = MyFloat.Zero;
		y = MyFloat.Zero;
		z = MyFloat.Zero;
		int num = 0;
		for (int i = 0; i < 10; i++)
		{
			if (!enumerator.MoveNext())
			{
				break;
			}
			if (enumerator.Name == "_x")
			{
				x = new MyFloat(isRaw: true, (long)enumerator.Value * MyFloat.One._serializedValue / 1000);
				num++;
			}
			else if (enumerator.Name == "_y")
			{
				y = new MyFloat(isRaw: true, (long)enumerator.Value * MyFloat.One._serializedValue / 1000);
				num++;
			}
			if (enumerator.Name == "_z")
			{
				z = new MyFloat(isRaw: true, (long)enumerator.Value * MyFloat.One._serializedValue / 1000);
				num++;
			}
			if (num >= 3)
			{
				return;
			}
		}
		x = (MyFloat)info.GetValue("x", typeof(MyFloat));
		y = (MyFloat)info.GetValue("y", typeof(MyFloat));
		z = (MyFloat)info.GetValue("z", typeof(MyFloat));
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("x", x, typeof(MyFloat));
		info.AddValue("y", y, typeof(MyFloat));
		info.AddValue("z", z, typeof(MyFloat));
	}

	static MyVector3()
	{
		ZeroEpsilonSq = MyMath.Epsilon;
		one = new MyVector3(1, 1, 1);
		zero = new MyVector3(0, 0, 0);
		left = new MyVector3(-1, 0, 0);
		right = new MyVector3(1, 0, 0);
		up = new MyVector3(0, 1, 0);
		down = new MyVector3(0, -1, 0);
		back = new MyVector3(0, 0, -1);
		forward = new MyVector3(0, 0, 1);
		MinValue = new MyVector3(MyFloat.MinValue);
		MaxValue = new MyVector3(MyFloat.MaxValue);
		Arbitrary = new MyVector3(1, 1, 1);
		InternalZero = zero;
	}

	public static MyVector3 Abs(MyVector3 other)
	{
		return new MyVector3(MyFloat.Abs(other.x), MyFloat.Abs(other.y), MyFloat.Abs(other.z));
	}

	public static MyVector3 ClampMagnitude(MyVector3 vector, MyFloat maxLength)
	{
		return Normalize(vector) * maxLength;
	}

	public MyVector3(MyFloat x, MyFloat y, MyFloat z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public void Scale(MyVector3 other)
	{
		x *= other.x;
		y *= other.y;
		z *= other.z;
	}

	public void Set(MyFloat x, MyFloat y, MyFloat z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public MyVector3(MyFloat xyz)
	{
		x = xyz;
		y = xyz;
		z = xyz;
	}

	public static MyVector3 Lerp(MyVector3 from, MyVector3 to, MyFloat percent)
	{
		percent = MyMath.Min(MyFloat.One, percent);
		percent = MyMath.Max(MyFloat.Zero, percent);
		return from + (to - from) * percent;
	}

	public override string ToString()
	{
		return $"({x.ToFloat():f1}, {y.ToFloat():f1}, {z.ToFloat():f1})";
	}

	public override bool Equals(object obj)
	{
		if (!(obj is MyVector3 myVector))
		{
			return false;
		}
		if (x == myVector.x && y == myVector.y)
		{
			return z == myVector.z;
		}
		return false;
	}

	public static MyVector3 Scale(MyVector3 vecA, MyVector3 vecB)
	{
		MyVector3 result = default;
		result.x = vecA.x * vecB.x;
		result.y = vecA.y * vecB.y;
		result.z = vecA.z * vecB.z;
		return result;
	}

	public static bool operator ==(MyVector3 value1, MyVector3 value2)
	{
		if (value1.x == value2.x && value1.y == value2.y)
		{
			return value1.z == value2.z;
		}
		return false;
	}

	public static bool operator !=(MyVector3 value1, MyVector3 value2)
	{
		if (value1.x == value2.x && value1.y == value2.y)
		{
			return value1.z != value2.z;
		}
		return true;
	}

	public static MyVector3 Min(MyVector3 value1, MyVector3 value2)
	{
		Min(ref value1, ref value2, out var result);
		return result;
	}

	public static void Min(ref MyVector3 value1, ref MyVector3 value2, out MyVector3 result)
	{
		result.x = ((value1.x < value2.x) ? value1.x : value2.x);
		result.y = ((value1.y < value2.y) ? value1.y : value2.y);
		result.z = ((value1.z < value2.z) ? value1.z : value2.z);
	}

	public static MyVector3 Max(MyVector3 value1, MyVector3 value2)
	{
		Max(ref value1, ref value2, out var result);
		return result;
	}

	public static MyFloat Distance(MyVector3 v1, MyVector3 v2)
	{
		return MyFloat.Sqrt((v1.x - v2.x) * (v1.x - v2.x) + (v1.y - v2.y) * (v1.y - v2.y) + (v1.z - v2.z) * (v1.z - v2.z));
	}

	public static MyFloat SqrDistance(MyVector3 v1, MyVector3 v2)
	{
		return (v1.x - v2.x) * (v1.x - v2.x) + (v1.y - v2.y) * (v1.y - v2.y) + (v1.z - v2.z) * (v1.z - v2.z);
	}

	public static void Max(ref MyVector3 value1, ref MyVector3 value2, out MyVector3 result)
	{
		result.x = ((value1.x > value2.x) ? value1.x : value2.x);
		result.y = ((value1.y > value2.y) ? value1.y : value2.y);
		result.z = ((value1.z > value2.z) ? value1.z : value2.z);
	}

	public void MakeZero()
	{
		x = MyFloat.Zero;
		y = MyFloat.Zero;
		z = MyFloat.Zero;
	}

	public bool IsZero()
	{
		return sqrMagnitude == MyFloat.Zero;
	}

	public bool IsNearlyZero()
	{
		return sqrMagnitude < ZeroEpsilonSq;
	}

	public static MyVector3 Transform(MyVector3 position, MyMatrix matrix)
	{
		Transform(ref position, ref matrix, out var result);
		return result;
	}

	public static void Transform(ref MyVector3 position, ref MyMatrix matrix, out MyVector3 result)
	{
		MyFloat myFloat = position.x * matrix.M11 + position.y * matrix.M21 + position.z * matrix.M31;
		MyFloat myFloat2 = position.x * matrix.M12 + position.y * matrix.M22 + position.z * matrix.M32;
		MyFloat myFloat3 = position.x * matrix.M13 + position.y * matrix.M23 + position.z * matrix.M33;
		result.x = myFloat;
		result.y = myFloat2;
		result.z = myFloat3;
	}

	public static void TransposedTransform(ref MyVector3 position, ref MyMatrix matrix, out MyVector3 result)
	{
		MyFloat myFloat = position.x * matrix.M11 + position.y * matrix.M12 + position.z * matrix.M13;
		MyFloat myFloat2 = position.x * matrix.M21 + position.y * matrix.M22 + position.z * matrix.M23;
		MyFloat myFloat3 = position.x * matrix.M31 + position.y * matrix.M32 + position.z * matrix.M33;
		result.x = myFloat;
		result.y = myFloat2;
		result.z = myFloat3;
	}

	public static MyFloat Dot(MyVector3 vector1, MyVector3 vector2)
	{
		return Dot(ref vector1, ref vector2);
	}

	public static MyFloat Dot(ref MyVector3 vector1, ref MyVector3 vector2)
	{
		return vector1.x * vector2.x + vector1.y * vector2.y + vector1.z * vector2.z;
	}

	public static MyVector3 Add(MyVector3 value1, MyVector3 value2)
	{
		Add(ref value1, ref value2, out var result);
		return result;
	}

	public static void Add(ref MyVector3 value1, ref MyVector3 value2, out MyVector3 result)
	{
		MyFloat myFloat = value1.x + value2.x;
		MyFloat myFloat2 = value1.y + value2.y;
		MyFloat myFloat3 = value1.z + value2.z;
		result.x = myFloat;
		result.y = myFloat2;
		result.z = myFloat3;
	}

	public static MyVector3 Divide(MyVector3 value1, MyFloat scaleFactor)
	{
		Divide(ref value1, scaleFactor, out var result);
		return result;
	}

	public static void Divide(ref MyVector3 value1, MyFloat scaleFactor, out MyVector3 result)
	{
		result.x = value1.x / scaleFactor;
		result.y = value1.y / scaleFactor;
		result.z = value1.z / scaleFactor;
	}

	public static MyVector3 Subtract(MyVector3 value1, MyVector3 value2)
	{
		Subtract(ref value1, ref value2, out var result);
		return result;
	}

	public static void Subtract(ref MyVector3 value1, ref MyVector3 value2, out MyVector3 result)
	{
		MyFloat myFloat = value1.x - value2.x;
		MyFloat myFloat2 = value1.y - value2.y;
		MyFloat myFloat3 = value1.z - value2.z;
		result.x = myFloat;
		result.y = myFloat2;
		result.z = myFloat3;
	}

	public static MyVector3 Cross(MyVector3 vector1, MyVector3 vector2)
	{
		Cross(ref vector1, ref vector2, out var result);
		return result;
	}

	public static void Cross(ref MyVector3 vector1, ref MyVector3 vector2, out MyVector3 result)
	{
		MyFloat myFloat = vector1.y * vector2.z - vector1.z * vector2.y;
		MyFloat myFloat2 = vector1.z * vector2.x - vector1.x * vector2.z;
		MyFloat myFloat3 = vector1.x * vector2.y - vector1.y * vector2.x;
		result.x = myFloat;
		result.y = myFloat2;
		result.z = myFloat3;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ y.GetHashCode() ^ z.GetHashCode();
	}

	public void Negate()
	{
		x = -x;
		y = -y;
		z = -z;
	}

	public static MyVector3 Negate(MyVector3 value)
	{
		Negate(ref value, out var result);
		return result;
	}

	public static void Negate(ref MyVector3 value, out MyVector3 result)
	{
		MyFloat myFloat = -value.x;
		MyFloat myFloat2 = -value.y;
		MyFloat myFloat3 = -value.z;
		result.x = myFloat;
		result.y = myFloat2;
		result.z = myFloat3;
	}

	public static MyVector3 Normalize(MyVector3 value)
	{
		Normalize(ref value, out var result);
		return result;
	}

	public void Normalize()
	{
		MyFloat myFloat = x * x + y * y + z * z;
		if (myFloat._serializedValue == 0L)
		{
			x = 0;
			y = 0;
			z = 0;
		}
		else
		{
			MyFloat myFloat2 = MyFloat.One / MyFloat.Sqrt(myFloat);
			x *= myFloat2;
			y *= myFloat2;
			z *= myFloat2;
		}
	}

	public static void Normalize(ref MyVector3 value, out MyVector3 result)
	{
		MyFloat myFloat = value.x * value.x + value.y * value.y + value.z * value.z;
		if (myFloat._serializedValue == 0L)
		{
			result.x = 0;
			result.y = 0;
			result.z = 0;
		}
		else
		{
			MyFloat myFloat2 = MyFloat.One / MyFloat.Sqrt(myFloat);
			result.x = value.x * myFloat2;
			result.y = value.y * myFloat2;
			result.z = value.z * myFloat2;
		}
	}

	public static void Swap(ref MyVector3 vector1, ref MyVector3 vector2)
	{
		MyFloat myFloat = vector1.x;
		vector1.x = vector2.x;
		vector2.x = myFloat;
		myFloat = vector1.y;
		vector1.y = vector2.y;
		vector2.y = myFloat;
		myFloat = vector1.z;
		vector1.z = vector2.z;
		vector2.z = myFloat;
	}

	public static MyVector3 Multiply(MyVector3 value1, MyFloat scaleFactor)
	{
		Multiply(ref value1, scaleFactor, out var result);
		return result;
	}

	public static void Multiply(ref MyVector3 value1, MyFloat scaleFactor, out MyVector3 result)
	{
		result.x = value1.x * scaleFactor;
		result.y = value1.y * scaleFactor;
		result.z = value1.z * scaleFactor;
	}

	public static MyVector3 operator %(MyVector3 value1, MyVector3 value2)
	{
		Cross(ref value1, ref value2, out var result);
		return result;
	}

	public static MyFloat operator *(MyVector3 value1, MyVector3 value2)
	{
		return Dot(ref value1, ref value2);
	}

	public static MyVector3 operator *(MyVector3 value1, MyFloat value2)
	{
		Multiply(ref value1, value2, out var result);
		return result;
	}

	public static MyVector3 operator *(MyFloat value1, MyVector3 value2)
	{
		Multiply(ref value2, value1, out var result);
		return result;
	}

	public static MyVector3 operator -(MyVector3 value1, MyVector3 value2)
	{
		Subtract(ref value1, ref value2, out var result);
		return result;
	}

	public static MyVector3 operator -(MyVector3 lhs)
	{
		lhs.x = -lhs.x;
		lhs.y = -lhs.y;
		lhs.z = -lhs.z;
		return lhs;
	}

	public static MyVector3 operator +(MyVector3 value1, MyVector3 value2)
	{
		Add(ref value1, ref value2, out var result);
		return result;
	}

	public static MyVector3 operator /(MyVector3 value1, MyFloat value2)
	{
		Divide(ref value1, value2, out var result);
		return result;
	}

	public static MyFloat Angle(MyVector3 a, MyVector3 b)
	{
		return MyFloat.Acos(a.normalized * b.normalized) * MyFloat.Rad2Deg;
	}

	public static MyFloat SignedAngle(MyVector3 from, MyVector3 to, MyVector3 axis)
	{
		MyFloat myFloat = Angle(from, to);
		MyFloat myFloat2 = from.y * to.z - from.z * to.y;
		MyFloat myFloat3 = from.z * to.x - from.x * to.z;
		MyFloat myFloat4 = from.x * to.y - from.y * to.x;
		MyFloat myFloat5 = MyMath.Sign(axis.x * myFloat2 + axis.y * myFloat3 + axis.z * myFloat4);
		return myFloat * myFloat5;
	}

	public MyVector2 ToVector2()
	{
		return new MyVector2(x, y);
	}

	public static implicit operator Vector3(MyVector3 value)
	{
		return new Vector3(value.x, value.y, value.z);
	}

	public static implicit operator MyVector3(Vector3 value)
	{
		return new MyVector3(value.x, value.y, value.z);
	}
}
