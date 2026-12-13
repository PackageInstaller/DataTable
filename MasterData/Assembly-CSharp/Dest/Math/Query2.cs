namespace Dest.Math;

internal class Query2 : Query
{
	private static double Zero;

	private Vector2D[] _vertices;

	public Query2(Vector2D[] _1)
	{
		_vertices = _1;
	}

	public int ToLine(int _1, int _1, int _1)
	{
		return ToLine(ref _vertices[_1], _1, _1);
	}

	public int ToLine(ref Vector2D _1, int _1, int _1)
	{
		bool flag = Query.Sort(ref _1, ref _1);
		Vector2D vector2D = _vertices[_1];
		Vector2D vector2D2 = _vertices[_1];
		double num = _1.x - vector2D.x;
		double num2 = _1.y - vector2D.y;
		double num3 = vector2D2.x - vector2D.x;
		double num4 = vector2D2.y - vector2D.y;
		double num5 = Det2(num, num2, num3, num4);
		if (!flag)
		{
			num5 = 0.0 - num5;
		}
		if (!(num5 > Zero))
		{
			if (!(num5 < Zero))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public int ToTriangle(int _1, int _1, int _1, int _1)
	{
		return ToTriangle(ref _vertices[_1], _1, _1, _1);
	}

	public int ToTriangle(ref Vector2D _1, int _1, int _1, int _1)
	{
		int num = ToLine(ref _1, _1, _1);
		if (num > 0)
		{
			return 1;
		}
		int num2 = ToLine(ref _1, _1, _1);
		if (num2 < 0)
		{
			return 1;
		}
		int num3 = ToLine(ref _1, _1, _1);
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

	public int ToCircumcircle(int _1, int _1, int _1, int _1)
	{
		return ToCircumcircle(ref _vertices[_1], _1, _1, _1);
	}

	public int ToCircumcircle(ref Vector2D _1, int _1, int _1, int _1)
	{
		bool flag = Query.Sort(ref _1, ref _1, ref _1);
		Vector2D vector2D = _vertices[_1];
		Vector2D vector2D2 = _vertices[_1];
		Vector2D vector2D3 = _vertices[_1];
		double num = vector2D.x + _1.x;
		double num2 = vector2D.x - _1.x;
		double num3 = vector2D.y + _1.y;
		double num4 = vector2D.y - _1.y;
		double num5 = vector2D2.x + _1.x;
		double num6 = vector2D2.x - _1.x;
		double num7 = vector2D2.y + _1.y;
		double num8 = vector2D2.y - _1.y;
		double num9 = vector2D3.x + _1.x;
		double num10 = vector2D3.x - _1.x;
		double num11 = vector2D3.y + _1.y;
		double num12 = vector2D3.y - _1.y;
		double num13 = num * num2 + num3 * num4;
		double num14 = num5 * num6 + num7 * num8;
		double num15 = num9 * num10 + num11 * num12;
		double num16 = Det3(num2, num4, num13, num6, num8, num14, num10, num12, num15);
		if (!flag)
		{
			num16 = 0.0 - num16;
		}
		if (!(num16 < Zero))
		{
			if (!(num16 > Zero))
			{
				return 0;
			}
			return -1;
		}
		return 1;
	}

	public double Dot(double _1, double _1, double _1, double _1)
	{
		return _1 * _1 + _1 * _1;
	}

	public double Det2(double _1, double _1, double _1, double _1)
	{
		return _1 * _1 - _1 * _1;
	}

	public double Det3(double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1, double _1)
	{
		double num = _1 * _1 - _1 * _1;
		double num2 = _1 * _1 - _1 * _1;
		double num3 = _1 * _1 - _1 * _1;
		return _1 * num + _1 * num2 + _1 * num3;
	}
}
