using System;

namespace Dest.Math;

public static class RootFinder
{
	private class PolyRootFinder
	{
		private int _count;

		private int _maxRoot;

		private double[] _roots;

		private double _epsilon;

		public double[] Roots => _roots;

		public PolyRootFinder(double _1)
		{
			_count = 0;
			_maxRoot = 4;
			_roots = new double[_maxRoot];
			_epsilon = _1;
		}

		public bool Bisection(Polynomial _1, double _1, double _1, int _1, out double _1)
		{
			double num = _1.Eval(_1);
			if (System.Math.Abs(num) <= 1E-05)
			{
				_1 = _1;
				return true;
			}
			double num2 = _1.Eval(_1);
			if (System.Math.Abs(num2) <= 1E-05)
			{
				_1 = _1;
				return true;
			}
			_1 = double.NaN;
			if (num * num2 > 0.0)
			{
				return false;
			}
			double num3 = System.Math.Log(_1 - _1);
			double num4 = (double)_1 * System.Math.Log(10.0);
			int num5 = (int)((num3 + num4) / System.Math.Log(2.0) + 0.5);
			for (int i = 0; i < num5; i++)
			{
				_1 = 0.5 * (_1 + _1);
				double num6 = _1.Eval(_1);
				double num7 = num6 * num;
				if (num7 < 0.0)
				{
					_1 = _1;
					num2 = num6;
					continue;
				}
				if (!(num7 > 0.0))
				{
					break;
				}
				_1 = _1;
				num = num6;
			}
			return true;
		}

		public bool Find(Polynomial _1, double _1, double _1, int _1)
		{
			if (_1.Degree > _maxRoot)
			{
				_maxRoot = _1.Degree;
				_roots = new double[_maxRoot];
			}
			double _2;
			if (_1.Degree == 1)
			{
				if (Bisection(_1, _1, _1, _1, out _2) && _2 != double.NaN)
				{
					_count = 1;
					_roots[0] = _2;
					return true;
				}
				_count = 0;
				return false;
			}
			Polynomial polynomial = _1.CalcDerivative();
			Find(polynomial, _1, _1, _1);
			int num = 0;
			double[] array = new double[_count + 1];
			if (_count > 0)
			{
				if (Bisection(_1, _1, _roots[0], _1, out _2))
				{
					array[num++] = _2;
				}
				for (int i = 0; i <= _count - 2; i++)
				{
					if (Bisection(_1, _roots[i], _roots[i + 1], _1, out _2))
					{
						array[num++] = _2;
					}
				}
				if (Bisection(_1, _roots[_count - 1], _1, _1, out _2))
				{
					array[num++] = _2;
				}
			}
			else if (Bisection(_1, _1, _1, _1, out _2))
			{
				array[num++] = _2;
			}
			if (num > 0)
			{
				_count = 1;
				_roots[0] = array[0];
				for (int i = 1; i < num; i++)
				{
					if (System.Math.Abs(array[i] - array[i - 1]) > _epsilon)
					{
						_roots[_count++] = array[i];
					}
				}
			}
			else
			{
				_count = 0;
			}
			return _count > 0;
		}
	}

	private const double third = 0.3333333432674408;

	private const double twentySeventh = 0.03703703731298447;

	private static double sqrt3 = System.Math.Sqrt(3.0);

