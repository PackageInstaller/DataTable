using System;
using System.Collections.Generic;

namespace Dest.Math;

public struct Sphere3
{
	private const double _4div3mulPi = 4.1887903296220665;

	public Vector3D Center;

	public double Radius;

	public Sphere3(ref Vector3D _1, double _1)
	{
		Center = _1;
		Radius = _1;
	}

	public Sphere3(Vector3D _1, double _1)
	{
		Center = _1;
		Radius = _1;
	}

	public static Sphere3 CreateFromPointsAAB(IEnumerable<Vector3D> _1)
	{
		IEnumerator<Vector3D> enumerator = _1.GetEnumerator();
		enumerator.Reset();
		if (!enumerator.MoveNext())
		{
			return default;
		}
		AAB3.CreateFromPoints(_1).CalcCenterExtents(out var _2, out var _3);
		Sphere3 result = default;
		result.Center = _2;
		result.Radius = _3.magnitude;
		return result;
	}

	public static Sphere3 CreateFromPointsAAB(IList<Vector3D> _1)
	{
		if (_1.Count == 0)
		{
			return default;
		}
		AAB3.CreateFromPoints(_1).CalcCenterExtents(out var _2, out var _3);
		Sphere3 result = default;
		result.Center = _2;
		result.Radius = _3.magnitude;
		return result;
	}

	public static Sphere3 CreateFromPointsAverage(IEnumerable<Vector3D> _1)
	{
		IEnumerator<Vector3D> enumerator = _1.GetEnumerator();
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
		foreach (Vector3D item in _1)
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

	public static Sphere3 CreateFromPointsAverage(IList<Vector3D> _1)
	{
		int count = _1.Count;
		if (count == 0)
		{
			return default;
		}
		Vector3D vector3D = _1.get_Item(0);
		for (int i = 1; i < count; i++)
		{
			vector3D += _1.get_Item(i);
		}
		vector3D /= (double)count;
		double num = 0.0;
		for (int j = 0; j < count; j++)
		{
			double sqrMagnitude = (_1.get_Item(j) - vector3D).sqrMagnitude;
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

	public static bool CreateCircumscribed(Vector3D _1, Vector3D _1, Vector3D _1, Vector3D _1, out Sphere3 _1)
	{
		Vector3D vector3D = _1 - _1;
		Vector3D vector3D2 = _1 - _1;
		Vector3D vector3D3 = _1 - _1;
		double[,] array = new double[3, 3]
		{
			{ vector3D.x, vector3D.y, vector3D.z },
			{ vector3D2.x, vector3D2.y, vector3D2.z },
			{ vector3D3.x, vector3D3.y, vector3D3.z }
		};
		double[] array2 = new double[3]
		{
			0.5 * vector3D.sqrMagnitude,
			0.5 * vector3D2.sqrMagnitude,
			0.5 * vector3D3.sqrMagnitude
		};
		if (LinearSystem.Solve3(array, array2, out Vector3D _2, 1E-05))
		{
			_1.Center = _1 + _2;
			_1.Radius = _2.magnitude;
			return true;
		}
		_1 = default;
		return false;
	}

	public static bool CreateInscribed(Vector3D _1, Vector3D _1, Vector3D _1, Vector3D _1, out Sphere3 _1)
	{
		Vector3D vector3D = _1 - _1;
		Vector3D vector3D2 = _1 - _1;
		Vector3D vector3D3 = _1 - _1;
		Vector3D vector3D4 = _1 - _1;
		Vector3D _2 = (_1 - _1).Cross(vector3D4);
		Vector3D _3 = vector3D2.Cross(vector3D3);
		Vector3D _4 = vector3D3.Cross(vector3D);
		Vector3D _5 = vector3D.Cross(vector3D2);
		if (System.Math.Abs(Vector3Dex.Normalize(ref _2)) < 1E-05)
		{
			_1 = default;
			return false;
		}
		if (System.Math.Abs(Vector3Dex.Normalize(ref _3)) < 1E-05)
		{
			_1 = default;
			return false;
		}
		if (System.Math.Abs(Vector3Dex.Normalize(ref _4)) < 1E-05)
		{
			_1 = default;
			return false;
		}
		if (System.Math.Abs(Vector3Dex.Normalize(ref _5)) < 1E-05)
		{
			_1 = default;
			return false;
		}
		double[,] array = new double[3, 3]
		{
			{
				_3.x - _2.x,
				_3.y - _2.y,
				_3.z - _2.z
			},
			{
				_4.x - _2.x,
				_4.y - _2.y,
				_4.z - _2.z
			},
			{
				_5.x - _2.x,
				_5.y - _2.y,
				_5.z - _2.z
			}
		};
		double[] array2 = new double[3]
		{
			0.0,
			0.0,
			0.0 - _5.Dot(vector3D3)
		};
		if (LinearSystem.Solve3(array, array2, out Vector3D _6, 1E-05))
		{
			_1.Center = _1 + _6;
			_1.Radius = System.Math.Abs(_2.Dot(_6));
			return true;
		}
		_1 = default;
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

	public Vector3D Eval(double _1, double _1)
	{
		double num = System.Math.Sin(_1);
		return new Vector3D(Center.x + Radius * System.Math.Cos(_1) * num, Center.y + Radius * System.Math.Sin(_1) * num, Center.z + Radius * System.Math.Cos(_1));
	}

	public double DistanceTo(Vector3D _1)
	{
		return Distance.Point3Sphere3(ref _1, ref this);
	}

	public Vector3D Project(Vector3D _1)
	{
		Distance.SqrPoint3Sphere3(ref _1, ref this, out var _2);
		return _2;
	}

	public bool Contains(ref Vector3D _1)
	{
		return (_1 - Center).sqrMagnitude <= Radius * Radius;
	}

	public bool Contains(Vector3D _1)
	{
		return (_1 - Center).sqrMagnitude <= Radius * Radius;
	}

	public void Include(ref Sphere3 _1)
	{
		Vector3D vector3D = _1.Center - Center;
		double sqrMagnitude = vector3D.sqrMagnitude;
		double num = _1.Radius - Radius;
		if (num * num >= sqrMagnitude)
		{
			if (num >= 0.0)
			{
				this = _1;
			}
			return;
		}
		double num2 = System.Math.Sqrt(sqrMagnitude);
		if (num2 > 1E-05)
		{
			double num3 = (num2 + num) / (2.0 * num2);
			Center += num3 * vector3D;
		}
		Radius = 0.5 * (num2 + Radius + _1.Radius);
	}

	public void Include(Sphere3 _1)
	{
		Include(ref _1);
	}

	public override string ToString()
	{
		return $"[Center: {Center.ToStringEx()} Radius: {Radius.ToString()}]";
	}
}
