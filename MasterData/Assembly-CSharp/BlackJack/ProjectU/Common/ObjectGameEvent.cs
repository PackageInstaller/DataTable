using System;

namespace BlackJack.ProjectU.Common;

public class ObjectGameEvent : GameEvent
{
	private readonly object[] _0024IEA;

	public ObjectGameEvent(GameEventIdDefine _1, int _1)
		: base(_1)
	{
		_0024IEA = new object[_1];
	}

	public T _0024Bhb<T>(int _1)
	{
		if (_1 < 0 || _1 >= _0024IEA.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return (T)_0024IEA[_1];
	}

	public void _0024chb(int _1, object _1)
	{
		if (_1 < 0 || _1 >= _0024IEA.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024IEA[_1] = _1;
	}

	public int _0024Chb()
	{
		return _0024IEA.Length;
	}
}