	public static bool BrentsMethod(Func<double, double> _1, double _1, double _1, out BrentsRoot _1, int _1 = 128, double _1 = -1E-05, double _1 = 1E-05, double _1 = 1E-05, double _1 = 1E-05)
	{
		_1.Iterations = 0;
		_1.ExceededMaxIterations = false;
		if (_1 <= _1)
		{
			_1.X = double.NaN;
			return false;
		}
		double num = _1(_1);
		if (_1 <= num && num <= _1)
		{
			_1.X = _1;
			return true;
		}
		double num2 = _1(_1);
		if (_1 <= num2 && num2 <= _1)
		{
			_1.X = _1;
			return true;
		}
		if (num * num2 >= 0.0)
		{
			_1.X = double.NaN;
			return false;
		}
		if (System.Math.Abs(num) < System.Math.Abs(num2))
		{
			double num3 = _1;
			_1 = _1;
			_1 = num3;
			double num4 = num;
			num = num2;
			num2 = num4;
		}
		double num5 = _1;
		double num6 = _1;
		double num7 = num;
		bool flag = true;
		int i;
		for (i = 0; i < _1; i++)
		{
			double num8 = num - num2;
			double num9 = num - num7;
			double num10 = num2 - num7;
			double num11 = 1.0 / num8;
			double num14;
			if (num9 != 0.0 && num10 != 0.0)
			{
				double num12 = 1.0 / num9;
				double num13 = 1.0 / num10;
				num14 = _1 * num2 * num7 * num11 * num12 - _1 * num * num7 * num11 * num13 + num5 * num * num2 * num12 * num13;
			}
			else
			{
				num14 = (_1 * num - _1 * num2) * num11;
			}
			double num15 = num14 - 0.75 * _1 - 0.25 * _1;
			double num16 = num14 - _1;
			double num17 = System.Math.Abs(num16);
			double num18 = System.Math.Abs(_1 - num5);
			double num19 = System.Math.Abs(num5 - num6);
			bool flag2 = false;
			if (num15 * num16 > 0.0 || ((!flag) ? (num17 >= 0.5 * num19 || num19 <= _1) : (num17 >= 0.5 * num18 || num18 <= _1)))
			{
				num14 = 0.5 * (_1 + _1);
				flag = true;
			}
			else
			{
				flag = false;
			}
			double num20 = _1(num14);
			if (_1 <= num20 && num20 <= _1)
			{
				_1.X = num14;
				_1.Iterations = i;
				return true;
			}
			num6 = num5;
			num5 = _1;
			num7 = num2;
			if (num * num20 < 0.0)
			{
				_1 = num14;
				num2 = num20;
			}
			else
			{
				_1 = num14;
				num = num20;
			}
			if (System.Math.Abs(_1 - _1) <= _1)
			{
				_1.X = _1;
				_1.Iterations = i;
				return true;
			}
			if (System.Math.Abs(num) < System.Math.Abs(num2))
			{
				double num21 = _1;
				_1 = _1;
				_1 = num21;
				double num22 = num;
				num = num2;
				num2 = num22;
			}
		}
		_1.X = _1;
		_1.Iterations = i;
		_1.ExceededMaxIterations = true;
		return true;
	}

	public static bool Linear(double _1, double _1, out double _1, double _1 = 1E-05)
	{
		if (System.Math.Abs(_1) >= _1)
		{
			_1 = (0.0 - _1) / _1;
			return true;
		}
		_1 = double.NaN;
		return false;
	}

	public static bool Quadratic(double _1, double _1, double _1, out QuadraticRoots _1, double _1 = 1E-05)
	{
		if (System.Math.Abs(_1) <= _1)
		{
			bool flag = Linear(_1, _1, out var _2, _1);
			if (flag)
			{
				_1.X0 = _2;
				_1.X1 = double.NaN;
				_1.RootCount = 1;
				return flag;
			}
			_1.X0 = double.NaN;
			_1.X1 = double.NaN;
			_1.RootCount = 0;
			return flag;
		}
		double num = _1 * _1 - 4.0 * _1 * _1;
		if (System.Math.Abs(num) <= _1)
		{
			num = 0.0;
		}
		if (num < 0.0)
		{
			_1.X0 = double.NaN;
			_1.X1 = double.NaN;
			_1.RootCount = 0;
			return false;
		}
		double num2 = 0.5 / _1;
		if (num > 0.0)
		{
			num = System.Math.Sqrt(num);
			_1.X0 = num2 * (0.0 - _1 - num);
			_1.X1 = num2 * (0.0 - _1 + num);
			_1.RootCount = 2;
		}
		else
		{
			_1.X0 = (0.0 - num2) * _1;
			_1.X1 = double.NaN;
			_1.RootCount = 1;
		}
		return true;
	}

