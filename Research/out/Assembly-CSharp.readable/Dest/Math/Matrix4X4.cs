using System;

namespace Dest.Math;

public struct Matrix4X4
{
	public double m00;

	public double m10;

	public double m20;

	public double m30;

	public double m01;

	public double m11;

	public double m21;

	public double m31;

	public double m02;

	public double m12;

	public double m22;

	public double m32;

	public double m03;

	public double m13;

	public double m23;

	public double m33;

	public double this[int p1, int p2]
	{
		get
		{
			return this[p1 + p2 * 4];
		}
		set
		{
			this[p1 + p2 * 4] = value;
		}
	}

	public double this[int p1]
	{
		get
		{
			return p1 switch
			{
				0 => m00, 
				1 => m10, 
				2 => m20, 
				3 => m30, 
				4 => m01, 
				5 => m11, 
				6 => m21, 
				7 => m31, 
				8 => m02, 
				9 => m12, 
				10 => m22, 
				11 => m32, 
				12 => m03, 
				13 => m13, 
				14 => m23, 
				15 => m33, 
				_ => throw new IndexOutOfRangeException("Invalid matrix index!"), 
			};
		}
		set
		{
			switch (p1)
			{
			case 0:
				m00 = value;
				break;
			case 1:
				m10 = value;
				break;
			case 2:
				m20 = value;
				break;
			case 3:
				m30 = value;
				break;
			case 4:
				m01 = value;
				break;
			case 5:
				m11 = value;
				break;
			case 6:
				m21 = value;
				break;
			case 7:
				m31 = value;
				break;
			case 8:
				m02 = value;
				break;
			case 9:
				m12 = value;
				break;
			case 10:
				m22 = value;
				break;
			case 11:
				m32 = value;
				break;
			case 12:
				m03 = value;
				break;
			case 13:
				m13 = value;
				break;
			case 14:
				m23 = value;
				break;
			case 15:
				m33 = value;
				break;
			default:
				throw new IndexOutOfRangeException("Invalid matrix index!");
			}
		}
	}

	public Matrix4X4 inverse => Inverse(this);

	public Matrix4X4 transpose => Transpose(this);

	public bool isIdentity
	{
		get
		{
			if (m00 == 1.0 && m01 == 0.0 && m02 == 0.0 && m03 == 0.0 && m10 == 0.0 && m11 == 1.0 && m12 == 0.0 && m13 == 0.0 && m20 == 0.0 && m21 == 0.0 && m22 == 1.0 && m23 == 0.0 && m30 == 0.0 && m31 == 0.0 && m32 == 0.0)
			{
				return m33 == 1.0;
			}
			return false;
		}
	}

	public static Matrix4X4 zero => new Matrix4X4
	{
		m00 = 0.0,
		m01 = 0.0,
		m02 = 0.0,
		m03 = 0.0,
		m10 = 0.0,
		m11 = 0.0,
		m12 = 0.0,
		m13 = 0.0,
		m20 = 0.0,
		m21 = 0.0,
		m22 = 0.0,
		m23 = 0.0,
		m30 = 0.0,
		m31 = 0.0,
		m32 = 0.0,
		m33 = 0.0
	};

	public static Matrix4X4 identity => new Matrix4X4
	{
		m00 = 1.0,
		m01 = 0.0,
		m02 = 0.0,
		m03 = 0.0,
		m10 = 0.0,
		m11 = 1.0,
		m12 = 0.0,
		m13 = 0.0,
		m20 = 0.0,
		m21 = 0.0,
		m22 = 1.0,
		m23 = 0.0,
		m30 = 0.0,
		m31 = 0.0,
		m32 = 0.0,
		m33 = 1.0
	};

