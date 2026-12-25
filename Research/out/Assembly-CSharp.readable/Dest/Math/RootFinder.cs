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

		public PolyRootFinder(double p1)
		{
			_count = 0;
			_maxRoot = 4;
			_roots = new double[_maxRoot];
			_epsilon = p1;
		}

		public bool Bisection(Polynomial p1, double p2, double p3, int p4, out double p5)
		{
			double num = p1.Eval(p2);
			if (System.Math.Abs(num) <= 1E-05)
			{
				p5 = p2;
				return true;
			}
			double num2 = p1.Eval(p3);
			if (System.Math.Abs(num2) <= 1E-05)
			{
				p5 = p3;
				return true;
			}
			p5 = double.NaN;
			if (num * num2 > 0.0)
			{
				return false;
			}
			double num3 = System.Math.Log(p3 - p2);
			double num4 = (double)p4 * System.Math.Log(10.0);
			int num5 = (int)((num3 + num4) / System.Math.Log(2.0) + 0.5);
			for (int i = 0; i < num5; i++)
			{
				p5 = 0.5 * (p2 + p3);
				double num6 = p1.Eval(p5);
				double num7 = num6 * num;
				if (num7 < 0.0)
				{
					p3 = p5;
					num2 = num6;
					continue;
				}
				if (!(num7 > 0.0))
				{
					break;
				}
				p2 = p5;
				num = num6;
			}
			return true;
		}

		public bool Find(Polynomial p1, double p2, double p3, int p4)
		{
			if (p1.Degree > _maxRoot)
			{
				_maxRoot = p1.Degree;
				_roots = new double[_maxRoot];
			}
			double p5;
			if (p1.Degree == 1)
			{
				if (Bisection(p1, p2, p3, p4, out p5) && p5 != double.NaN)
				{
					_count = 1;
					_roots[0] = p5;
					return true;
				}
				_count = 0;
				return false;
			}
			Polynomial p6 = p1.CalcDerivative();
			Find(p6, p2, p3, p4);
			int num = 0;
			double[] array = new double[_count + 1];
			if (_count > 0)
			{
				if (Bisection(p1, p2, _roots[0], p4, out p5))
				{
					array[num++] = p5;
				}
				for (int i = 0; i <= _count - 2; i++)
				{
					if (Bisection(p1, _roots[i], _roots[i + 1], p4, out p5))
					{
						array[num++] = p5;
					}
				}
				if (Bisection(p1, _roots[_count - 1], p3, p4, out p5))
				{
					array[num++] = p5;
				}
			}
			else if (Bisection(p1, p2, p3, p4, out p5))
			{
				array[num++] = p5;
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

	public static bool BrentsMethod(Func<double, double> p1, double p2, double p3, out BrentsRoot p4, int p5 = 128, double p6 = -1E-05, double p7 = 1E-05, double p8 = 1E-05, double p9 = 1E-05)
	{
		p4.Iterations = 0;
		p4.ExceededMaxIterations = false;
		if (p3 <= p2)
		{
			p4.X = double.NaN;
			return false;
		}
		double num = p1(p2);
		if (p6 <= num && num <= p7)
		{
			p4.X = p2;
			return true;
		}
		double num2 = p1(p3);
		if (p6 <= num2 && num2 <= p7)
		{
			p4.X = p3;
			return true;
		}
		if (num * num2 >= 0.0)
		{
			p4.X = double.NaN;
			return false;
		}
		if (System.Math.Abs(num) < System.Math.Abs(num2))
		{
			double num3 = p2;
			p2 = p3;
			p3 = num3;
			double num4 = num;
			num = num2;
			num2 = num4;
		}
		double num5 = p2;
		double num6 = p2;
		double num7 = num;
		bool flag = true;
		int i;
		for (i = 0; i < p5; i++)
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
				num14 = p2 * num2 * num7 * num11 * num12 - p3 * num * num7 * num11 * num13 + num5 * num * num2 * num12 * num13;
			}
			else
			{
				num14 = (p3 * num - p2 * num2) * num11;
			}
			double num15 = num14 - 0.75 * p2 - 0.25 * p3;
			double num16 = num14 - p3;
			double num17 = System.Math.Abs(num16);
			double num18 = System.Math.Abs(p3 - num5);
			double num19 = System.Math.Abs(num5 - num6);
			bool flag2 = false;
			if (num15 * num16 > 0.0 || ((!flag) ? (num17 >= 0.5 * num19 || num19 <= p8) : (num17 >= 0.5 * num18 || num18 <= p8)))
			{
				num14 = 0.5 * (p2 + p3);
				flag = true;
			}
			else
			{
				flag = false;
			}
			double num20 = p1(num14);
			if (p6 <= num20 && num20 <= p7)
			{
				p4.X = num14;
				p4.Iterations = i;
				return true;
			}
			num6 = num5;
			num5 = p3;
			num7 = num2;
			if (num * num20 < 0.0)
			{
				p3 = num14;
				num2 = num20;
			}
			else
			{
				p2 = num14;
				num = num20;
			}
			if (System.Math.Abs(p3 - p2) <= p9)
			{
				p4.X = p3;
				p4.Iterations = i;
				return true;
			}
			if (System.Math.Abs(num) < System.Math.Abs(num2))
			{
				double num21 = p2;
				p2 = p3;
				p3 = num21;
				double num22 = num;
				num = num2;
				num2 = num22;
			}
		}
		p4.X = p3;
		p4.Iterations = i;
		p4.ExceededMaxIterations = true;
		return true;
	}

	public static bool Linear(double p1, double p2, out double p3, double p4 = 1E-05)
	{
		if (System.Math.Abs(p2) >= p4)
		{
			p3 = (0.0 - p1) / p2;
			return true;
		}
		p3 = double.NaN;
		return false;
	}

	public static bool Quadratic(double p1, double p2, double p3, out QuadraticRoots p4, double p5 = 1E-05)
	{
		if (System.Math.Abs(p3) <= p5)
		{
			bool flag = Linear(p1, p2, out var p6, p5);
			if (flag)
			{
				p4.X0 = p6;
				p4.X1 = double.NaN;
				p4.RootCount = 1;
				return flag;
			}
			p4.X0 = double.NaN;
			p4.X1 = double.NaN;
			p4.RootCount = 0;
			return flag;
		}
		double num = p2 * p2 - 4.0 * p1 * p3;
		if (System.Math.Abs(num) <= p5)
		{
			num = 0.0;
		}
		if (num < 0.0)
		{
			p4.X0 = double.NaN;
			p4.X1 = double.NaN;
			p4.RootCount = 0;
			return false;
		}
		double num2 = 0.5 / p3;
		if (num > 0.0)
		{
			num = System.Math.Sqrt(num);
			p4.X0 = num2 * (0.0 - p2 - num);
			p4.X1 = num2 * (0.0 - p2 + num);
			p4.RootCount = 2;
		}
		else
		{
			p4.X0 = (0.0 - num2) * p2;
			p4.X1 = double.NaN;
			p4.RootCount = 1;
		}
		return true;
	}

	public static bool Cubic(double p1, double p2, double p3, double p4, out CubicRoots p5, double p6 = 1E-05)
	{
		if (System.Math.Abs(p4) <= p6)
		{
			bool flag = Quadratic(p1, p2, p3, out var p7, p6);
			if (flag)
			{
				p5.X0 = p7.X0;
				p5.X1 = p7.X1;
				p5.X2 = double.NaN;
				p5.RootCount = p7.RootCount;
				return flag;
			}
			p5.X0 = double.NaN;
			p5.X1 = double.NaN;
			p5.X2 = double.NaN;
			p5.RootCount = 0;
			return flag;
		}
		double num = 1.0 / p4;
		p3 *= num;
		p2 *= num;
		p1 *= num;
		double num2 = 0.3333333432674408 * p3;
		double num3 = p2 - p3 * num2;
		double num4 = p1 + p3 * (2.0 * p3 * p3 - 9.0 * p2) * 0.03703703731298447;
		double num5 = 0.5 * num4;
		double num6 = num5 * num5 + num3 * num3 * num3 * 0.03703703731298447;
		if (System.Math.Abs(num6) <= p6)
		{
			num6 = 0.0;
		}
		if (num6 > 0.0)
		{
			num6 = System.Math.Sqrt(num6);
			double num7 = 0.0 - num5 + num6;
			if (num7 >= 0.0)
			{
				p5.X0 = System.Math.Pow(num7, 0.3333333432674408);
			}
			else
			{
				p5.X0 = 0.0 - System.Math.Pow(0.0 - num7, 0.3333333432674408);
			}
			num7 = 0.0 - num5 - num6;
			if (num7 >= 0.0)
			{
				p5.X0 += System.Math.Pow(num7, 0.3333333432674408);
			}
			else
			{
				p5.X0 -= System.Math.Pow(0.0 - num7, 0.3333333432674408);
			}
			p5.X0 -= num2;
			p5.X1 = double.NaN;
			p5.X2 = double.NaN;
			p5.RootCount = 1;
		}
		else if (num6 < 0.0)
		{
			double num8 = System.Math.Sqrt(-0.3333333432674408 * num3);
			double num9 = 0.3333333432674408 * System.Math.Atan2(System.Math.Sqrt(0.0 - num6), 0.0 - num5);
			double num10 = System.Math.Cos(num9);
			double num11 = System.Math.Sin(num9);
			p5.X0 = 2.0 * num8 * num10 - num2;
			p5.X1 = (0.0 - num8) * (num10 + sqrt3 * num11) - num2;
			p5.X2 = (0.0 - num8) * (num10 - sqrt3 * num11) - num2;
			p5.RootCount = 3;
		}
		else
		{
			double num12 = ((!(num5 >= 0.0)) ? System.Math.Pow(0.0 - num5, 0.3333333432674408) : (0.0 - System.Math.Pow(num5, 0.3333333432674408)));
			p5.X0 = 2.0 * num12 - num2;
			p5.X1 = 0.0 - num12 - num2;
			p5.X2 = p5.X1;
			p5.RootCount = 3;
		}
		return true;
	}

	public static bool Quartic(double p1, double p2, double p3, double p4, double p5, out QuarticRoots p6, double p7 = 1E-05)
	{
		p6.X0 = double.NaN;
		p6.X1 = double.NaN;
		p6.X2 = double.NaN;
		p6.X3 = double.NaN;
		if (System.Math.Abs(p5) <= p7)
		{
			bool flag = Cubic(p1, p2, p3, p4, out var p8, p7);
			if (flag)
			{
				p6.X0 = p8.X0;
				p6.X1 = p8.X1;
				p6.X2 = p8.X2;
				p6.RootCount = p8.RootCount;
				return flag;
			}
			p6.RootCount = 0;
			return flag;
		}
		double num = 1.0 / p5;
		p1 *= num;
		p2 *= num;
		p3 *= num;
		p4 *= num;
		double p9 = (0.0 - p4) * p4 * p1 + 4.0 * p3 * p1 - p2 * p2;
		double p10 = p4 * p2 - 4.0 * p1;
		double p11 = 0.0 - p3;
		Cubic(p9, p10, p11, 1.0, out var p12, p7);
		double x = p12.X0;
		p6.RootCount = 0;
		double num2 = 0.25 * p4 * p4 - p3 + x;
		if (System.Math.Abs(num2) <= p7)
		{
			num2 = 0.0;
		}
		if (num2 > 0.0)
		{
			double num3 = System.Math.Sqrt(num2);
			double num4 = 0.75 * p4 * p4 - num3 * num3 - 2.0 * p3;
			double num5 = (4.0 * p4 * p3 - 8.0 * p2 - p4 * p4 * p4) / (4.0 * num3);
			double num6 = num4 + num5;
			double num7 = num4 - num5;
			if (System.Math.Abs(num6) <= p7)
			{
				num6 = 0.0;
			}
			if (System.Math.Abs(num7) <= p7)
			{
				num7 = 0.0;
			}
			if (num6 >= 0.0)
			{
				double num8 = System.Math.Sqrt(num6);
				p6.X0 = -0.25 * p4 + 0.5 * (num3 + num8);
				p6.X1 = -0.25 * p4 + 0.5 * (num3 - num8);
				p6.RootCount += 2;
			}
			if (num7 >= 0.0)
			{
				double num9 = System.Math.Sqrt(num7);
				if (p6.RootCount == 0)
				{
					p6.X0 = -0.25 * p4 + 0.5 * (num9 - num3);
					p6.X1 = -0.25 * p4 - 0.5 * (num9 + num3);
				}
				else
				{
					p6.X2 = -0.25 * p4 + 0.5 * (num9 - num3);
					p6.X3 = -0.25 * p4 - 0.5 * (num9 + num3);
				}
				p6.RootCount += 2;
			}
		}
		else if (num2 < 0.0)
		{
			p6.RootCount = 0;
		}
		else
		{
			double num10 = x * x - 4.0 * p1;
			if (num10 >= 0.0 - p7)
			{
				if (num10 < 0.0)
				{
					num10 = 0.0;
				}
				num10 = 2.0 * System.Math.Sqrt(num10);
				double num11 = 0.75 * p4 * p4 - 2.0 * p3;
				double num12 = num11 + num10;
				if (num12 >= p7)
				{
					double num13 = System.Math.Sqrt(num12);
					p6.X0 = -0.25 * p4 + 0.5 * num13;
					p6.X1 = -0.25 * p4 - 0.5 * num13;
					p6.RootCount += 2;
				}
				double num14 = num11 - num10;
				if (num14 >= p7)
				{
					double num15 = System.Math.Sqrt(num14);
					if (p6.RootCount == 0)
					{
						p6.X0 = -0.25 * p4 + 0.5 * num15;
						p6.X1 = -0.25 * p4 - 0.5 * num15;
					}
					else
					{
						p6.X2 = -0.25 * p4 + 0.5 * num15;
						p6.X3 = -0.25 * p4 - 0.5 * num15;
					}
					p6.RootCount += 2;
				}
			}
		}
		return p6.RootCount > 0;
	}

	public static double PolynomialBound(Polynomial p1, double p2 = 1E-05)
	{
		Polynomial polynomial = p1.DeepCopy();
		polynomial.Compress(p2);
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

	public static bool Polynomial(Polynomial p1, double p2, double p3, out double[] p4, int p5 = 6, double p6 = 1E-05)
	{
		PolyRootFinder polyRootFinder = new PolyRootFinder(p6);
		if (polyRootFinder.Find(p1, p2, p3, p5))
		{
			p4 = polyRootFinder.Roots;
			return true;
		}
		p4 = new double[0];
		return false;
	}

	public static bool Polynomial(Polynomial p1, out double[] p2, int p3 = 6, double p4 = 1E-05)
	{
		double num = PolynomialBound(p1);
		if (num == -1.0)
		{
			p2 = new double[0];
			return false;
		}
		return Polynomial(p1, 0.0 - num, num, out p2, p3, p4);
	}
}
