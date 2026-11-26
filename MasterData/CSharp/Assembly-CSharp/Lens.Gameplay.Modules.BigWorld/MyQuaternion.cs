using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public struct MyQuaternion : IEquatable<MyQuaternion>
{
	public MyFloat x;

	public MyFloat y;

	public MyFloat z;

	public MyFloat w;

	public static readonly MyQuaternion identity;

	public MyVector3 eulerAngles
	{
		get
		{
			return ToEulerAngles(this);
		}
		set
		{
			this = Euler(value);
		}
	}

	static MyQuaternion()
	{
		identity = new MyQuaternion(0, 0, 0, 1);
	}

	public MyQuaternion(MyFloat x, MyFloat y, MyFloat z, MyFloat w)
	{
		this.x = x;
		this.y = y;
		this.z = z;
		this.w = w;
	}

	public void Set(MyFloat new_x, MyFloat new_y, MyFloat new_z, MyFloat new_w)
	{
		x = new_x;
		y = new_y;
		z = new_z;
		w = new_w;
	}

	public void SetFromToRotation(MyVector3 fromDirection, MyVector3 toDirection)
	{
		MyQuaternion myQuaternion = FromToRotation(fromDirection, toDirection);
		Set(myQuaternion.x, myQuaternion.y, myQuaternion.z, myQuaternion.w);
	}

	public static MyVector3 ToEulerAngles(MyQuaternion q1)
	{
		MyFloat myFloat = q1.w * q1.w;
		MyFloat myFloat2 = q1.x * q1.x;
		MyFloat myFloat3 = q1.y * q1.y;
		MyFloat myFloat4 = q1.z * q1.z;
		MyFloat myFloat5 = (myFloat2 + myFloat3 + myFloat4 + myFloat) * 4995 / 10000;
		MyFloat myFloat6 = q1.x * q1.w - q1.y * q1.z;
		MyVector3 myVector = default;
		if (myFloat6 > myFloat5)
		{
			myVector.y = 2 * MyMath.Atan2(q1.y, q1.x);
			myVector.x = MyMath.PiOver2;
			myVector.z = 0;
			return NormalizeAngles(myVector * MyMath.Rad2Deg);
		}
		if (myFloat6 < -myFloat5)
		{
			myVector.y = -2 * MyMath.Atan2(q1.y, q1.x);
			myVector.x = -MyMath.PiOver2;
			myVector.z = 0;
			return NormalizeAngles(myVector * MyMath.Rad2Deg);
		}
		MyQuaternion myQuaternion = new MyQuaternion(q1.w, q1.z, q1.x, q1.y);
		myVector.y = MyMath.Atan2(2 * myQuaternion.x * myQuaternion.w + 2 * myQuaternion.y * myQuaternion.z, 1 - 2 * (myQuaternion.z * myQuaternion.z + myQuaternion.w * myQuaternion.w));
		myVector.x = MyMath.Asin(2 * (myQuaternion.x * myQuaternion.z - myQuaternion.w * myQuaternion.y));
		myVector.z = MyMath.Atan2(2 * myQuaternion.x * myQuaternion.y + 2 * myQuaternion.z * myQuaternion.w, 1 - 2 * (myQuaternion.y * myQuaternion.y + myQuaternion.z * myQuaternion.z));
		return NormalizeAngles(myVector * MyMath.Rad2Deg);
	}

	private static MyVector3 NormalizeAngles(MyVector3 angles)
	{
		angles.x = NormalizeAngle(angles.x);
		angles.y = NormalizeAngle(angles.y);
		angles.z = NormalizeAngle(angles.z);
		return angles;
	}

	private static MyFloat NormalizeAngle(MyFloat angle)
	{
		MyFloat myFloat = angle % 360;
		if (!(myFloat < 0))
		{
			return myFloat;
		}
		return 360 + myFloat;
	}

	public static MyFloat Radian(MyQuaternion a)
	{
		MyQuaternion myQuaternion = Inverse(a);
		return MyFloat.Acos((identity * myQuaternion).w);
	}

	public static MyFloat Angle(MyQuaternion a, MyQuaternion b)
	{
		MyQuaternion myQuaternion = Inverse(a);
		MyFloat myFloat = MyFloat.Acos((b * myQuaternion).w) * 2 * MyFloat.Rad2Deg;
		if (myFloat > 180)
		{
			myFloat = 360 - myFloat;
		}
		return myFloat;
	}

	public static MyQuaternion Add(MyQuaternion quaternion1, MyQuaternion quaternion2)
	{
		Add(ref quaternion1, ref quaternion2, out var result);
		return result;
	}

	public static MyQuaternion LookRotation(MyVector3 forward)
	{
		return CreateFromMatrix(MyMatrix.LookAt(forward, MyVector3.up));
	}

	public static MyQuaternion LookRotation(MyVector3 forward, MyVector3 upwards)
	{
		return CreateFromMatrix(MyMatrix.LookAt(forward, upwards));
	}

	public static MyQuaternion Slerp(MyQuaternion from, MyQuaternion to, MyFloat t)
	{
		t = MyMath.Clamp(t, 0, 1);
		MyFloat myFloat = Dot(from, to);
		if (myFloat < MyFloat.Zero)
		{
			to = Multiply(to, -1);
			myFloat = -myFloat;
		}
		MyFloat myFloat2 = MyFloat.Acos(myFloat);
		return Multiply(Multiply(from, MyFloat.Sin((1 - t) * myFloat2)) + Multiply(to, MyFloat.Sin(t * myFloat2)), 1 / MyFloat.Sin(myFloat2));
	}

	public static MyQuaternion RotateTowards(MyQuaternion from, MyQuaternion to, MyFloat maxDegreesDelta)
	{
		MyFloat myFloat = Dot(from, to);
		if (myFloat < MyFloat.Zero)
		{
			to = Multiply(to, -1);
			myFloat = -myFloat;
		}
		MyFloat myFloat2 = MyFloat.Acos(myFloat);
		MyFloat myFloat3 = myFloat2 * 2;
		maxDegreesDelta *= MyFloat.Deg2Rad;
		if (maxDegreesDelta >= myFloat3)
		{
			return to;
		}
		maxDegreesDelta /= myFloat3;
		return Multiply(Multiply(from, MyFloat.Sin((1 - maxDegreesDelta) * myFloat2)) + Multiply(to, MyFloat.Sin(maxDegreesDelta * myFloat2)), 1 / MyFloat.Sin(myFloat2));
	}

	public static MyQuaternion Euler(MyFloat x, MyFloat y, MyFloat z)
	{
		x *= MyFloat.Deg2Rad;
		y *= MyFloat.Deg2Rad;
		z *= MyFloat.Deg2Rad;
		CreateFromYawPitchRoll(y, x, z, out var result);
		return result;
	}

	public static MyQuaternion Euler(MyVector3 eulerAngles)
	{
		return Euler(eulerAngles.x, eulerAngles.y, eulerAngles.z);
	}

	public static MyQuaternion AngleAxis(MyFloat angle, MyVector3 axis)
	{
		axis *= MyFloat.Deg2Rad;
		axis.Normalize();
		MyFloat myFloat = angle * MyFloat.Deg2Rad * MyFloat.Half;
		MyFloat myFloat2 = MyFloat.Sin(myFloat);
		MyQuaternion result = default;
		result.x = axis.x * myFloat2;
		result.y = axis.y * myFloat2;
		result.z = axis.z * myFloat2;
		result.w = MyFloat.Cos(myFloat);
		return result;
	}

	public static void CreateFromYawPitchRoll(MyFloat yaw, MyFloat pitch, MyFloat roll, out MyQuaternion result)
	{
		MyFloat myFloat = roll * MyFloat.Half;
		MyFloat myFloat2 = MyFloat.Sin(myFloat);
		MyFloat myFloat3 = MyFloat.Cos(myFloat);
		MyFloat myFloat4 = pitch * MyFloat.Half;
		MyFloat myFloat5 = MyFloat.Sin(myFloat4);
		MyFloat myFloat6 = MyFloat.Cos(myFloat4);
		MyFloat myFloat7 = yaw * MyFloat.Half;
		MyFloat myFloat8 = MyFloat.Sin(myFloat7);
		MyFloat myFloat9 = MyFloat.Cos(myFloat7);
		result.x = myFloat9 * myFloat5 * myFloat3 + myFloat8 * myFloat6 * myFloat2;
		result.y = myFloat8 * myFloat6 * myFloat3 - myFloat9 * myFloat5 * myFloat2;
		result.z = myFloat9 * myFloat6 * myFloat2 - myFloat8 * myFloat5 * myFloat3;
		result.w = myFloat9 * myFloat6 * myFloat3 + myFloat8 * myFloat5 * myFloat2;
	}

	public static void Add(ref MyQuaternion quaternion1, ref MyQuaternion quaternion2, out MyQuaternion result)
	{
		result.x = quaternion1.x + quaternion2.x;
		result.y = quaternion1.y + quaternion2.y;
		result.z = quaternion1.z + quaternion2.z;
		result.w = quaternion1.w + quaternion2.w;
	}

	public static MyQuaternion Conjugate(MyQuaternion value)
	{
		MyQuaternion result = default;
		result.x = -value.x;
		result.y = -value.y;
		result.z = -value.z;
		result.w = value.w;
		return result;
	}

	public static MyFloat Dot(MyQuaternion a, MyQuaternion b)
	{
		return a.w * b.w + a.x * b.x + a.y * b.y + a.z * b.z;
	}

	public static MyQuaternion Inverse(MyQuaternion rotation)
	{
		MyFloat scaleFactor = MyFloat.One / (rotation.x * rotation.x + rotation.y * rotation.y + rotation.z * rotation.z + rotation.w * rotation.w);
		return Multiply(Conjugate(rotation), scaleFactor);
	}

	public static MyQuaternion FromToRotation(MyVector3 fromVector, MyVector3 toVector)
	{
		MyVector3 myVector = MyVector3.Cross(fromVector, toVector);
		MyQuaternion result = new MyQuaternion(myVector.x, myVector.y, myVector.z, MyVector3.Dot(fromVector, toVector));
		result.w += MyFloat.Sqrt(fromVector.sqrMagnitude * toVector.sqrMagnitude);
		result.Normalize();
		return result;
	}

	public static MyQuaternion Lerp(MyQuaternion a, MyQuaternion b, MyFloat t)
	{
		t = MyMath.Clamp(t, MyFloat.Zero, MyFloat.One);
		return LerpUnclamped(a, b, t);
	}

	public static MyQuaternion LerpUnclamped(MyQuaternion a, MyQuaternion b, MyFloat t)
	{
		MyQuaternion result = Multiply(a, 1 - t) + Multiply(b, t);
		result.Normalize();
		return result;
	}

	public static MyQuaternion Subtract(MyQuaternion quaternion1, MyQuaternion quaternion2)
	{
		Subtract(ref quaternion1, ref quaternion2, out var result);
		return result;
	}

	public static void Subtract(ref MyQuaternion quaternion1, ref MyQuaternion quaternion2, out MyQuaternion result)
	{
		result.x = quaternion1.x - quaternion2.x;
		result.y = quaternion1.y - quaternion2.y;
		result.z = quaternion1.z - quaternion2.z;
		result.w = quaternion1.w - quaternion2.w;
	}

	public static MyQuaternion Multiply(MyQuaternion quaternion1, MyQuaternion quaternion2)
	{
		Multiply(ref quaternion1, ref quaternion2, out var result);
		return result;
	}

	public static void Multiply(ref MyQuaternion quaternion1, ref MyQuaternion quaternion2, out MyQuaternion result)
	{
		MyFloat myFloat = quaternion1.x;
		MyFloat myFloat2 = quaternion1.y;
		MyFloat myFloat3 = quaternion1.z;
		MyFloat myFloat4 = quaternion1.w;
		MyFloat myFloat5 = quaternion2.x;
		MyFloat myFloat6 = quaternion2.y;
		MyFloat myFloat7 = quaternion2.z;
		MyFloat myFloat8 = quaternion2.w;
		MyFloat myFloat9 = myFloat2 * myFloat7 - myFloat3 * myFloat6;
		MyFloat myFloat10 = myFloat3 * myFloat5 - myFloat * myFloat7;
		MyFloat myFloat11 = myFloat * myFloat6 - myFloat2 * myFloat5;
		MyFloat myFloat12 = myFloat * myFloat5 + myFloat2 * myFloat6 + myFloat3 * myFloat7;
		result.x = myFloat * myFloat8 + myFloat5 * myFloat4 + myFloat9;
		result.y = myFloat2 * myFloat8 + myFloat6 * myFloat4 + myFloat10;
		result.z = myFloat3 * myFloat8 + myFloat7 * myFloat4 + myFloat11;
		result.w = myFloat4 * myFloat8 - myFloat12;
	}

	public static MyQuaternion Multiply(MyQuaternion quaternion1, MyFloat scaleFactor)
	{
		Multiply(ref quaternion1, scaleFactor, out var result);
		return result;
	}

	public static void Multiply(ref MyQuaternion quaternion1, MyFloat scaleFactor, out MyQuaternion result)
	{
		result.x = quaternion1.x * scaleFactor;
		result.y = quaternion1.y * scaleFactor;
		result.z = quaternion1.z * scaleFactor;
		result.w = quaternion1.w * scaleFactor;
	}

	public void Normalize()
	{
		MyFloat myFloat = x * x + y * y + z * z + w * w;
		MyFloat myFloat2 = 1 / MyFloat.Sqrt(myFloat);
		x *= myFloat2;
		y *= myFloat2;
		z *= myFloat2;
		w *= myFloat2;
	}

	public static MyQuaternion CreateFromMatrix(MyMatrix matrix)
	{
		CreateFromMatrix(ref matrix, out var result);
		return result;
	}

	public static MyMatrix QuaternionToMatrix(MyQuaternion quat)
	{
		MyMatrix result = default;
		MyFloat myFloat = quat.x * 2;
		MyFloat myFloat2 = quat.y * 2;
		MyFloat myFloat3 = quat.z * 2;
		MyFloat myFloat4 = quat.x * myFloat;
		MyFloat myFloat5 = quat.y * myFloat2;
		MyFloat myFloat6 = quat.z * myFloat3;
		MyFloat myFloat7 = quat.x * myFloat2;
		MyFloat myFloat8 = quat.x * myFloat3;
		MyFloat myFloat9 = quat.y * myFloat3;
		MyFloat myFloat10 = quat.w * myFloat;
		MyFloat myFloat11 = quat.w * myFloat2;
		MyFloat myFloat12 = quat.w * myFloat3;
		result[0] = 1 - (myFloat5 + myFloat6);
		result[1] = myFloat7 + myFloat12;
		result[2] = myFloat8 - myFloat11;
		result[3] = myFloat7 - myFloat12;
		result[4] = 1 - (myFloat4 + myFloat6);
		result[5] = myFloat9 + myFloat10;
		result[6] = myFloat8 + myFloat11;
		result[7] = myFloat9 - myFloat10;
		result[8] = 1 - (myFloat4 + myFloat5);
		return result;
	}

	public static void CreateFromMatrix(ref MyMatrix matrix, out MyQuaternion result)
	{
		MyFloat myFloat = matrix.M11 + matrix.M22 + matrix.M33;
		if (myFloat > MyFloat.Zero)
		{
			MyFloat myFloat2 = MyFloat.Sqrt(myFloat + MyFloat.One);
			result.w = myFloat2 * MyFloat.Half;
			myFloat2 = MyFloat.Half / myFloat2;
			result.x = (matrix.M23 - matrix.M32) * myFloat2;
			result.y = (matrix.M31 - matrix.M13) * myFloat2;
			result.z = (matrix.M12 - matrix.M21) * myFloat2;
		}
		else if (matrix.M11 >= matrix.M22 && matrix.M11 >= matrix.M33)
		{
			MyFloat myFloat3 = MyFloat.Sqrt(MyFloat.One + matrix.M11 - matrix.M22 - matrix.M33);
			MyFloat myFloat4 = MyFloat.Half / myFloat3;
			result.x = MyFloat.Half * myFloat3;
			result.y = (matrix.M12 + matrix.M21) * myFloat4;
			result.z = (matrix.M13 + matrix.M31) * myFloat4;
			result.w = (matrix.M23 - matrix.M32) * myFloat4;
		}
		else if (matrix.M22 > matrix.M33)
		{
			MyFloat myFloat5 = MyFloat.Sqrt(MyFloat.One + matrix.M22 - matrix.M11 - matrix.M33);
			MyFloat myFloat6 = MyFloat.Half / myFloat5;
			result.x = (matrix.M21 + matrix.M12) * myFloat6;
			result.y = MyFloat.Half * myFloat5;
			result.z = (matrix.M32 + matrix.M23) * myFloat6;
			result.w = (matrix.M31 - matrix.M13) * myFloat6;
		}
		else
		{
			MyFloat myFloat7 = MyFloat.Sqrt(MyFloat.One + matrix.M33 - matrix.M11 - matrix.M22);
			MyFloat myFloat8 = MyFloat.Half / myFloat7;
			result.x = (matrix.M31 + matrix.M13) * myFloat8;
			result.y = (matrix.M32 + matrix.M23) * myFloat8;
			result.z = MyFloat.Half * myFloat7;
			result.w = (matrix.M12 - matrix.M21) * myFloat8;
		}
	}

	public static MyQuaternion operator *(MyQuaternion value1, MyQuaternion value2)
	{
		Multiply(ref value1, ref value2, out var result);
		return result;
	}

	public static MyQuaternion operator +(MyQuaternion value1, MyQuaternion value2)
	{
		Add(ref value1, ref value2, out var result);
		return result;
	}

	public static MyQuaternion operator -(MyQuaternion value1, MyQuaternion value2)
	{
		Subtract(ref value1, ref value2, out var result);
		return result;
	}

	public static MyVector3 operator *(MyQuaternion quat, MyVector3 vec)
	{
		MyFloat myFloat = quat.x * 2;
		MyFloat myFloat2 = quat.y * 2;
		MyFloat myFloat3 = quat.z * 2;
		MyFloat myFloat4 = quat.x * myFloat;
		MyFloat myFloat5 = quat.y * myFloat2;
		MyFloat myFloat6 = quat.z * myFloat3;
		MyFloat myFloat7 = quat.x * myFloat2;
		MyFloat myFloat8 = quat.x * myFloat3;
		MyFloat myFloat9 = quat.y * myFloat3;
		MyFloat myFloat10 = quat.w * myFloat;
		MyFloat myFloat11 = quat.w * myFloat2;
		MyFloat myFloat12 = quat.w * myFloat3;
		MyVector3 result = default;
		result.x = (1 - (myFloat5 + myFloat6)) * vec.x + (myFloat7 - myFloat12) * vec.y + (myFloat8 + myFloat11) * vec.z;
		result.y = (myFloat7 + myFloat12) * vec.x + (1 - (myFloat4 + myFloat6)) * vec.y + (myFloat9 - myFloat10) * vec.z;
		result.z = (myFloat8 - myFloat11) * vec.x + (myFloat9 + myFloat10) * vec.y + (1 - (myFloat4 + myFloat5)) * vec.z;
		return result;
	}

	public static bool operator ==(MyQuaternion a, MyQuaternion b)
	{
		if (a.x == b.x && a.y == b.y && a.z == b.z)
		{
			return a.w == b.w;
		}
		return false;
	}

	public static bool operator !=(MyQuaternion a, MyQuaternion b)
	{
		if (!(a.x != b.x) && !(a.y != b.y) && !(a.z != b.z))
		{
			return a.w != b.w;
		}
		return true;
	}

	public bool Equals(MyQuaternion other)
	{
		if (other.x == x && other.y == y && other.z == z)
		{
			return other.w == w;
		}
		return false;
	}

	public override string ToString()
	{
		return $"({x.ToFloat():f1}, {y.ToFloat():f1}, {z.ToFloat():f1}, {w.ToFloat():f1})";
	}

	public static implicit operator Quaternion(MyQuaternion value)
	{
		return Quaternion.Euler(value.eulerAngles);
	}
}
