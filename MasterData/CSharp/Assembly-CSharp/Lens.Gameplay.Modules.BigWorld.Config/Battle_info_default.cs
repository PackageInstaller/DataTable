using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Battle_info_default
{
	private Dictionary<int, TBattle_info_default> m_dict;

	private TBattle_info_default[] m_array;

	public TBattle_info_default this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TBattle_info_default>();
		TBattle_info_default[] array = m_array;
		foreach (TBattle_info_default tBattle_info_default in array)
		{
			m_dict.set_Item(tBattle_info_default.id, tBattle_info_default);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TBattle_info_default GetId(int index)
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
			return null;
		}
		return null;
	}

	public Dictionary<int, TBattle_info_default>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TBattle_info_default[] All()
	{
		return m_array;
	}
}
