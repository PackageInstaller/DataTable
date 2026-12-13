using System;

namespace Dest.Math;

public static class Matrix4X4ex
{
	public static readonly Matrix4X4 Identity = new Matrix4X4
	{
		m00 = 1.0,
		m11 = 1.0,
		m22 = 1.0,
		m33 = 1.0
	};

	public static void RotationMatrixToQuaternion(ref Matrix4X4 _1, out Quaternion _1)
	{
		_1 = Quaternion.LookRotation(_1.GetColumn(2), _1.GetColumn(1));
	}

	public static void QuaternionToRotationMatrix(Quaternion _1, out Matrix4X4 _1)
	{
		double x = _1.x;
		double y = _1.y;
		double z = _1.z;
		double w = _1.w;
		_1.m00 = 1.0 - 2.0 * y * y - 2.0 * z * z;
		_1.m01 = 2.0 * x * y - 2.0 * z * w;
		_1.m02 = 2.0 * x * z + 2.0 * y * w;
		_1.m03 = 0.0;
		_1.m10 = 2.0 * x * y + 2.0 * z * w;
		_1.m11 = 1.0 - 2.0 * x * x - 2.0 * z * z;
		_1.m12 = 2.0 * y * z - 2.0 * x * w;
		_1.m13 = 0.0;
		_1.m20 = 2.0 * x * z - 2.0 * y * w;
		_1.m21 = 2.0 * y * z + 2.0 * x * w;
		_1.m22 = 1.0 - 2.0 * x * x - 2.0 * y * y;
		_1.m23 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m33 = 1.0;
	}

