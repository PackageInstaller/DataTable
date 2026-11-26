using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Battlefield_item
{
	private Dictionary<int, TBattlefield_item> m_dict;

	private TBattlefield_item[] m_array;

	public TBattlefield_item this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TBattlefield_item>();
		TBattlefield_item[] array = m_array;
		foreach (TBattlefield_item tBattlefield_item in array)
		{
			m_dict.set_Item(tBattlefield_item.id, tBattlefield_item);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TBattlefield_item GetId(int index)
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

	public Dictionary<int, TBattlefield_item>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
