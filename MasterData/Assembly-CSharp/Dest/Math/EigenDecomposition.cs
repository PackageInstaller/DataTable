using System;

namespace Dest.Math;

public static class EigenDecomposition
{
	private static void Tridiagonal2(double[] _1, double[] _1, double[,] _1, out bool _1)
	{
		_1[0] = _1[0, 0];
		_1[1] = _1[1, 1];
		_1[0] = _1[0, 1];
		_1[1] = 0.0;
		_1[0, 0] = 1.0;
		_1[0, 1] = 0.0;
		_1[1, 0] = 0.0;
		_1[1, 1] = 1.0;
		_1 = true;
	}

	private static void Tridiagonal3(double[] _1, double[] _1, double[,] _1, out bool _1)
	{
		double num = _1[0, 0];
		double num2 = _1[0, 1];
		double num3 = _1[0, 2];
		double num4 = _1[1, 1];
		double num5 = _1[1, 2];
		double num6 = _1[2, 2];
		_1[0] = num;
		_1[2] = 0.0;
		if (System.Math.Abs(num3) > 1E-05)
		{
			double num7 = System.Math.Sqrt(num2 * num2 + num3 * num3);
			double num8 = 1.0 / num7;
			num2 *= num8;
			num3 *= num8;
			double num9 = 2.0 * num2 * num5 + num3 * (num6 - num4);
			_1[1] = num4 + num3 * num9;
			_1[2] = num6 - num3 * num9;
			_1[0] = num7;
			_1[1] = num5 - num2 * num9;
			_1[0, 0] = 1.0;
			_1[0, 1] = 0.0;
			_1[0, 2] = 0.0;
			_1[1, 0] = 0.0;
			_1[1, 1] = num2;
			_1[1, 2] = num3;
			_1[2, 0] = 0.0;
			_1[2, 1] = num3;
			_1[2, 2] = 0.0 - num2;
			_1 = false;
		}
		else
		{
			_1[1] = num4;
			_1[2] = num6;
			_1[0] = num2;
			_1[1] = num5;
			_1[0, 0] = 1.0;
			_1[0, 1] = 0.0;
			_1[0, 2] = 0.0;
			_1[1, 0] = 0.0;
			_1[1, 1] = 1.0;
			_1[1, 2] = 0.0;
			_1[2, 0] = 0.0;
			_1[2, 1] = 0.0;
			_1[2, 2] = 1.0;
			_1 = true;
		}
	}

