using System;

namespace BlackJack.ProjectU.Common;

public class NumericalCalcParam
{
	private readonly object[] _0024cR;

	private readonly int[] _0024CR;

	public NumericalCalcParam(int _1, int _1)
	{
		if (_1 > 0)
		{
			_0024CR = new int[_1];
		}
		if (_1 > 0)
		{
			_0024cR = new object[_1];
		}
	}

	public T _0024JmA<T>(int _1) where T : class
	{
		if (_1 < 0 || _0024cR == null || _1 >= _0024cR.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return (T)_0024cR[_1];
	}

	public void _0024kmA(int _1, object _1)
	{
		if (_1 < 0 || _0024cR == null || _1 >= _0024cR.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024cR[_1] = _1;
	}

	public int _0024KmA(int _1)
	{
		if (_1 < 0 || _0024CR == null || _1 >= _0024CR.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return _0024CR[_1];
	}

	public void _0024lmA(int _1, int _1)
	{
		if (_1 < 0 || _0024CR == null || _1 >= _0024CR.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024CR[_1] = _1;
	}
}
