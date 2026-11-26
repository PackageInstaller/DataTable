using System;

namespace Lens.Gameplay.Modules.BigWorld;

public struct MyMatrix
{
	public MyFloat M11;

	public MyFloat M12;

	public MyFloat M13;

	public MyFloat M21;

	public MyFloat M22;

	public MyFloat M23;

	public MyFloat M31;

	public MyFloat M32;

	public MyFloat M33;

	internal static MyMatrix InternalIdentity;

	public static readonly MyMatrix Identity;

	public static readonly MyMatrix Zero;

	public MyFloat this[int index]
	{
		get
		{
			return index switch
			{
				0 => M11, 
				1 => M21, 
				2 => M31, 
				3 => M12, 
				4 => M22, 
				5 => M32, 
				6 => M13, 
				7 => M23, 
				8 => M33, 
				_ => throw new IndexOutOfRangeException("Invalid matrix index!"), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				M11 = value;
				break;
			case 1:
				M21 = value;
				break;
			case 2:
				M31 = value;
				break;
			case 3:
				M12 = value;
				break;
			case 4:
				M22 = value;
				break;
			case 5:
				M32 = value;
				break;
			case 6:
				M13 = value;
				break;
			case 7:
				M23 = value;
				break;
			case 8:
				M33 = value;
				break;
			default:
				throw new IndexOutOfRangeException("Invalid matrix index!");
			}
		}
	}

	public MyVector3 eulerAngles => new MyVector3
	{
		x = MyMath.Atan2(M32, M33) * MyFloat.Rad2Deg,
		y = MyMath.Atan2(-M31, MyMath.Sqrt(M32 * M32 + M33 * M33)) * MyFloat.Rad2Deg,
		z = MyMath.Atan2(M21, M11) * MyFloat.Rad2Deg
	} * -1;

	static MyMatrix()
	{
		Zero = default;
		Identity = default;
		Identity.M11 = MyFloat.One;
		Identity.M22 = MyFloat.One;
		Identity.M33 = MyFloat.One;
		InternalIdentity = Identity;
	}

	public static MyMatrix CreateFromYawPitchRoll(MyFloat yaw, MyFloat pitch, MyFloat roll)
	{
		MyQuaternion.CreateFromYawPitchRoll(yaw, pitch, roll, out var result);
		CreateFromQuaternion(ref result, out var result2);
		return result2;
	}

	public static MyMatrix CreateRotationX(MyFloat radians)
	{
		MyFloat myFloat = MyFloat.Cos(radians);
		MyFloat myFloat2 = MyFloat.Sin(radians);
		MyMatrix result = default;
		result.M11 = MyFloat.One;
		result.M12 = MyFloat.Zero;
		result.M13 = MyFloat.Zero;
		result.M21 = MyFloat.Zero;
		result.M22 = myFloat;
		result.M23 = myFloat2;
		result.M31 = MyFloat.Zero;
		result.M32 = -myFloat2;
		result.M33 = myFloat;
		return result;
	}

	public static void CreateRotationX(MyFloat radians, out MyMatrix result)
	{
		MyFloat myFloat = MyFloat.Cos(radians);
		MyFloat myFloat2 = MyFloat.Sin(radians);
		result.M11 = MyFloat.One;
		result.M12 = MyFloat.Zero;
		result.M13 = MyFloat.Zero;
		result.M21 = MyFloat.Zero;
		result.M22 = myFloat;
		result.M23 = myFloat2;
		result.M31 = MyFloat.Zero;
		result.M32 = -myFloat2;
		result.M33 = myFloat;
	}

	public static MyMatrix CreateRotationY(MyFloat radians)
	{
		MyFloat myFloat = MyFloat.Cos(radians);
		MyFloat myFloat2 = MyFloat.Sin(radians);
		MyMatrix result = default;
		result.M11 = myFloat;
		result.M12 = MyFloat.Zero;
		result.M13 = -myFloat2;
		result.M21 = MyFloat.Zero;
		result.M22 = MyFloat.One;
		result.M23 = MyFloat.Zero;
		result.M31 = myFloat2;
		result.M32 = MyFloat.Zero;
		result.M33 = myFloat;
		return result;
	}

