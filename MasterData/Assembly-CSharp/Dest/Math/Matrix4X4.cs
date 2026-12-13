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

	public double this[int _1, int _1]
	{
		get
		{
			return this[_1 + _1 * 4];
		}
		set
		{
			this[_1 + _1 * 4] = value;
		}
	}

	public double this[int _1]
	{
		get
		{
			return _1 switch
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
			switch (_1)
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

	public static Matrix4X4 operator *(Matrix4X4 _1, Matrix4X4 _1)
	{
		return new Matrix4X4
		{
			m00 = _1.m00 * _1.m00 + _1.m01 * _1.m10 + _1.m02 * _1.m20 + _1.m03 * _1.m30,
			m01 = _1.m00 * _1.m01 + _1.m01 * _1.m11 + _1.m02 * _1.m21 + _1.m03 * _1.m31,
			m02 = _1.m00 * _1.m02 + _1.m01 * _1.m12 + _1.m02 * _1.m22 + _1.m03 * _1.m32,
			m03 = _1.m00 * _1.m03 + _1.m01 * _1.m13 + _1.m02 * _1.m23 + _1.m03 * _1.m33,
			m10 = _1.m10 * _1.m00 + _1.m11 * _1.m10 + _1.m12 * _1.m20 + _1.m13 * _1.m30,
			m11 = _1.m10 * _1.m01 + _1.m11 * _1.m11 + _1.m12 * _1.m21 + _1.m13 * _1.m31,
			m12 = _1.m10 * _1.m02 + _1.m11 * _1.m12 + _1.m12 * _1.m22 + _1.m13 * _1.m32,
			m13 = _1.m10 * _1.m03 + _1.m11 * _1.m13 + _1.m12 * _1.m23 + _1.m13 * _1.m33,
			m20 = _1.m20 * _1.m00 + _1.m21 * _1.m10 + _1.m22 * _1.m20 + _1.m23 * _1.m30,
			m21 = _1.m20 * _1.m01 + _1.m21 * _1.m11 + _1.m22 * _1.m21 + _1.m23 * _1.m31,
			m22 = _1.m20 * _1.m02 + _1.m21 * _1.m12 + _1.m22 * _1.m22 + _1.m23 * _1.m32,
			m23 = _1.m20 * _1.m03 + _1.m21 * _1.m13 + _1.m22 * _1.m23 + _1.m23 * _1.m33,
			m30 = _1.m30 * _1.m00 + _1.m31 * _1.m10 + _1.m32 * _1.m20 + _1.m33 * _1.m30,
			m31 = _1.m30 * _1.m01 + _1.m31 * _1.m11 + _1.m32 * _1.m21 + _1.m33 * _1.m31,
			m32 = _1.m30 * _1.m02 + _1.m31 * _1.m12 + _1.m32 * _1.m22 + _1.m33 * _1.m32,
			m33 = _1.m30 * _1.m03 + _1.m31 * _1.m13 + _1.m32 * _1.m23 + _1.m33 * _1.m33
		};
	}

	public static Vector4D operator *(Matrix4X4 _1, Vector4D _1)
	{
		Vector4D result = default;
		result.x = _1.m00 * _1.x + _1.m01 * _1.y + _1.m02 * _1.z + _1.m03 * _1.w;
		result.y = _1.m10 * _1.x + _1.m11 * _1.y + _1.m12 * _1.z + _1.m13 * _1.w;
		result.z = _1.m20 * _1.x + _1.m21 * _1.y + _1.m22 * _1.z + _1.m23 * _1.w;
		result.w = _1.m30 * _1.x + _1.m31 * _1.y + _1.m32 * _1.z + _1.m33 * _1.w;
		return result;
	}

	public static bool operator ==(Matrix4X4 _1, Matrix4X4 _1)
	{
		if (_1.GetColumn(0) == _1.GetColumn(0) && _1.GetColumn(1) == _1.GetColumn(1) && _1.GetColumn(2) == _1.GetColumn(2))
		{
			return _1.GetColumn(3) == _1.GetColumn(3);
		}
		return false;
	}

	public static bool operator !=(Matrix4X4 _1, Matrix4X4 _1)
	{
		return !(_1 == _1);
	}

	public override int GetHashCode()
	{
		return GetColumn(0).GetHashCode() ^ (GetColumn(1).GetHashCode() << 2) ^ (GetColumn(2).GetHashCode() >> 2) ^ (GetColumn(3).GetHashCode() >> 1);
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is Matrix4X4 matrix4X))
		{
			return false;
		}
		if (GetColumn(0).Equals(matrix4X.GetColumn(0)) && GetColumn(1).Equals(matrix4X.GetColumn(1)) && GetColumn(2).Equals(matrix4X.GetColumn(2)))
		{
			return GetColumn(3).Equals(matrix4X.GetColumn(3));
		}
		return false;
	}

	public static Matrix4X4 Inverse(Matrix4X4 _1)
	{
		return INTERNAL_CALL_Inverse(ref _1);
	}

	private static Matrix4X4 INTERNAL_CALL_Inverse(ref Matrix4X4 _1)
	{
		Matrix4X4 _2 = default;
		Matrix4X4ex.Inverse(ref _1, out _2);
		return _2;
	}

	public static Matrix4X4 Transpose(Matrix4X4 _1)
	{
		return INTERNAL_CALL_Transpose(ref _1);
	}

	private static Matrix4X4 INTERNAL_CALL_Transpose(ref Matrix4X4 _1)
	{
		return new Matrix4X4
		{
			m00 = _1.m00,
			m01 = _1.m10,
			m02 = _1.m20,
			m03 = _1.m30,
			m10 = _1.m01,
			m11 = _1.m11,
			m12 = _1.m21,
			m13 = _1.m31,
			m20 = _1.m02,
			m21 = _1.m12,
			m22 = _1.m22,
			m23 = _1.m32,
			m30 = _1.m03,
			m31 = _1.m13,
			m32 = _1.m23,
			m33 = _1.m33
		};
	}

	public Vector4D GetColumn(int _1)
	{
		return new Vector4D(this[0, _1], this[1, _1], this[2, _1], this[3, _1]);
	}

	public Vector4D GetRow(int _1)
	{
		return new Vector4D(this[_1, 0], this[_1, 1], this[_1, 2], this[_1, 3]);
	}

	public void SetColumn(int _1, Vector4D _1)
	{
		this[0, _1] = _1.x;
		this[1, _1] = _1.y;
		this[2, _1] = _1.z;
		this[3, _1] = _1.w;
	}

	public void SetRow(int _1, Vector4D _1)
	{
		this[_1, 0] = _1.x;
		this[_1, 1] = _1.y;
		this[_1, 2] = _1.z;
		this[_1, 3] = _1.w;
	}

	public Vector3D MultiplyPoint(Vector3D _1)
	{
		Vector3D result = new Vector3D
		{
			x = m00 * _1.x + m01 * _1.y + m02 * _1.z + m03,
			y = m10 * _1.x + m11 * _1.y + m12 * _1.z + m13,
			z = m20 * _1.x + m21 * _1.y + m22 * _1.z + m23
		};
		double num = 1.0 / (m30 * _1.x + m31 * _1.y + m32 * _1.z + m33);
		result.x *= num;
		result.y *= num;
		result.z *= num;
		return result;
	}

	public Vector3D MultiplyPoint3x4(Vector3D _1)
	{
		return new Vector3D
		{
			x = m00 * _1.x + m01 * _1.y + m02 * _1.z + m03,
			y = m10 * _1.x + m11 * _1.y + m12 * _1.z + m13,
			z = m20 * _1.x + m21 * _1.y + m22 * _1.z + m23
		};
	}

	public Vector3D MultiplyVector(Vector3D _1)
	{
		return new Vector3D
		{
			x = m00 * _1.x + m01 * _1.y + m02 * _1.z,
			y = m10 * _1.x + m11 * _1.y + m12 * _1.z,
			z = m20 * _1.x + m21 * _1.y + m22 * _1.z
		};
	}

	public static Matrix4X4 Scale(Vector3D _1)
	{
		return new Matrix4X4
		{
			m00 = _1.x,
			m01 = 0.0,
			m02 = 0.0,
			m03 = 0.0,
			m10 = 0.0,
			m11 = _1.y,
			m12 = 0.0,
			m13 = 0.0,
			m20 = 0.0,
			m21 = 0.0,
			m22 = _1.z,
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

	public string ToString(string _1)
	{
		object[] array = new object[16];
		int num = 0;
		string text = m00.ToString(_1);
		array[num] = text;
		int num2 = 1;
		string text2 = m01.ToString(_1);
		array[num2] = text2;
		int num3 = 2;
		string text3 = m02.ToString(_1);
		array[num3] = text3;
		int num4 = 3;
		string text4 = m03.ToString(_1);
		array[num4] = text4;
		int num5 = 4;
		string text5 = m10.ToString(_1);
		array[num5] = text5;
		int num6 = 5;
		string text6 = m11.ToString(_1);
		array[num6] = text6;
		int num7 = 6;
		string text7 = m12.ToString(_1);
		array[num7] = text7;
		int num8 = 7;
		string text8 = m13.ToString(_1);
		array[num8] = text8;
		int num9 = 8;
		string text9 = m20.ToString(_1);
		array[num9] = text9;
		int num10 = 9;
		string text10 = m21.ToString(_1);
		array[num10] = text10;
		int num11 = 10;
		string text11 = m22.ToString(_1);
		array[num11] = text11;
		int num12 = 11;
		string text12 = m23.ToString(_1);
		array[num12] = text12;
		int num13 = 12;
		string text13 = m30.ToString(_1);
		array[num13] = text13;
		int num14 = 13;
		string text14 = m31.ToString(_1);
		array[num14] = text14;
		int num15 = 14;
		string text15 = m32.ToString(_1);
		array[num15] = text15;
		int num16 = 15;
		string text16 = m33.ToString(_1);
		array[num16] = text16;
		return string.Format("{0}\t{1}\t{2}\t{3}\n{4}\t{5}\t{6}\t{7}\n{8}\t{9}\t{10}\t{11}\n{12}\t{13}\t{14}\t{15}\n", array);
	}
}
