using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Hero_break
{
	private Dictionary<int, THero_break> m_dict;

	private THero_break[] m_array;

	public THero_break this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, THero_break>();
		THero_break[] array = m_array;
		foreach (THero_break tHero_break in array)
		{
			m_dict.set_Item(tHero_break.id, tHero_break);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public THero_break GetId(int index)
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

	public Dictionary<int, THero_break>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
