using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ErasableRedPointProvider : IErasableRedPointProvider
{
	private List<int> _0024nEb = new List<int>();

	private Dictionary<int, int> _0024NEb = new Dictionary<int, int>();

	private Dictionary<int, List<int>> _0024oEb = new Dictionary<int, List<int>>();

	public bool _0024PaD(int p1)
	{
		return _0024nEb.Contains(p1);
	}

	public bool _0024qaD(int p1)
	{
		return _0024nEb.Remove(p1);
	}

	public bool _0024QaD(int p1)
	{
		if (_0024PaD(p1))
		{
			return false;
		}
		_0024nEb.Add(p1);
		return true;
	}

	public bool _0024RaD()
	{
		return _0024nEb.Count > 0;
	}

	public IEnumerable<int> _0024raD()
	{
		return _0024nEb;
	}

	public void _0024saD()
	{
		_0024nEb.Clear();
	}

	public void _0024SaD()
	{
		_0024NEb.Clear();
	}

	public bool _0024taD(int p1)
	{
		if (_0024NEb.ContainsKey(p1))
		{
			_0024NEb.Remove(p1);
			return true;
		}
		return false;
	}

	public bool _0024TaD(int p1, out int p2)
	{
		return _0024NEb.TryGetValue(p1, out p2);
	}

	public bool _0024uaD(int p1, int p2)
	{
		if (_0024NEb.TryGetValue(p1, out var _))
		{
			return false;
		}
		_0024NEb.Add(p1, p2);
		return true;
	}

	public void _0024UaD()
	{
		_0024oEb.Clear();
	}

	public bool _0024vaD(int p1)
	{
		if (_0024oEb.ContainsKey(p1))
		{
			_0024oEb.Remove(p1);
			return true;
		}
		return false;
	}

	public bool _0024VaD(int p1, out List<int> p2)
	{
		return _0024oEb.TryGetValue(p1, out p2);
	}

	public bool _0024waD(int p1, List<int> p2)
	{
		if (_0024oEb.ContainsKey(p1))
		{
			return false;
		}
		_0024oEb.Add(p1, p2);
		return true;
	}

	public Dictionary<int, int>.Enumerator _0024JJB()
	{
		return _0024NEb.GetEnumerator();
	}

	public Dictionary<int, List<int>>.Enumerator _0024kJB()
	{
		return _0024oEb.GetEnumerator();
	}
}