	private static void TridiagonalN(double[] _1, double[] _1, double[,] _1, out bool _1)
	{
		int num = _1.Length;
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
					num5 += System.Math.Abs(_1[num2, i]);
				}
				if (num5 == 0.0)
				{
					_1[num2] = _1[num2, num3];
				}
				else
				{
					double num6 = 1.0 / num5;
					for (int i = 0; i <= num3; i++)
					{
						_1[num2, i] *= num6;
						num4 += _1[num2, i] * _1[num2, i];
					}
					double num7 = _1[num2, num3];
					double num8 = System.Math.Sqrt(num4);
					if (num7 > 0.0)
					{
						num8 = 0.0 - num8;
					}
					_1[num2] = num5 * num8;
					num4 -= num7 * num8;
					_1[num2, num3] = num7 - num8;
					num7 = 0.0;
					double num9 = 1.0 / num4;
					for (int j = 0; j <= num3; j++)
					{
						_1[j, num2] = _1[num2, j] * num9;
						num8 = 0.0;
						for (int i = 0; i <= j; i++)
						{
							num8 += _1[j, i] * _1[num2, i];
						}
						for (int i = j + 1; i <= num3; i++)
						{
							num8 += _1[i, j] * _1[num2, i];
						}
						_1[j] = num8 * num9;
						num7 += _1[j] * _1[num2, j];
					}
					double num10 = 0.5 * num7 * num9;
					for (int j = 0; j <= num3; j++)
					{
						num7 = _1[num2, j];
						num8 = (_1[j] -= num10 * num7);
						for (int i = 0; i <= j; i++)
						{
							_1[j, i] -= num7 * _1[i] + num8 * _1[num2, i];
						}
					}
				}
			}
			else
			{
				_1[num2] = _1[num2, num3];
			}
			_1[num2] = num4;
			num2--;
			num3--;
		}
		_1[0] = 0.0;
		_1[0] = 0.0;
		num2 = 0;
		num3 = -1;
		while (num2 <= num - 1)
		{
			if (_1[num2] != 0.0)
			{
				for (int j = 0; j <= num3; j++)
				{
					double num11 = 0.0;
					for (int i = 0; i <= num3; i++)
					{
						num11 += _1[num2, i] * _1[i, j];
					}
					for (int i = 0; i <= num3; i++)
					{
						_1[i, j] -= num11 * _1[i, num2];
					}
				}
			}
			_1[num2] = _1[num2, num2];
			_1[num2, num2] = 1.0;
			for (int j = 0; j <= num3; j++)
			{
				_1[j, num2] = 0.0;
				_1[num2, j] = 0.0;
			}
			num2++;
			num3++;
		}
		num2 = 1;
		num3 = 0;
		while (num2 < num)
		{
			_1[num3] = _1[num2];
			num2++;
			num3++;
		}
		_1[num - 1] = 0.0;
		_1 = num % 2 == 0;
	}

	private static bool QLAlgorithm(double[] _1, double[] _1, double[,] _1)
	{
		int num = 32;
		int num2 = _1.Length;
		for (int i = 0; i < num2; i++)
		{
			int j;
			for (j = 0; j < num; j++)
			{
				int k;
				for (k = i; k <= num2 - 2; k++)
				{
					double num3 = System.Math.Abs(_1[k]) + System.Math.Abs(_1[k + 1]);
					if (System.Math.Abs(_1[k]) + num3 == num3)
					{
						break;
					}
				}
				if (k == i)
				{
					break;
				}
				double num4 = (_1[i + 1] - _1[i]) / (2.0 * _1[i]);
				double num5 = System.Math.Sqrt(num4 * num4 + 1.0);
				num4 = ((!(num4 < 0.0)) ? (_1[k] - _1[i] + _1[i] / (num4 + num5)) : (_1[k] - _1[i] + _1[i] / (num4 - num5)));
				double num6 = 1.0;
				double num7 = 1.0;
				double num8 = 0.0;
				for (int num9 = k - 1; num9 >= i; num9--)
				{
					double num10 = num6 * _1[num9];
					double num11 = num7 * _1[num9];
					if (System.Math.Abs(num10) >= System.Math.Abs(num4))
					{
						num7 = num4 / num10;
						num5 = System.Math.Sqrt(num7 * num7 + 1.0);
						_1[num9 + 1] = num10 * num5;
						num6 = 1.0 / num5;
						num7 *= num6;
					}
					else
					{
						num6 = num10 / num4;
						num5 = System.Math.Sqrt(num6 * num6 + 1.0);
						_1[num9 + 1] = num4 * num5;
						num7 = 1.0 / num5;
						num6 *= num7;
					}
					num4 = _1[num9 + 1] - num8;
					num5 = (_1[num9] - num4) * num6 + 2.0 * num11 * num7;
					num8 = num6 * num5;
					_1[num9 + 1] = num4 + num8;
					num4 = num7 * num5 - num11;
					for (int l = 0; l < num2; l++)
					{
						num10 = _1[l, num9 + 1];
						_1[l, num9 + 1] = num6 * _1[l, num9] + num7 * num10;
						_1[l, num9] = num7 * _1[l, num9] - num6 * num10;
					}
				}
				_1[i] -= num8;
				_1[i] = num4;
				_1[k] = 0.0;
			}
			if (j == num)
			{
				return false;
			}
		}
		return true;
	}

	private static void IncreasingSort(double[] _1, double[] _1, double[,] _1, ref bool _1)
	{
		int num = _1.Length;
		for (int i = 0; i <= num - 2; i++)
		{
			int num2 = i;
			double num3 = _1[num2];
			for (int j = i + 1; j < num; j++)
			{
				if (_1[j] < num3)
				{
					num2 = j;
					num3 = _1[num2];
				}
			}
			if (num2 != i)
			{
				_1[num2] = _1[i];
				_1[i] = num3;
				for (int j = 0; j < num; j++)
				{
					double num4 = _1[j, i];
					_1[j, i] = _1[j, num2];
					_1[j, num2] = num4;
					_1 = !_1;
				}
			}
		}
	}

	private static void DecreasingSort(double[] _1, double[] _1, double[,] _1, ref bool _1)
	{
		int num = _1.Length;
		for (int i = 0; i <= num - 2; i++)
		{
			int num2 = i;
			double num3 = _1[num2];
			for (int j = i + 1; j < num; j++)
			{
				if (_1[j] > num3)
				{
					num2 = j;
					num3 = _1[num2];
				}
			}
			if (num2 != i)
			{
				_1[num2] = _1[i];
				_1[i] = num3;
				for (int j = 0; j < num; j++)
				{
					double num4 = _1[j, i];
					_1[j, i] = _1[j, num2];
					_1[j, num2] = num4;
					_1 = !_1;
				}
			}
		}
	}

	private static void GuaranteeRotation(double[,] _1, bool _1)
	{
		if (!_1)
		{
			int length = _1.GetLength(0);
			for (int i = 0; i < length; i++)
			{
				_1[i, 0] = 0.0 - _1[i, 0];
			}
		}
	}

	public static EigenData Solve(double[,] _1, bool _1)
	{
		int length;
		if ((length = _1.GetLength(0)) != _1.GetLength(1))
		{
			return null;
		}
		if (length < 2)
		{
			return null;
		}
		double[,] array = new double[length, length];
		Buffer.BlockCopy(_1, 0, array, 0, _1.Length * 8);
		double[] array2 = new double[length];
		double[] array3 = new double[length];
		bool _2;
		switch (length)
		{
		case 2:
			Tridiagonal2(array2, array3, array, out _2);
			break;
		case 3:
			Tridiagonal3(array2, array3, array, out _2);
			break;
		default:
			TridiagonalN(array2, array3, array, out _2);
			break;
		}
		QLAlgorithm(array2, array3, array);
		if (_1)
		{
			IncreasingSort(array2, array3, array, ref _2);
		}
		else
		{
			DecreasingSort(array2, array3, array, ref _2);
		}
		GuaranteeRotation(array, _2);
		return new EigenData(array2, array);
	}
}
