using System;

namespace BlackJack.ProjectU.Common;

public class NumericalCalcParam
{
	private readonly object[] _0024mR;

	private readonly int[] _0024MR;

	public NumericalCalcParam(int p1, int p2)
	{
		if (p1 > 0)
		{
			_0024MR = new int[p1];
		}
		if (p2 > 0)
		{
			_0024mR = new object[p2];
		}
	}

	public T _0024ZmA<T>(int p1) where T : class
	{
		if (p1 < 0 || _0024mR == null || p1 >= _0024mR.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return (T)_0024mR[p1];
	}

	public void _0024aMA(int p1, object p2)
	{
		if (p1 < 0 || _0024mR == null || p1 >= _0024mR.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024mR[p1] = p2;
	}

	public int _0024AMA(int p1)
	{
		if (p1 < 0 || _0024MR == null || p1 >= _0024MR.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return _0024MR[p1];
	}

	public void _0024bMA(int p1, int p2)
	{
		if (p1 < 0 || _0024MR == null || p1 >= _0024MR.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024MR[p1] = p2;
	}
}
