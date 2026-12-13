using System.Collections.Generic;

namespace Dest.Math;

public struct AAB3
{
	public Vector3D Min;

	public Vector3D Max;

	public AAB3(ref Vector3D _1, ref Vector3D _1)
	{
		Min = _1;
		Max = _1;
	}

	public AAB3(Vector3D _1, Vector3D _1)
	{
		Min = _1;
		Max = _1;
	}

	public AAB3(double _1, double _1, double _1, double _1, double _1, double _1)
	{
		Min = new Vector3D(_1, _1, _1);
		Max = new Vector3D(_1, _1, _1);
	}

	public static AAB3 CreateFromPoint(ref Vector3D _1)
	{
		AAB3 result = default;
		result.Min = _1;
		result.Max = _1;
		return result;
	}

	public static AAB3 CreateFromPoint(Vector3D _1)
	{
		AAB3 result = default;
		result.Min = _1;
		result.Max = _1;
		return result;
	}

	public static AAB3 CreateFromTwoPoints(ref Vector3D _1, ref Vector3D _1)
	{
		AAB3 result = default;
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
		if (_1.z < _1.z)
		{
			result.Min.z = _1.z;
			result.Max.z = _1.z;
		}
		else
		{
			result.Min.z = _1.z;
			result.Max.z = _1.z;
		}
		return result;
	}

	public static AAB3 CreateFromTwoPoints(Vector3D _1, Vector3D _1)
	{
		return CreateFromTwoPoints(ref _1, ref _1);
	}

	public static AAB3 CreateFromPoints(IEnumerable<Vector3D> _1)
	{
		IEnumerator<Vector3D> enumerator = _1.GetEnumerator();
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

	public static AAB3 CreateFromPoints(IList<Vector3D> _1)
	{
		int count = _1.Count;
		if (count > 0)
		{
			AAB3 result = CreateFromPoint(_1.get_Item(0));
			for (int i = 1; i < count; i++)
			{
				result.Include(_1.get_Item(i));
			}
			return result;
		}
		return default;
	}

	public static AAB3 CreateFromPoints(Vector3D[] _1)
	{
		int num = _1.Length;
		if (num > 0)
		{
			AAB3 result = CreateFromPoint(ref _1[0]);
			for (int i = 1; i < num; i++)
			{
				result.Include(ref _1[i]);
			}
			return result;
		}
		return default;
	}

	public void CalcCenterExtents(out Vector3D _1, out Vector3D _1)
	{
		_1 = default;
		_1.x = 0.5 * (Max.x + Min.x);
		_1.y = 0.5 * (Max.y + Min.y);
		_1.z = 0.5 * (Max.z + Min.z);
		_1 = default;
		_1.x = 0.5 * (Max.x - Min.x);
		_1.y = 0.5 * (Max.y - Min.y);
		_1.z = 0.5 * (Max.z - Min.z);
	}

	public void CalcVertices(out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1, out Vector3D _1)
	{
		_1 = Min;
		_1 = new Vector3D(Max.x, Min.y, Min.z);
		_1 = new Vector3D(Max.x, Max.y, Min.z);
		_1 = new Vector3D(Min.x, Max.y, Min.z);
		_1 = new Vector3D(Min.x, Min.y, Max.z);
		_1 = new Vector3D(Max.x, Min.y, Max.z);
		_1 = Max;
		_1 = new Vector3D(Min.x, Max.y, Max.z);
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

	public void CalcVertices(Vector3D[] _1)
	{
		_1[0] = Min;
		_1[1] = new Vector3D(Max.x, Min.y, Min.z);
		_1[2] = new Vector3D(Max.x, Max.y, Min.z);
		_1[3] = new Vector3D(Min.x, Max.y, Min.z);
		_1[4] = new Vector3D(Min.x, Min.y, Max.z);
		_1[5] = new Vector3D(Max.x, Min.y, Max.z);
		_1[6] = Max;
		_1[7] = new Vector3D(Min.x, Max.y, Max.z);
	}

	public double CalcVolume()
	{
		return (Max.x - Min.x) * (Max.y - Min.y) * (Max.z - Min.z);
	}

	public double DistanceTo(Vector3D _1)
	{
		return Distance.Point3AAB3(ref _1, ref this);
	}

	public Vector3D Project(Vector3D _1)
	{
		Distance.SqrPoint3AAB3(ref _1, ref this, out var _2);
		return _2;
	}

	public bool Contains(ref Vector3D _1)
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
		if (_1.z < Min.z)
		{
			return false;
		}
		if (_1.z > Max.z)
		{
			return false;
		}
		return true;
	}

	public bool Contains(Vector3D _1)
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
		if (_1.z < Min.z)
		{
			return false;
		}
		if (_1.z > Max.z)
		{
			return false;
		}
		return true;
	}

	public void Include(ref Vector3D _1)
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
		if (_1.z < Min.z)
		{
			Min.z = _1.z;
		}
		else if (_1.z > Max.z)
		{
			Max.z = _1.z;
		}
	}

	public void Include(Vector3D _1)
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
		if (_1.z < Min.z)
		{
			Min.z = _1.z;
		}
		else if (_1.z > Max.z)
		{
			Max.z = _1.z;
		}
	}

	public void Include(ref AAB3 _1)
	{
		Include(ref _1.Min);
		Include(ref _1.Max);
	}

	public void Include(AAB3 _1)
	{
		Include(ref _1.Min);
		Include(ref _1.Max);
	}

	public override string ToString()
	{
		return $"[Min: {Min.ToStringEx()} Max: {Max.ToStringEx()}]";
	}
}
