using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ErasableRedPointProvider : IErasableRedPointProvider
{
	private List<int> _0024tcb = new List<int>();

	private Dictionary<int, int> _0024Tcb = new Dictionary<int, int>();

	private Dictionary<int, List<int>> _0024ucb = new Dictionary<int, List<int>>();

	public bool _0024DUd(int _1)
	{
		return _0024tcb.Contains(_1);
	}

	public bool _0024eUd(int _1)
	{
		return _0024tcb.Remove(_1);
	}

	public bool _0024EUd(int _1)
	{
		if (_0024DUd(_1))
		{
			return false;
		}
		_0024tcb.Add(_1);
		return true;
	}

	public bool _0024FUd()
	{
		return _0024tcb.Count > 0;
	}

	public IEnumerable<int> _0024fUd()
	{
		return _0024tcb;
	}

	public void _0024gUd()
	{
		_0024tcb.Clear();
	}

	public void _0024GUd()
	{
		_0024Tcb.Clear();
	}

	public bool _0024hUd(int _1)
	{
		if (_0024Tcb.ContainsKey(_1))
		{
			_0024Tcb.Remove(_1);
			return true;
		}
		return false;
	}

	public bool _0024HUd(int _1, out int _1)
	{
		return _0024Tcb.TryGetValue(_1, out _1);
	}

	public bool _0024iUd(int _1, int _1)
	{
		if (_0024Tcb.TryGetValue(_1, out var _))
		{
			return false;
		}
		_0024Tcb.Add(_1, _1);
		return true;
	}

	public void _0024IUd()
	{
		_0024ucb.Clear();
	}

	public bool _0024jUd(int _1)
	{
		if (_0024ucb.ContainsKey(_1))
		{
			_0024ucb.Remove(_1);
			return true;
		}
		return false;
	}

	public bool _0024JUd(int _1, out List<int> _1)
	{
		return _0024ucb.TryGetValue(_1, out _1);
	}

	public bool _0024kUd(int _1, List<int> _1)
	{
		if (_0024ucb.ContainsKey(_1))
		{
			return false;
		}
		_0024ucb.Add(_1, _1);
		return true;
	}

	public Dictionary<int, int>.Enumerator _0024piB()
	{
		return _0024Tcb.GetEnumerator();
	}

	public Dictionary<int, List<int>>.Enumerator _0024PiB()
	{
		return _0024ucb.GetEnumerator();
	}
}
