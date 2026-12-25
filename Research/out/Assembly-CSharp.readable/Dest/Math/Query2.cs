namespace Dest.Math;

internal class Query2 : Query
{
	private static double Zero;

	private Vector2D[] _vertices;

	public Query2(Vector2D[] p1)
	{
		_vertices = p1;
	}

	public int ToLine(int p1, int p2, int p3)
	{
		return ToLine(ref _vertices[p1], p2, p3);
	}

	public int ToLine(ref Vector2D p1, int p2, int p3)
	{
		bool flag = Query.Sort(ref p2, ref p3);
		Vector2D vector2D = _vertices[p2];
		Vector2D vector2D2 = _vertices[p3];
		double p4 = p1.x - vector2D.x;
		double p5 = p1.y - vector2D.y;
		double p6 = vector2D2.x - vector2D.x;
		double p7 = vector2D2.y - vector2D.y;
		double num = Det2(p4, p5, p6, p7);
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

	public int ToTriangle(int p1, int p2, int p3, int p4)
	{
		return ToTriangle(ref _vertices[p1], p2, p3, p4);
	}

	public int ToTriangle(ref Vector2D p1, int p2, int p3, int p4)
	{
		int num = ToLine(ref p1, p3, p4);
		if (num > 0)
		{
			return 1;
		}
		int num2 = ToLine(ref p1, p2, p4);
		if (num2 < 0)
		{
			return 1;
		}
		int num3 = ToLine(ref p1, p2, p3);
		if (num3 > 0)
		{
			return 1;
		}
		if (num == 0 || num2 == 0 || num3 == 0)
		{
			return 0;
		}
		return -1;
	}

	public int ToCircumcircle(int p1, int p2, int p3, int p4)
	{
		return ToCircumcircle(ref _vertices[p1], p2, p3, p4);
	}

	public int ToCircumcircle(ref Vector2D p1, int p2, int p3, int p4)
	{
		bool flag = Query.Sort(ref p2, ref p3, ref p4);
		Vector2D vector2D = _vertices[p2];
		Vector2D vector2D2 = _vertices[p3];
		Vector2D vector2D3 = _vertices[p4];
		double num = vector2D.x + p1.x;
		double num2 = vector2D.x - p1.x;
		double num3 = vector2D.y + p1.y;
		double num4 = vector2D.y - p1.y;
		double num5 = vector2D2.x + p1.x;
		double num6 = vector2D2.x - p1.x;
		double num7 = vector2D2.y + p1.y;
		double num8 = vector2D2.y - p1.y;
		double num9 = vector2D3.x + p1.x;
		double num10 = vector2D3.x - p1.x;
		double num11 = vector2D3.y + p1.y;
		double num12 = vector2D3.y - p1.y;
		double p5 = num * num2 + num3 * num4;
		double p6 = num5 * num6 + num7 * num8;
		double p7 = num9 * num10 + num11 * num12;
		double num13 = Det3(num2, num4, p5, num6, num8, p6, num10, num12, p7);
		if (!flag)
		{
			num13 = 0.0 - num13;
		}
		if (!(num13 < Zero))
		{
			if (!(num13 > Zero))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public double Dot(double p1, double p2, double p3, double p4)
	{
		return p1 * p3 + p2 * p4;
	}

	public double Det2(double p1, double p2, double p3, double p4)
	{
		return p1 * p4 - p3 * p2;
	}

	public double Det3(double p1, double p2, double p3, double p4, double p5, double p6, double p7, double p8, double p9)
	{
		double num = p5 * p9 - p8 * p6;
		double num2 = p8 * p3 - p2 * p9;
		double num3 = p2 * p6 - p5 * p3;
		return p1 * num + p4 * num2 + p7 * num3;
	}
}
