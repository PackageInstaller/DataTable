using System;
using System.Collections.Generic;

namespace Dest.Math;

public struct Sphere3
{
	private const double _4div3mulPi = 4.1887903296220665;

	public Vector3D Center;

	public double Radius;

	public Sphere3(ref Vector3D p1, double p2)
	{
		Center = p1;
		Radius = p2;
	}

	public Sphere3(Vector3D p1, double p2)
	{
		Center = p1;
		Radius = p2;
	}

	public static Sphere3 CreateFromPointsAAB(IEnumerable<Vector3D> p1)
	{
		IEnumerator<Vector3D> enumerator = p1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		AAB3.CreateFromPoints(p1).CalcCenterExtents(out var p2, out var p3);
		Sphere3 result = default;
		result.Center = p2;
		result.Radius = p3.magnitude;
		return result;
	}

	public static Sphere3 CreateFromPointsAAB(IList<Vector3D> p1)
	{
		if (p1.Count == 0)
		{
			return default;
		}
		AAB3.CreateFromPoints(p1).CalcCenterExtents(out var p2, out var p3);
		Sphere3 result = default;
		result.Center = p2;
		result.Radius = p3.magnitude;
		return result;
	}

	public static Sphere3 CreateFromPointsAverage(IEnumerable<Vector3D> p1)
	{
		IEnumerator<Vector3D> enumerator = p1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		Vector3D current = enumerator.Current;
		int num = 1;
		while (enumerator.MoveNext())
		{
			current += enumerator.Current;
			num++;
		}
		current /= (double)num;
		double num2 = 0.0;
		foreach (Vector3D item in p1)
		{
			double sqrMagnitude = (item - current).sqrMagnitude;
			if (sqrMagnitude > num2)
			{
				num2 = sqrMagnitude;
			}
		}
		Sphere3 result = default;
		result.Center = current;
		result.Radius = System.Math.Sqrt(num2);
		return result;
	}

	public static Sphere3 CreateFromPointsAverage(IList<Vector3D> p1)
	{
		int count = p1.Count;
		if (count == 0)
		{
			return default;
		}
		Vector3D vector3D = p1.get_Item(0);
		for (int i = 1; i < count; i++)
		{
			vector3D += p1.get_Item(i);
		}
		vector3D /= (double)count;
		double num = 0.0;
		for (int j = 0; j < count; j++)
		{
			double sqrMagnitude = (p1.get_Item(j) - vector3D).sqrMagnitude;
			if (sqrMagnitude > num)
			{
				num = sqrMagnitude;
			}
		}
		Sphere3 result = default;
		result.Center = vector3D;
		result.Radius = System.Math.Sqrt(num);
		return result;
	}

	public static bool CreateCircumscribed(Vector3D p1, Vector3D p2, Vector3D p3, Vector3D p4, out Sphere3 p5)
	{
		Vector3D vector3D = p2 - p1;
		Vector3D vector3D2 = p3 - p1;
		Vector3D vector3D3 = p4 - p1;
		double[,] p6 = new double[3, 3]
		{
			{ vector3D.x, vector3D.y, vector3D.z },
			{ vector3D2.x, vector3D2.y, vector3D2.z },
			{ vector3D3.x, vector3D3.y, vector3D3.z }
		};
		double[] p7 = new double[3]
		{
			0.5 * vector3D.sqrMagnitude,
			0.5 * vector3D2.sqrMagnitude,
			0.5 * vector3D3.sqrMagnitude
		};
		if (LinearSystem.Solve3(p6, p7, out Vector3D p8, 1E-05))
		{
			p5.Center = p1 + p8;
			p5.Radius = p8.magnitude;
			return true;
		}
		p5 = default;
		return false;
	}

	public static bool CreateInscribed(Vector3D p1, Vector3D p2, Vector3D p3, Vector3D p4, out Sphere3 p5)
	{
		Vector3D vector3D = p2 - p1;
		Vector3D vector3D2 = p3 - p1;
		Vector3D vector3D3 = p4 - p1;
		Vector3D p6 = p3 - p2;
		Vector3D p7 = (p4 - p2).Cross(p6);
		Vector3D p8 = vector3D2.Cross(vector3D3);
		Vector3D p9 = vector3D3.Cross(vector3D);
		Vector3D p10 = vector3D.Cross(vector3D2);
		if (System.Math.Abs(Vector3Dex.Normalize(ref p7)) < 1E-05)
		{
			p5 = default;
			return false;
		}
		if (System.Math.Abs(Vector3Dex.Normalize(ref p8)) < 1E-05)
		{
			p5 = default;
			return false;
		}
		if (System.Math.Abs(Vector3Dex.Normalize(ref p9)) < 1E-05)
		{
			p5 = default;
			return false;
		}
		if (System.Math.Abs(Vector3Dex.Normalize(ref p10)) < 1E-05)
		{
			p5 = default;
			return false;
		}
		double[,] p11 = new double[3, 3]
		{
			{
				p8.x - p7.x,
				p8.y - p7.y,
				p8.z - p7.z
			},
			{
				p9.x - p7.x,
				p9.y - p7.y,
				p9.z - p7.z
			},
			{
				p10.x - p7.x,
				p10.y - p7.y,
				p10.z - p7.z
			}
		};
		double[] p12 = new double[3]
		{
			0.0,
			0.0,
			0.0 - p10.Dot(vector3D3)
		};
		if (LinearSystem.Solve3(p11, p12, out Vector3D p13, 1E-05))
		{
			p5.Center = p4 + p13;
			p5.Radius = System.Math.Abs(p7.Dot(p13));
			return true;
		}
		p5 = default;
		return false;
	}

	public double CalcArea()
	{
		return System.Math.PI * 4.0 * Radius * Radius;
	}

	public double CalcVolume()
	{
		return 4.1887903296220665 * Radius * Radius * Radius;
	}

	public Vector3D Eval(double p1, double p2)
	{
		double num = System.Math.Sin(p2);
		return new Vector3D(Center.x + Radius * System.Math.Cos(p1) * num, Center.y + Radius * System.Math.Sin(p1) * num, Center.z + Radius * System.Math.Cos(p2));
	}

	public double DistanceTo(Vector3D p1)
	{
		return Distance.Point3Sphere3(ref p1, ref this);
	}

	public Vector3D Project(Vector3D p1)
	{
		Distance.SqrPoint3Sphere3(ref p1, ref this, out var p2);
		return p2;
	}

	public bool Contains(ref Vector3D p1)
	{
		return (p1 - Center).sqrMagnitude <= Radius * Radius;
	}

	public bool Contains(Vector3D p1)
	{
		return (p1 - Center).sqrMagnitude <= Radius * Radius;
	}

	public void Include(ref Sphere3 p1)
	{
		Vector3D vector3D = p1.Center - Center;
		double sqrMagnitude = vector3D.sqrMagnitude;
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
			Center += num3 * vector3D;
		}
		Radius = 0.5 * (num2 + Radius + p1.Radius);
	}

	public void Include(Sphere3 p1)
	{
		Include(ref p1);
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Radius: {Radius.ToString()}]";
	}
}
