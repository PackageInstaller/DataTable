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

	public CountMinSketch(double p1, double p2)
	{
		_width = (uint)Math.Ceiling(Math.E / p1);
		_depth = (uint)Math.Ceiling(Math.Log(1.0 / p2));
		_epsilon = p1;
		_delta = p2;
		Reset();
	}

	public CountMinSketch Add(ulong p1)
	{
		for (int i = 0; i < _depth; i++)
		{
			_matrix[i][Hash(i, p1)]++;
		}
		_count++;
		return this;
	}

	public ulong Count(ulong p1)
	{
		ulong num = ulong.MaxValue;
		for (int i = 0; i < _depth; i++)
		{
			num = Math.Min(num, _matrix[i][Hash(i, p1)]);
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

	public ulong Hash(int p1, ulong p2)
	{
		return (_a[p1] * p2 + _b[p1]) % 2305843009213693951L % _width;
	}
}
