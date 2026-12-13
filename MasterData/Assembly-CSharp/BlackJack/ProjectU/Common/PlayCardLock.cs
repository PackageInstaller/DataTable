using System;

namespace BlackJack.ProjectU.Common;

public class PlayCardLock
{
	private bool _0024VQ;

	private Action _0024wQ;

	public void _0024NKA()
	{
		_0024VQ = true;
	}

	public void _0024oKA()
	{
		_0024VQ = false;
		if (_0024wQ != null)
		{
			_0024wQ();
		}
	}

	public bool _0024OKA()
	{
		return _0024VQ;
	}

	public void _0024pKA(Action _1)
	{
		_0024wQ = (Action)Delegate.Combine(_0024wQ, _1);
	}

	public void _0024PKA(Action _1)
	{
		_0024wQ = (Action)Delegate.Remove(_0024wQ, _1);
	}
}
