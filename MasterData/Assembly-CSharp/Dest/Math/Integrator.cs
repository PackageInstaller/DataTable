using System;

namespace Dest.Math;

public static class Integrator
{
	private const int _degree = 5;

	private static double[] root = new double[5] { -0.9061798453330994, -0.5384693145751953, 0.0, 0.5384693145751953, 0.9061798453330994 };

	private static double[] coeff = new double[5] { 0.2369268834590912, 0.47862866520881653, 0.5688889026641846, 0.47862866520881653, 0.2369268834590912 };

	public static double TrapezoidRule(Func<double, double> p1, double p2, double p3, int p4)
	{
		if (p4 < 2)
		{
			return double.NaN;
		}
		double num = (p3 - p2) / (double)(p4 - 1);
		double num2 = 0.5 * (p1(p2) + p1(p3));
		for (int i = 1; i <= p4 - 2; i++)
		{
			num2 += p1(p2 + (double)i * num);
		}
		return num2 * num;
	}

	public static double RombergIntegral(Func<double, double> p1, double p2, double p3, int p4)
	{
		if (p4 <= 0)
		{
			return double.NaN;
		}
		double[,] array = new double[2, p4];
		double num = p3 - p2;
		array[0, 0] = 0.5 * num * (p1(p2) + p1(p3));
		int num2 = 2;
		int num3 = 1;
		while (num2 <= p4)
		{
			double num4 = 0.0;
			for (int i = 1; i <= num3; i++)
			{
				num4 += p1(p2 + num * (double)((float)i - 0.5f));
			}
			array[1, 0] = 0.5 * (array[0, 0] + num * num4);
			int num5 = 1;
			int num6 = 4;
			while (num5 < num2)
			{
				array[1, num5] = ((double)num6 * array[1, num5 - 1] - array[0, num5 - 1]) / (double)(num6 - 1);
				num5++;
				num6 *= 4;
			}
			for (int i = 0; i < num2; i++)
			{
				array[0, i] = array[1, i];
			}
			num2++;
			num3 *= 2;
			num *= 0.5;
		}
		return array[0, p4 - 1];
	}

	public static double GaussianQuadrature(Func<double, double> p1, double p2, double p3)
	{
		double num = 0.5 * (p3 - p2);
		double num2 = 0.5 * (p3 + p2);
		double num3 = 0.0;
		for (int i = 0; i < 5; i++)
		{
			num3 += coeff[i] * p1(num * root[i] + num2);
		}
		return num3 * num;
	}
}
