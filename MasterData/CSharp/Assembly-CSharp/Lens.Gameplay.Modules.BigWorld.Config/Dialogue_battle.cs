using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Dialogue_battle
{
	private Dictionary<int, TDialogue_battle> m_dict;

	private TDialogue_battle[] m_array;

	public TDialogue_battle this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TDialogue_battle>();
		TDialogue_battle[] array = m_array;
		foreach (TDialogue_battle tDialogue_battle in array)
		{
			m_dict.set_Item(tDialogue_battle.id, tDialogue_battle);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TDialogue_battle GetId(int index)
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

	public Dictionary<int, TDialogue_battle>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TDialogue_battle[] All()
	{
		return m_array;
	}
}
