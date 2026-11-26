using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Skillsub_attrup
{
	private Dictionary<int, TSkillsub_attrup> m_dict;

	private TSkillsub_attrup[] m_array;

	public TSkillsub_attrup this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TSkillsub_attrup>();
		TSkillsub_attrup[] array = m_array;
		foreach (TSkillsub_attrup tSkillsub_attrup in array)
		{
			m_dict.set_Item(tSkillsub_attrup.id, tSkillsub_attrup);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TSkillsub_attrup GetId(int index)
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

	public Dictionary<int, TSkillsub_attrup>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
