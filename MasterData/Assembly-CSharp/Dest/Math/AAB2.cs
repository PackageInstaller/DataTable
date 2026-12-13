using System.Collections.Generic;

namespace Dest.Math;

public struct AAB2
{
	public Vector2D Min;

	public Vector2D Max;

	public AAB2(ref Vector2D _1, ref Vector2D _1)
	{
		Min = _1;
		Max = _1;
	}

	public AAB2(Vector2D _1, Vector2D _1)
	{
		Min = _1;
		Max = _1;
	}

	public AAB2(double _1, double _1, double _1, double _1)
	{
		Min = new Vector2D(_1, _1);
		Max = new Vector2D(_1, _1);
	}

	public static AAB2 CreateFromPoint(ref Vector2D _1)
	{
		AAB2 result = default;
		result.Min = _1;
		result.Max = _1;
		return result;
	}

	public static AAB2 CreateFromPoint(Vector2D _1)
	{
		AAB2 result = default;
		result.Min = _1;
		result.Max = _1;
		return result;
	}

	public static AAB2 CreateFromTwoPoints(ref Vector2D _1, ref Vector2D _1)
	{
		AAB2 result = default;
		if (_1.x < _1.x)
		{
			result.Min.x = _1.x;
			result.Max.x = _1.x;
		}
		else
		{
			result.Min.x = _1.x;
			result.Max.x = _1.x;
		}
		if (_1.y < _1.y)
		{
			result.Min.y = _1.y;
			result.Max.y = _1.y;
		}
		else
		{
			result.Min.y = _1.y;
			result.Max.y = _1.y;
		}
		return result;
	}

	public static AAB2 CreateFromTwoPoints(Vector2D _1, Vector2D _1)
	{
		return CreateFromTwoPoints(ref _1, ref _1);
	}

	public static AAB2 CreateFromPoints(IEnumerable<Vector2D> _1)
	{
		IEnumerator<Vector2D> enumerator = _1.GetEnumerator();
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

	public static AAB2 CreateFromPoints(IList<Vector2D> _1)
	{
		int count = _1.Count;
		if (count > 0)
		{
			AAB2 result = CreateFromPoint(_1.get_Item(0));
			for (int i = 1; i < count; i++)
			{
				result.Include(_1.get_Item(i));
			}
			return result;
		}
		return default;
	}

	public static AAB2 CreateFromPoints(Vector2D[] _1)
	{
		int num = _1.Length;
		if (num > 0)
		{
			AAB2 result = CreateFromPoint(ref _1[0]);
			for (int i = 1; i < num; i++)
			{
				result.Include(ref _1[i]);
			}
			return result;
		}
		return default;
	}

	public void CalcCenterExtents(out Vector2D _1, out Vector2D _1)
	{
		_1 = new Vector2D(0.5 * (Max.x + Min.x), 0.5 * (Max.y + Min.y));
		_1 = new Vector2D(0.5 * (Max.x - Min.x), 0.5 * (Max.y - Min.y));
	}

	public void CalcVertices(out Vector2D _1, out Vector2D _1, out Vector2D _1, out Vector2D _1)
	{
		_1 = Min;
		_1 = new Vector2D(Max.x, Min.y);
		_1 = Max;
		_1 = new Vector2D(Min.x, Max.y);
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

	public void CalcVertices(Vector2D[] _1)
	{
		_1[0] = Min;
		_1[1] = new Vector2D(Max.x, Min.y);
		_1[2] = Max;
		_1[3] = new Vector2D(Min.x, Max.y);
	}

	public double CalcArea()
	{
		return (Max.x - Min.x) * (Max.y - Min.y);
	}

	public double DistanceTo(Vector2D _1)
	{
		return Distance.Point2AAB2(ref _1, ref this);
	}

	public Vector2D Project(Vector2D _1)
	{
		Distance.SqrPoint2AAB2(ref _1, ref this, out var _2);
		return _2;
	}

	public bool Contains(ref Vector2D _1)
	{
		if (_1.x < Min.x)
		{
			return false;
		}
		if (_1.x > Max.x)
		{
			return false;
		}
		if (_1.y < Min.y)
		{
			return false;
		}
		if (_1.y > Max.y)
		{
			return false;
		}
		return true;
	}

	public bool Contains(Vector2D _1)
	{
		if (_1.x < Min.x)
		{
			return false;
		}
		if (_1.x > Max.x)
		{
			return false;
		}
		if (_1.y < Min.y)
		{
			return false;
		}
		if (_1.y > Max.y)
		{
			return false;
		}
		return true;
	}

	public void Include(ref Vector2D _1)
	{
		if (_1.x < Min.x)
		{
			Min.x = _1.x;
		}
		else if (_1.x > Max.x)
		{
			Max.x = _1.x;
		}
		if (_1.y < Min.y)
		{
			Min.y = _1.y;
		}
		else if (_1.y > Max.y)
		{
			Max.y = _1.y;
		}
	}

	public void Include(Vector2D _1)
	{
		if (_1.x < Min.x)
		{
			Min.x = _1.x;
		}
		else if (_1.x > Max.x)
		{
			Max.x = _1.x;
		}
		if (_1.y < Min.y)
		{
			Min.y = _1.y;
		}
		else if (_1.y > Max.y)
		{
			Max.y = _1.y;
		}
	}

	public void Include(ref AAB2 _1)
	{
		Include(ref _1.Min);
		Include(ref _1.Max);
	}

	public void Include(AAB2 _1)
	{
		Include(ref _1.Min);
		Include(ref _1.Max);
	}

	public override string ToString()
	{
		return $"[Min: {Min.ToStringEx()} Max: {Max.ToStringEx()}]";
	}
}
