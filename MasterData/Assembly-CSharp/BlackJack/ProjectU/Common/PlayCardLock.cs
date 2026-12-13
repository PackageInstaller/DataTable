using System;

namespace BlackJack.ProjectU.Common;

public class PlayCardLock
{
	private bool _0024RQ;

	private Action _0024sQ;

	public void _0024jKA()
	{
		_0024RQ = true;
	}

	public void _0024JKA()
	{
		_0024RQ = false;
		if (_0024sQ != null)
		{
			_0024sQ();
		}
	}

	public bool _0024kKA()
	{
		return _0024RQ;
	}

	public void _0024KKA(Action _1)
	{
		_0024sQ = (Action)Delegate.Combine(_0024sQ, _1);
	}

	public void _0024lKA(Action _1)
	{
		_0024sQ = (Action)Delegate.Remove(_0024sQ, _1);
	}
}
