using System;

namespace BlackJack.ProjectU.Common;

public class NumericalCalcParam
{
	private readonly object[] _0024yr;

	private readonly int[] _0024Yr;

	public NumericalCalcParam(int _1, int _1)
	{
		if (_1 > 0)
		{
			_0024Yr = new int[_1];
		}
		if (_1 > 0)
		{
			_0024yr = new object[_1];
		}
	}

	public T _0024fmA<T>(int _1) where T : class
	{
		if (_1 < 0 || _0024yr == null || _1 >= _0024yr.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return (T)_0024yr[_1];
	}

	public void _0024FmA(int _1, object _1)
	{
		if (_1 < 0 || _0024yr == null || _1 >= _0024yr.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024yr[_1] = _1;
	}

	public int _0024gmA(int _1)
	{
		if (_1 < 0 || _0024Yr == null || _1 >= _0024Yr.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return _0024Yr[_1];
	}

	public void _0024GmA(int _1, int _1)
	{
		if (_1 < 0 || _0024Yr == null || _1 >= _0024Yr.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024Yr[_1] = _1;
	}
}
