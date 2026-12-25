using System.Collections.Generic;

namespace Dest.Math;

public struct Box2
{
	public Vector2D Center;

	public Vector2D Axis0;

	public Vector2D Axis1;

	public Vector2D Extents;

	public Box2(ref Vector2D p1, ref Vector2D p2, ref Vector2D p3, ref Vector2D p4)
	{
		Center = p1;
		Axis0 = p2;
		Axis1 = p3;
		Extents = p4;
	}

	public Box2(Vector2D p1, Vector2D p2, Vector2D p3, Vector2D p4)
	{
		Center = p1;
		Axis0 = p2;
		Axis1 = p3;
		Extents = p4;
	}

	public Box2(ref AAB2 p1)
	{
		p1.CalcCenterExtents(out Center, out Extents);
		Axis0 = Vector2Dex.UnitX;
		Axis1 = Vector2Dex.UnitY;
	}

	public Box2(AAB2 p1)
	{
		p1.CalcCenterExtents(out Center, out Extents);
		Axis0 = Vector2Dex.UnitX;
		Axis1 = Vector2Dex.UnitY;
	}

	public static Box2 CreateFromPoints(IList<Vector2D> p1)
	{
		int count = p1.Count;
		if (count == 0)
		{
			return default;
		}
		Box2 result = Approximation.GaussPointsFit2(p1);
		Vector2D p2 = p1.get_Item(0) - result.Center;
		Vector2D vector2D = new Vector2D(p2.Dot(result.Axis0), p2.Dot(result.Axis1));
		Vector2D vector2D2 = vector2D;
		for (int i = 1; i < count; i++)
		{
			p2 = p1.get_Item(i) - result.Center;
			for (int j = 0; j < 2; j++)
			{
				double num = p2.Dot(result.GetAxis(j));
				if (num < vector2D[j])
				{
					vector2D[j] = num;
				}
				else if (num > vector2D2[j])
				{
					vector2D2[j] = num;
				}
			}
		}
		result.Center += 0.5 * (vector2D[0] + vector2D2[0]) * result.Axis0 + 0.5 * (vector2D[1] + vector2D2[1]) * result.Axis1;
		result.Extents.x = 0.5 * (vector2D2[0] - vector2D[0]);
		result.Extents.y = 0.5 * (vector2D2[1] - vector2D[1]);
		return result;
	}

	public Vector2D GetAxis(int p1)
	{
		return p1 switch
		{
			0 => Axis0, 
			1 => Axis1, 
			_ => Vector2Dex.Zero, 
		};
	}

	public void CalcVertices(out Vector2D p1, out Vector2D p2, out Vector2D p3, out Vector2D p4)
	{
		Vector2D vector2D = Axis0 * Extents.x;
		Vector2D vector2D2 = Axis1 * Extents.y;
		p1 = Center - vector2D - vector2D2;
		p2 = Center + vector2D - vector2D2;
		p3 = Center + vector2D + vector2D2;
		p4 = Center - vector2D + vector2D2;
	}

	public Vector2D[] CalcVertices()
	{
		Vector2D vector2D = Axis0 * Extents.x;
		Vector2D vector2D2 = Axis1 * Extents.y;
		return new Vector2D[4]
		{
			Center - vector2D - vector2D2,
			Center + vector2D - vector2D2,
			Center + vector2D + vector2D2,
			Center - vector2D + vector2D2
		};
	}

	public void CalcVertices(Vector2D[] p1)
	{
		Vector2D vector2D = Axis0 * Extents.x;
		Vector2D vector2D2 = Axis1 * Extents.y;
		p1[0] = Center - vector2D - vector2D2;
		p1[1] = Center + vector2D - vector2D2;
		p1[2] = Center + vector2D + vector2D2;
		p1[3] = Center - vector2D + vector2D2;
	}

	public double CalcArea()
	{
		return 4.0 * Extents.x * Extents.y;
	}

	public double DistanceTo(Vector2D p1)
	{
		return Distance.Point2Box2(ref p1, ref this);
	}

	public Vector2D Project(Vector2D p1)
	{
		Distance.SqrPoint2Box2(ref p1, ref this, out var p2);
		return p2;
	}

	public bool Contains(ref Vector2D p1)
	{
		Vector2D p2 = new Vector2D(p1.x - Center.x, p1.y - Center.y);
		double num = p2.Dot(Axis0);
		if (num < 0.0 - Extents.x)
		{
			return false;
		}
		if (num > Extents.x)
		{
			return false;
		}
		num = p2.Dot(Axis1);
		if (num < 0.0 - Extents.y)
		{
			return false;
		}
		if (num > Extents.y)
		{
			return false;
		}
		return true;
	}

	public bool Contains(Vector2D p1)
	{
		Vector2D p2 = new Vector2D(p1.x - Center.x, p1.y - Center.y);
		double num = p2.Dot(Axis0);
		if (num < 0.0 - Extents.x)
		{
			return false;
		}
		if (num > Extents.x)
		{
			return false;
		}
		num = p2.Dot(Axis1);
		if (num < 0.0 - Extents.y)
		{
			return false;
		}
		if (num > Extents.y)
		{
			return false;
		}
		return true;
	}

	public void Include(ref Box2 p1)
	{
		Box2 box = new Box2
		{
			Center = 0.5 * (Center + p1.Center)
		};
		if (Axis0.Dot(p1.Axis0) >= 0.0)
		{
			box.Axis0 = 0.5 * (Axis0 + p1.Axis0);
			box.Axis0.Normalize();
		}
		else
		{
			box.Axis0 = 0.5 * (Axis0 - p1.Axis0);
			box.Axis0.Normalize();
		}
		box.Axis1 = -box.Axis0.Perp();
		Vector2D zero = Vector2Dex.Zero;
		Vector2D zero2 = Vector2Dex.Zero;
		Vector2D[] array = CalcVertices();
		for (int i = 0; i < 4; i++)
		{
			Vector2D p2 = array[i] - box.Center;
			for (int j = 0; j < 2; j++)
			{
				double num = p2.Dot(box.GetAxis(j));
				if (num > zero2[j])
				{
					zero2[j] = num;
				}
				else if (num < zero[j])
				{
					zero[j] = num;
				}
			}
		}
		p1.CalcVertices(out array[0], out array[1], out array[2], out array[3]);
		for (int i = 0; i < 4; i++)
		{
			Vector2D p2 = array[i] - box.Center;
			for (int j = 0; j < 2; j++)
			{
				double num = p2.Dot(box.GetAxis(j));
				if (num > zero2[j])
				{
					zero2[j] = num;
				}
				else if (num < zero[j])
				{
					zero[j] = num;
				}
			}
		}
		for (int j = 0; j < 2; j++)
		{
			box.Center += box.GetAxis(j) * (0.5 * (zero2[j] + zero[j]));
			box.Extents[j] = 0.5 * (zero2[j] - zero[j]);
		}
		this = box;
	}

	public void Include(Box2 p1)
	{
		Include(ref p1);
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Axis0: {Axis0.ToStringEx()} Axis1: {Axis1.ToStringEx()} Extents: {Extents.ToStringEx()}]";
	}
}
