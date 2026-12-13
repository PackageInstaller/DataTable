using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ErasableRedPointProvider : IErasableRedPointProvider
{
	private List<int> _0024Peb = new List<int>();

	private Dictionary<int, int> _0024qeb = new Dictionary<int, int>();

	private Dictionary<int, List<int>> _0024Qeb = new Dictionary<int, List<int>>();

	public bool _0024Nzd(int _1)
	{
		return _0024Peb.Contains(_1);
	}

	public bool _0024ozd(int _1)
	{
		return _0024Peb.Remove(_1);
	}

	public bool _0024Ozd(int _1)
	{
		if (_0024Nzd(_1))
		{
			return false;
		}
		_0024Peb.Add(_1);
		return true;
	}

	public bool _0024Pzd()
	{
		return _0024Peb.Count > 0;
	}

	public IEnumerable<int> _0024pzd()
	{
		return _0024Peb;
	}

	public void _0024qzd()
	{
		_0024Peb.Clear();
	}

	public void _0024Qzd()
	{
		_0024qeb.Clear();
	}

	public bool _0024rzd(int _1)
	{
		if (_0024qeb.ContainsKey(_1))
		{
			_0024qeb.Remove(_1);
			return true;
		}
		return false;
	}

	public bool _0024Rzd(int _1, out int _1)
	{
		return _0024qeb.TryGetValue(_1, out _1);
	}

	public bool _0024szd(int _1, int _1)
	{
		if (_0024qeb.TryGetValue(_1, out var _))
		{
			return false;
		}
		_0024qeb.Add(_1, _1);
		return true;
	}

	public void _0024Szd()
	{
		_0024Qeb.Clear();
	}

	public bool _0024tzd(int _1)
	{
		if (_0024Qeb.ContainsKey(_1))
		{
			_0024Qeb.Remove(_1);
			return true;
		}
		return false;
	}

	public bool _0024Tzd(int _1, out List<int> _1)
	{
		return _0024Qeb.TryGetValue(_1, out _1);
	}

	public bool _0024uzd(int _1, List<int> _1)
	{
		if (_0024Qeb.ContainsKey(_1))
		{
			return false;
		}
		_0024Qeb.Add(_1, _1);
		return true;
	}

	public Dictionary<int, int>.Enumerator _0024bjB()
	{
		return _0024qeb.GetEnumerator();
	}

	public Dictionary<int, List<int>>.Enumerator _0024BjB()
	{
		return _0024Qeb.GetEnumerator();
	}
}
