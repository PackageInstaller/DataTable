using System;

namespace BlackJack.ProjectU.Common;

public class PlayCardLock
{
	private bool _0024Fr;

	private Action _0024gr;

	public void _0024DlA()
	{
		_0024Fr = true;
	}

	public void _0024elA()
	{
		_0024Fr = false;
		if (_0024gr != null)
		{
			_0024gr();
		}
	}

	public bool _0024ElA()
	{
		return _0024Fr;
	}

	public void _0024flA(Action p1)
	{
		_0024gr = (Action)Delegate.Combine(_0024gr, p1);
	}

	public void _0024FlA(Action p1)
	{
		_0024gr = (Action)Delegate.Remove(_0024gr, p1);
	}
}