	public static void CreateRotationY(MyFloat radians, out MyMatrix result)
	{
		MyFloat myFloat = MyFloat.Cos(radians);
		MyFloat myFloat2 = MyFloat.Sin(radians);
		result.M11 = myFloat;
		result.M12 = MyFloat.Zero;
		result.M13 = -myFloat2;
		result.M21 = MyFloat.Zero;
		result.M22 = MyFloat.One;
		result.M23 = MyFloat.Zero;
		result.M31 = myFloat2;
		result.M32 = MyFloat.Zero;
		result.M33 = myFloat;
	}

	public static MyMatrix CreateRotationZ(MyFloat radians)
	{
		MyFloat myFloat = MyFloat.Cos(radians);
		MyFloat myFloat2 = MyFloat.Sin(radians);
		MyMatrix result = default;
		result.M11 = myFloat;
		result.M12 = myFloat2;
		result.M13 = MyFloat.Zero;
		result.M21 = -myFloat2;
		result.M22 = myFloat;
		result.M23 = MyFloat.Zero;
		result.M31 = MyFloat.Zero;
		result.M32 = MyFloat.Zero;
		result.M33 = MyFloat.One;
		return result;
	}

	public static void CreateRotationZ(MyFloat radians, out MyMatrix result)
	{
		MyFloat myFloat = MyFloat.Cos(radians);
		MyFloat myFloat2 = MyFloat.Sin(radians);
		result.M11 = myFloat;
		result.M12 = myFloat2;
		result.M13 = MyFloat.Zero;
		result.M21 = -myFloat2;
		result.M22 = myFloat;
		result.M23 = MyFloat.Zero;
		result.M31 = MyFloat.Zero;
		result.M32 = MyFloat.Zero;
		result.M33 = MyFloat.One;
	}

	public MyMatrix(MyFloat m11, MyFloat m12, MyFloat m13, MyFloat m21, MyFloat m22, MyFloat m23, MyFloat m31, MyFloat m32, MyFloat m33)
	{
		M11 = m11;
		M12 = m12;
		M13 = m13;
		M21 = m21;
		M22 = m22;
		M23 = m23;
		M31 = m31;
		M32 = m32;
		M33 = m33;
	}

	public static MyMatrix Multiply(MyMatrix matrix1, MyMatrix matrix2)
	{
		Multiply(ref matrix1, ref matrix2, out var result);
		return result;
	}

	public static void Multiply(ref MyMatrix matrix1, ref MyMatrix matrix2, out MyMatrix result)
	{
		MyFloat m = matrix1.M11 * matrix2.M11 + matrix1.M12 * matrix2.M21 + matrix1.M13 * matrix2.M31;
		MyFloat m2 = matrix1.M11 * matrix2.M12 + matrix1.M12 * matrix2.M22 + matrix1.M13 * matrix2.M32;
		MyFloat m3 = matrix1.M11 * matrix2.M13 + matrix1.M12 * matrix2.M23 + matrix1.M13 * matrix2.M33;
		MyFloat m4 = matrix1.M21 * matrix2.M11 + matrix1.M22 * matrix2.M21 + matrix1.M23 * matrix2.M31;
		MyFloat m5 = matrix1.M21 * matrix2.M12 + matrix1.M22 * matrix2.M22 + matrix1.M23 * matrix2.M32;
		MyFloat m6 = matrix1.M21 * matrix2.M13 + matrix1.M22 * matrix2.M23 + matrix1.M23 * matrix2.M33;
		MyFloat m7 = matrix1.M31 * matrix2.M11 + matrix1.M32 * matrix2.M21 + matrix1.M33 * matrix2.M31;
		MyFloat m8 = matrix1.M31 * matrix2.M12 + matrix1.M32 * matrix2.M22 + matrix1.M33 * matrix2.M32;
		MyFloat m9 = matrix1.M31 * matrix2.M13 + matrix1.M32 * matrix2.M23 + matrix1.M33 * matrix2.M33;
		result.M11 = m;
		result.M12 = m2;
		result.M13 = m3;
		result.M21 = m4;
		result.M22 = m5;
		result.M23 = m6;
		result.M31 = m7;
		result.M32 = m8;
		result.M33 = m9;
	}

	public static MyMatrix Add(MyMatrix matrix1, MyMatrix matrix2)
	{
		Add(ref matrix1, ref matrix2, out var result);
		return result;
	}

