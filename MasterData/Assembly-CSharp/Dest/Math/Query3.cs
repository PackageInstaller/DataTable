namespace Dest.Math;

internal class Query3 : Query
{
	private static double Zero;

	private Vector3D[] _vertices;

	public Query3(Vector3D[] p1)
	{
		_vertices = p1;
	}

	public int ToPlane(int p1, int p2, int p3, int p4)
	{
		return ToPlane(ref _vertices[p1], p2, p3, p4);
	}

	public int ToPlane(ref Vector3D p1, int p2, int p3, int p4)
	{
		bool flag = Query.Sort(ref p2, ref p3, ref p4);
		Vector3D vector3D = _vertices[p2];
		Vector3D vector3D2 = _vertices[p3];
		Vector3D vector3D3 = _vertices[p4];
		double p5 = p1.x - vector3D.x;
		double p6 = p1.y - vector3D.y;
		double p7 = p1.z - vector3D.z;
		double p8 = vector3D2.x - vector3D.x;
		double p9 = vector3D2.y - vector3D.y;
		double p10 = vector3D2.z - vector3D.z;
		double p11 = vector3D3.x - vector3D.x;
		double p12 = vector3D3.y - vector3D.y;
		double p13 = vector3D3.z - vector3D.z;
		double num = Det3(p5, p6, p7, p8, p9, p10, p11, p12, p13);
		if (!flag)
		{
			num = 0.0 - num;
		}
		if (!(num > Zero))
		{
			if (!(num < Zero))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public int ToTetrahedron(int p1, int p2, int p3, int p4, int p5)
	{
		return ToTetrahedron(ref _vertices[p1], p2, p3, p4, p5);
	}

	public int ToTetrahedron(ref Vector3D p1, int p2, int p3, int p4, int p5)
	{
		int num = ToPlane(ref p1, p3, p4, p5);
		if (num > 0)
		{
			return 1;
		}
		int num2 = ToPlane(ref p1, p2, p4, p5);
		if (num2 < 0)
		{
			return 1;
		}
		int num3 = ToPlane(ref p1, p2, p3, p5);
		if (num3 > 0)
		{
			return 1;
		}
		int num4 = ToPlane(ref p1, p2, p3, p4);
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

	public int ToCircumsphere(int p1, int p2, int p3, int p4, int p5)
	{
		return ToCircumsphere(ref _vertices[p1], p2, p3, p4, p5);
	}

	public int ToCircumsphere(ref Vector3D p1, int p2, int p3, int p4, int p5)
	{
		bool flag = Query.Sort(ref p2, ref p3, ref p4, ref p5);
		Vector3D vector3D = _vertices[p2];
		Vector3D vector3D2 = _vertices[p3];
		Vector3D vector3D3 = _vertices[p4];
		Vector3D vector3D4 = _vertices[p5];
		double num = vector3D.x + p1.x;
		double num2 = vector3D.x - p1.x;
		double num3 = vector3D.y + p1.y;
		double num4 = vector3D.y - p1.y;
		double num5 = vector3D.z + p1.z;
		double num6 = vector3D.z - p1.z;
		double num7 = vector3D2.x + p1.x;
		double num8 = vector3D2.x - p1.x;
		double num9 = vector3D2.y + p1.y;
		double num10 = vector3D2.y - p1.y;
		double num11 = vector3D2.z + p1.z;
		double num12 = vector3D2.z - p1.z;
		double num13 = vector3D3.x + p1.x;
		double num14 = vector3D3.x - p1.x;
		double num15 = vector3D3.y + p1.y;
		double num16 = vector3D3.y - p1.y;
		double num17 = vector3D3.z + p1.z;
		double num18 = vector3D3.z - p1.z;
		double num19 = vector3D4.x + p1.x;
		double num20 = vector3D4.x - p1.x;
		double num21 = vector3D4.y + p1.y;
		double num22 = vector3D4.y - p1.y;
		double num23 = vector3D4.z + p1.z;
		double num24 = vector3D4.z - p1.z;
		double p6 = num * num2 + num3 * num4 + num5 * num6;
		double p7 = num7 * num8 + num9 * num10 + num11 * num12;
		double p8 = num13 * num14 + num15 * num16 + num17 * num18;
		double p9 = num19 * num20 + num21 * num22 + num23 * num24;
		double num25 = Det4(num2, num4, num6, p6, num8, num10, num12, p7, num14, num16, num18, p8, num20, num22, num24, p9);
		if (!flag)
		{
			num25 = 0.0 - num25;
		}
		if (!(num25 > Zero))
		{
			if (!(num25 < Zero))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public double Dot(double p1, double p2, double p3, double p4, double p5, double p6)
	{
		return p1 * p4 + p2 * p5 + p3 * p6;
	}

	public double Det3(double p1, double p2, double p3, double p4, double p5, double p6, double p7, double p8, double p9)
	{
		double num = p5 * p9 - p8 * p6;
		double num2 = p8 * p3 - p2 * p9;
		double num3 = p2 * p6 - p5 * p3;
		return p1 * num + p4 * num2 + p7 * num3;
	}

	public double Det4(double p1, double p2, double p3, double p4, double p5, double p6, double p7, double p8, double p9, double p10, double p11, double p12, double p13, double p14, double p15, double p16)
	{
		double num = p1 * p6 - p5 * p2;
		double num2 = p1 * p10 - p9 * p2;
		double num3 = p1 * p14 - p13 * p2;
		double num4 = p5 * p10 - p9 * p6;
		double num5 = p5 * p14 - p13 * p6;
		double num6 = p9 * p14 - p13 * p10;
		double num7 = p3 * p8 - p7 * p4;
		double num8 = p3 * p12 - p11 * p4;
		double num9 = p3 * p16 - p15 * p4;
		double num10 = p7 * p12 - p11 * p8;
		double num11 = p7 * p16 - p15 * p8;
		double num12 = p11 * p16 - p15 * p12;
		return num * num12 - num2 * num11 + num3 * num10 + num4 * num9 - num5 * num8 + num6 * num7;
	}
}
