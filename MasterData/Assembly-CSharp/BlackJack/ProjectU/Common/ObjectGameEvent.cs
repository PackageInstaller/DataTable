using System;

namespace BlackJack.ProjectU.Common;

public class ObjectGameEvent : GameEvent
{
	private readonly object[] _0024FEA;

	public ObjectGameEvent(GameEventIdDefine _1, int _1)
		: base(_1)
	{
		_0024FEA = new object[_1];
	}

	public T _0024zGb<T>(int _1)
	{
		if (_1 < 0 || _1 >= _0024FEA.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return (T)_0024FEA[_1];
	}

	public void _0024ZGb(int _1, object _1)
	{
		if (_1 < 0 || _1 >= _0024FEA.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024FEA[_1] = _1;
	}

	public int _0024ahb()
	{
		return _0024FEA.Length;
	}
}
