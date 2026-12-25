using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceCache : Singleton<BattleResourceCache>
{
	private readonly Dictionary<string, UnityEngine.Object> m_resourceMap = new Dictionary<string, UnityEngine.Object>();

	public int Count => m_resourceMap.Count;

	public bool TryGet<T>(string p1, out T p2) where T : UnityEngine.Object
	{
		p2 = null;
		if (!string.IsNullOrEmpty(p1) && m_resourceMap.TryGetValue(p1, out var value))
		{
			p2 = value as T;
		}
		return p2 != null;
	}

	public bool Contains(string p1, Type p2)
	{
		if (!string.IsNullOrEmpty(p1) && m_resourceMap.TryGetValue(p1, out var value) && value != null)
		{
			if (!(p2 == null))
			{
				return p2.IsInstanceOfType(value);
			}
			return true;
		}
		return false;
	}

	public void Add(string p1, UnityEngine.Object p2)
	{
		if (!string.IsNullOrEmpty(p1) && !(p2 == null))
		{
			m_resourceMap.set_Item(p1, p2);
		}
	}

	public void Clear()
	{
		m_resourceMap.Clear();
	}
}
