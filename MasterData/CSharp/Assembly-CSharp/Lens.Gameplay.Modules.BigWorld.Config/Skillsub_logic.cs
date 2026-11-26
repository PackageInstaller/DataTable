using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Skillsub_logic
{
	private Dictionary<int, TSkillsub_logic> m_dict;

	private TSkillsub_logic[] m_array;

	public TSkillsub_logic this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TSkillsub_logic>();
		TSkillsub_logic[] array = m_array;
		foreach (TSkillsub_logic tSkillsub_logic in array)
		{
			m_dict.set_Item(tSkillsub_logic.skillId, tSkillsub_logic);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TSkillsub_logic GetId(int index)
	{
		if (m_dict == null && !Init())
		{
			for (int i = 0; i < m_array.Length; i++)
			{
				if (m_array[i].skillId == index)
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

	public Dictionary<int, TSkillsub_logic>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TSkillsub_logic[] All()
	{
		return m_array;
	}
}
