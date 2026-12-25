using System;

namespace BlackJack.ProjectU.Common;

public class ObjectGameEvent : GameEvent
{
	private readonly object[] _0024AfA;

	public ObjectGameEvent(GameEventIdDefine p1, int p2)
		: base(p1)
	{
		_0024AfA = new object[p2];
	}

	public T _0024HHb<T>(int p1)
	{
		if (p1 < 0 || p1 >= _0024AfA.Length)
		{
			throw new IndexOutOfRangeException();
		}
		return (T)_0024AfA[p1];
	}

	public void _0024iHb(int p1, object p2)
	{
		if (p1 < 0 || p1 >= _0024AfA.Length)
		{
			throw new IndexOutOfRangeException();
		}
		_0024AfA[p1] = p2;
	}

	public int _0024IHb()
	{
		return _0024AfA.Length;
	}
}