	public static Matrix4X4 operator *(Matrix4X4 p1, Matrix4X4 p2)
	{
		return new Matrix4X4
		{
			m00 = p1.m00 * p2.m00 + p1.m01 * p2.m10 + p1.m02 * p2.m20 + p1.m03 * p2.m30,
			m01 = p1.m00 * p2.m01 + p1.m01 * p2.m11 + p1.m02 * p2.m21 + p1.m03 * p2.m31,
			m02 = p1.m00 * p2.m02 + p1.m01 * p2.m12 + p1.m02 * p2.m22 + p1.m03 * p2.m32,
			m03 = p1.m00 * p2.m03 + p1.m01 * p2.m13 + p1.m02 * p2.m23 + p1.m03 * p2.m33,
			m10 = p1.m10 * p2.m00 + p1.m11 * p2.m10 + p1.m12 * p2.m20 + p1.m13 * p2.m30,
			m11 = p1.m10 * p2.m01 + p1.m11 * p2.m11 + p1.m12 * p2.m21 + p1.m13 * p2.m31,
			m12 = p1.m10 * p2.m02 + p1.m11 * p2.m12 + p1.m12 * p2.m22 + p1.m13 * p2.m32,
			m13 = p1.m10 * p2.m03 + p1.m11 * p2.m13 + p1.m12 * p2.m23 + p1.m13 * p2.m33,
			m20 = p1.m20 * p2.m00 + p1.m21 * p2.m10 + p1.m22 * p2.m20 + p1.m23 * p2.m30,
			m21 = p1.m20 * p2.m01 + p1.m21 * p2.m11 + p1.m22 * p2.m21 + p1.m23 * p2.m31,
			m22 = p1.m20 * p2.m02 + p1.m21 * p2.m12 + p1.m22 * p2.m22 + p1.m23 * p2.m32,
			m23 = p1.m20 * p2.m03 + p1.m21 * p2.m13 + p1.m22 * p2.m23 + p1.m23 * p2.m33,
			m30 = p1.m30 * p2.m00 + p1.m31 * p2.m10 + p1.m32 * p2.m20 + p1.m33 * p2.m30,
			m31 = p1.m30 * p2.m01 + p1.m31 * p2.m11 + p1.m32 * p2.m21 + p1.m33 * p2.m31,
			m32 = p1.m30 * p2.m02 + p1.m31 * p2.m12 + p1.m32 * p2.m22 + p1.m33 * p2.m32,
			m33 = p1.m30 * p2.m03 + p1.m31 * p2.m13 + p1.m32 * p2.m23 + p1.m33 * p2.m33
		};
	}

	public static Vector4D operator *(Matrix4X4 p1, Vector4D p2)
	{
		Vector4D result = default;
		result.x = p1.m00 * p2.x + p1.m01 * p2.y + p1.m02 * p2.z + p1.m03 * p2.w;
		result.y = p1.m10 * p2.x + p1.m11 * p2.y + p1.m12 * p2.z + p1.m13 * p2.w;
		result.z = p1.m20 * p2.x + p1.m21 * p2.y + p1.m22 * p2.z + p1.m23 * p2.w;
		result.w = p1.m30 * p2.x + p1.m31 * p2.y + p1.m32 * p2.z + p1.m33 * p2.w;
		return result;
	}

	public static bool operator ==(Matrix4X4 p1, Matrix4X4 p2)
	{
		if (p1.GetColumn(0) == p2.GetColumn(0) && p1.GetColumn(1) == p2.GetColumn(1) && p1.GetColumn(2) == p2.GetColumn(2))
		{
			return p1.GetColumn(3) == p2.GetColumn(3);
		}
		return false;
	}

	public static bool operator !=(Matrix4X4 p1, Matrix4X4 p2)
	{
		return !(p1 == p2);
	}