	public static bool Cubic(double _1, double _1, double _1, double _1, out CubicRoots _1, double _1 = 1E-05)
	{
		if (System.Math.Abs(_1) <= _1)
		{
			bool flag = Quadratic(_1, _1, _1, out var _2, _1);
			if (flag)
			{
				_1.X0 = _2.X0;
				_1.X1 = _2.X1;
				_1.X2 = double.NaN;
				_1.RootCount = _2.RootCount;
				return flag;
			}
			_1.X0 = double.NaN;
			_1.X1 = double.NaN;
			_1.X2 = double.NaN;
			_1.RootCount = 0;
			return flag;
		}
		double num = 1.0 / _1;
		_1 *= num;
		_1 *= num;
		_1 *= num;
		double num2 = 0.3333333432674408 * _1;
		double num3 = _1 - _1 * num2;
		double num4 = _1 + _1 * (2.0 * _1 * _1 - 9.0 * _1) * 0.03703703731298447;
		double num5 = 0.5 * num4;
		double num6 = num5 * num5 + num3 * num3 * num3 * 0.03703703731298447;
		if (System.Math.Abs(num6) <= _1)
		{
			num6 = 0.0;
		}
		if (num6 > 0.0)
		{
			num6 = System.Math.Sqrt(num6);
			double num7 = 0.0 - num5 + num6;
			if (num7 >= 0.0)
			{
				_1.X0 = System.Math.Pow(num7, 0.3333333432674408);
			}
			else
			{
				_1.X0 = 0.0 - System.Math.Pow(0.0 - num7, 0.3333333432674408);
			}
			num7 = 0.0 - num5 - num6;
			if (num7 >= 0.0)
			{
				_1.X0 += System.Math.Pow(num7, 0.3333333432674408);
			}
			else
			{
				_1.X0 -= System.Math.Pow(0.0 - num7, 0.3333333432674408);
			}
			_1.X0 -= num2;
			_1.X1 = double.NaN;
			_1.X2 = double.NaN;
			_1.RootCount = 1;
		}
		else if (num6 < 0.0)
		{
			double num8 = System.Math.Sqrt(-0.3333333432674408 * num3);
			double num9 = 0.3333333432674408 * System.Math.Atan2(System.Math.Sqrt(0.0 - num6), 0.0 - num5);
			double num10 = System.Math.Cos(num9);
			double num11 = System.Math.Sin(num9);
			_1.X0 = 2.0 * num8 * num10 - num2;
			_1.X1 = (0.0 - num8) * (num10 + sqrt3 * num11) - num2;
			_1.X2 = (0.0 - num8) * (num10 - sqrt3 * num11) - num2;
			_1.RootCount = 3;
		}
		else
		{
			double num12 = ((!(num5 >= 0.0)) ? System.Math.Pow(0.0 - num5, 0.3333333432674408) : (0.0 - System.Math.Pow(num5, 0.3333333432674408)));
			_1.X0 = 2.0 * num12 - num2;
			_1.X1 = 0.0 - num12 - num2;
			_1.X2 = _1.X1;
			_1.RootCount = 3;
		}
		return true;
	}

