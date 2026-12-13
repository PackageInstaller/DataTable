using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceCache : Singleton<BattleResourceCache>
{
	private readonly Dictionary<string, UnityEngine.Object> m_resourceMap = new Dictionary<string, UnityEngine.Object>();

	public int Count => m_resourceMap.Count;

	public bool TryGet<T>(string _1, out T _1) where T : UnityEngine.Object
	{
		_1 = null;
		if (!string.IsNullOrEmpty(_1) && m_resourceMap.TryGetValue(_1, out var value))
		{
			_1 = value as T;
		}
		return _1 != null;
	}

	public bool Contains(string _1, Type _1)
	{
		if (!string.IsNullOrEmpty(_1) && m_resourceMap.TryGetValue(_1, out var value) && value != null)
		{
			if (!(_1 == null))
			{
				return _1.IsInstanceOfType(value);
			}
			return true;
		}
		return false;
	}

	public void Add(string _1, UnityEngine.Object _1)
	{
		if (!string.IsNullOrEmpty(_1) && !(_1 == null))
		{
			m_resourceMap.set_Item(_1, _1);
		}
	}

	public void Clear()
	{
		m_resourceMap.Clear();
	}
}
