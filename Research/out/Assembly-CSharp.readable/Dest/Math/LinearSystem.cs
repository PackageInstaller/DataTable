using System;

namespace Dest.Math;

public static class LinearSystem
{
	public static bool Solve2(double[,] p1, double[] p2, out double[] p3, double p4 = 1E-05)
	{
		double num = p1[0, 0] * p1[1, 1] - p1[0, 1] * p1[1, 0];
		if (System.Math.Abs(num) < p4)
		{
			p3 = null;
			return false;
		}
		double num2 = 1.0 / num;
		p3 = new double[2];
		p3[0] = (p1[1, 1] * p2[0] - p1[0, 1] * p2[1]) * num2;
		p3[1] = (p1[0, 0] * p2[1] - p1[1, 0] * p2[0]) * num2;
		return true;
	}

	public static bool Solve2(double[,] p1, double[] p2, out Vector2D p3, double p4 = 1E-05)
	{
		p3 = default;
		bool flag = Solve2(p1, p2, out double[] p5, p4);
		if (flag)
		{
			p3.x = p5[0];
			p3.y = p5[1];
			return flag;
		}
		p3 = Vector2Dex.Zero;
		return flag;
	}

	public static bool Solve3(double[,] p1, double[] p2, out double[] p3, double p4 = 1E-05)
	{
		double[,] array = new double[3, 3]
		{
			{
				p1[1, 1] * p1[2, 2] - p1[1, 2] * p1[2, 1],
				p1[0, 2] * p1[2, 1] - p1[0, 1] * p1[2, 2],
				p1[0, 1] * p1[1, 2] - p1[0, 2] * p1[1, 1]
			},
			{
				p1[1, 2] * p1[2, 0] - p1[1, 0] * p1[2, 2],
				p1[0, 0] * p1[2, 2] - p1[0, 2] * p1[2, 0],
				p1[0, 2] * p1[1, 0] - p1[0, 0] * p1[1, 2]
			},
			{
				p1[1, 0] * p1[2, 1] - p1[1, 1] * p1[2, 0],
				p1[0, 1] * p1[2, 0] - p1[0, 0] * p1[2, 1],
				p1[0, 0] * p1[1, 1] - p1[0, 1] * p1[1, 0]
			}
		};
		double num = p1[0, 0] * array[0, 0] + p1[0, 1] * array[1, 0] + p1[0, 2] * array[2, 0];
		if (System.Math.Abs(num) < p4)
		{
			p3 = null;
			return false;
		}
		double num2 = 1.0 / num;
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				array[i, j] *= num2;
			}
		}
		p3 = new double[3];
		p3[0] = array[0, 0] * p2[0] + array[0, 1] * p2[1] + array[0, 2] * p2[2];
		p3[1] = array[1, 0] * p2[0] + array[1, 1] * p2[1] + array[1, 2] * p2[2];
		p3[2] = array[2, 0] * p2[0] + array[2, 1] * p2[1] + array[2, 2] * p2[2];
		return true;
	}

	public static bool Solve3(double[,] p1, double[] p2, out Vector3D p3, double p4 = 1E-05)
	{
		p3 = default;
		bool flag = Solve3(p1, p2, out double[] p5, p4);
		if (flag)
		{
			p3.x = p5[0];
			p3.y = p5[1];
			p3.z = p5[2];
			return flag;
		}
		p3 = Vector3Dex.Zero;
		return flag;
	}

	private static void SwapRows(double[,] p1, int p2, int p3, int p4)
	{
		if (p2 != p3)
		{
			for (int i = 0; i < p4; i++)
			{
				double num = p1[p2, i];
				p1[p2, i] = p1[p3, i];
				p1[p3, i] = num;
			}
		}
	}

	public static bool Solve(double[,] p1, double[] p2, out double[] p3)
	{
		if (p1.GetLength(0) != p1.GetLength(1) || p1.GetLength(0) != p2.Length)
		{
			p3 = null;
			return false;
		}
		int length = p1.GetLength(1);
		double[,] array = new double[p1.GetLength(0), p1.GetLength(1)];
		Buffer.BlockCopy(p1, 0, array, 0, p1.Length * 8);
		p3 = new double[length];
		Buffer.BlockCopy(p2, 0, p3, 0, length * 8);
		int[] array2 = new int[length];
		int[] array3 = new int[length];
		bool[] array4 = new bool[length];
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < length; i++)
		{
			double num3 = 0.0;
			for (int j = 0; j < length; j++)
			{
				if (array4[j])
				{
					continue;
				}
				for (int k = 0; k < length; k++)
				{
					if (!array4[k])
					{
						double num4 = System.Math.Abs(array[j, k]);
						if (num4 > num3)
						{
							num3 = num4;
							num = j;
							num2 = k;
						}
					}
				}
			}
			if (num3 == 0.0)
			{
				p3 = null;
				return false;
			}
			array4[num2] = true;
			if (num != num2)
			{
				SwapRows(array, num, num2, length);
				double num5 = p3[num];
				p3[num] = p3[num2];
				p3[num2] = num5;
			}
			array3[i] = num;
			array2[i] = num2;
			double num6 = 1.0 / array[num2, num2];
			array[num2, num2] = 1.0;
			for (int k = 0; k < length; k++)
			{
				array[num2, k] *= num6;
			}
			p3[num2] *= num6;
			for (int j = 0; j < length; j++)
			{
				if (j != num2)
				{
					double num5 = array[j, num2];
					array[j, num2] = 0.0;
					for (int k = 0; k < length; k++)
					{
						array[j, k] -= array[num2, k] * num5;
					}
					p3[j] -= p3[num2] * num5;
				}
			}
		}
		return true;
	}

	public static bool SolveTridiagonal(double[] p1, double[] p2, double[] p3, double[] p4, out double[] p5)
	{
		int num = p2.Length;
		if (p2[0] == 0.0)
		{
			p5 = null;
			return false;
		}
		double[] array = new double[num - 1];
		double num2 = p2[0];
		double num3 = 1.0 / num2;
		p5 = new double[num];
		p5[0] = p4[0] * num3;
		int num4 = 0;
		for (int i = 1; i < num; i++)
		{
			array[num4] = p3[num4] * num3;
			num2 = p2[i] - p1[num4] * array[num4];
			if (num2 == 0.0)
			{
				p5 = null;
				return false;
			}
			num3 = 1.0 / num2;
			p5[i] = (p4[i] - p1[num4] * p5[num4]) * num3;
			num4++;
		}
		num4 = num - 1;
		for (int i = num - 2; i >= 0; i--)
		{
			p5[i] -= array[i] * p5[num4];
			num4--;
		}
		return true;
	}

	public static bool Inverse(double[,] p1, out double[,] p2)
	{
		if (p1.GetLength(0) != p1.GetLength(1))
		{
			p2 = null;
			return false;
		}
		int length = p1.GetLength(0);
		p2 = new double[length, length];
		Buffer.BlockCopy(p1, 0, p2, 0, p1.Length * 8);
		int[] array = new int[length];
		int[] array2 = new int[length];
		bool[] array3 = new bool[length];
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < length; i++)
		{
			double num3 = 0.0;
			for (int j = 0; j < length; j++)
			{
				if (array3[j])
				{
					continue;
				}
				for (int k = 0; k < length; k++)
				{
					if (!array3[k])
					{
						double num4 = System.Math.Abs(p2[j, k]);
						if (num4 > num3)
						{
							num3 = num4;
							num = j;
							num2 = k;
						}
					}
				}
			}
			if (num3 == 0.0)
			{
				p2 = null;
				return false;
			}
			array3[num2] = true;
			if (num != num2)
			{
				SwapRows(p2, num, num2, length);
			}
			array2[i] = num;
			array[i] = num2;
			double num5 = 1.0 / p2[num2, num2];
			p2[num2, num2] = 1.0;
			for (int k = 0; k < length; k++)
			{
				p2[num2, k] *= num5;
			}
			for (int j = 0; j < length; j++)
			{
				if (j != num2)
				{
					double num6 = p2[j, num2];
					p2[j, num2] = 0.0;
					for (int k = 0; k < length; k++)
					{
						p2[j, k] -= p2[num2, k] * num6;
					}
				}
			}
		}
		for (int j = length - 1; j >= 0; j--)
		{
			if (array2[j] != array[j])
			{
				for (int k = 0; k < length; k++)
				{
					double num6 = p2[k, array2[j]];
					p2[k, array2[j]] = p2[k, array[j]];
					p2[k, array[j]] = num6;
				}
			}
		}
		return true;
	}
}
