using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class RedPointCacheName
{
	protected RedPointSystem.E_UIList m_eUI;

	private Dictionary<long, string> _0024EYA = new Dictionary<long, string>();

	public RedPointCacheName(RedPointSystem.E_UIList p1)
	{
		m_eUI = p1;
	}

	public string _0024TPb(int p1)
	{
		if (_0024EYA.TryGetValue(p1, out var value))
		{
			return value;
		}
		value = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(m_eUI), p1);
		_0024EYA.set_Item((long)p1, value);
		return value;
	}

	public string _0024uPb(int p1, int p2)
	{
		long key = ((long)p1 << 32) | (uint)p2;
		if (_0024EYA.TryGetValue(key, out var value))
		{
			return value;
		}
		value = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(m_eUI), p1, p2);
		_0024EYA.set_Item(key, value);
		return value;
	}
}
