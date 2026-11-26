using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Template_difficulty
{
	private Dictionary<int, TTemplate_difficulty> m_dict;

	private TTemplate_difficulty[] m_array;

	public TTemplate_difficulty this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TTemplate_difficulty>();
		TTemplate_difficulty[] array = m_array;
		foreach (TTemplate_difficulty tTemplate_difficulty in array)
		{
			m_dict.set_Item(tTemplate_difficulty.id, tTemplate_difficulty);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TTemplate_difficulty GetId(int index)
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

	public TTemplate_difficulty GetDifficulty(int difficulty, int type, int level)
	{
		for (int i = 0; i < m_array.Length; i++)
		{
			if (m_array[i].difficulty == difficulty && m_array[i].type == type && m_array[i].level == level)
			{
				return m_array[i];
			}
		}
		return null;
	}

	public Dictionary<int, TTemplate_difficulty>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