	public static bool Quartic(double _1, double _1, double _1, double _1, double _1, out QuarticRoots _1, double _1 = 1E-05)
	{
		_1.X0 = double.NaN;
		_1.X1 = double.NaN;
		_1.X2 = double.NaN;
		_1.X3 = double.NaN;
		if (System.Math.Abs(_1) <= _1)
		{
			bool flag = Cubic(_1, _1, _1, _1, out var _2, _1);
			if (flag)
			{
				_1.X0 = _2.X0;
				_1.X1 = _2.X1;
				_1.X2 = _2.X2;
				_1.RootCount = _2.RootCount;
				return flag;
			}
			_1.RootCount = 0;
			return flag;
		}
		double num = 1.0 / _1;
		_1 *= num;
		_1 *= num;
		_1 *= num;
		_1 *= num;
		double num2 = (0.0 - _1) * _1 * _1 + 4.0 * _1 * _1 - _1 * _1;
		double num3 = _1 * _1 - 4.0 * _1;
		double num4 = 0.0 - _1;
		Cubic(num2, num3, num4, 1.0, out var _3, _1);
		double x = _3.X0;
		_1.RootCount = 0;
		double num5 = 0.25 * _1 * _1 - _1 + x;
		if (System.Math.Abs(num5) <= _1)
		{
			num5 = 0.0;
		}
		if (num5 > 0.0)
		{
			double num6 = System.Math.Sqrt(num5);
			double num7 = 0.75 * _1 * _1 - num6 * num6 - 2.0 * _1;
			double num8 = (4.0 * _1 * _1 - 8.0 * _1 - _1 * _1 * _1) / (4.0 * num6);
			double num9 = num7 + num8;
			double num10 = num7 - num8;
			if (System.Math.Abs(num9) <= _1)
			{
				num9 = 0.0;
			}
			if (System.Math.Abs(num10) <= _1)
			{
				num10 = 0.0;
			}
			if (num9 >= 0.0)
			{
				double num11 = System.Math.Sqrt(num9);
				_1.X0 = -0.25 * _1 + 0.5 * (num6 + num11);
				_1.X1 = -0.25 * _1 + 0.5 * (num6 - num11);
				_1.RootCount += 2;
			}
			if (num10 >= 0.0)
			{
				double num12 = System.Math.Sqrt(num10);
				if (_1.RootCount == 0)
				{
					_1.X0 = -0.25 * _1 + 0.5 * (num12 - num6);
					_1.X1 = -0.25 * _1 - 0.5 * (num12 + num6);
				}
				else
				{
					_1.X2 = -0.25 * _1 + 0.5 * (num12 - num6);
					_1.X3 = -0.25 * _1 - 0.5 * (num12 + num6);
				}
				_1.RootCount += 2;
			}
		}
		else if (num5 < 0.0)
		{
			_1.RootCount = 0;
		}
		else
		{
			double num13 = x * x - 4.0 * _1;
			if (num13 >= 0.0 - _1)
			{
				if (num13 < 0.0)
				{
					num13 = 0.0;
				}
				num13 = 2.0 * System.Math.Sqrt(num13);
				double num14 = 0.75 * _1 * _1 - 2.0 * _1;
				double num15 = num14 + num13;
				if (num15 >= _1)
				{
					double num16 = System.Math.Sqrt(num15);
					_1.X0 = -0.25 * _1 + 0.5 * num16;
					_1.X1 = -0.25 * _1 - 0.5 * num16;
					_1.RootCount += 2;
				}
				double num17 = num14 - num13;
				if (num17 >= _1)
				{
					double num18 = System.Math.Sqrt(num17);
					if (_1.RootCount == 0)
					{
						_1.X0 = -0.25 * _1 + 0.5 * num18;
						_1.X1 = -0.25 * _1 - 0.5 * num18;
					}
					else
					{
						_1.X2 = -0.25 * _1 + 0.5 * num18;
						_1.X3 = -0.25 * _1 - 0.5 * num18;
					}
					_1.RootCount += 2;
				}
			}
		}
		return _1.RootCount > 0;
	}

	public static double PolynomialBound(Polynomial _1, double _1 = 1E-05)
	{
		Polynomial polynomial = _1.DeepCopy();
		polynomial.Compress(_1);
		int degree = polynomial.Degree;
		if (degree < 1)
		{
			return -1.0;
		}
		double num = 1.0 / polynomial[degree];
		double num2 = 0.0;
		for (int i = 0; i < degree; i++)
		{
			double num3 = System.Math.Abs(polynomial[i]) * num;
			if (num3 > num2)
			{
				num2 = num3;
			}
		}
		return 1.0 + num2;
	}

	public static bool Polynomial(Polynomial _1, double _1, double _1, out double[] _1, int _1 = 6, double _1 = 1E-05)
	{
		PolyRootFinder polyRootFinder = new PolyRootFinder(_1);
		if (polyRootFinder.Find(_1, _1, _1, _1))
		{
			_1 = polyRootFinder.Roots;
			return true;
		}
		_1 = new double[0];
		return false;
	}

	public static bool Polynomial(Polynomial _1, out double[] _1, int _1 = 6, double _1 = 1E-05)
	{
		double num = PolynomialBound(_1);
		if (num == -1.0)
		{
			_1 = new double[0];
			return false;
		}
		return Polynomial(_1, 0.0 - num, num, out _1, _1, _1);
	}
}
