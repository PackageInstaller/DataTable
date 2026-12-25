using System;

namespace Dest.Math;

public static class EigenDecomposition
{
	private static void Tridiagonal2(double[] p1, double[] p2, double[,] p3, out bool p4)
	{
		p1[0] = p3[0, 0];
		p1[1] = p3[1, 1];
		p2[0] = p3[0, 1];
		p2[1] = 0.0;
		p3[0, 0] = 1.0;
		p3[0, 1] = 0.0;
		p3[1, 0] = 0.0;
		p3[1, 1] = 1.0;
		p4 = true;
	}

	private static void Tridiagonal3(double[] p1, double[] p2, double[,] p3, out bool p4)
	{
		double num = p3[0, 0];
		double num2 = p3[0, 1];
		double num3 = p3[0, 2];
		double num4 = p3[1, 1];
		double num5 = p3[1, 2];
		double num6 = p3[2, 2];
		p1[0] = num;
		p2[2] = 0.0;
		if (System.Math.Abs(num3) > 1E-05)
		{
			double num7 = System.Math.Sqrt(num2 * num2 + num3 * num3);
			double num8 = 1.0 / num7;
			num2 *= num8;
			num3 *= num8;
			double num9 = 2.0 * num2 * num5 + num3 * (num6 - num4);
			p1[1] = num4 + num3 * num9;
			p1[2] = num6 - num3 * num9;
			p2[0] = num7;
			p2[1] = num5 - num2 * num9;
			p3[0, 0] = 1.0;
			p3[0, 1] = 0.0;
			p3[0, 2] = 0.0;
			p3[1, 0] = 0.0;
			p3[1, 1] = num2;
			p3[1, 2] = num3;
			p3[2, 0] = 0.0;
			p3[2, 1] = num3;
			p3[2, 2] = 0.0 - num2;
			p4 = false;
		}
		else
		{
			p1[1] = num4;
			p1[2] = num6;
			p2[0] = num2;
			p2[1] = num5;
			p3[0, 0] = 1.0;
			p3[0, 1] = 0.0;
			p3[0, 2] = 0.0;
			p3[1, 0] = 0.0;
			p3[1, 1] = 1.0;
			p3[1, 2] = 0.0;
			p3[2, 0] = 0.0;
			p3[2, 1] = 0.0;
			p3[2, 2] = 1.0;
			p4 = true;
		}
	}

	private static void TridiagonalN(double[] p1, double[] p2, double[,] p3, out bool p4)
	{
		int num = p1.Length;
		int num2 = num - 1;
		int num3 = num - 2;
		while (num2 >= 1)
		{
			double num4 = 0.0;
			double num5 = 0.0;
			if (num3 > 0)
			{
				for (int i = 0; i <= num3; i++)
				{
					num5 += System.Math.Abs(p3[num2, i]);
				}
				if (num5 == 0.0)
				{
					p2[num2] = p3[num2, num3];
				}
				else
				{
					double num6 = 1.0 / num5;
					for (int i = 0; i <= num3; i++)
					{
						p3[num2, i] *= num6;
						num4 += p3[num2, i] * p3[num2, i];
					}
					double num7 = p3[num2, num3];
					double num8 = System.Math.Sqrt(num4);
					if (num7 > 0.0)
					{
						num8 = 0.0 - num8;
					}
					p2[num2] = num5 * num8;
					num4 -= num7 * num8;
					p3[num2, num3] = num7 - num8;
					num7 = 0.0;
					double num9 = 1.0 / num4;
					for (int j = 0; j <= num3; j++)
					{
						p3[j, num2] = p3[num2, j] * num9;
						num8 = 0.0;
						for (int i = 0; i <= j; i++)
						{
							num8 += p3[j, i] * p3[num2, i];
						}
						for (int i = j + 1; i <= num3; i++)
						{
							num8 += p3[i, j] * p3[num2, i];
						}
						p2[j] = num8 * num9;
						num7 += p2[j] * p3[num2, j];
					}
					double num10 = 0.5 * num7 * num9;
					for (int j = 0; j <= num3; j++)
					{
						num7 = p3[num2, j];
						num8 = (p2[j] -= num10 * num7);
						for (int i = 0; i <= j; i++)
						{
							p3[j, i] -= num7 * p2[i] + num8 * p3[num2, i];
						}
					}
				}
			}
			else
			{
				p2[num2] = p3[num2, num3];
			}
			p1[num2] = num4;
			num2--;
			num3--;
		}
		p1[0] = 0.0;
		p2[0] = 0.0;
		num2 = 0;
		num3 = -1;
		while (num2 <= num - 1)
		{
			if (p1[num2] != 0.0)
			{
				for (int j = 0; j <= num3; j++)
				{
					double num11 = 0.0;
					for (int i = 0; i <= num3; i++)
					{
						num11 += p3[num2, i] * p3[i, j];
					}
					for (int i = 0; i <= num3; i++)
					{
						p3[i, j] -= num11 * p3[i, num2];
					}
				}
			}
			p1[num2] = p3[num2, num2];
			p3[num2, num2] = 1.0;
			for (int j = 0; j <= num3; j++)
			{
				p3[j, num2] = 0.0;
				p3[num2, j] = 0.0;
			}
			num2++;
			num3++;
		}
		num2 = 1;
		num3 = 0;
		while (num2 < num)
		{
			p2[num3] = p2[num2];
			num2++;
			num3++;
		}
		p2[num - 1] = 0.0;
		p4 = num % 2 == 0;
	}

