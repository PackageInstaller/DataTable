using System;
using System.Collections.Generic;

namespace Dest.Math;

public struct Circle2
{
	public Vector2D Center;

	public double Radius;

	public Circle2(ref Vector2D p1, double p2)
	{
		Center = p1;
		Radius = p2;
	}

	public Circle2(Vector2D p1, double p2)
	{
		Center = p1;
		Radius = p2;
	}

	public static Circle2 CreateFromPointsAAB(IEnumerable<Vector2D> p1)
	{
		IEnumerator<Vector2D> enumerator = p1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		AAB2.CreateFromPoints(p1).CalcCenterExtents(out var p2, out var p3);
		Circle2 result = default;
		result.Center = p2;
		result.Radius = p3.magnitude;
		return result;
	}

	public static Circle2 CreateFromPointsAAB(IList<Vector2D> p1)
	{
		if (p1.Count == 0)
		{
			return default;
		}
		AAB2.CreateFromPoints(p1).CalcCenterExtents(out var p2, out var p3);
		Circle2 result = default;
		result.Center = p2;
		result.Radius = p3.magnitude;
		return result;
	}

	public static Circle2 CreateFromPointsAverage(IEnumerable<Vector2D> p1)
	{
		IEnumerator<Vector2D> enumerator = p1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		Vector2D current = enumerator.Current;
		int num = 1;
		while (enumerator.MoveNext())
		{
			current += enumerator.Current;
			num++;
		}
		current /= (double)num;
		double num2 = 0.0;
		foreach (Vector2D item in p1)
		{
			double sqrMagnitude = (item - current).sqrMagnitude;
			if (sqrMagnitude > num2)
			{
				num2 = sqrMagnitude;
			}
		}
		Circle2 result = default;
		result.Center = current;
		result.Radius = System.Math.Sqrt(num2);
		return result;
	}

	public static Circle2 CreateFromPointsAverage(IList<Vector2D> p1)
	{
		int count = p1.Count;
		if (count == 0)
		{
			return default;
		}
		Vector2D vector2D = p1.get_Item(0);
		for (int i = 1; i < count; i++)
		{
			vector2D += p1.get_Item(i);
		}
		vector2D /= (double)count;
		double num = 0.0;
		for (int j = 0; j < count; j++)
		{
			double sqrMagnitude = (p1.get_Item(j) - vector2D).sqrMagnitude;
			if (sqrMagnitude > num)
			{
				num = sqrMagnitude;
			}
		}
		Circle2 result = default;
		result.Center = vector2D;
		result.Radius = System.Math.Sqrt(num);
		return result;
	}

	public static bool CreateCircumscribed(Vector2D p1, Vector2D p2, Vector2D p3, out Circle2 p4)
	{
		Vector2D vector2D = p2 - p1;
		Vector2D vector2D2 = p3 - p1;
		double[,] p5 = new double[2, 2]
		{
			{ vector2D.x, vector2D.y },
			{ vector2D2.x, vector2D2.y }
		};
		double[] p6 = new double[2]
		{
			0.5 * vector2D.sqrMagnitude,
			0.5 * vector2D2.sqrMagnitude
		};
		if (LinearSystem.Solve2(p5, p6, out Vector2D p7, 1E-05))
		{
			p4.Center = p1 + p7;
			p4.Radius = p7.magnitude;
			return true;
		}
		p4 = default;
		return false;
	}

	public static bool CreateInscribed(Vector2D p1, Vector2D p2, Vector2D p3, out Circle2 p4)
	{
		Vector2D p5 = p2 - p1;
		Vector2D p6 = p3 - p1;
		Vector2D vector2D = p3 - p2;
		double magnitude = p5.magnitude;
		double magnitude2 = p6.magnitude;
		double magnitude3 = vector2D.magnitude;
		double num = magnitude + magnitude2 + magnitude3;
		if (num > 1E-05)
		{
			double num2 = 1.0 / num;
			magnitude *= num2;
			magnitude2 *= num2;
			magnitude3 *= num2;
			p4.Center = magnitude3 * p1 + magnitude2 * p2 + magnitude * p3;
			p4.Radius = num2 * System.Math.Abs(p5.DotPerp(p6));
			if (p4.Radius > 1E-05)
			{
				return true;
			}
		}
		p4 = default;
		return false;
	}

	public double CalcPerimeter()
	{
		return System.Math.PI * 2.0 * Radius;
	}

	public double CalcArea()
	{
		return System.Math.PI * Radius * Radius;
	}

	public Vector2D Eval(double p1)
	{
		return new Vector2D(Center.x + Radius * System.Math.Cos(p1), Center.y + Radius * System.Math.Sin(p1));
	}

	public Vector2D Eval(double p1, double p2)
	{
		return new Vector2D(Center.x + p2 * System.Math.Cos(p1), Center.y + p2 * System.Math.Sin(p1));
	}

	public double DistanceTo(Vector2D p1)
	{
		return Distance.Point2Circle2(ref p1, ref this);
	}

	public Vector2D Project(Vector2D p1)
	{
		Distance.SqrPoint2Circle2(ref p1, ref this, out var p2);
		return p2;
	}

	public bool Contains(ref Vector2D p1)
	{
		return (p1 - Center).sqrMagnitude <= Radius * Radius;
	}

	public bool Contains(Vector2D p1)
	{
		return (p1 - Center).sqrMagnitude <= Radius * Radius;
	}

	public void Include(ref Circle2 p1)
	{
		Vector2D vector2D = p1.Center - Center;
		double sqrMagnitude = vector2D.sqrMagnitude;
		double num = p1.Radius - Radius;
		if (num * num >= sqrMagnitude)
		{
			if (num >= 0.0)
			{
				this = p1;
			}
			return;
		}
		double num2 = System.Math.Sqrt(sqrMagnitude);
		if (num2 > 1E-05)
		{
			double num3 = (num2 + num) / (2.0 * num2);
			Center += num3 * vector2D;
		}
		Radius = 0.5 * (num2 + Radius + p1.Radius);
	}

	public void Include(Circle2 p1)
	{
		Include(ref p1);
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Radius: {Radius.ToString()}]";
	}
}