	public static void Add(ref MyMatrix matrix1, ref MyMatrix matrix2, out MyMatrix result)
	{
		result.M11 = matrix1.M11 + matrix2.M11;
		result.M12 = matrix1.M12 + matrix2.M12;
		result.M13 = matrix1.M13 + matrix2.M13;
		result.M21 = matrix1.M21 + matrix2.M21;
		result.M22 = matrix1.M22 + matrix2.M22;
		result.M23 = matrix1.M23 + matrix2.M23;
		result.M31 = matrix1.M31 + matrix2.M31;
		result.M32 = matrix1.M32 + matrix2.M32;
		result.M33 = matrix1.M33 + matrix2.M33;
	}

	public static MyMatrix Inverse(MyMatrix matrix)
	{
		Inverse(ref matrix, out var result);
		return result;
	}

	public MyFloat Determinant()
	{
		return M11 * M22 * M33 + M12 * M23 * M31 + M13 * M21 * M32 - M31 * M22 * M13 - M32 * M23 * M11 - M33 * M21 * M12;
	}

	public static void Invert(ref MyMatrix matrix, out MyMatrix result)
	{
		MyFloat myFloat = 1 / matrix.Determinant();
		MyFloat m = (matrix.M22 * matrix.M33 - matrix.M23 * matrix.M32) * myFloat;
		MyFloat m2 = (matrix.M13 * matrix.M32 - matrix.M33 * matrix.M12) * myFloat;
		MyFloat m3 = (matrix.M12 * matrix.M23 - matrix.M22 * matrix.M13) * myFloat;
		MyFloat m4 = (matrix.M23 * matrix.M31 - matrix.M21 * matrix.M33) * myFloat;
		MyFloat m5 = (matrix.M11 * matrix.M33 - matrix.M13 * matrix.M31) * myFloat;
		MyFloat m6 = (matrix.M13 * matrix.M21 - matrix.M11 * matrix.M23) * myFloat;
		MyFloat m7 = (matrix.M21 * matrix.M32 - matrix.M22 * matrix.M31) * myFloat;
		MyFloat m8 = (matrix.M12 * matrix.M31 - matrix.M11 * matrix.M32) * myFloat;
		MyFloat m9 = (matrix.M11 * matrix.M22 - matrix.M12 * matrix.M21) * myFloat;
		result.M11 = m;
		result.M12 = m2;
		result.M13 = m3;
		result.M21 = m4;
		result.M22 = m5;
		result.M23 = m6;
		result.M31 = m7;
		result.M32 = m8;
		result.M33 = m9;
	}

	public static void Inverse(ref MyMatrix matrix, out MyMatrix result)
	{
		MyFloat myFloat = 1024 * matrix.M11 * matrix.M22 * matrix.M33 - 1024 * matrix.M11 * matrix.M23 * matrix.M32 - 1024 * matrix.M12 * matrix.M21 * matrix.M33 + 1024 * matrix.M12 * matrix.M23 * matrix.M31 + 1024 * matrix.M13 * matrix.M21 * matrix.M32 - 1024 * matrix.M13 * matrix.M22 * matrix.M31;
		MyFloat myFloat2 = 1024 * matrix.M22 * matrix.M33 - 1024 * matrix.M23 * matrix.M32;
		MyFloat myFloat3 = 1024 * matrix.M13 * matrix.M32 - 1024 * matrix.M12 * matrix.M33;
		MyFloat myFloat4 = 1024 * matrix.M12 * matrix.M23 - 1024 * matrix.M22 * matrix.M13;
		MyFloat myFloat5 = 1024 * matrix.M23 * matrix.M31 - 1024 * matrix.M33 * matrix.M21;
		MyFloat myFloat6 = 1024 * matrix.M11 * matrix.M33 - 1024 * matrix.M31 * matrix.M13;
		MyFloat myFloat7 = 1024 * matrix.M13 * matrix.M21 - 1024 * matrix.M23 * matrix.M11;
		MyFloat myFloat8 = 1024 * matrix.M21 * matrix.M32 - 1024 * matrix.M31 * matrix.M22;
		MyFloat myFloat9 = 1024 * matrix.M12 * matrix.M31 - 1024 * matrix.M32 * matrix.M11;
		MyFloat myFloat10 = 1024 * matrix.M11 * matrix.M22 - 1024 * matrix.M21 * matrix.M12;
		if (myFloat == 0)
		{
			result.M11 = MyFloat.PositiveInfinity;
			result.M12 = MyFloat.PositiveInfinity;
			result.M13 = MyFloat.PositiveInfinity;
			result.M21 = MyFloat.PositiveInfinity;
			result.M22 = MyFloat.PositiveInfinity;
			result.M23 = MyFloat.PositiveInfinity;
			result.M31 = MyFloat.PositiveInfinity;
			result.M32 = MyFloat.PositiveInfinity;
			result.M33 = MyFloat.PositiveInfinity;
		}
		else
		{
			result.M11 = myFloat2 / myFloat;
			result.M12 = myFloat3 / myFloat;
			result.M13 = myFloat4 / myFloat;
			result.M21 = myFloat5 / myFloat;
			result.M22 = myFloat6 / myFloat;
			result.M23 = myFloat7 / myFloat;
			result.M31 = myFloat8 / myFloat;
			result.M32 = myFloat9 / myFloat;
			result.M33 = myFloat10 / myFloat;
		}
	}

