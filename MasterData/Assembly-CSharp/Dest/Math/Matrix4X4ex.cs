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

	public static void RotationMatrixToQuaternion(ref Matrix4X4 p1, out Quaternion p2)
	{
		p2 = Quaternion.LookRotation(p1.GetColumn(2), p1.GetColumn(1));
	}

	public static void QuaternionToRotationMatrix(Quaternion p1, out Matrix4X4 p2)
	{
		double x = p1.x;
		double y = p1.y;
		double z = p1.z;
		double w = p1.w;
		p2.m00 = 1.0 - 2.0 * y * y - 2.0 * z * z;
		p2.m01 = 2.0 * x * y - 2.0 * z * w;
		p2.m02 = 2.0 * x * z + 2.0 * y * w;
		p2.m03 = 0.0;
		p2.m10 = 2.0 * x * y + 2.0 * z * w;
		p2.m11 = 1.0 - 2.0 * x * x - 2.0 * z * z;
		p2.m12 = 2.0 * y * z - 2.0 * x * w;
		p2.m13 = 0.0;
		p2.m20 = 2.0 * x * z - 2.0 * y * w;
		p2.m21 = 2.0 * y * z + 2.0 * x * w;
		p2.m22 = 1.0 - 2.0 * x * x - 2.0 * y * y;
		p2.m23 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m33 = 1.0;
	}

	public static void QuaternionToRotationMatrix(ref Quaternion p1, out Matrix4X4 p2)
	{
		double x = p1.x;
		double y = p1.y;
		double z = p1.z;
		double w = p1.w;
		p2.m00 = 1.0 - 2.0 * y * y - 2.0 * z * z;
		p2.m01 = 2.0 * x * y - 2.0 * z * w;
		p2.m02 = 2.0 * x * z + 2.0 * y * w;
		p2.m03 = 0.0;
		p2.m10 = 2.0 * x * y + 2.0 * z * w;
		p2.m11 = 1.0 - 2.0 * x * x - 2.0 * z * z;
		p2.m12 = 2.0 * y * z - 2.0 * x * w;
		p2.m13 = 0.0;
		p2.m20 = 2.0 * x * z - 2.0 * y * w;
		p2.m21 = 2.0 * y * z + 2.0 * x * w;
		p2.m22 = 1.0 - 2.0 * x * x - 2.0 * y * y;
		p2.m23 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m33 = 1.0;
	}

	public static void CreateTranslation(Vector3D p1, out Matrix4X4 p2)
	{
		p2.m01 = 0.0;
		p2.m02 = 0.0;
		p2.m10 = 0.0;
		p2.m12 = 0.0;
		p2.m20 = 0.0;
		p2.m21 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m03 = p1.x;
		p2.m13 = p1.y;
		p2.m23 = p1.z;
		p2.m00 = 0.0;
		p2.m11 = 0.0;
		p2.m22 = 0.0;
		p2.m33 = 1.0;
	}

	public static void CreateTranslation(ref Vector3D p1, out Matrix4X4 p2)
	{
		p2.m01 = 0.0;
		p2.m02 = 0.0;
		p2.m10 = 0.0;
		p2.m12 = 0.0;
		p2.m20 = 0.0;
		p2.m21 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m03 = p1.x;
		p2.m13 = p1.y;
		p2.m23 = p1.z;
		p2.m00 = 0.0;
		p2.m11 = 0.0;
		p2.m22 = 0.0;
		p2.m33 = 1.0;
	}

	public static void CreateScale(Vector3D p1, out Matrix4X4 p2)
	{
		p2.m01 = 0.0;
		p2.m02 = 0.0;
		p2.m03 = 0.0;
		p2.m10 = 0.0;
		p2.m12 = 0.0;
		p2.m13 = 0.0;
		p2.m20 = 0.0;
		p2.m21 = 0.0;
		p2.m23 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m00 = p1.x;
		p2.m11 = p1.y;
		p2.m22 = p1.z;
		p2.m33 = 1.0;
	}

	public static void CreateScale(ref Vector3D p1, out Matrix4X4 p2)
	{
		p2.m01 = 0.0;
		p2.m02 = 0.0;
		p2.m03 = 0.0;
		p2.m10 = 0.0;
		p2.m12 = 0.0;
		p2.m13 = 0.0;
		p2.m20 = 0.0;
		p2.m21 = 0.0;
		p2.m23 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m00 = p1.x;
		p2.m11 = p1.y;
		p2.m22 = p1.z;
		p2.m33 = 1.0;
	}

	public static void CreateScale(double p1, out Matrix4X4 p2)
	{
		p2.m01 = 0.0;
		p2.m02 = 0.0;
		p2.m03 = 0.0;
		p2.m10 = 0.0;
		p2.m12 = 0.0;
		p2.m13 = 0.0;
		p2.m20 = 0.0;
		p2.m21 = 0.0;
		p2.m23 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m00 = p1;
		p2.m11 = p1;
		p2.m22 = p1;
		p2.m33 = 1.0;
	}

	public static void CreateRotationEuler(double p1, double p2, double p3, out Matrix4X4 p4)
	{
		Quaternion p5 = Quaternion.Euler(p1, p2, p3);
		QuaternionToRotationMatrix(ref p5, out p4);
	}

	public static void CreateRotationEuler(Vector3D p1, out Matrix4X4 p2)
	{
		Quaternion p3 = Quaternion.Euler(p1.x, p1.y, p1.z);
		QuaternionToRotationMatrix(ref p3, out p2);
	}

	public static void CreateRotationEuler(ref Vector3D p1, out Matrix4X4 p2)
	{
		Quaternion p3 = Quaternion.Euler(p1.x, p1.y, p1.z);
		QuaternionToRotationMatrix(ref p3, out p2);
	}

	public static void CreateRotationX(double p1, out Matrix4X4 p2)
	{
		double num = p1 * 0.017453299835324287;
		double num2 = System.Math.Sin(num);
		double num3 = System.Math.Cos(num);
		p2.m00 = 1.0;
		p2.m01 = 0.0;
		p2.m02 = 0.0;
		p2.m03 = 0.0;
		p2.m10 = 0.0;
		p2.m11 = num3;
		p2.m12 = 0.0 - num2;
		p2.m13 = 0.0;
		p2.m20 = 0.0;
		p2.m21 = num2;
		p2.m22 = num3;
		p2.m23 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m33 = 1.0;
	}

	public static void CreateRotationY(double p1, out Matrix4X4 p2)
	{
		double num = p1 * 0.017453299835324287;
		double num2 = System.Math.Sin(num);
		double m = (p2.m00 = System.Math.Cos(num));
		p2.m01 = 0.0;
		p2.m02 = num2;
		p2.m03 = 0.0;
		p2.m10 = 0.0;
		p2.m11 = 1.0;
		p2.m12 = 0.0;
		p2.m13 = 0.0;
		p2.m20 = 0.0 - num2;
		p2.m21 = 0.0;
		p2.m22 = m;
		p2.m23 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m33 = 1.0;
	}

	public static void CreateRotationZ(double p1, out Matrix4X4 p2)
	{
		double num = p1 * 0.017453299835324287;
		double num2 = System.Math.Sin(num);
		double m = (p2.m00 = System.Math.Cos(num));
		p2.m01 = 0.0 - num2;
		p2.m02 = 0.0;
		p2.m03 = 0.0;
		p2.m10 = num2;
		p2.m11 = m;
		p2.m12 = 0.0;
		p2.m13 = 0.0;
		p2.m20 = 0.0;
		p2.m21 = 0.0;
		p2.m22 = 1.0;
		p2.m23 = 0.0;
		p2.m30 = 0.0;
		p2.m31 = 0.0;
		p2.m32 = 0.0;
		p2.m33 = 1.0;
	}

	public static void CreateRotationAngleAxis(double p1, Vector3D p2, out Matrix4X4 p3)
	{
		Vector3D normalized = p2.normalized;
		double num = p1 * 0.017453299835324287;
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
		p3.m00 = num5 * num4 + num2;
		p3.m01 = num8 - num13;
		p3.m02 = num9 + num12;
		p3.m10 = num8 + num13;
		p3.m11 = num6 * num4 + num2;
		p3.m12 = num10 - num11;
		p3.m20 = num9 - num12;
		p3.m21 = num10 + num11;
		p3.m22 = num7 * num4 + num2;
		p3.m30 = 0.0;
		p3.m31 = 0.0;
		p3.m32 = 0.0;
		p3.m03 = 0.0;
		p3.m13 = 0.0;
		p3.m23 = 0.0;
		p3.m33 = 1.0;
	}

	public static void CreateRotationAngleUnitAxis(double p1, Vector3D p2, out Matrix4X4 p3)
	{
		double num = p1 * 0.017453299835324287;
		double num2 = System.Math.Cos(num);
		double num3 = System.Math.Sin(num);
		double num4 = 1.0 - num2;
		double num5 = p2.x * p2.x;
		double num6 = p2.y * p2.y;
		double num7 = p2.z * p2.z;
		double num8 = p2.x * p2.y * num4;
		double num9 = p2.x * p2.z * num4;
		double num10 = p2.y * p2.z * num4;
		double num11 = p2.x * num3;
		double num12 = p2.y * num3;
		double num13 = p2.z * num3;
		p3.m00 = num5 * num4 + num2;
		p3.m01 = num8 - num13;
		p3.m02 = num9 + num12;
		p3.m10 = num8 + num13;
		p3.m11 = num6 * num4 + num2;
		p3.m12 = num10 - num11;
		p3.m20 = num9 - num12;
		p3.m21 = num10 + num11;
		p3.m22 = num7 * num4 + num2;
		p3.m30 = 0.0;
		p3.m31 = 0.0;
		p3.m32 = 0.0;
		p3.m03 = 0.0;
		p3.m13 = 0.0;
		p3.m23 = 0.0;
		p3.m33 = 1.0;
	}

	public static void CreateRotation(Vector3D p1, Quaternion p2, out Matrix4X4 p3)
	{
		QuaternionToRotationMatrix(ref p2, out p3);
		p3.m03 = 0.0 - (p3.m00 * p1.x + p3.m01 * p1.y + p3.m02 * p1.z - p1.x);
		p3.m13 = 0.0 - (p3.m10 * p1.x + p3.m11 * p1.y + p3.m12 * p1.z - p1.y);
		p3.m23 = 0.0 - (p3.m20 * p1.x + p3.m21 * p1.y + p3.m22 * p1.z - p1.z);
	}

	public static void CreateRotation(ref Vector3D p1, ref Quaternion p2, out Matrix4X4 p3)
	{
		QuaternionToRotationMatrix(ref p2, out p3);
		p3.m03 = 0.0 - (p3.m00 * p1.x + p3.m01 * p1.y + p3.m02 * p1.z - p1.x);
		p3.m13 = 0.0 - (p3.m10 * p1.x + p3.m11 * p1.y + p3.m12 * p1.z - p1.y);
		p3.m23 = 0.0 - (p3.m20 * p1.x + p3.m21 * p1.y + p3.m22 * p1.z - p1.z);
	}

	public static void Transpose(ref Matrix4X4 p1)
	{
		double m = p1.m01;
		p1.m01 = p1.m10;
		p1.m10 = m;
		m = p1.m02;
		p1.m02 = p1.m20;
		p1.m20 = m;
		m = p1.m03;
		p1.m03 = p1.m30;
		p1.m30 = m;
		m = p1.m12;
		p1.m12 = p1.m21;
		p1.m21 = m;
		m = p1.m13;
		p1.m13 = p1.m31;
		p1.m31 = m;
		m = p1.m23;
		p1.m23 = p1.m32;
		p1.m32 = m;
	}

	public static void Transpose(ref Matrix4X4 p1, out Matrix4X4 p2)
	{
		p2.m00 = p1.m00;
		p2.m01 = p1.m10;
		p2.m02 = p1.m20;
		p2.m03 = p1.m30;
		p2.m10 = p1.m01;
		p2.m11 = p1.m11;
		p2.m12 = p1.m21;
		p2.m13 = p1.m31;
		p2.m20 = p1.m02;
		p2.m21 = p1.m12;
		p2.m22 = p1.m22;
		p2.m23 = p1.m32;
		p2.m30 = p1.m03;
		p2.m31 = p1.m13;
		p2.m32 = p1.m23;
		p2.m33 = p1.m33;
	}

	public static double CalcDeterminant(ref Matrix4X4 p1)
	{
		double num = p1.m00 * p1.m11 - p1.m10 * p1.m01;
		double num2 = p1.m00 * p1.m21 - p1.m20 * p1.m01;
		double num3 = p1.m00 * p1.m31 - p1.m30 * p1.m01;
		double num4 = p1.m10 * p1.m21 - p1.m20 * p1.m11;
		double num5 = p1.m10 * p1.m31 - p1.m30 * p1.m11;
		double num6 = p1.m20 * p1.m31 - p1.m30 * p1.m21;
		double num7 = p1.m02 * p1.m13 - p1.m12 * p1.m03;
		double num8 = p1.m02 * p1.m23 - p1.m22 * p1.m03;
		double num9 = p1.m02 * p1.m33 - p1.m32 * p1.m03;
		double num10 = p1.m12 * p1.m23 - p1.m22 * p1.m13;
		double num11 = p1.m12 * p1.m33 - p1.m32 * p1.m13;
		double num12 = p1.m22 * p1.m33 - p1.m32 * p1.m23;
		return num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
	}

	public static void Inverse(ref Matrix4X4 p1, double p2 = 1E-05)
	{
		double num = p1.m00 * p1.m11 - p1.m10 * p1.m01;
		double num2 = p1.m00 * p1.m21 - p1.m20 * p1.m01;
		double num3 = p1.m00 * p1.m31 - p1.m30 * p1.m01;
		double num4 = p1.m10 * p1.m21 - p1.m20 * p1.m11;
		double num5 = p1.m10 * p1.m31 - p1.m30 * p1.m11;
		double num6 = p1.m20 * p1.m31 - p1.m30 * p1.m21;
		double num7 = p1.m02 * p1.m13 - p1.m12 * p1.m03;
		double num8 = p1.m02 * p1.m23 - p1.m22 * p1.m03;
		double num9 = p1.m02 * p1.m33 - p1.m32 * p1.m03;
		double num10 = p1.m12 * p1.m23 - p1.m22 * p1.m13;
		double num11 = p1.m12 * p1.m33 - p1.m32 * p1.m13;
		double num12 = p1.m22 * p1.m33 - p1.m32 * p1.m23;
		double num13 = num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
		if (System.Math.Abs(num13) > p2)
		{
			Matrix4X4 matrix4X = default;
			matrix4X.m00 = p1.m11 * num12 - p1.m21 * num11 + p1.m31 * num10;
			matrix4X.m01 = (0.0 - p1.m01) * num12 + p1.m21 * num9 - p1.m31 * num8;
			matrix4X.m02 = p1.m01 * num11 - p1.m11 * num9 + p1.m31 * num7;
			matrix4X.m03 = (0.0 - p1.m01) * num10 + p1.m11 * num8 - p1.m21 * num7;
			matrix4X.m10 = (0.0 - p1.m10) * num12 + p1.m20 * num11 - p1.m30 * num10;
			matrix4X.m11 = p1.m00 * num12 - p1.m20 * num9 + p1.m30 * num8;
			matrix4X.m12 = (0.0 - p1.m00) * num11 + p1.m10 * num9 - p1.m30 * num7;
			matrix4X.m13 = p1.m00 * num10 - p1.m10 * num8 + p1.m20 * num7;
			matrix4X.m20 = p1.m13 * num6 - p1.m23 * num5 + p1.m33 * num4;
			matrix4X.m21 = (0.0 - p1.m03) * num6 + p1.m23 * num3 - p1.m33 * num2;
			matrix4X.m22 = p1.m03 * num5 - p1.m13 * num3 + p1.m33 * num;
			matrix4X.m23 = (0.0 - p1.m03) * num4 + p1.m13 * num2 - p1.m23 * num;
			matrix4X.m30 = (0.0 - p1.m12) * num6 + p1.m22 * num5 - p1.m32 * num4;
			matrix4X.m31 = p1.m02 * num6 - p1.m22 * num3 + p1.m32 * num2;
			matrix4X.m32 = (0.0 - p1.m02) * num5 + p1.m12 * num3 - p1.m32 * num;
			matrix4X.m33 = p1.m02 * num4 - p1.m12 * num2 + p1.m22 * num;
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
			p1 = matrix4X;
		}
		else
		{
			p1 = Matrix4X4.zero;
		}
	}

	public static void Inverse(ref Matrix4X4 p1, out Matrix4X4 p2, double p3 = 1E-05)
	{
		double num = p1.m00 * p1.m11 - p1.m10 * p1.m01;
		double num2 = p1.m00 * p1.m21 - p1.m20 * p1.m01;
		double num3 = p1.m00 * p1.m31 - p1.m30 * p1.m01;
		double num4 = p1.m10 * p1.m21 - p1.m20 * p1.m11;
		double num5 = p1.m10 * p1.m31 - p1.m30 * p1.m11;
		double num6 = p1.m20 * p1.m31 - p1.m30 * p1.m21;
		double num7 = p1.m02 * p1.m13 - p1.m12 * p1.m03;
		double num8 = p1.m02 * p1.m23 - p1.m22 * p1.m03;
		double num9 = p1.m02 * p1.m33 - p1.m32 * p1.m03;
		double num10 = p1.m12 * p1.m23 - p1.m22 * p1.m13;
		double num11 = p1.m12 * p1.m33 - p1.m32 * p1.m13;
		double num12 = p1.m22 * p1.m33 - p1.m32 * p1.m23;
		double num13 = num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
		if (System.Math.Abs(num13) > p3)
		{
			p2.m00 = p1.m11 * num12 - p1.m21 * num11 + p1.m31 * num10;
			p2.m01 = (0.0 - p1.m01) * num12 + p1.m21 * num9 - p1.m31 * num8;
			p2.m02 = p1.m01 * num11 - p1.m11 * num9 + p1.m31 * num7;
			p2.m03 = (0.0 - p1.m01) * num10 + p1.m11 * num8 - p1.m21 * num7;
			p2.m10 = (0.0 - p1.m10) * num12 + p1.m20 * num11 - p1.m30 * num10;
			p2.m11 = p1.m00 * num12 - p1.m20 * num9 + p1.m30 * num8;
			p2.m12 = (0.0 - p1.m00) * num11 + p1.m10 * num9 - p1.m30 * num7;
			p2.m13 = p1.m00 * num10 - p1.m10 * num8 + p1.m20 * num7;
			p2.m20 = p1.m13 * num6 - p1.m23 * num5 + p1.m33 * num4;
			p2.m21 = (0.0 - p1.m03) * num6 + p1.m23 * num3 - p1.m33 * num2;
			p2.m22 = p1.m03 * num5 - p1.m13 * num3 + p1.m33 * num;
			p2.m23 = (0.0 - p1.m03) * num4 + p1.m13 * num2 - p1.m23 * num;
			p2.m30 = (0.0 - p1.m12) * num6 + p1.m22 * num5 - p1.m32 * num4;
			p2.m31 = p1.m02 * num6 - p1.m22 * num3 + p1.m32 * num2;
			p2.m32 = (0.0 - p1.m02) * num5 + p1.m12 * num3 - p1.m32 * num;
			p2.m33 = p1.m02 * num4 - p1.m12 * num2 + p1.m22 * num;
			double num14 = 1.0 / num13;
			p2.m00 *= num14;
			p2.m01 *= num14;
			p2.m02 *= num14;
			p2.m03 *= num14;
			p2.m10 *= num14;
			p2.m11 *= num14;
			p2.m12 *= num14;
			p2.m13 *= num14;
			p2.m20 *= num14;
			p2.m21 *= num14;
			p2.m22 *= num14;
			p2.m23 *= num14;
			p2.m30 *= num14;
			p2.m31 *= num14;
			p2.m32 *= num14;
			p2.m33 *= num14;
		}
		else
		{
			p2 = Matrix4X4.zero;
		}
	}

	public static void CopyMatrix(ref Matrix4X4 p1, out Matrix4X4 p2)
	{
		p2.m00 = p1.m00;
		p2.m01 = p1.m01;
		p2.m02 = p1.m02;
		p2.m03 = p1.m03;
		p2.m10 = p1.m10;
		p2.m11 = p1.m11;
		p2.m12 = p1.m12;
		p2.m13 = p1.m13;
		p2.m20 = p1.m20;
		p2.m21 = p1.m21;
		p2.m22 = p1.m22;
		p2.m23 = p1.m23;
		p2.m30 = p1.m30;
		p2.m31 = p1.m31;
		p2.m32 = p1.m32;
		p2.m33 = p1.m33;
	}

	public static void Multiply(ref Matrix4X4 p1, ref Matrix4X4 p2, out Matrix4X4 p3)
	{
		p3.m00 = p1.m00 * p2.m00 + p1.m01 * p2.m10 + p1.m02 * p2.m20 + p1.m03 * p2.m30;
		p3.m01 = p1.m00 * p2.m01 + p1.m01 * p2.m11 + p1.m02 * p2.m21 + p1.m03 * p2.m31;
		p3.m02 = p1.m00 * p2.m02 + p1.m01 * p2.m12 + p1.m02 * p2.m22 + p1.m03 * p2.m32;
		p3.m03 = p1.m00 * p2.m03 + p1.m01 * p2.m13 + p1.m02 * p2.m23 + p1.m03 * p2.m33;
		p3.m10 = p1.m10 * p2.m00 + p1.m11 * p2.m10 + p1.m12 * p2.m20 + p1.m13 * p2.m30;
		p3.m11 = p1.m10 * p2.m01 + p1.m11 * p2.m11 + p1.m12 * p2.m21 + p1.m13 * p2.m31;
		p3.m12 = p1.m10 * p2.m02 + p1.m11 * p2.m12 + p1.m12 * p2.m22 + p1.m13 * p2.m32;
		p3.m13 = p1.m10 * p2.m03 + p1.m11 * p2.m13 + p1.m12 * p2.m23 + p1.m13 * p2.m33;
		p3.m20 = p1.m20 * p2.m00 + p1.m21 * p2.m10 + p1.m22 * p2.m20 + p1.m23 * p2.m30;
		p3.m21 = p1.m20 * p2.m01 + p1.m21 * p2.m11 + p1.m22 * p2.m21 + p1.m23 * p2.m31;
		p3.m22 = p1.m20 * p2.m02 + p1.m21 * p2.m12 + p1.m22 * p2.m22 + p1.m23 * p2.m32;
		p3.m23 = p1.m20 * p2.m03 + p1.m21 * p2.m13 + p1.m22 * p2.m23 + p1.m23 * p2.m33;
		p3.m30 = p1.m30 * p2.m00 + p1.m31 * p2.m10 + p1.m32 * p2.m20 + p1.m33 * p2.m30;
		p3.m31 = p1.m30 * p2.m01 + p1.m31 * p2.m11 + p1.m32 * p2.m21 + p1.m33 * p2.m31;
		p3.m32 = p1.m30 * p2.m02 + p1.m31 * p2.m12 + p1.m32 * p2.m22 + p1.m33 * p2.m32;
		p3.m33 = p1.m30 * p2.m03 + p1.m31 * p2.m13 + p1.m32 * p2.m23 + p1.m33 * p2.m33;
	}

	public static void MultiplyRight(ref Matrix4X4 p1, ref Matrix4X4 p2)
	{
		Matrix4X4 p3 = default;
		p3.m00 = p1.m00 * p2.m00 + p1.m01 * p2.m10 + p1.m02 * p2.m20 + p1.m03 * p2.m30;
		p3.m01 = p1.m00 * p2.m01 + p1.m01 * p2.m11 + p1.m02 * p2.m21 + p1.m03 * p2.m31;
		p3.m02 = p1.m00 * p2.m02 + p1.m01 * p2.m12 + p1.m02 * p2.m22 + p1.m03 * p2.m32;
		p3.m03 = p1.m00 * p2.m03 + p1.m01 * p2.m13 + p1.m02 * p2.m23 + p1.m03 * p2.m33;
		p3.m10 = p1.m10 * p2.m00 + p1.m11 * p2.m10 + p1.m12 * p2.m20 + p1.m13 * p2.m30;
		p3.m11 = p1.m10 * p2.m01 + p1.m11 * p2.m11 + p1.m12 * p2.m21 + p1.m13 * p2.m31;
		p3.m12 = p1.m10 * p2.m02 + p1.m11 * p2.m12 + p1.m12 * p2.m22 + p1.m13 * p2.m32;
		p3.m13 = p1.m10 * p2.m03 + p1.m11 * p2.m13 + p1.m12 * p2.m23 + p1.m13 * p2.m33;
		p3.m20 = p1.m20 * p2.m00 + p1.m21 * p2.m10 + p1.m22 * p2.m20 + p1.m23 * p2.m30;
		p3.m21 = p1.m20 * p2.m01 + p1.m21 * p2.m11 + p1.m22 * p2.m21 + p1.m23 * p2.m31;
		p3.m22 = p1.m20 * p2.m02 + p1.m21 * p2.m12 + p1.m22 * p2.m22 + p1.m23 * p2.m32;
		p3.m23 = p1.m20 * p2.m03 + p1.m21 * p2.m13 + p1.m22 * p2.m23 + p1.m23 * p2.m33;
		p3.m30 = p1.m30 * p2.m00 + p1.m31 * p2.m10 + p1.m32 * p2.m20 + p1.m33 * p2.m30;
		p3.m31 = p1.m30 * p2.m01 + p1.m31 * p2.m11 + p1.m32 * p2.m21 + p1.m33 * p2.m31;
		p3.m32 = p1.m30 * p2.m02 + p1.m31 * p2.m12 + p1.m32 * p2.m22 + p1.m33 * p2.m32;
		p3.m33 = p1.m30 * p2.m03 + p1.m31 * p2.m13 + p1.m32 * p2.m23 + p1.m33 * p2.m33;
		CopyMatrix(ref p3, out p1);
	}

	public static void MultiplyLeft(ref Matrix4X4 p1, ref Matrix4X4 p2)
	{
		Matrix4X4 p3 = default;
		p3.m00 = p2.m00 * p1.m00 + p2.m01 * p1.m10 + p2.m02 * p1.m20 + p2.m03 * p1.m30;
		p3.m01 = p2.m00 * p1.m01 + p2.m01 * p1.m11 + p2.m02 * p1.m21 + p2.m03 * p1.m31;
		p3.m02 = p2.m00 * p1.m02 + p2.m01 * p1.m12 + p2.m02 * p1.m22 + p2.m03 * p1.m32;
		p3.m03 = p2.m00 * p1.m03 + p2.m01 * p1.m13 + p2.m02 * p1.m23 + p2.m03 * p1.m33;
		p3.m10 = p2.m10 * p1.m00 + p2.m11 * p1.m10 + p2.m12 * p1.m20 + p2.m13 * p1.m30;
		p3.m11 = p2.m10 * p1.m01 + p2.m11 * p1.m11 + p2.m12 * p1.m21 + p2.m13 * p1.m31;
		p3.m12 = p2.m10 * p1.m02 + p2.m11 * p1.m12 + p2.m12 * p1.m22 + p2.m13 * p1.m32;
		p3.m13 = p2.m10 * p1.m03 + p2.m11 * p1.m13 + p2.m12 * p1.m23 + p2.m13 * p1.m33;
		p3.m20 = p2.m20 * p1.m00 + p2.m21 * p1.m10 + p2.m22 * p1.m20 + p2.m23 * p1.m30;
		p3.m21 = p2.m20 * p1.m01 + p2.m21 * p1.m11 + p2.m22 * p1.m21 + p2.m23 * p1.m31;
		p3.m22 = p2.m20 * p1.m02 + p2.m21 * p1.m12 + p2.m22 * p1.m22 + p2.m23 * p1.m32;
		p3.m23 = p2.m20 * p1.m03 + p2.m21 * p1.m13 + p2.m22 * p1.m23 + p2.m23 * p1.m33;
		p3.m30 = p2.m30 * p1.m00 + p2.m31 * p1.m10 + p2.m32 * p1.m20 + p2.m33 * p1.m30;
		p3.m31 = p2.m30 * p1.m01 + p2.m31 * p1.m11 + p2.m32 * p1.m21 + p2.m33 * p1.m31;
		p3.m32 = p2.m30 * p1.m02 + p2.m31 * p1.m12 + p2.m32 * p1.m22 + p2.m33 * p1.m32;
		p3.m33 = p2.m30 * p1.m03 + p2.m31 * p1.m13 + p2.m32 * p1.m23 + p2.m33 * p1.m33;
		CopyMatrix(ref p3, out p1);
	}

	public static void Multiply(ref Matrix4X4 p1, double p2)
	{
		p1.m00 *= p2;
		p1.m01 *= p2;
		p1.m02 *= p2;
		p1.m03 *= p2;
		p1.m10 *= p2;
		p1.m11 *= p2;
		p1.m12 *= p2;
		p1.m13 *= p2;
		p1.m20 *= p2;
		p1.m21 *= p2;
		p1.m22 *= p2;
		p1.m23 *= p2;
		p1.m30 *= p2;
		p1.m31 *= p2;
		p1.m32 *= p2;
		p1.m33 *= p2;
	}

	public static void Multiply(ref Matrix4X4 p1, double p2, out Matrix4X4 p3)
	{
		p3.m00 = p1.m00 * p2;
		p3.m01 = p1.m01 * p2;
		p3.m02 = p1.m02 * p2;
		p3.m03 = p1.m03 * p2;
		p3.m10 = p1.m10 * p2;
		p3.m11 = p1.m11 * p2;
		p3.m12 = p1.m12 * p2;
		p3.m13 = p1.m13 * p2;
		p3.m20 = p1.m20 * p2;
		p3.m21 = p1.m21 * p2;
		p3.m22 = p1.m22 * p2;
		p3.m23 = p1.m23 * p2;
		p3.m30 = p1.m30 * p2;
		p3.m31 = p1.m31 * p2;
		p3.m32 = p1.m32 * p2;
		p3.m33 = p1.m33 * p2;
	}

	public static Vector4D Multiply(ref Matrix4X4 p1, Vector4D p2)
	{
		Vector4D result = default;
		result.x = p1.m00 * p2.x + p1.m01 * p2.y + p1.m02 * p2.z + p1.m03 * p2.w;
		result.y = p1.m10 * p2.x + p1.m11 * p2.y + p1.m12 * p2.z + p1.m13 * p2.w;
		result.z = p1.m20 * p2.x + p1.m21 * p2.y + p1.m22 * p2.z + p1.m23 * p2.w;
		result.w = p1.m30 * p2.x + p1.m31 * p2.y + p1.m32 * p2.z + p1.m33 * p2.w;
		return result;
	}

	public static Vector4D Multiply(ref Matrix4X4 p1, ref Vector4D p2)
	{
		Vector4D result = default;
		result.x = p1.m00 * p2.x + p1.m01 * p2.y + p1.m02 * p2.z + p1.m03 * p2.w;
		result.y = p1.m10 * p2.x + p1.m11 * p2.y + p1.m12 * p2.z + p1.m13 * p2.w;
		result.z = p1.m20 * p2.x + p1.m21 * p2.y + p1.m22 * p2.z + p1.m23 * p2.w;
		result.w = p1.m30 * p2.x + p1.m31 * p2.y + p1.m32 * p2.z + p1.m33 * p2.w;
		return result;
	}

	public static void CreateSRT(Vector3D p1, Quaternion p2, Vector3D p3, out Matrix4X4 p4)
	{
		QuaternionToRotationMatrix(ref p2, out p4);
		p4.m00 *= p1.x;
		p4.m10 *= p1.x;
		p4.m20 *= p1.x;
		p4.m01 *= p1.y;
		p4.m11 *= p1.y;
		p4.m21 *= p1.y;
		p4.m02 *= p1.z;
		p4.m12 *= p1.z;
		p4.m22 *= p1.z;
		p4.m03 = p3.x;
		p4.m13 = p3.y;
		p4.m23 = p3.z;
	}

	public static void CreateSRT(ref Vector3D p1, ref Quaternion p2, ref Vector3D p3, out Matrix4X4 p4)
	{
		QuaternionToRotationMatrix(ref p2, out p4);
		p4.m00 *= p1.x;
		p4.m10 *= p1.x;
		p4.m20 *= p1.x;
		p4.m01 *= p1.y;
		p4.m11 *= p1.y;
		p4.m21 *= p1.y;
		p4.m02 *= p1.z;
		p4.m12 *= p1.z;
		p4.m22 *= p1.z;
		p4.m03 = p3.x;
		p4.m13 = p3.y;
		p4.m23 = p3.z;
	}

	public static void CreateSRT(double p1, Quaternion p2, Vector3D p3, out Matrix4X4 p4)
	{
		QuaternionToRotationMatrix(ref p2, out p4);
		p4.m00 *= p1;
		p4.m10 *= p1;
		p4.m20 *= p1;
		p4.m01 *= p1;
		p4.m11 *= p1;
		p4.m21 *= p1;
		p4.m02 *= p1;
		p4.m12 *= p1;
		p4.m22 *= p1;
		p4.m03 = p3.x;
		p4.m13 = p3.y;
		p4.m23 = p3.z;
	}

	public static void CreateSRT(double p1, ref Quaternion p2, ref Vector3D p3, out Matrix4X4 p4)
	{
		QuaternionToRotationMatrix(ref p2, out p4);
		p4.m00 *= p1;
		p4.m10 *= p1;
		p4.m20 *= p1;
		p4.m01 *= p1;
		p4.m11 *= p1;
		p4.m21 *= p1;
		p4.m02 *= p1;
		p4.m12 *= p1;
		p4.m22 *= p1;
		p4.m03 = p3.x;
		p4.m13 = p3.y;
		p4.m23 = p3.z;
	}

	public static void CreateSRT(Vector3D p1, Vector3D p2, Quaternion p3, Vector3D p4, out Matrix4X4 p5)
	{
		QuaternionToRotationMatrix(ref p3, out p5);
		p5.m03 = 0.0 - (p5.m00 * p2.x + p5.m01 * p2.y + p5.m02 * p2.z - p2.x) + p4.x;
		p5.m13 = 0.0 - (p5.m10 * p2.x + p5.m11 * p2.y + p5.m12 * p2.z - p2.y) + p4.y;
		p5.m23 = 0.0 - (p5.m20 * p2.x + p5.m21 * p2.y + p5.m22 * p2.z - p2.z) + p4.z;
		p5.m00 *= p1.x;
		p5.m10 *= p1.x;
		p5.m20 *= p1.x;
		p5.m01 *= p1.y;
		p5.m11 *= p1.y;
		p5.m21 *= p1.y;
		p5.m02 *= p1.z;
		p5.m12 *= p1.z;
		p5.m22 *= p1.z;
	}

	public static void CreateSRT(ref Vector3D p1, ref Vector3D p2, ref Quaternion p3, ref Vector3D p4, out Matrix4X4 p5)
	{
		QuaternionToRotationMatrix(ref p3, out p5);
		p5.m03 = 0.0 - (p5.m00 * p2.x + p5.m01 * p2.y + p5.m02 * p2.z - p2.x) + p4.x;
		p5.m13 = 0.0 - (p5.m10 * p2.x + p5.m11 * p2.y + p5.m12 * p2.z - p2.y) + p4.y;
		p5.m23 = 0.0 - (p5.m20 * p2.x + p5.m21 * p2.y + p5.m22 * p2.z - p2.z) + p4.z;
		p5.m00 *= p1.x;
		p5.m10 *= p1.x;
		p5.m20 *= p1.x;
		p5.m01 *= p1.y;
		p5.m11 *= p1.y;
		p5.m21 *= p1.y;
		p5.m02 *= p1.z;
		p5.m12 *= p1.z;
		p5.m22 *= p1.z;
	}

	public static void CreateSRT(double p1, Vector3D p2, Quaternion p3, Vector3D p4, out Matrix4X4 p5)
	{
		QuaternionToRotationMatrix(ref p3, out p5);
		p5.m03 = 0.0 - (p5.m00 * p2.x + p5.m01 * p2.y + p5.m02 * p2.z - p2.x) + p4.x;
		p5.m13 = 0.0 - (p5.m10 * p2.x + p5.m11 * p2.y + p5.m12 * p2.z - p2.y) + p4.y;
		p5.m23 = 0.0 - (p5.m20 * p2.x + p5.m21 * p2.y + p5.m22 * p2.z - p2.z) + p4.z;
		p5.m00 *= p1;
		p5.m10 *= p1;
		p5.m20 *= p1;
		p5.m01 *= p1;
		p5.m11 *= p1;
		p5.m21 *= p1;
		p5.m02 *= p1;
		p5.m12 *= p1;
		p5.m22 *= p1;
	}

	public static void CreateSRT(double p1, ref Vector3D p2, ref Quaternion p3, ref Vector3D p4, out Matrix4X4 p5)
	{
		QuaternionToRotationMatrix(ref p3, out p5);
		p5.m03 = 0.0 - (p5.m00 * p2.x + p5.m01 * p2.y + p5.m02 * p2.z - p2.x) + p4.x;
		p5.m13 = 0.0 - (p5.m10 * p2.x + p5.m11 * p2.y + p5.m12 * p2.z - p2.y) + p4.y;
		p5.m23 = 0.0 - (p5.m20 * p2.x + p5.m21 * p2.y + p5.m22 * p2.z - p2.z) + p4.z;
		p5.m00 *= p1;
		p5.m10 *= p1;
		p5.m20 *= p1;
		p5.m01 *= p1;
		p5.m11 *= p1;
		p5.m21 *= p1;
		p5.m02 *= p1;
		p5.m12 *= p1;
		p5.m22 *= p1;
	}

	public static void CreateRT(Quaternion p1, Vector3D p2, out Matrix4X4 p3)
	{
		QuaternionToRotationMatrix(ref p1, out p3);
		p3.m03 = p2.x;
		p3.m13 = p2.y;
		p3.m23 = p2.z;
	}

	public static void CreateRT(ref Quaternion p1, ref Vector3D p2, out Matrix4X4 p3)
	{
		QuaternionToRotationMatrix(ref p1, out p3);
		p3.m03 = p2.x;
		p3.m13 = p2.y;
		p3.m23 = p2.z;
	}

	public static void CreateRT(Vector3D p1, Quaternion p2, Vector3D p3, out Matrix4X4 p4)
	{
		QuaternionToRotationMatrix(ref p2, out p4);
		p4.m03 = 0.0 - (p4.m00 * p1.x + p4.m01 * p1.y + p4.m02 * p1.z - p1.x) + p3.x;
		p4.m13 = 0.0 - (p4.m10 * p1.x + p4.m11 * p1.y + p4.m12 * p1.z - p1.y) + p3.y;
		p4.m23 = 0.0 - (p4.m20 * p1.x + p4.m21 * p1.y + p4.m22 * p1.z - p1.z) + p3.z;
	}

	public static void CreateRT(ref Vector3D p1, ref Quaternion p2, ref Vector3D p3, out Matrix4X4 p4)
	{
		QuaternionToRotationMatrix(ref p2, out p4);
		p4.m03 = 0.0 - (p4.m00 * p1.x + p4.m01 * p1.y + p4.m02 * p1.z - p1.x) + p3.x;
		p4.m13 = 0.0 - (p4.m10 * p1.x + p4.m11 * p1.y + p4.m12 * p1.z - p1.y) + p3.y;
		p4.m23 = 0.0 - (p4.m20 * p1.x + p4.m21 * p1.y + p4.m22 * p1.z - p1.z) + p3.z;
	}

	public static void CreateST(Vector3D p1, Vector3D p2, out Matrix4X4 p3)
	{
		p3.m00 = p1.x;
		p3.m11 = p1.y;
		p3.m22 = p1.z;
		p3.m03 = p2.x;
		p3.m13 = p2.y;
		p3.m23 = p2.z;
		p3.m01 = 0.0;
		p3.m02 = 0.0;
		p3.m10 = 0.0;
		p3.m12 = 0.0;
		p3.m20 = 0.0;
		p3.m21 = 0.0;
		p3.m30 = 0.0;
		p3.m31 = 0.0;
		p3.m32 = 0.0;
		p3.m33 = 1.0;
	}

	public static void CreateST(ref Vector3D p1, ref Vector3D p2, out Matrix4X4 p3)
	{
		p3.m00 = p1.x;
		p3.m11 = p1.y;
		p3.m22 = p1.z;
		p3.m03 = p2.x;
		p3.m13 = p2.y;
		p3.m23 = p2.z;
		p3.m01 = 0.0;
		p3.m02 = 0.0;
		p3.m10 = 0.0;
		p3.m12 = 0.0;
		p3.m20 = 0.0;
		p3.m21 = 0.0;
		p3.m30 = 0.0;
		p3.m31 = 0.0;
		p3.m32 = 0.0;
		p3.m33 = 1.0;
	}

	public static void CreateRotationFromColumns(Vector3D p1, Vector3D p2, Vector3D p3, out Matrix4X4 p4)
	{
		p4 = Matrix4X4.identity;
		p4.SetColumn(0, p1);
		p4.SetColumn(1, p2);
		p4.SetColumn(2, p3);
	}

	public static void CreateRotationFromColumns(ref Vector3D p1, ref Vector3D p2, ref Vector3D p3, out Matrix4X4 p4)
	{
		p4 = Matrix4X4.identity;
		p4.SetColumn(0, p1);
		p4.SetColumn(1, p2);
		p4.SetColumn(2, p3);
	}

	public static void CreateShadowDirectional(Plane3 p1, Vector3D p2, out Matrix4X4 p3)
	{
		Vector3D normal = p1.Normal;
		double constant = p1.Constant;
		double num = normal.x * p2.x + normal.y * p2.y + normal.z * p2.z;
		p3.m00 = num - p2.x * normal.x;
		p3.m01 = (0.0 - p2.x) * normal.y;
		p3.m02 = (0.0 - p2.x) * normal.z;
		p3.m03 = p2.x * constant;
		p3.m10 = (0.0 - p2.y) * normal.x;
		p3.m11 = num - p2.y * normal.y;
		p3.m12 = (0.0 - p2.y) * normal.z;
		p3.m13 = p2.y * constant;
		p3.m20 = (0.0 - p2.z) * normal.x;
		p3.m21 = (0.0 - p2.z) * normal.y;
		p3.m22 = num - p2.z * normal.z;
		p3.m23 = p2.z * constant;
		p3.m33 = num;
		p3.m30 = 0.0;
		p3.m31 = 0.0;
		p3.m32 = 0.0;
	}

	public static void CreateShadowDirectional(ref Plane3 p1, ref Vector3D p2, out Matrix4X4 p3)
	{
		Vector3D normal = p1.Normal;
		double constant = p1.Constant;
		double num = normal.x * p2.x + normal.y * p2.y + normal.z * p2.z;
		p3.m00 = num - p2.x * normal.x;
		p3.m01 = (0.0 - p2.x) * normal.y;
		p3.m02 = (0.0 - p2.x) * normal.z;
		p3.m03 = p2.x * constant;
		p3.m10 = (0.0 - p2.y) * normal.x;
		p3.m11 = num - p2.y * normal.y;
		p3.m12 = (0.0 - p2.y) * normal.z;
		p3.m13 = p2.y * constant;
		p3.m20 = (0.0 - p2.z) * normal.x;
		p3.m21 = (0.0 - p2.z) * normal.y;
		p3.m22 = num - p2.z * normal.z;
		p3.m23 = p2.z * constant;
		p3.m33 = num;
		p3.m30 = 0.0;
		p3.m31 = 0.0;
		p3.m32 = 0.0;
	}

	public static void CreateShadowPoint(Plane3 p1, Vector3D p2, out Matrix4X4 p3)
	{
		Vector3D normal = p1.Normal;
		double constant = p1.Constant;
		double num = normal.x * p2.x + normal.y * p2.y + normal.z * p2.z;
		p3.m00 = num + p2.x * normal.x - constant;
		p3.m01 = (0.0 - p2.x) * normal.y;
		p3.m02 = (0.0 - p2.x) * normal.z;
		p3.m03 = p2.x * constant;
		p3.m10 = (0.0 - p2.y) * normal.x;
		p3.m11 = num - p2.y * normal.y - constant;
		p3.m12 = (0.0 - p2.y) * normal.z;
		p3.m13 = p2.y * constant;
		p3.m20 = (0.0 - p2.z) * normal.x;
		p3.m21 = (0.0 - p2.z) * normal.y;
		p3.m22 = num - p2.z * normal.z - constant;
		p3.m23 = p2.z * constant;
		p3.m30 = 0.0 - normal.x;
		p3.m31 = 0.0 - normal.y;
		p3.m32 = 0.0 - normal.z;
		p3.m33 = num;
	}

	public static void CreateShadowPoint(ref Plane3 p1, ref Vector3D p2, out Matrix4X4 p3)
	{
		Vector3D normal = p1.Normal;
		double constant = p1.Constant;
		double num = normal.x * p2.x + normal.y * p2.y + normal.z * p2.z;
		p3.m00 = num + p2.x * normal.x - constant;
		p3.m01 = (0.0 - p2.x) * normal.y;
		p3.m02 = (0.0 - p2.x) * normal.z;
		p3.m03 = p2.x * constant;
		p3.m10 = (0.0 - p2.y) * normal.x;
		p3.m11 = num - p2.y * normal.y - constant;
		p3.m12 = (0.0 - p2.y) * normal.z;
		p3.m13 = p2.y * constant;
		p3.m20 = (0.0 - p2.z) * normal.x;
		p3.m21 = (0.0 - p2.z) * normal.y;
		p3.m22 = num - p2.z * normal.z - constant;
		p3.m23 = p2.z * constant;
		p3.m30 = 0.0 - normal.x;
		p3.m31 = 0.0 - normal.y;
		p3.m32 = 0.0 - normal.z;
		p3.m33 = num;
	}

	public static void CreateShadow(Plane3 p1, Vector4D p2, out Matrix4X4 p3)
	{
		Vector3D normal = p1.Normal;
		double constant = p1.Constant;
		double num = normal.x * p2.x + normal.y * p2.y + normal.z * p2.z;
		p3.m00 = num + p2.x * normal.x - constant * p2.w;
		p3.m01 = (0.0 - p2.x) * normal.y;
		p3.m02 = (0.0 - p2.x) * normal.z;
		p3.m03 = p2.x * constant;
		p3.m10 = (0.0 - p2.y) * normal.x;
		p3.m11 = num - p2.y * normal.y - constant * p2.w;
		p3.m12 = (0.0 - p2.y) * normal.z;
		p3.m13 = p2.y * constant;
		p3.m20 = (0.0 - p2.z) * normal.x;
		p3.m21 = (0.0 - p2.z) * normal.y;
		p3.m22 = num - p2.z * normal.z - constant * p2.w;
		p3.m23 = p2.z * constant;
		p3.m30 = (0.0 - normal.x) * p2.w;
		p3.m31 = (0.0 - normal.y) * p2.w;
		p3.m32 = (0.0 - normal.z) * p2.w;
		p3.m33 = num;
	}

	public static void CreateShadow(ref Plane3 p1, ref Vector4D p2, out Matrix4X4 p3)
	{
		Vector3D normal = p1.Normal;
		double constant = p1.Constant;
		double num = normal.x * p2.x + normal.y * p2.y + normal.z * p2.z;
		p3.m00 = num + p2.x * normal.x - constant * p2.w;
		p3.m01 = (0.0 - p2.x) * normal.y;
		p3.m02 = (0.0 - p2.x) * normal.z;
		p3.m03 = p2.x * constant;
		p3.m10 = (0.0 - p2.y) * normal.x;
		p3.m11 = num - p2.y * normal.y - constant * p2.w;
		p3.m12 = (0.0 - p2.y) * normal.z;
		p3.m13 = p2.y * constant;
		p3.m20 = (0.0 - p2.z) * normal.x;
		p3.m21 = (0.0 - p2.z) * normal.y;
		p3.m22 = num - p2.z * normal.z - constant * p2.w;
		p3.m23 = p2.z * constant;
		p3.m30 = (0.0 - normal.x) * p2.w;
		p3.m31 = (0.0 - normal.y) * p2.w;
		p3.m32 = (0.0 - normal.z) * p2.w;
		p3.m33 = num;
	}
}