	public static void QuaternionToRotationMatrix(ref Quaternion _1, out Matrix4X4 _1)
	{
		double x = _1.x;
		double y = _1.y;
		double z = _1.z;
		double w = _1.w;
		_1.m00 = 1.0 - 2.0 * y * y - 2.0 * z * z;
		_1.m01 = 2.0 * x * y - 2.0 * z * w;
		_1.m02 = 2.0 * x * z + 2.0 * y * w;
		_1.m03 = 0.0;
		_1.m10 = 2.0 * x * y + 2.0 * z * w;
		_1.m11 = 1.0 - 2.0 * x * x - 2.0 * z * z;
		_1.m12 = 2.0 * y * z - 2.0 * x * w;
		_1.m13 = 0.0;
		_1.m20 = 2.0 * x * z - 2.0 * y * w;
		_1.m21 = 2.0 * y * z + 2.0 * x * w;
		_1.m22 = 1.0 - 2.0 * x * x - 2.0 * y * y;
		_1.m23 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateTranslation(Vector3D _1, out Matrix4X4 _1)
	{
		_1.m01 = 0.0;
		_1.m02 = 0.0;
		_1.m10 = 0.0;
		_1.m12 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
		_1.m00 = 0.0;
		_1.m11 = 0.0;
		_1.m22 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateTranslation(ref Vector3D _1, out Matrix4X4 _1)
	{
		_1.m01 = 0.0;
		_1.m02 = 0.0;
		_1.m10 = 0.0;
		_1.m12 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
		_1.m00 = 0.0;
		_1.m11 = 0.0;
		_1.m22 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateScale(Vector3D _1, out Matrix4X4 _1)
	{
		_1.m01 = 0.0;
		_1.m02 = 0.0;
		_1.m03 = 0.0;
		_1.m10 = 0.0;
		_1.m12 = 0.0;
		_1.m13 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = 0.0;
		_1.m23 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m00 = _1.x;
		_1.m11 = _1.y;
		_1.m22 = _1.z;
		_1.m33 = 1.0;
	}

	public static void CreateScale(ref Vector3D _1, out Matrix4X4 _1)
	{
		_1.m01 = 0.0;
		_1.m02 = 0.0;
		_1.m03 = 0.0;
		_1.m10 = 0.0;
		_1.m12 = 0.0;
		_1.m13 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = 0.0;
		_1.m23 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m00 = _1.x;
		_1.m11 = _1.y;
		_1.m22 = _1.z;
		_1.m33 = 1.0;
	}

	public static void CreateScale(double _1, out Matrix4X4 _1)
	{
		_1.m01 = 0.0;
		_1.m02 = 0.0;
		_1.m03 = 0.0;
		_1.m10 = 0.0;
		_1.m12 = 0.0;
		_1.m13 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = 0.0;
		_1.m23 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m00 = _1;
		_1.m11 = _1;
		_1.m22 = _1;
		_1.m33 = 1.0;
	}

	public static void CreateRotationEuler(double _1, double _1, double _1, out Matrix4X4 _1)
	{
		Quaternion _2 = Quaternion.Euler(_1, _1, _1);
		QuaternionToRotationMatrix(ref _2, out _1);
	}

	public static void CreateRotationEuler(Vector3D _1, out Matrix4X4 _1)
	{
		Quaternion _2 = Quaternion.Euler(_1.x, _1.y, _1.z);
		QuaternionToRotationMatrix(ref _2, out _1);
	}

	public static void CreateRotationEuler(ref Vector3D _1, out Matrix4X4 _1)
	{
		Quaternion _2 = Quaternion.Euler(_1.x, _1.y, _1.z);
		QuaternionToRotationMatrix(ref _2, out _1);
	}

	public static void CreateRotationX(double _1, out Matrix4X4 _1)
	{
		double num = _1 * 0.017453299835324287;
		double num2 = System.Math.Sin(num);
		double num3 = System.Math.Cos(num);
		_1.m00 = 1.0;
		_1.m01 = 0.0;
		_1.m02 = 0.0;
		_1.m03 = 0.0;
		_1.m10 = 0.0;
		_1.m11 = num3;
		_1.m12 = 0.0 - num2;
		_1.m13 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = num2;
		_1.m22 = num3;
		_1.m23 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateRotationY(double _1, out Matrix4X4 _1)
	{
		double num = _1 * 0.017453299835324287;
		double num2 = System.Math.Sin(num);
		double m = (_1.m00 = System.Math.Cos(num));
		_1.m01 = 0.0;
		_1.m02 = num2;
		_1.m03 = 0.0;
		_1.m10 = 0.0;
		_1.m11 = 1.0;
		_1.m12 = 0.0;
		_1.m13 = 0.0;
		_1.m20 = 0.0 - num2;
		_1.m21 = 0.0;
		_1.m22 = m;
		_1.m23 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateRotationZ(double _1, out Matrix4X4 _1)
	{
		double num = _1 * 0.017453299835324287;
		double num2 = System.Math.Sin(num);
		double m = (_1.m00 = System.Math.Cos(num));
		_1.m01 = 0.0 - num2;
		_1.m02 = 0.0;
		_1.m03 = 0.0;
		_1.m10 = num2;
		_1.m11 = m;
		_1.m12 = 0.0;
		_1.m13 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = 0.0;
		_1.m22 = 1.0;
		_1.m23 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateRotationAngleAxis(double _1, Vector3D _1, out Matrix4X4 _1)
	{
		Vector3D normalized = _1.normalized;
		double num = _1 * 0.017453299835324287;
		double num2 = System.Math.Cos(num);
		double num3 = System.Math.Sin(num);
		double num4 = 1.0 - num2;
		double num5 = normalized.x * normalized.x;
		double num6 = normalized.y * normalized.y;
		double num7 = normalized.z * normalized.z;
		double num8 = normalized.x * normalized.y * num4;
		double num9 = normalized.x * normalized.z * num4;
		double num10 = normalized.y * normalized.z * num4;
		double num11 = normalized.x * num3;
		double num12 = normalized.y * num3;
		double num13 = normalized.z * num3;
		_1.m00 = num5 * num4 + num2;
		_1.m01 = num8 - num13;
		_1.m02 = num9 + num12;
		_1.m10 = num8 + num13;
		_1.m11 = num6 * num4 + num2;
		_1.m12 = num10 - num11;
		_1.m20 = num9 - num12;
		_1.m21 = num10 + num11;
		_1.m22 = num7 * num4 + num2;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m03 = 0.0;
		_1.m13 = 0.0;
		_1.m23 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateRotationAngleUnitAxis(double _1, Vector3D _1, out Matrix4X4 _1)
	{
		double num = _1 * 0.017453299835324287;
		double num2 = System.Math.Cos(num);
		double num3 = System.Math.Sin(num);
		double num4 = 1.0 - num2;
		double num5 = _1.x * _1.x;
		double num6 = _1.y * _1.y;
		double num7 = _1.z * _1.z;
		double num8 = _1.x * _1.y * num4;
		double num9 = _1.x * _1.z * num4;
		double num10 = _1.y * _1.z * num4;
		double num11 = _1.x * num3;
		double num12 = _1.y * num3;
		double num13 = _1.z * num3;
		_1.m00 = num5 * num4 + num2;
		_1.m01 = num8 - num13;
		_1.m02 = num9 + num12;
		_1.m10 = num8 + num13;
		_1.m11 = num6 * num4 + num2;
		_1.m12 = num10 - num11;
		_1.m20 = num9 - num12;
		_1.m21 = num10 + num11;
		_1.m22 = num7 * num4 + num2;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m03 = 0.0;
		_1.m13 = 0.0;
		_1.m23 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateRotation(Vector3D _1, Quaternion _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = 0.0 - (_1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z - _1.x);
		_1.m13 = 0.0 - (_1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z - _1.y);
		_1.m23 = 0.0 - (_1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z - _1.z);
	}

	public static void CreateRotation(ref Vector3D _1, ref Quaternion _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = 0.0 - (_1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z - _1.x);
		_1.m13 = 0.0 - (_1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z - _1.y);
		_1.m23 = 0.0 - (_1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z - _1.z);
	}

	public static void Transpose(ref Matrix4X4 _1)
	{
		double m = _1.m01;
		_1.m01 = _1.m10;
		_1.m10 = m;
		m = _1.m02;
		_1.m02 = _1.m20;
		_1.m20 = m;
		m = _1.m03;
		_1.m03 = _1.m30;
		_1.m30 = m;
		m = _1.m12;
		_1.m12 = _1.m21;
		_1.m21 = m;
		m = _1.m13;
		_1.m13 = _1.m31;
		_1.m31 = m;
		m = _1.m23;
		_1.m23 = _1.m32;
		_1.m32 = m;
	}

	public static void Transpose(ref Matrix4X4 _1, out Matrix4X4 _1)
	{
		_1.m00 = _1.m00;
		_1.m01 = _1.m10;
		_1.m02 = _1.m20;
		_1.m03 = _1.m30;
		_1.m10 = _1.m01;
		_1.m11 = _1.m11;
		_1.m12 = _1.m21;
		_1.m13 = _1.m31;
		_1.m20 = _1.m02;
		_1.m21 = _1.m12;
		_1.m22 = _1.m22;
		_1.m23 = _1.m32;
		_1.m30 = _1.m03;
		_1.m31 = _1.m13;
		_1.m32 = _1.m23;
		_1.m33 = _1.m33;
	}

	public static double CalcDeterminant(ref Matrix4X4 _1)
	{
		double num = _1.m00 * _1.m11 - _1.m10 * _1.m01;
		double num2 = _1.m00 * _1.m21 - _1.m20 * _1.m01;
		double num3 = _1.m00 * _1.m31 - _1.m30 * _1.m01;
		double num4 = _1.m10 * _1.m21 - _1.m20 * _1.m11;
		double num5 = _1.m10 * _1.m31 - _1.m30 * _1.m11;
		double num6 = _1.m20 * _1.m31 - _1.m30 * _1.m21;
		double num7 = _1.m02 * _1.m13 - _1.m12 * _1.m03;
		double num8 = _1.m02 * _1.m23 - _1.m22 * _1.m03;
		double num9 = _1.m02 * _1.m33 - _1.m32 * _1.m03;
		double num10 = _1.m12 * _1.m23 - _1.m22 * _1.m13;
		double num11 = _1.m12 * _1.m33 - _1.m32 * _1.m13;
		double num12 = _1.m22 * _1.m33 - _1.m32 * _1.m23;
		return num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
	}

	public static void Inverse(ref Matrix4X4 _1, double _1 = 1E-05)
	{
		double num = _1.m00 * _1.m11 - _1.m10 * _1.m01;
		double num2 = _1.m00 * _1.m21 - _1.m20 * _1.m01;
		double num3 = _1.m00 * _1.m31 - _1.m30 * _1.m01;
		double num4 = _1.m10 * _1.m21 - _1.m20 * _1.m11;
		double num5 = _1.m10 * _1.m31 - _1.m30 * _1.m11;
		double num6 = _1.m20 * _1.m31 - _1.m30 * _1.m21;
		double num7 = _1.m02 * _1.m13 - _1.m12 * _1.m03;
		double num8 = _1.m02 * _1.m23 - _1.m22 * _1.m03;
		double num9 = _1.m02 * _1.m33 - _1.m32 * _1.m03;
		double num10 = _1.m12 * _1.m23 - _1.m22 * _1.m13;
		double num11 = _1.m12 * _1.m33 - _1.m32 * _1.m13;
		double num12 = _1.m22 * _1.m33 - _1.m32 * _1.m23;
		double num13 = num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
		if (System.Math.Abs(num13) > _1)
		{
			Matrix4X4 matrix4X = default;
			matrix4X.m00 = _1.m11 * num12 - _1.m21 * num11 + _1.m31 * num10;
			matrix4X.m01 = (0.0 - _1.m01) * num12 + _1.m21 * num9 - _1.m31 * num8;
			matrix4X.m02 = _1.m01 * num11 - _1.m11 * num9 + _1.m31 * num7;
			matrix4X.m03 = (0.0 - _1.m01) * num10 + _1.m11 * num8 - _1.m21 * num7;
			matrix4X.m10 = (0.0 - _1.m10) * num12 + _1.m20 * num11 - _1.m30 * num10;
			matrix4X.m11 = _1.m00 * num12 - _1.m20 * num9 + _1.m30 * num8;
			matrix4X.m12 = (0.0 - _1.m00) * num11 + _1.m10 * num9 - _1.m30 * num7;
			matrix4X.m13 = _1.m00 * num10 - _1.m10 * num8 + _1.m20 * num7;
			matrix4X.m20 = _1.m13 * num6 - _1.m23 * num5 + _1.m33 * num4;
			matrix4X.m21 = (0.0 - _1.m03) * num6 + _1.m23 * num3 - _1.m33 * num2;
			matrix4X.m22 = _1.m03 * num5 - _1.m13 * num3 + _1.m33 * num;
			matrix4X.m23 = (0.0 - _1.m03) * num4 + _1.m13 * num2 - _1.m23 * num;
			matrix4X.m30 = (0.0 - _1.m12) * num6 + _1.m22 * num5 - _1.m32 * num4;
			matrix4X.m31 = _1.m02 * num6 - _1.m22 * num3 + _1.m32 * num2;
			matrix4X.m32 = (0.0 - _1.m02) * num5 + _1.m12 * num3 - _1.m32 * num;
			matrix4X.m33 = _1.m02 * num4 - _1.m12 * num2 + _1.m22 * num;
			double num14 = 1.0 / num13;
			matrix4X.m00 *= num14;
			matrix4X.m01 *= num14;
			matrix4X.m02 *= num14;
			matrix4X.m03 *= num14;
			matrix4X.m10 *= num14;
			matrix4X.m11 *= num14;
			matrix4X.m12 *= num14;
			matrix4X.m13 *= num14;
			matrix4X.m20 *= num14;
			matrix4X.m21 *= num14;
			matrix4X.m22 *= num14;
			matrix4X.m23 *= num14;
			matrix4X.m30 *= num14;
			matrix4X.m31 *= num14;
			matrix4X.m32 *= num14;
			matrix4X.m33 *= num14;
			_1 = matrix4X;
		}
		else
		{
			_1 = Matrix4X4.zero;
		}
	}

	public static void Inverse(ref Matrix4X4 _1, out Matrix4X4 _1, double _1 = 1E-05)
	{
		double num = _1.m00 * _1.m11 - _1.m10 * _1.m01;
		double num2 = _1.m00 * _1.m21 - _1.m20 * _1.m01;
		double num3 = _1.m00 * _1.m31 - _1.m30 * _1.m01;
		double num4 = _1.m10 * _1.m21 - _1.m20 * _1.m11;
		double num5 = _1.m10 * _1.m31 - _1.m30 * _1.m11;
		double num6 = _1.m20 * _1.m31 - _1.m30 * _1.m21;
		double num7 = _1.m02 * _1.m13 - _1.m12 * _1.m03;
		double num8 = _1.m02 * _1.m23 - _1.m22 * _1.m03;
		double num9 = _1.m02 * _1.m33 - _1.m32 * _1.m03;
		double num10 = _1.m12 * _1.m23 - _1.m22 * _1.m13;
		double num11 = _1.m12 * _1.m33 - _1.m32 * _1.m13;
		double num12 = _1.m22 * _1.m33 - _1.m32 * _1.m23;
		double num13 = num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
		if (System.Math.Abs(num13) > _1)
		{
			_1.m00 = _1.m11 * num12 - _1.m21 * num11 + _1.m31 * num10;
			_1.m01 = (0.0 - _1.m01) * num12 + _1.m21 * num9 - _1.m31 * num8;
			_1.m02 = _1.m01 * num11 - _1.m11 * num9 + _1.m31 * num7;
			_1.m03 = (0.0 - _1.m01) * num10 + _1.m11 * num8 - _1.m21 * num7;
			_1.m10 = (0.0 - _1.m10) * num12 + _1.m20 * num11 - _1.m30 * num10;
			_1.m11 = _1.m00 * num12 - _1.m20 * num9 + _1.m30 * num8;
			_1.m12 = (0.0 - _1.m00) * num11 + _1.m10 * num9 - _1.m30 * num7;
			_1.m13 = _1.m00 * num10 - _1.m10 * num8 + _1.m20 * num7;
			_1.m20 = _1.m13 * num6 - _1.m23 * num5 + _1.m33 * num4;
			_1.m21 = (0.0 - _1.m03) * num6 + _1.m23 * num3 - _1.m33 * num2;
			_1.m22 = _1.m03 * num5 - _1.m13 * num3 + _1.m33 * num;
			_1.m23 = (0.0 - _1.m03) * num4 + _1.m13 * num2 - _1.m23 * num;
			_1.m30 = (0.0 - _1.m12) * num6 + _1.m22 * num5 - _1.m32 * num4;
			_1.m31 = _1.m02 * num6 - _1.m22 * num3 + _1.m32 * num2;
			_1.m32 = (0.0 - _1.m02) * num5 + _1.m12 * num3 - _1.m32 * num;
			_1.m33 = _1.m02 * num4 - _1.m12 * num2 + _1.m22 * num;
			double num14 = 1.0 / num13;
			_1.m00 *= num14;
			_1.m01 *= num14;
			_1.m02 *= num14;
			_1.m03 *= num14;
			_1.m10 *= num14;
			_1.m11 *= num14;
			_1.m12 *= num14;
			_1.m13 *= num14;
			_1.m20 *= num14;
			_1.m21 *= num14;
			_1.m22 *= num14;
			_1.m23 *= num14;
			_1.m30 *= num14;
			_1.m31 *= num14;
			_1.m32 *= num14;
			_1.m33 *= num14;
		}
		else
		{
			_1 = Matrix4X4.zero;
		}
	}

	public static void CopyMatrix(ref Matrix4X4 _1, out Matrix4X4 _1)
	{
		_1.m00 = _1.m00;
		_1.m01 = _1.m01;
		_1.m02 = _1.m02;
		_1.m03 = _1.m03;
		_1.m10 = _1.m10;
		_1.m11 = _1.m11;
		_1.m12 = _1.m12;
		_1.m13 = _1.m13;
		_1.m20 = _1.m20;
		_1.m21 = _1.m21;
		_1.m22 = _1.m22;
		_1.m23 = _1.m23;
		_1.m30 = _1.m30;
		_1.m31 = _1.m31;
		_1.m32 = _1.m32;
		_1.m33 = _1.m33;
	}

	public static void Multiply(ref Matrix4X4 _1, ref Matrix4X4 _1, out Matrix4X4 _1)
	{
		_1.m00 = _1.m00 * _1.m00 + _1.m01 * _1.m10 + _1.m02 * _1.m20 + _1.m03 * _1.m30;
		_1.m01 = _1.m00 * _1.m01 + _1.m01 * _1.m11 + _1.m02 * _1.m21 + _1.m03 * _1.m31;
		_1.m02 = _1.m00 * _1.m02 + _1.m01 * _1.m12 + _1.m02 * _1.m22 + _1.m03 * _1.m32;
		_1.m03 = _1.m00 * _1.m03 + _1.m01 * _1.m13 + _1.m02 * _1.m23 + _1.m03 * _1.m33;
		_1.m10 = _1.m10 * _1.m00 + _1.m11 * _1.m10 + _1.m12 * _1.m20 + _1.m13 * _1.m30;
		_1.m11 = _1.m10 * _1.m01 + _1.m11 * _1.m11 + _1.m12 * _1.m21 + _1.m13 * _1.m31;
		_1.m12 = _1.m10 * _1.m02 + _1.m11 * _1.m12 + _1.m12 * _1.m22 + _1.m13 * _1.m32;
		_1.m13 = _1.m10 * _1.m03 + _1.m11 * _1.m13 + _1.m12 * _1.m23 + _1.m13 * _1.m33;
		_1.m20 = _1.m20 * _1.m00 + _1.m21 * _1.m10 + _1.m22 * _1.m20 + _1.m23 * _1.m30;
		_1.m21 = _1.m20 * _1.m01 + _1.m21 * _1.m11 + _1.m22 * _1.m21 + _1.m23 * _1.m31;
		_1.m22 = _1.m20 * _1.m02 + _1.m21 * _1.m12 + _1.m22 * _1.m22 + _1.m23 * _1.m32;
		_1.m23 = _1.m20 * _1.m03 + _1.m21 * _1.m13 + _1.m22 * _1.m23 + _1.m23 * _1.m33;
		_1.m30 = _1.m30 * _1.m00 + _1.m31 * _1.m10 + _1.m32 * _1.m20 + _1.m33 * _1.m30;
		_1.m31 = _1.m30 * _1.m01 + _1.m31 * _1.m11 + _1.m32 * _1.m21 + _1.m33 * _1.m31;
		_1.m32 = _1.m30 * _1.m02 + _1.m31 * _1.m12 + _1.m32 * _1.m22 + _1.m33 * _1.m32;
		_1.m33 = _1.m30 * _1.m03 + _1.m31 * _1.m13 + _1.m32 * _1.m23 + _1.m33 * _1.m33;
	}

	public static void MultiplyRight(ref Matrix4X4 _1, ref Matrix4X4 _1)
	{
		Matrix4X4 _2 = default;
		_2.m00 = _1.m00 * _1.m00 + _1.m01 * _1.m10 + _1.m02 * _1.m20 + _1.m03 * _1.m30;
		_2.m01 = _1.m00 * _1.m01 + _1.m01 * _1.m11 + _1.m02 * _1.m21 + _1.m03 * _1.m31;
		_2.m02 = _1.m00 * _1.m02 + _1.m01 * _1.m12 + _1.m02 * _1.m22 + _1.m03 * _1.m32;
		_2.m03 = _1.m00 * _1.m03 + _1.m01 * _1.m13 + _1.m02 * _1.m23 + _1.m03 * _1.m33;
		_2.m10 = _1.m10 * _1.m00 + _1.m11 * _1.m10 + _1.m12 * _1.m20 + _1.m13 * _1.m30;
		_2.m11 = _1.m10 * _1.m01 + _1.m11 * _1.m11 + _1.m12 * _1.m21 + _1.m13 * _1.m31;
		_2.m12 = _1.m10 * _1.m02 + _1.m11 * _1.m12 + _1.m12 * _1.m22 + _1.m13 * _1.m32;
		_2.m13 = _1.m10 * _1.m03 + _1.m11 * _1.m13 + _1.m12 * _1.m23 + _1.m13 * _1.m33;
		_2.m20 = _1.m20 * _1.m00 + _1.m21 * _1.m10 + _1.m22 * _1.m20 + _1.m23 * _1.m30;
		_2.m21 = _1.m20 * _1.m01 + _1.m21 * _1.m11 + _1.m22 * _1.m21 + _1.m23 * _1.m31;
		_2.m22 = _1.m20 * _1.m02 + _1.m21 * _1.m12 + _1.m22 * _1.m22 + _1.m23 * _1.m32;
		_2.m23 = _1.m20 * _1.m03 + _1.m21 * _1.m13 + _1.m22 * _1.m23 + _1.m23 * _1.m33;
		_2.m30 = _1.m30 * _1.m00 + _1.m31 * _1.m10 + _1.m32 * _1.m20 + _1.m33 * _1.m30;
		_2.m31 = _1.m30 * _1.m01 + _1.m31 * _1.m11 + _1.m32 * _1.m21 + _1.m33 * _1.m31;
		_2.m32 = _1.m30 * _1.m02 + _1.m31 * _1.m12 + _1.m32 * _1.m22 + _1.m33 * _1.m32;
		_2.m33 = _1.m30 * _1.m03 + _1.m31 * _1.m13 + _1.m32 * _1.m23 + _1.m33 * _1.m33;
		CopyMatrix(ref _2, out _1);
	}

	public static void MultiplyLeft(ref Matrix4X4 _1, ref Matrix4X4 _1)
	{
		Matrix4X4 _2 = default;
		_2.m00 = _1.m00 * _1.m00 + _1.m01 * _1.m10 + _1.m02 * _1.m20 + _1.m03 * _1.m30;
		_2.m01 = _1.m00 * _1.m01 + _1.m01 * _1.m11 + _1.m02 * _1.m21 + _1.m03 * _1.m31;
		_2.m02 = _1.m00 * _1.m02 + _1.m01 * _1.m12 + _1.m02 * _1.m22 + _1.m03 * _1.m32;
		_2.m03 = _1.m00 * _1.m03 + _1.m01 * _1.m13 + _1.m02 * _1.m23 + _1.m03 * _1.m33;
		_2.m10 = _1.m10 * _1.m00 + _1.m11 * _1.m10 + _1.m12 * _1.m20 + _1.m13 * _1.m30;
		_2.m11 = _1.m10 * _1.m01 + _1.m11 * _1.m11 + _1.m12 * _1.m21 + _1.m13 * _1.m31;
		_2.m12 = _1.m10 * _1.m02 + _1.m11 * _1.m12 + _1.m12 * _1.m22 + _1.m13 * _1.m32;
		_2.m13 = _1.m10 * _1.m03 + _1.m11 * _1.m13 + _1.m12 * _1.m23 + _1.m13 * _1.m33;
		_2.m20 = _1.m20 * _1.m00 + _1.m21 * _1.m10 + _1.m22 * _1.m20 + _1.m23 * _1.m30;
		_2.m21 = _1.m20 * _1.m01 + _1.m21 * _1.m11 + _1.m22 * _1.m21 + _1.m23 * _1.m31;
		_2.m22 = _1.m20 * _1.m02 + _1.m21 * _1.m12 + _1.m22 * _1.m22 + _1.m23 * _1.m32;
		_2.m23 = _1.m20 * _1.m03 + _1.m21 * _1.m13 + _1.m22 * _1.m23 + _1.m23 * _1.m33;
		_2.m30 = _1.m30 * _1.m00 + _1.m31 * _1.m10 + _1.m32 * _1.m20 + _1.m33 * _1.m30;
		_2.m31 = _1.m30 * _1.m01 + _1.m31 * _1.m11 + _1.m32 * _1.m21 + _1.m33 * _1.m31;
		_2.m32 = _1.m30 * _1.m02 + _1.m31 * _1.m12 + _1.m32 * _1.m22 + _1.m33 * _1.m32;
		_2.m33 = _1.m30 * _1.m03 + _1.m31 * _1.m13 + _1.m32 * _1.m23 + _1.m33 * _1.m33;
		CopyMatrix(ref _2, out _1);
	}

	public static void Multiply(ref Matrix4X4 _1, double _1)
	{
		_1.m00 *= _1;
		_1.m01 *= _1;
		_1.m02 *= _1;
		_1.m03 *= _1;
		_1.m10 *= _1;
		_1.m11 *= _1;
		_1.m12 *= _1;
		_1.m13 *= _1;
		_1.m20 *= _1;
		_1.m21 *= _1;
		_1.m22 *= _1;
		_1.m23 *= _1;
		_1.m30 *= _1;
		_1.m31 *= _1;
		_1.m32 *= _1;
		_1.m33 *= _1;
	}

	public static void Multiply(ref Matrix4X4 _1, double _1, out Matrix4X4 _1)
	{
		_1.m00 *= _1;
		_1.m01 *= _1;
		_1.m02 *= _1;
		_1.m03 *= _1;
		_1.m10 *= _1;
		_1.m11 *= _1;
		_1.m12 *= _1;
		_1.m13 *= _1;
		_1.m20 *= _1;
		_1.m21 *= _1;
		_1.m22 *= _1;
		_1.m23 *= _1;
		_1.m30 *= _1;
		_1.m31 *= _1;
		_1.m32 *= _1;
		_1.m33 *= _1;
	}

	public static Vector4D Multiply(ref Matrix4X4 _1, Vector4D _1)
	{
		Vector4D result = default;
		result.x = _1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z + _1.m03 * _1.w;
		result.y = _1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z + _1.m13 * _1.w;
		result.z = _1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z + _1.m23 * _1.w;
		result.w = _1.m30 * _1.x + _1.m31 * _1.y + _1.m32 * _1.z + _1.m33 * _1.w;
		return result;
	}

	public static Vector4D Multiply(ref Matrix4X4 _1, ref Vector4D _1)
	{
		Vector4D result = default;
		result.x = _1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z + _1.m03 * _1.w;
		result.y = _1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z + _1.m13 * _1.w;
		result.z = _1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z + _1.m23 * _1.w;
		result.w = _1.m30 * _1.x + _1.m31 * _1.y + _1.m32 * _1.z + _1.m33 * _1.w;
		return result;
	}

	public static void CreateSRT(Vector3D _1, Quaternion _1, Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m00 *= _1.x;
		_1.m10 *= _1.x;
		_1.m20 *= _1.x;
		_1.m01 *= _1.y;
		_1.m11 *= _1.y;
		_1.m21 *= _1.y;
		_1.m02 *= _1.z;
		_1.m12 *= _1.z;
		_1.m22 *= _1.z;
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
	}

	public static void CreateSRT(ref Vector3D _1, ref Quaternion _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m00 *= _1.x;
		_1.m10 *= _1.x;
		_1.m20 *= _1.x;
		_1.m01 *= _1.y;
		_1.m11 *= _1.y;
		_1.m21 *= _1.y;
		_1.m02 *= _1.z;
		_1.m12 *= _1.z;
		_1.m22 *= _1.z;
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
	}

	public static void CreateSRT(double _1, Quaternion _1, Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m00 *= _1;
		_1.m10 *= _1;
		_1.m20 *= _1;
		_1.m01 *= _1;
		_1.m11 *= _1;
		_1.m21 *= _1;
		_1.m02 *= _1;
		_1.m12 *= _1;
		_1.m22 *= _1;
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
	}

	public static void CreateSRT(double _1, ref Quaternion _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m00 *= _1;
		_1.m10 *= _1;
		_1.m20 *= _1;
		_1.m01 *= _1;
		_1.m11 *= _1;
		_1.m21 *= _1;
		_1.m02 *= _1;
		_1.m12 *= _1;
		_1.m22 *= _1;
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
	}

	public static void CreateSRT(Vector3D _1, Vector3D _1, Quaternion _1, Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = 0.0 - (_1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z - _1.x) + _1.x;
		_1.m13 = 0.0 - (_1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z - _1.y) + _1.y;
		_1.m23 = 0.0 - (_1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z - _1.z) + _1.z;
		_1.m00 *= _1.x;
		_1.m10 *= _1.x;
		_1.m20 *= _1.x;
		_1.m01 *= _1.y;
		_1.m11 *= _1.y;
		_1.m21 *= _1.y;
		_1.m02 *= _1.z;
		_1.m12 *= _1.z;
		_1.m22 *= _1.z;
	}

	public static void CreateSRT(ref Vector3D _1, ref Vector3D _1, ref Quaternion _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = 0.0 - (_1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z - _1.x) + _1.x;
		_1.m13 = 0.0 - (_1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z - _1.y) + _1.y;
		_1.m23 = 0.0 - (_1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z - _1.z) + _1.z;
		_1.m00 *= _1.x;
		_1.m10 *= _1.x;
		_1.m20 *= _1.x;
		_1.m01 *= _1.y;
		_1.m11 *= _1.y;
		_1.m21 *= _1.y;
		_1.m02 *= _1.z;
		_1.m12 *= _1.z;
		_1.m22 *= _1.z;
	}

	public static void CreateSRT(double _1, Vector3D _1, Quaternion _1, Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = 0.0 - (_1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z - _1.x) + _1.x;
		_1.m13 = 0.0 - (_1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z - _1.y) + _1.y;
		_1.m23 = 0.0 - (_1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z - _1.z) + _1.z;
		_1.m00 *= _1;
		_1.m10 *= _1;
		_1.m20 *= _1;
		_1.m01 *= _1;
		_1.m11 *= _1;
		_1.m21 *= _1;
		_1.m02 *= _1;
		_1.m12 *= _1;
		_1.m22 *= _1;
	}

	public static void CreateSRT(double _1, ref Vector3D _1, ref Quaternion _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = 0.0 - (_1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z - _1.x) + _1.x;
		_1.m13 = 0.0 - (_1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z - _1.y) + _1.y;
		_1.m23 = 0.0 - (_1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z - _1.z) + _1.z;
		_1.m00 *= _1;
		_1.m10 *= _1;
		_1.m20 *= _1;
		_1.m01 *= _1;
		_1.m11 *= _1;
		_1.m21 *= _1;
		_1.m02 *= _1;
		_1.m12 *= _1;
		_1.m22 *= _1;
	}

	public static void CreateRT(Quaternion _1, Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
	}

	public static void CreateRT(ref Quaternion _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
	}

	public static void CreateRT(Vector3D _1, Quaternion _1, Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = 0.0 - (_1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z - _1.x) + _1.x;
		_1.m13 = 0.0 - (_1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z - _1.y) + _1.y;
		_1.m23 = 0.0 - (_1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z - _1.z) + _1.z;
	}

	public static void CreateRT(ref Vector3D _1, ref Quaternion _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		QuaternionToRotationMatrix(ref _1, out _1);
		_1.m03 = 0.0 - (_1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z - _1.x) + _1.x;
		_1.m13 = 0.0 - (_1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z - _1.y) + _1.y;
		_1.m23 = 0.0 - (_1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z - _1.z) + _1.z;
	}

	public static void CreateST(Vector3D _1, Vector3D _1, out Matrix4X4 _1)
	{
		_1.m00 = _1.x;
		_1.m11 = _1.y;
		_1.m22 = _1.z;
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
		_1.m01 = 0.0;
		_1.m02 = 0.0;
		_1.m10 = 0.0;
		_1.m12 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateST(ref Vector3D _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		_1.m00 = _1.x;
		_1.m11 = _1.y;
		_1.m22 = _1.z;
		_1.m03 = _1.x;
		_1.m13 = _1.y;
		_1.m23 = _1.z;
		_1.m01 = 0.0;
		_1.m02 = 0.0;
		_1.m10 = 0.0;
		_1.m12 = 0.0;
		_1.m20 = 0.0;
		_1.m21 = 0.0;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
		_1.m33 = 1.0;
	}

	public static void CreateRotationFromColumns(Vector3D _1, Vector3D _1, Vector3D _1, out Matrix4X4 _1)
	{
		_1 = Matrix4X4.identity;
		_1.SetColumn(0, _1);
		_1.SetColumn(1, _1);
		_1.SetColumn(2, _1);
	}

	public static void CreateRotationFromColumns(ref Vector3D _1, ref Vector3D _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		_1 = Matrix4X4.identity;
		_1.SetColumn(0, _1);
		_1.SetColumn(1, _1);
		_1.SetColumn(2, _1);
	}

	public static void CreateShadowDirectional(Plane3 _1, Vector3D _1, out Matrix4X4 _1)
	{
		Vector3D normal = _1.Normal;
		double constant = _1.Constant;
		double num = normal.x * _1.x + normal.y * _1.y + normal.z * _1.z;
		_1.m00 = num - _1.x * normal.x;
		_1.m01 = (0.0 - _1.x) * normal.y;
		_1.m02 = (0.0 - _1.x) * normal.z;
		_1.m03 = _1.x * constant;
		_1.m10 = (0.0 - _1.y) * normal.x;
		_1.m11 = num - _1.y * normal.y;
		_1.m12 = (0.0 - _1.y) * normal.z;
		_1.m13 = _1.y * constant;
		_1.m20 = (0.0 - _1.z) * normal.x;
		_1.m21 = (0.0 - _1.z) * normal.y;
		_1.m22 = num - _1.z * normal.z;
		_1.m23 = _1.z * constant;
		_1.m33 = num;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
	}

	public static void CreateShadowDirectional(ref Plane3 _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		Vector3D normal = _1.Normal;
		double constant = _1.Constant;
		double num = normal.x * _1.x + normal.y * _1.y + normal.z * _1.z;
		_1.m00 = num - _1.x * normal.x;
		_1.m01 = (0.0 - _1.x) * normal.y;
		_1.m02 = (0.0 - _1.x) * normal.z;
		_1.m03 = _1.x * constant;
		_1.m10 = (0.0 - _1.y) * normal.x;
		_1.m11 = num - _1.y * normal.y;
		_1.m12 = (0.0 - _1.y) * normal.z;
		_1.m13 = _1.y * constant;
		_1.m20 = (0.0 - _1.z) * normal.x;
		_1.m21 = (0.0 - _1.z) * normal.y;
		_1.m22 = num - _1.z * normal.z;
		_1.m23 = _1.z * constant;
		_1.m33 = num;
		_1.m30 = 0.0;
		_1.m31 = 0.0;
		_1.m32 = 0.0;
	}

	public static void CreateShadowPoint(Plane3 _1, Vector3D _1, out Matrix4X4 _1)
	{
		Vector3D normal = _1.Normal;
		double constant = _1.Constant;
		double num = normal.x * _1.x + normal.y * _1.y + normal.z * _1.z;
		_1.m00 = num + _1.x * normal.x - constant;
		_1.m01 = (0.0 - _1.x) * normal.y;
		_1.m02 = (0.0 - _1.x) * normal.z;
		_1.m03 = _1.x * constant;
		_1.m10 = (0.0 - _1.y) * normal.x;
		_1.m11 = num - _1.y * normal.y - constant;
		_1.m12 = (0.0 - _1.y) * normal.z;
		_1.m13 = _1.y * constant;
		_1.m20 = (0.0 - _1.z) * normal.x;
		_1.m21 = (0.0 - _1.z) * normal.y;
		_1.m22 = num - _1.z * normal.z - constant;
		_1.m23 = _1.z * constant;
		_1.m30 = 0.0 - normal.x;
		_1.m31 = 0.0 - normal.y;
		_1.m32 = 0.0 - normal.z;
		_1.m33 = num;
	}

	public static void CreateShadowPoint(ref Plane3 _1, ref Vector3D _1, out Matrix4X4 _1)
	{
		Vector3D normal = _1.Normal;
		double constant = _1.Constant;
		double num = normal.x * _1.x + normal.y * _1.y + normal.z * _1.z;
		_1.m00 = num + _1.x * normal.x - constant;
		_1.m01 = (0.0 - _1.x) * normal.y;
		_1.m02 = (0.0 - _1.x) * normal.z;
		_1.m03 = _1.x * constant;
		_1.m10 = (0.0 - _1.y) * normal.x;
		_1.m11 = num - _1.y * normal.y - constant;
		_1.m12 = (0.0 - _1.y) * normal.z;
		_1.m13 = _1.y * constant;
		_1.m20 = (0.0 - _1.z) * normal.x;
		_1.m21 = (0.0 - _1.z) * normal.y;
		_1.m22 = num - _1.z * normal.z - constant;
		_1.m23 = _1.z * constant;
		_1.m30 = 0.0 - normal.x;
		_1.m31 = 0.0 - normal.y;
		_1.m32 = 0.0 - normal.z;
		_1.m33 = num;
	}

	public static void CreateShadow(Plane3 _1, Vector4D _1, out Matrix4X4 _1)
	{
		Vector3D normal = _1.Normal;
		double constant = _1.Constant;
		double num = normal.x * _1.x + normal.y * _1.y + normal.z * _1.z;
		_1.m00 = num + _1.x * normal.x - constant * _1.w;
		_1.m01 = (0.0 - _1.x) * normal.y;
		_1.m02 = (0.0 - _1.x) * normal.z;
		_1.m03 = _1.x * constant;
		_1.m10 = (0.0 - _1.y) * normal.x;
		_1.m11 = num - _1.y * normal.y - constant * _1.w;
		_1.m12 = (0.0 - _1.y) * normal.z;
		_1.m13 = _1.y * constant;
		_1.m20 = (0.0 - _1.z) * normal.x;
		_1.m21 = (0.0 - _1.z) * normal.y;
		_1.m22 = num - _1.z * normal.z - constant * _1.w;
		_1.m23 = _1.z * constant;
		_1.m30 = (0.0 - normal.x) * _1.w;
		_1.m31 = (0.0 - normal.y) * _1.w;
		_1.m32 = (0.0 - normal.z) * _1.w;
		_1.m33 = num;
	}

	public static void CreateShadow(ref Plane3 _1, ref Vector4D _1, out Matrix4X4 _1)
	{
		Vector3D normal = _1.Normal;
		double constant = _1.Constant;
		double num = normal.x * _1.x + normal.y * _1.y + normal.z * _1.z;
		_1.m00 = num + _1.x * normal.x - constant * _1.w;
		_1.m01 = (0.0 - _1.x) * normal.y;
		_1.m02 = (0.0 - _1.x) * normal.z;
		_1.m03 = _1.x * constant;
		_1.m10 = (0.0 - _1.y) * normal.x;
		_1.m11 = num - _1.y * normal.y - constant * _1.w;
		_1.m12 = (0.0 - _1.y) * normal.z;
		_1.m13 = _1.y * constant;
		_1.m20 = (0.0 - _1.z) * normal.x;
		_1.m21 = (0.0 - _1.z) * normal.y;
		_1.m22 = num - _1.z * normal.z - constant * _1.w;
		_1.m23 = _1.z * constant;
		_1.m30 = (0.0 - normal.x) * _1.w;
		_1.m31 = (0.0 - normal.y) * _1.w;
		_1.m32 = (0.0 - normal.z) * _1.w;
		_1.m33 = num;
	}
}