	private static bool QLAlgorithm(double[] p1, double[] p2, double[,] p3)
	{
		int num = 32;
		int num2 = p1.Length;
		for (int i = 0; i < num2; i++)
		{
			int j;
			for (j = 0; j < num; j++)
			{
				int k;
				for (k = i; k <= num2 - 2; k++)
				{
					double num3 = System.Math.Abs(p1[k]) + System.Math.Abs(p1[k + 1]);
					if (System.Math.Abs(p2[k]) + num3 == num3)
					{
						break;
					}
				}
				if (k == i)
				{
					break;
				}
				double num4 = (p1[i + 1] - p1[i]) / (2.0 * p2[i]);
				double num5 = System.Math.Sqrt(num4 * num4 + 1.0);
				num4 = ((!(num4 < 0.0)) ? (p1[k] - p1[i] + p2[i] / (num4 + num5)) : (p1[k] - p1[i] + p2[i] / (num4 - num5)));
				double num6 = 1.0;
				double num7 = 1.0;
				double num8 = 0.0;
				for (int num9 = k - 1; num9 >= i; num9--)
				{
					double num10 = num6 * p2[num9];
					double num11 = num7 * p2[num9];
					if (System.Math.Abs(num10) >= System.Math.Abs(num4))
					{
						num7 = num4 / num10;
						num5 = System.Math.Sqrt(num7 * num7 + 1.0);
						p2[num9 + 1] = num10 * num5;
						num6 = 1.0 / num5;
						num7 *= num6;
					}
					else
					{
						num6 = num10 / num4;
						num5 = System.Math.Sqrt(num6 * num6 + 1.0);
						p2[num9 + 1] = num4 * num5;
						num7 = 1.0 / num5;
						num6 *= num7;
					}
					num4 = p1[num9 + 1] - num8;
					num5 = (p1[num9] - num4) * num6 + 2.0 * num11 * num7;
					num8 = num6 * num5;
					p1[num9 + 1] = num4 + num8;
					num4 = num7 * num5 - num11;
					for (int l = 0; l < num2; l++)
					{
						num10 = p3[l, num9 + 1];
						p3[l, num9 + 1] = num6 * p3[l, num9] + num7 * num10;
						p3[l, num9] = num7 * p3[l, num9] - num6 * num10;
					}
				}
				p1[i] -= num8;
				p2[i] = num4;
				p2[k] = 0.0;
			}
			if (j == num)
			{
				return false;
			}
		}
		return true;
	}

	private static void IncreasingSort(double[] p1, double[] p2, double[,] p3, ref bool p4)
	{
		int num = p1.Length;
		for (int i = 0; i <= num - 2; i++)
		{
			int num2 = i;
			double num3 = p1[num2];
			for (int j = i + 1; j < num; j++)
			{
				if (p1[j] < num3)
				{
					num2 = j;
					num3 = p1[num2];
				}
			}
			if (num2 != i)
			{
				p1[num2] = p1[i];
				p1[i] = num3;
				for (int j = 0; j < num; j++)
				{
					double num4 = p3[j, i];
					p3[j, i] = p3[j, num2];
					p3[j, num2] = num4;
					p4 = !p4;
				}
			}
		}
	}

	private static void DecreasingSort(double[] p1, double[] p2, double[,] p3, ref bool p4)
	{
		int num = p1.Length;
		for (int i = 0; i <= num - 2; i++)
		{
			int num2 = i;
			double num3 = p1[num2];
			for (int j = i + 1; j < num; j++)
			{
				if (p1[j] > num3)
				{
					num2 = j;
					num3 = p1[num2];
				}
			}
			if (num2 != i)
			{
				p1[num2] = p1[i];
				p1[i] = num3;
				for (int j = 0; j < num; j++)
				{
					double num4 = p3[j, i];
					p3[j, i] = p3[j, num2];
					p3[j, num2] = num4;
					p4 = !p4;
				}
			}
		}
	}

	private static void GuaranteeRotation(double[,] p1, bool p2)
	{
		if (!p2)
		{
			int length = p1.GetLength(0);
			for (int i = 0; i < length; i++)
			{
				p1[i, 0] = 0.0 - p1[i, 0];
			}
		}
	}

	public static EigenData Solve(double[,] p1, bool p2)
	{
		int length;
		if ((length = p1.GetLength(0)) != p1.GetLength(1))
		{
			return null;
		}
		if (length < 2)
		{
			return null;
		}
		double[,] array = new double[length, length];
		Buffer.BlockCopy(p1, 0, array, 0, p1.Length * 8);
		double[] p3 = new double[length];
		double[] p4 = new double[length];
		bool p5;
		switch (length)
		{
		case 2:
			Tridiagonal2(p3, p4, array, out p5);
			break;
		case 3:
			Tridiagonal3(p3, p4, array, out p5);
			break;
		default:
			TridiagonalN(p3, p4, array, out p5);
			break;
		}
		QLAlgorithm(p3, p4, array);
		if (p2)
		{
			IncreasingSort(p3, p4, array, ref p5);
		}
		else
		{
			DecreasingSort(p3, p4, array, ref p5);
		}
		GuaranteeRotation(array, p5);
		return new EigenData(p3, array);
	}
}
