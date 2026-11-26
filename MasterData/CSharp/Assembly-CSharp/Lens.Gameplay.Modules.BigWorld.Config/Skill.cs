using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Skill
{
	private Dictionary<int, TSkill> m_dict;

	private TSkill[] m_array;

	public TSkill this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TSkill>();
		TSkill[] array = m_array;
		foreach (TSkill tSkill in array)
		{
			m_dict.set_Item(tSkill.id, tSkill);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TSkill GetId(int index)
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
			LogManager.LogError($"Table of {GetType()} does not have key: {index}");
			return null;
		}
		return null;
	}

	public Dictionary<int, TSkill>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TSkill[] All()
	{
		return m_array;
	}
}
