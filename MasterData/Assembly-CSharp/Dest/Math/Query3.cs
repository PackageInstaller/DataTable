namespace Dest.Math;

internal class Query3 : Query
{
	private static double Zero;

	private Vector3D[] _vertices;

	public Query3(Vector3D[] _1)
	{
		_vertices = _1;
	}

	public int ToPlane(int _1, int _1, int _1, int _1)
	{
		return ToPlane(ref _vertices[_1], _1, _1, _1);
	}

	public int ToPlane(ref Vector3D _1, int _1, int _1, int _1)
	{
		bool flag = Query.Sort(ref _1, ref _1, ref _1);
		Vector3D vector3D = _vertices[_1];
		Vector3D vector3D2 = _vertices[_1];
		Vector3D vector3D3 = _vertices[_1];
		double num = _1.x - vector3D.x;
		double num2 = _1.y - vector3D.y;
		double num3 = _1.z - vector3D.z;
		double num4 = vector3D2.x - vector3D.x;
		double num5 = vector3D2.y - vector3D.y;
		double num6 = vector3D2.z - vector3D.z;
		double num7 = vector3D3.x - vector3D.x;
		double num8 = vector3D3.y - vector3D.y;
		double num9 = vector3D3.z - vector3D.z;
		double num10 = Det3(num, num2, num3, num4, num5, num6, num7, num8, num9);
		if (!flag)
		{
			num10 = 0.0 - num10;
		}
		if (!(num10 > Zero))
		{
			if (!(num10 < Zero))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public int ToTetrahedron(int _1, int _1, int _1, int _1, int _1)
	{
		return ToTetrahedron(ref _vertices[_1], _1, _1, _1, _1);
	}

	public int ToTetrahedron(ref Vector3D _1, int _1, int _1, int _1, int _1)
	{
		int num = ToPlane(ref _1, _1, _1, _1);
		if (num > 0)
		{
			return 1;
		}
		int num2 = ToPlane(ref _1, _1, _1, _1);
		if (num2 < 0)
		{
			return 1;
		}
		int num3 = ToPlane(ref _1, _1, _1, _1);
		if (num3 > 0)
		{
			return 1;
		}
		int num4 = ToPlane(ref _1, _1, _1, _1);
		if (num4 < 0)
		{
			return 1;
		}
		if (num == 0 || num2 == 0 || num3 == 0 || num4 == 0)
		{
			return 0;
		}
		return -1;
	}

	public int ToCircumsphere(int _1, int _1, int _1, int _1, int _1)
	{
		return ToCircumsphere(ref _vertices[_1], _1, _1, _1, _1);
	}

	public int ToCircumsphere(ref Vector3D _1, int _1, int _1, int _1, int _1)
	{
		bool flag = Query.Sort(ref _1, ref _1, ref _1, ref _1);
		Vector3D vector3D = _vertices[_1];
		Vector3D vector3D2 = _vertices[_1];
		Vector3D vector3D3 = _vertices[_1];
		Vector3D vector3D4 = _vertices[_1];
		double num = vector3D.x + _1.x;
		double num2 = vector3D.x - _1.x;
		double num3 = vector3D.y + _1.y;
		double num4 = vector3D.y - _1.y;
		double num5 = vector3D.z + _1.z;
		double num6 = vector3D.z - _1.z;
		double num7 = vector3D2.x + _1.x;
		double num8 = vector3D2.x - _1.x;
		double num9 = vector3D2.y + _1.y;
		double num10 = vector3D2.y - _1.y;
		double num11 = vector3D2.z + _1.z;
		double num12 = vector3D2.z - _1.z;
		double num13 = vector3D3.x + _1.x;
		double num14 = vector3D3.x - _1.x;
		double num15 = vector3D3.y + _1.y;
		double num16 = vector3D3.y - _1.y;
		double num17 = vector3D3.z + _1.z;
		double num18 = vector3D3.z - _1.z;
		double num19 = vector3D4.x + _1.x;
		double num20 = vector3D4.x - _1.x;
		double num21 = vector3D4.y + _1.y;
		double num22 = vector3D4.y - _1.y;
		double num23 = vector3D4.z + _1.z;
		double num24 = vector3D4.z - _1.z;
		double num25 = num * num2 + num3 * num4 + num5 * num6;
		double num26 = num7 * num8 + num9 * num10 + num11 * num12;
		double num27 = num13 * num14 + num15 * num16 + num17 * num18;
		double num28 = num19 * num20 + num21 * num22 + num23 * num24;
		double num29 = Det4(num2, num4, num6, num25, num8, num10, num12, num26, num14, num16, num18, num27, num20, num22, num24, num28);
		if (!flag)
		{
			num29 = 0.0 - num29;
		}
		if (!(num29 > Zero))
		{
			if (!(num29 < Zero))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public double Dot(double _1, double _1, double _1, double _1, double _1, double _1)
	{
		return _1 * _1 + _1 * _1 + _1 * _1;
	}

	public double Det3(double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1)
	{
		double num = _1 * _1 - _1 * _1;
		double num2 = _1 * _1 - _1 * _1;
		double num3 = _1 * _1 - _1 * _1;
		return _1 * num + _1 * num2 + _1 * num3;
	}

	public double Det4(double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1)
	{
		double num = _1 * _1 - _1 * _1;
		double num2 = _1 * _1 - _1 * _1;
		double num3 = _1 * _1 - _1 * _1;
		double num4 = _1 * _1 - _1 * _1;
		double num5 = _1 * _1 - _1 * _1;
		double num6 = _1 * _1 - _1 * _1;
		double num7 = _1 * _1 - _1 * _1;
		double num8 = _1 * _1 - _1 * _1;
		double num9 = _1 * _1 - _1 * _1;
		double num10 = _1 * _1 - _1 * _1;
		double num11 = _1 * _1 - _1 * _1;
		double num12 = _1 * _1 - _1 * _1;
		return num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
	}
}