	public override int GetHashCode()
	{
		return GetColumn(0).GetHashCode() ^ (GetColumn(1).GetHashCode() << 2) ^ (GetColumn(2).GetHashCode() >> 2) ^ (GetColumn(3).GetHashCode() >> 1);
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is Matrix4X4 matrix4X))
		{
			return false;
		}
		if (GetColumn(0).Equals(matrix4X.GetColumn(0)) && GetColumn(1).Equals(matrix4X.GetColumn(1)) && GetColumn(2).Equals(matrix4X.GetColumn(2)))
		{
			return GetColumn(3).Equals(matrix4X.GetColumn(3));
		}
		return false;
	}

	public static Matrix4X4 Inverse(Matrix4X4 p1)
	{
		return INTERNAL_CALL_Inverse(ref p1);
	}

	private static Matrix4X4 INTERNAL_CALL_Inverse(ref Matrix4X4 p1)
	{
		Matrix4X4 p2 = default;
		Matrix4X4ex.Inverse(ref p1, out p2);
		return p2;
	}

	public static Matrix4X4 Transpose(Matrix4X4 p1)
	{
		return INTERNAL_CALL_Transpose(ref p1);
	}

	private static Matrix4X4 INTERNAL_CALL_Transpose(ref Matrix4X4 p1)
	{
		return new Matrix4X4
		{
			m00 = p1.m00,
			m01 = p1.m10,
			m02 = p1.m20,
			m03 = p1.m30,
			m10 = p1.m01,
			m11 = p1.m11,
			m12 = p1.m21,
			m13 = p1.m31,
			m20 = p1.m02,
			m21 = p1.m12,
			m22 = p1.m22,
			m23 = p1.m32,
			m30 = p1.m03,
			m31 = p1.m13,
			m32 = p1.m23,
			m33 = p1.m33
		};
	}

	public Vector4D GetColumn(int p1)
	{
		return new Vector4D(this[0, p1], this[1, p1], this[2, p1], this[3, p1]);
	}

	public Vector4D GetRow(int p1)
	{
		return new Vector4D(this[p1, 0], this[p1, 1], this[p1, 2], this[p1, 3]);
	}

	public void SetColumn(int p1, Vector4D p2)
	{
		this[0, p1] = p2.x;
		this[1, p1] = p2.y;
		this[2, p1] = p2.z;
		this[3, p1] = p2.w;
	}

	public void SetRow(int p1, Vector4D p2)
	{
		this[p1, 0] = p2.x;
		this[p1, 1] = p2.y;
		this[p1, 2] = p2.z;
		this[p1, 3] = p2.w;
	}

	public Vector3D MultiplyPoint(Vector3D p1)
	{
		Vector3D result = new Vector3D
		{
			x = m00 * p1.x + m01 * p1.y + m02 * p1.z + m03,
			y = m10 * p1.x + m11 * p1.y + m12 * p1.z + m13,
			z = m20 * p1.x + m21 * p1.y + m22 * p1.z + m23
		};
		double num = 1.0 / (m30 * p1.x + m31 * p1.y + m32 * p1.z + m33);
		result.x *= num;
		result.y *= num;
		result.z *= num;
		return result;
	}

	public Vector3D MultiplyPoint3x4(Vector3D p1)
	{
		return new Vector3D
		{
			x = m00 * p1.x + m01 * p1.y + m02 * p1.z + m03,
			y = m10 * p1.x + m11 * p1.y + m12 * p1.z + m13,
			z = m20 * p1.x + m21 * p1.y + m22 * p1.z + m23
		};
	}

	public Vector3D MultiplyVector(Vector3D p1)
	{
		return new Vector3D
		{
			x = m00 * p1.x + m01 * p1.y + m02 * p1.z,
			y = m10 * p1.x + m11 * p1.y + m12 * p1.z,
			z = m20 * p1.x + m21 * p1.y + m22 * p1.z
		};
	}

	public static Matrix4X4 Scale(Vector3D p1)
	{
		return new Matrix4X4
		{
			m00 = p1.x,
			m01 = 0.0,
			m02 = 0.0,
			m03 = 0.0,
			m10 = 0.0,
			m11 = p1.y,
			m12 = 0.0,
			m13 = 0.0,
			m20 = 0.0,
			m21 = 0.0,
			m22 = p1.z,
			m23 = 0.0,
			m30 = 0.0,
			m31 = 0.0,
			m32 = 0.0,
			m33 = 1.0
		};
	}

	public override string ToString()
	{
		string text = "F5";
		return ToString(text);
	}

	public string ToString(string p1)
	{
		object[] array = new object[16];
		int num = 0;
		string text = m00.ToString(p1);
		array[num] = text;
		int num2 = 1;
		string text2 = m01.ToString(p1);
		array[num2] = text2;
		int num3 = 2;
		string text3 = m02.ToString(p1);
		array[num3] = text3;
		int num4 = 3;
		string text4 = m03.ToString(p1);
		array[num4] = text4;
		int num5 = 4;
		string text5 = m10.ToString(p1);
		array[num5] = text5;
		int num6 = 5;
		string text6 = m11.ToString(p1);
		array[num6] = text6;
		int num7 = 6;
		string text7 = m12.ToString(p1);
		array[num7] = text7;
		int num8 = 7;
		string text8 = m13.ToString(p1);
		array[num8] = text8;
		int num9 = 8;
		string text9 = m20.ToString(p1);
		array[num9] = text9;
		int num10 = 9;
		string text10 = m21.ToString(p1);
		array[num10] = text10;
		int num11 = 10;
		string text11 = m22.ToString(p1);
		array[num11] = text11;
		int num12 = 11;
		string text12 = m23.ToString(p1);
		array[num12] = text12;
		int num13 = 12;
		string text13 = m30.ToString(p1);
		array[num13] = text13;
		int num14 = 13;
		string text14 = m31.ToString(p1);
		array[num14] = text14;
		int num15 = 14;
		string text15 = m32.ToString(p1);
		array[num15] = text15;
		int num16 = 15;
		string text16 = m33.ToString(p1);
		array[num16] = text16;
		return string.Format("{0}\t{1}\t{2}\t{3}\n{4}\t{5}\t{6}\t{7}\n{8}\t{9}\t{10}\t{11}\n{12}\t{13}\t{14}\t{15}\n", array);
	}
}
