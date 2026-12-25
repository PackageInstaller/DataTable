using System.Collections.Generic;

namespace Dest.Math;

public struct AAB3
{
	public Vector3D Min;

	public Vector3D Max;

	public AAB3(ref Vector3D p1, ref Vector3D p2)
	{
		Min = p1;
		Max = p2;
	}

	public AAB3(Vector3D p1, Vector3D p2)
	{
		Min = p1;
		Max = p2;
	}

	public AAB3(double p1, double p2, double p3, double p4, double p5, double p6)
	{
		Min = new Vector3D(p1, p3, p5);
		Max = new Vector3D(p2, p4, p6);
	}

	public static AAB3 CreateFromPoint(ref Vector3D p1)
	{
		AAB3 result = default;
		result.Min = p1;
		result.Max = p1;
		return result;
	}

	public static AAB3 CreateFromPoint(Vector3D p1)
	{
		AAB3 result = default;
		result.Min = p1;
		result.Max = p1;
		return result;
	}

	public static AAB3 CreateFromTwoPoints(ref Vector3D p1, ref Vector3D p2)
	{
		AAB3 result = default;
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
		if (p1.z < p2.z)
		{
			result.Min.z = p1.z;
			result.Max.z = p2.z;
		}
		else
		{
			result.Min.z = p2.z;
			result.Max.z = p1.z;
		}
		return result;
	}

	public static AAB3 CreateFromTwoPoints(Vector3D p1, Vector3D p2)
	{
		return CreateFromTwoPoints(ref p1, ref p2);
	}

	public static AAB3 CreateFromPoints(IEnumerable<Vector3D> p1)
	{
		IEnumerator<Vector3D> enumerator = p1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		AAB3 result = CreateFromPoint(enumerator.Current);
		while (enumerator.MoveNext())
		{
			result.Include(enumerator.Current);
		}
		return result;
	}

	public static AAB3 CreateFromPoints(IList<Vector3D> p1)
	{
		int count = p1.Count;
		if (count > 0)
		{
			AAB3 result = CreateFromPoint(p1.get_Item(0));
			for (int i = 1; i < count; i++)
			{
				result.Include(p1.get_Item(i));
			}
			return result;
		}
		return default;
	}

	public static AAB3 CreateFromPoints(Vector3D[] p1)
	{
		int num = p1.Length;
		if (num > 0)
		{
			AAB3 result = CreateFromPoint(ref p1[0]);
			for (int i = 1; i < num; i++)
			{
				result.Include(ref p1[i]);
			}
			return result;
		}
		return default;
	}

	public void CalcCenterExtents(out Vector3D p1, out Vector3D p2)
	{
		p1 = default;
		p1.x = 0.5 * (Max.x + Min.x);
		p1.y = 0.5 * (Max.y + Min.y);
		p1.z = 0.5 * (Max.z + Min.z);
		p2 = default;
		p2.x = 0.5 * (Max.x - Min.x);
		p2.y = 0.5 * (Max.y - Min.y);
		p2.z = 0.5 * (Max.z - Min.z);
	}

	public void CalcVertices(out Vector3D p1, out Vector3D p2, out Vector3D p3, out Vector3D p4, out Vector3D p5, out Vector3D p6, out Vector3D p7, out Vector3D p8)
	{
		p1 = Min;
		p2 = new Vector3D(Max.x, Min.y, Min.z);
		p3 = new Vector3D(Max.x, Max.y, Min.z);
		p4 = new Vector3D(Min.x, Max.y, Min.z);
		p5 = new Vector3D(Min.x, Min.y, Max.z);
		p6 = new Vector3D(Max.x, Min.y, Max.z);
		p7 = Max;
		p8 = new Vector3D(Min.x, Max.y, Max.z);
	}

	public Vector3D[] CalcVertices()
	{
		return new Vector3D[8]
		{
			Min,
			new Vector3D(Max.x, Min.y, Min.z),
			new Vector3D(Max.x, Max.y, Min.z),
			new Vector3D(Min.x, Max.y, Min.z),
			new Vector3D(Min.x, Min.y, Max.z),
			new Vector3D(Max.x, Min.y, Max.z),
			Max,
			new Vector3D(Min.x, Max.y, Max.z)
		};
	}

	public void CalcVertices(Vector3D[] p1)
	{
		p1[0] = Min;
		p1[1] = new Vector3D(Max.x, Min.y, Min.z);
		p1[2] = new Vector3D(Max.x, Max.y, Min.z);
		p1[3] = new Vector3D(Min.x, Max.y, Min.z);
		p1[4] = new Vector3D(Min.x, Min.y, Max.z);
		p1[5] = new Vector3D(Max.x, Min.y, Max.z);
		p1[6] = Max;
		p1[7] = new Vector3D(Min.x, Max.y, Max.z);
	}

	public double CalcVolume()
	{
		return (Max.x - Min.x) * (Max.y - Min.y) * (Max.z - Min.z);
	}

	public double DistanceTo(Vector3D p1)
	{
		return Distance.Point3AAB3(ref p1, ref this);
	}

	public Vector3D Project(Vector3D p1)
	{
		Distance.SqrPoint3AAB3(ref p1, ref this, out var p2);
		return p2;
	}

	public bool Contains(ref Vector3D p1)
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
		if (p1.z < Min.z)
		{
			return false;
		}
		if (p1.z > Max.z)
		{
			return false;
		}
		return true;
	}

	public bool Contains(Vector3D p1)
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
		if (p1.z < Min.z)
		{
			return false;
		}
		if (p1.z > Max.z)
		{
			return false;
		}
		return true;
	}

	public void Include(ref Vector3D p1)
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
		if (p1.z < Min.z)
		{
			Min.z = p1.z;
		}
		else if (p1.z > Max.z)
		{
			Max.z = p1.z;
		}
	}

	public void Include(Vector3D p1)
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
		if (p1.z < Min.z)
		{
			Min.z = p1.z;
		}
		else if (p1.z > Max.z)
		{
			Max.z = p1.z;
		}
	}

	public void Include(ref AAB3 p1)
	{
		Include(ref p1.Min);
		Include(ref p1.Max);
	}

	public void Include(AAB3 p1)
	{
		Include(ref p1.Min);
		Include(ref p1.Max);
	}

	public override string ToString()
	{
		return $"[Min: {Min.ToStringEx()} Max: {Max.ToStringEx()}]";
	}
}