	public static MyMatrix Multiply(MyMatrix matrix1, MyFloat scaleFactor)
	{
		Multiply(ref matrix1, scaleFactor, out var result);
		return result;
	}

	public static void Multiply(ref MyMatrix matrix1, MyFloat scaleFactor, out MyMatrix result)
	{
		result.M11 = matrix1.M11 * scaleFactor;
		result.M12 = matrix1.M12 * scaleFactor;
		result.M13 = matrix1.M13 * scaleFactor;
		result.M21 = matrix1.M21 * scaleFactor;
		result.M22 = matrix1.M22 * scaleFactor;
		result.M23 = matrix1.M23 * scaleFactor;
		result.M31 = matrix1.M31 * scaleFactor;
		result.M32 = matrix1.M32 * scaleFactor;
		result.M33 = matrix1.M33 * scaleFactor;
	}

	public static MyMatrix CreateFromLookAt(MyVector3 position, MyVector3 target)
	{
		LookAt(target - position, MyVector3.up, out var result);
		return result;
	}

	public static MyMatrix LookAt(MyVector3 forward, MyVector3 upwards)
	{
		LookAt(forward, upwards, out var result);
		return result;
	}

	public static void LookAt(MyVector3 forward, MyVector3 upwards, out MyMatrix result)
	{
		MyVector3 myVector = forward;
		myVector.Normalize();
		MyVector3 vector = MyVector3.Cross(upwards, myVector);
		vector.Normalize();
		MyVector3 myVector2 = MyVector3.Cross(myVector, vector);
		result.M11 = vector.x;
		result.M21 = myVector2.x;
		result.M31 = myVector.x;
		result.M12 = vector.y;
		result.M22 = myVector2.y;
		result.M32 = myVector.y;
		result.M13 = vector.z;
		result.M23 = myVector2.z;
		result.M33 = myVector.z;
	}

	public static MyMatrix CreateFromQuaternion(MyQuaternion quaternion)
	{
		CreateFromQuaternion(ref quaternion, out var result);
		return result;
	}

	public static void CreateFromQuaternion(ref MyQuaternion quaternion, out MyMatrix result)
	{
		MyFloat myFloat = quaternion.x * quaternion.x;
		MyFloat myFloat2 = quaternion.y * quaternion.y;
		MyFloat myFloat3 = quaternion.z * quaternion.z;
		MyFloat myFloat4 = quaternion.x * quaternion.y;
		MyFloat myFloat5 = quaternion.z * quaternion.w;
		MyFloat myFloat6 = quaternion.z * quaternion.x;
		MyFloat myFloat7 = quaternion.y * quaternion.w;
		MyFloat myFloat8 = quaternion.y * quaternion.z;
		MyFloat myFloat9 = quaternion.x * quaternion.w;
		result.M11 = MyFloat.One - 2 * (myFloat2 + myFloat3);
		result.M12 = 2 * (myFloat4 + myFloat5);
		result.M13 = 2 * (myFloat6 - myFloat7);
		result.M21 = 2 * (myFloat4 - myFloat5);
		result.M22 = MyFloat.One - 2 * (myFloat3 + myFloat);
		result.M23 = 2 * (myFloat8 + myFloat9);
		result.M31 = 2 * (myFloat6 + myFloat7);
		result.M32 = 2 * (myFloat8 - myFloat9);
		result.M33 = MyFloat.One - 2 * (myFloat2 + myFloat);
	}

	public static MyMatrix Transpose(MyMatrix matrix)
	{
		Transpose(ref matrix, out var result);
		return result;
	}

