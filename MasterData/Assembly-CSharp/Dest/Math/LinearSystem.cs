using System;

namespace Dest.Math;

public static class LinearSystem
{
	public static bool Solve2(double[,] _1, double[] _1, out double[] _1, double _1 = 1E-05)
	{
		double num = _1[0, 0] * _1[1, 1] - _1[0, 1] * _1[1, 0];
		if (System.Math.Abs(num) < _1)
		{
			_1 = null;
			return false;
		}
		double num2 = 1.0 / num;
		_1 = new double[2];
		_1[0] = (_1[1, 1] * _1[0] - _1[0, 1] * _1[1]) * num2;
		_1[1] = (_1[0, 0] * _1[1] - _1[1, 0] * _1[0]) * num2;
		return true;
	}

	public static bool Solve2(double[,] _1, double[] _1, out Vector2D _1, double _1 = 1E-05)
	{
		_1 = default;
		bool flag = Solve2(_1, _1, out double[] _2, _1);
		if (flag)
		{
			_1.x = _2[0];
			_1.y = _2[1];
			return flag;
		}
		_1 = Vector2Dex.Zero;
		return flag;
	}

	public static bool Solve3(double[,] _1, double[] _1, out double[] _1, double _1 = 1E-05)
	{
		double[,] array = new double[3, 3]
		{
			{
				_1[1, 1] * _1[2, 2] - _1[1, 2] * _1[2, 1],
				_1[0, 2] * _1[2, 1] - _1[0, 1] * _1[2, 2],
				_1[0, 1] * _1[1, 2] - _1[0, 2] * _1[1, 1]
			},
			{
				_1[1, 2] * _1[2, 0] - _1[1, 0] * _1[2, 2],
				_1[0, 0] * _1[2, 2] - _1[0, 2] * _1[2, 0],
				_1[0, 2] * _1[1, 0] - _1[0, 0] * _1[1, 2]
			},
			{
				_1[1, 0] * _1[2, 1] - _1[1, 1] * _1[2, 0],
				_1[0, 1] * _1[2, 0] - _1[0, 0] * _1[2, 1],
				_1[0, 0] * _1[1, 1] - _1[0, 1] * _1[1, 0]
			}
		};
		double num = _1[0, 0] * array[0, 0] + _1[0, 1] * array[1, 0] + _1[0, 2] * array[2, 0];
		if (System.Math.Abs(num) < _1)
		{
			_1 = null;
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
		_1 = new double[3];
		_1[0] = array[0, 0] * _1[0] + array[0, 1] * _1[1] + array[0, 2] * _1[2];
		_1[1] = array[1, 0] * _1[0] + array[1, 1] * _1[1] + array[1, 2] * _1[2];
		_1[2] = array[2, 0] * _1[0] + array[2, 1] * _1[1] + array[2, 2] * _1[2];
		return true;
	}

	public static bool Solve3(double[,] _1, double[] _1, out Vector3D _1, double _1 = 1E-05)
	{
		_1 = default;
		bool flag = Solve3(_1, _1, out double[] _2, _1);
		if (flag)
		{
			_1.x = _2[0];
			_1.y = _2[1];
			_1.z = _2[2];
			return flag;
		}
		_1 = Vector3Dex.Zero;
		return flag;
	}

	private static void SwapRows(double[,] _1, int _1, int _1, int _1)
	{
		if (_1 != _1)
		{
			for (int i = 0; i < _1; i++)
			{
				double num = _1[_1, i];
				_1[_1, i] = _1[_1, i];
				_1[_1, i] = num;
			}
		}
	}

	public static bool Solve(double[,] _1, double[] _1, out double[] _1)
	{
		if (_1.GetLength(0) != _1.GetLength(1) || _1.GetLength(0) != _1.Length)
		{
			_1 = null;
			return false;
		}
		int length = _1.GetLength(1);
		double[,] array = new double[_1.GetLength(0), _1.GetLength(1)];
		Buffer.BlockCopy(_1, 0, array, 0, _1.Length * 8);
		_1 = new double[length];
		Buffer.BlockCopy(_1, 0, _1, 0, length * 8);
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
				_1 = null;
				return false;
			}
			array4[num2] = true;
			if (num != num2)
			{
				SwapRows(array, num, num2, length);
				double num5 = _1[num];
				_1[num] = _1[num2];
				_1[num2] = num5;
			}
			array3[i] = num;
			array2[i] = num2;
			double num6 = 1.0 / array[num2, num2];
			array[num2, num2] = 1.0;
			for (int k = 0; k < length; k++)
			{
				array[num2, k] *= num6;
			}
			_1[num2] *= num6;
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
					_1[j] -= _1[num2] * num5;
				}
			}
		}
		return true;
	}

	public static bool SolveTridiagonal(double[] _1, double[] _1, double[] _1, double[] _1, out double[] _1)
	{
		int num = _1.Length;
		if (_1[0] == 0.0)
		{
			_1 = null;
			return false;
		}
		double[] array = new double[num - 1];
		double num2 = _1[0];
		double num3 = 1.0 / num2;
		_1 = new double[num];
		_1[0] = _1[0] * num3;
		int num4 = 0;
		for (int i = 1; i < num; i++)
		{
			array[num4] = _1[num4] * num3;
			num2 = _1[i] - _1[num4] * array[num4];
			if (num2 == 0.0)
			{
				_1 = null;
				return false;
			}
			num3 = 1.0 / num2;
			_1[i] = (_1[i] - _1[num4] * _1[num4]) * num3;
			num4++;
		}
		num4 = num - 1;
		for (int i = num - 2; i >= 0; i--)
		{
			_1[i] -= array[i] * _1[num4];
			num4--;
		}
		return true;
	}

	public static bool Inverse(double[,] _1, out double[,] _1)
	{
		if (_1.GetLength(0) != _1.GetLength(1))
		{
			_1 = null;
			return false;
		}
		int length = _1.GetLength(0);
		_1 = new double[length, length];
		Buffer.BlockCopy(_1, 0, _1, 0, _1.Length * 8);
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
						double num4 = System.Math.Abs(_1[j, k]);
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
				_1 = null;
				return false;
			}
			array3[num2] = true;
			if (num != num2)
			{
				SwapRows(_1, num, num2, length);
			}
			array2[i] = num;
			array[i] = num2;
			double num5 = 1.0 / _1[num2, num2];
			_1[num2, num2] = 1.0;
			for (int k = 0; k < length; k++)
			{
				_1[num2, k] *= num5;
			}
			for (int j = 0; j < length; j++)
			{
				if (j != num2)
				{
					double num6 = _1[j, num2];
					_1[j, num2] = 0.0;
					for (int k = 0; k < length; k++)
					{
						_1[j, k] -= _1[num2, k] * num6;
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
					double num6 = _1[k, array2[j]];
					_1[k, array2[j]] = _1[k, array[j]];
					_1[k, array[j]] = num6;
				}
			}
		}
		return true;
	}
}
