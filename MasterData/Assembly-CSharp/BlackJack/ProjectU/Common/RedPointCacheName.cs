using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class RedPointCacheName
{
	protected RedPointSystem.E_UIList m_eUI;

	private Dictionary<long, string> _0024hyA = new Dictionary<long, string>();

	public RedPointCacheName(RedPointSystem.E_UIList _1)
	{
		m_eUI = _1;
	}

	public string _0024mpb(int _1)
	{
		if (_0024hyA.TryGetValue(_1, out var value))
		{
			return value;
		}
		value = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(m_eUI), _1);
		_0024hyA.set_Item((long)_1, value);
		return value;
	}

	public string _0024Mpb(int _1, int _1)
	{
		long key = ((long)_1 << 32) | (uint)_1;
		if (_0024hyA.TryGetValue(key, out var value))
		{
			return value;
		}
		value = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(m_eUI), _1, _1);
		_0024hyA.set_Item(key, value);
		return value;
	}
}