	public static void Transpose(ref MyMatrix matrix, out MyMatrix result)
	{
		result.M11 = matrix.M11;
		result.M12 = matrix.M21;
		result.M13 = matrix.M31;
		result.M21 = matrix.M12;
		result.M22 = matrix.M22;
		result.M23 = matrix.M32;
		result.M31 = matrix.M13;
		result.M32 = matrix.M23;
		result.M33 = matrix.M33;
	}

	public static MyMatrix operator *(MyMatrix value1, MyMatrix value2)
	{
		Multiply(ref value1, ref value2, out var result);
		return result;
	}

	public MyFloat Trace()
	{
		return M11 + M22 + M33;
	}

	public static MyMatrix operator +(MyMatrix value1, MyMatrix value2)
	{
		Add(ref value1, ref value2, out var result);
		return result;
	}

	public static MyMatrix operator -(MyMatrix value1, MyMatrix value2)
	{
		Multiply(ref value2, -MyFloat.One, out value2);
		Add(ref value1, ref value2, out var result);
		return result;
	}

	public static bool operator ==(MyMatrix value1, MyMatrix value2)
	{
		if (value1.M11 == value2.M11 && value1.M12 == value2.M12 && value1.M13 == value2.M13 && value1.M21 == value2.M21 && value1.M22 == value2.M22 && value1.M23 == value2.M23 && value1.M31 == value2.M31 && value1.M32 == value2.M32)
		{
			return value1.M33 == value2.M33;
		}
		return false;
	}

	public static bool operator !=(MyMatrix value1, MyMatrix value2)
	{
		if (!(value1.M11 != value2.M11) && !(value1.M12 != value2.M12) && !(value1.M13 != value2.M13) && !(value1.M21 != value2.M21) && !(value1.M22 != value2.M22) && !(value1.M23 != value2.M23) && !(value1.M31 != value2.M31) && !(value1.M32 != value2.M32))
		{
			return value1.M33 != value2.M33;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is MyMatrix myMatrix))
		{
			return false;
		}
		if (M11 == myMatrix.M11 && M12 == myMatrix.M12 && M13 == myMatrix.M13 && M21 == myMatrix.M21 && M22 == myMatrix.M22 && M23 == myMatrix.M23 && M31 == myMatrix.M31 && M32 == myMatrix.M32)
		{
			return M33 == myMatrix.M33;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return M11.GetHashCode() ^ M12.GetHashCode() ^ M13.GetHashCode() ^ M21.GetHashCode() ^ M22.GetHashCode() ^ M23.GetHashCode() ^ M31.GetHashCode() ^ M32.GetHashCode() ^ M33.GetHashCode();
	}

	public static void CreateFromAxisAngle(ref MyVector3 axis, MyFloat angle, out MyMatrix result)
	{
		MyFloat x = axis.x;
		MyFloat y = axis.y;
		MyFloat z = axis.z;
		MyFloat myFloat = MyFloat.Sin(angle);
		MyFloat myFloat2 = MyFloat.Cos(angle);
		MyFloat myFloat3 = x * x;
		MyFloat myFloat4 = y * y;
		MyFloat myFloat5 = z * z;
		MyFloat myFloat6 = x * y;
		MyFloat myFloat7 = x * z;
		MyFloat myFloat8 = y * z;
		result.M11 = myFloat3 + myFloat2 * (MyFloat.One - myFloat3);
		result.M12 = myFloat6 - myFloat2 * myFloat6 + myFloat * z;
		result.M13 = myFloat7 - myFloat2 * myFloat7 - myFloat * y;
		result.M21 = myFloat6 - myFloat2 * myFloat6 - myFloat * z;
		result.M22 = myFloat4 + myFloat2 * (MyFloat.One - myFloat4);
		result.M23 = myFloat8 - myFloat2 * myFloat8 + myFloat * x;
		result.M31 = myFloat7 - myFloat2 * myFloat7 + myFloat * y;
		result.M32 = myFloat8 - myFloat2 * myFloat8 - myFloat * x;
		result.M33 = myFloat5 + myFloat2 * (MyFloat.One - myFloat5);
	}

	public static MyMatrix AngleAxis(MyFloat angle, MyVector3 axis)
	{
		CreateFromAxisAngle(ref axis, angle, out var result);
		return result;
	}

	public override string ToString()
	{
		return $"{M11.RawValue}|{M12.RawValue}|{M13.RawValue}|{M21.RawValue}|{M22.RawValue}|{M23.RawValue}|{M31.RawValue}|{M32.RawValue}|{M33.RawValue}";
	}
}
