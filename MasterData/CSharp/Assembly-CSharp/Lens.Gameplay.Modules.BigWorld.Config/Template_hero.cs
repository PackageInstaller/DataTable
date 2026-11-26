using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Template_hero
{
	private Dictionary<int, TTemplate_hero> m_dict;

	private TTemplate_hero[] m_array;

	public TTemplate_hero this[int index] => GetId(index);

	public bool Init()
	{
		if (m_dict != null)
		{
			return true;
		}
		if (m_array == null || m_array.Length == 0)
		{
			return false;
		}
		m_dict = new Dictionary<int, TTemplate_hero>();
		TTemplate_hero[] array = m_array;
		foreach (TTemplate_hero tTemplate_hero in array)
		{
			m_dict.set_Item(tTemplate_hero.id, tTemplate_hero);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TTemplate_hero GetId(int index)
	{
		if (m_dict == null && !Init())
		{
			for (int i = 0; i < m_array.Length; i++)
			{
				if (m_array[i].id == index)
				{
					return m_array[i];
				}
			}
			return null;
		}
		if (m_dict != null)
		{
			if (m_dict.ContainsKey(index))
			{
				return m_dict.get_Item(index);
			}
			MJLog.LogError("Table of {0} does not have key: {1}", GetType(), index);
			return null;
		}
		return null;
	}

	public TTemplate_hero GetHero(int level, int star, int ascension = 1)
	{
		for (int i = 0; i < m_array.Length; i++)
		{
			if (m_array[i].star == star && m_array[i].level == level && m_array[i].ascension == ascension)
			{
				return m_array[i];
			}
		}
		return null;
	}

	public Dictionary<int, TTemplate_hero>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
