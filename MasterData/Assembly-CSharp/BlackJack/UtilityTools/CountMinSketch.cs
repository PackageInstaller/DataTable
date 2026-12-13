using System;

namespace BlackJack.UtilityTools;

public class CountMinSketch
{
	private const ulong VERY_LARGE_PRIME = 2305843009213693951uL;

	private double _epsilon;

	private double _delta;

	private ulong[][] _matrix;

	private uint _width;

	private uint _depth;

	private ulong[] _a;

	private ulong[] _b;

	private ulong _count;

	public CountMinSketch(double _1, double _1)
	{
		_width = (uint)Math.Ceiling(Math.E / _1);
		_depth = (uint)Math.Ceiling(Math.Log(1.0 / _1));
		_epsilon = _1;
		_delta = _1;
		Reset();
	}

	public CountMinSketch Add(ulong _1)
	{
		for (int i = 0; i < _depth; i++)
		{
			_matrix[i][Hash(i, _1)]++;
		}
		_count++;
		return this;
	}

	public ulong Count(ulong _1)
	{
		ulong num = ulong.MaxValue;
		for (int i = 0; i < _depth; i++)
		{
			num = Math.Min(num, _matrix[i][Hash(i, _1)]);
		}
		return num;
	}

	public CountMinSketch Reset()
	{
		Random random = new Random();
		_matrix = new ulong[_depth][];
		_a = new ulong[_depth];
		_b = new ulong[_depth];
		for (int i = 0; i < _depth; i++)
		{
			_matrix[i] = new ulong[_width];
			bool flag;
			ulong num;
			ulong num2;
			do
			{
				flag = true;
				num = (ulong)random.Next(1, (int)(_depth * 1000));
				num2 = (ulong)random.Next(1, (int)(_depth * 1000));
				for (int j = 0; j < i; j++)
				{
					if (_a[j] * num2 == _b[j] * num)
					{
						flag = false;
						break;
					}
				}
			}
			while (!flag);
			_a[i] = num;
			_b[i] = num2;
			if (_a[i] >= 2305843009213693951L || _b[i] >= 2305843009213693951L)
			{
				throw new ArgumentException("Hash function parameters must be 0 < a < P && b < P");
			}
		}
		return this;
	}

	public ulong Hash(int _1, ulong _1)
	{
		return (_a[_1] * _1 + _b[_1]) % 2305843009213693951L % _width;
	}
}
