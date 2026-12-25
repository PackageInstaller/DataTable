using System.Collections.Generic;

namespace Dest.Math;

public struct AAB2
{
	public Vector2D Min;

	public Vector2D Max;

	public AAB2(ref Vector2D p1, ref Vector2D p2)
	{
		Min = p1;
		Max = p2;
	}

	public AAB2(Vector2D p1, Vector2D p2)
	{
		Min = p1;
		Max = p2;
	}

	public AAB2(double p1, double p2, double p3, double p4)
	{
		Min = new Vector2D(p1, p3);
		Max = new Vector2D(p2, p4);
	}

	public static AAB2 CreateFromPoint(ref Vector2D p1)
	{
		AAB2 result = default;
		result.Min = p1;
		result.Max = p1;
		return result;
	}

	public static AAB2 CreateFromPoint(Vector2D p1)
	{
		AAB2 result = default;
		result.Min = p1;
		result.Max = p1;
		return result;
	}

	public static AAB2 CreateFromTwoPoints(ref Vector2D p1, ref Vector2D p2)
	{
		AAB2 result = default;
		if (p1.x < p2.x)
		{
			result.Min.x = p1.x;
			result.Max.x = p2.x;
		}
		else
		{
			result.Min.x = p2.x;
			result.Max.x = p1.x;
		}
		if (p1.y < p2.y)
		{
			result.Min.y = p1.y;
			result.Max.y = p2.y;
		}
		else
		{
			result.Min.y = p2.y;
			result.Max.y = p1.y;
		}
		return result;
	}

	public static AAB2 CreateFromTwoPoints(Vector2D p1, Vector2D p2)
	{
		return CreateFromTwoPoints(ref p1, ref p2);
	}

	public static AAB2 CreateFromPoints(IEnumerable<Vector2D> p1)
	{
		IEnumerator<Vector2D> enumerator = p1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		AAB2 result = CreateFromPoint(enumerator.Current);
		while (enumerator.MoveNext())
		{
			result.Include(enumerator.Current);
		}
		return result;
	}

	public static AAB2 CreateFromPoints(IList<Vector2D> p1)
	{
		int count = p1.Count;
		if (count > 0)
		{
			AAB2 result = CreateFromPoint(p1.get_Item(0));
			for (int i = 1; i < count; i++)
			{
				result.Include(p1.get_Item(i));
			}
			return result;
		}
		return default;
	}

	public static AAB2 CreateFromPoints(Vector2D[] p1)
	{
		int num = p1.Length;
		if (num > 0)
		{
			AAB2 result = CreateFromPoint(ref p1[0]);
			for (int i = 1; i < num; i++)
			{
				result.Include(ref p1[i]);
			}
			return result;
		}
		return default;
	}

	public void CalcCenterExtents(out Vector2D p1, out Vector2D p2)
	{
		p1 = new Vector2D(0.5 * (Max.x + Min.x), 0.5 * (Max.y + Min.y));
		p2 = new Vector2D(0.5 * (Max.x - Min.x), 0.5 * (Max.y - Min.y));
	}

	public void CalcVertices(out Vector2D p1, out Vector2D p2, out Vector2D p3, out Vector2D p4)
	{
		p1 = Min;
		p2 = new Vector2D(Max.x, Min.y);
		p3 = Max;
		p4 = new Vector2D(Min.x, Max.y);
	}

	public Vector2D[] CalcVertices()
	{
		return new Vector2D[4]
		{
			Min,
			new Vector2D(Max.x, Min.y),
			Max,
			new Vector2D(Min.x, Max.y)
		};
	}

	public void CalcVertices(Vector2D[] p1)
	{
		p1[0] = Min;
		p1[1] = new Vector2D(Max.x, Min.y);
		p1[2] = Max;
		p1[3] = new Vector2D(Min.x, Max.y);
	}

	public double CalcArea()
	{
		return (Max.x - Min.x) * (Max.y - Min.y);
	}

	public double DistanceTo(Vector2D p1)
	{
		return Distance.Point2AAB2(ref p1, ref this);
	}

	public Vector2D Project(Vector2D p1)
	{
		Distance.SqrPoint2AAB2(ref p1, ref this, out var p2);
		return p2;
	}

	public bool Contains(ref Vector2D p1)
	{
		if (p1.x < Min.x)
		{
			return false;
		}
		if (p1.x > Max.x)
		{
			return false;
		}
		if (p1.y < Min.y)
		{
			return false;
		}
		if (p1.y > Max.y)
		{
			return false;
		}
		return true;
	}

	public bool Contains(Vector2D p1)
	{
		if (p1.x < Min.x)
		{
			return false;
		}
		if (p1.x > Max.x)
		{
			return false;
		}
		if (p1.y < Min.y)
		{
			return false;
		}
		if (p1.y > Max.y)
		{
			return false;
		}
		return true;
	}

	public void Include(ref Vector2D p1)
	{
		if (p1.x < Min.x)
		{
			Min.x = p1.x;
		}
		else if (p1.x > Max.x)
		{
			Max.x = p1.x;
		}
		if (p1.y < Min.y)
		{
			Min.y = p1.y;
		}
		else if (p1.y > Max.y)
		{
			Max.y = p1.y;
		}
	}

	public void Include(Vector2D p1)
	{
		if (p1.x < Min.x)
		{
			Min.x = p1.x;
		}
		else if (p1.x > Max.x)
		{
			Max.x = p1.x;
		}
		if (p1.y < Min.y)
		{
			Min.y = p1.y;
		}
		else if (p1.y > Max.y)
		{
			Max.y = p1.y;
		}
	}

	public void Include(ref AAB2 p1)
	{
		Include(ref p1.Min);
		Include(ref p1.Max);
	}

	public void Include(AAB2 p1)
	{
		Include(ref p1.Min);
		Include(ref p1.Max);
	}

	public override string ToString()
	{
		return $"[Min: {Min.ToStringEx()} Max: {Max.ToStringEx()}]";
	}
}
