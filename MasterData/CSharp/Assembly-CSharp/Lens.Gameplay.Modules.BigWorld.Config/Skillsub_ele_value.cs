using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Skillsub_ele_value
{
	private Dictionary<int, List<TSkillsub_ele_value>> m_dict;

	private TSkillsub_ele_value[] m_array;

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
		m_dict = new Dictionary<int, List<TSkillsub_ele_value>>();
		TSkillsub_ele_value[] array = m_array;
		foreach (TSkillsub_ele_value tSkillsub_ele_value in array)
		{
			if (!m_dict.TryGetValue(tSkillsub_ele_value.elementId, out var value))
			{
				value = new List<TSkillsub_ele_value>();
				m_dict.Add(tSkillsub_ele_value.elementId, value);
			}
			value.Add(tSkillsub_ele_value);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TSkillsub_ele_value Get(int elementId, int skillId, int lv)
	{
		if (m_dict == null && !Init())
		{
			m_dict = new Dictionary<int, List<TSkillsub_ele_value>>();
			TSkillsub_ele_value[] array = m_array;
			foreach (TSkillsub_ele_value tSkillsub_ele_value in array)
			{
				if (!m_dict.TryGetValue(tSkillsub_ele_value.elementId, out var value))
				{
					value = new List<TSkillsub_ele_value>();
					m_dict.Add(tSkillsub_ele_value.elementId, value);
				}
				value.set_Item(tSkillsub_ele_value.level, tSkillsub_ele_value);
			}
		}
		if (m_dict != null)
		{
			if (m_dict.TryGetValue(elementId, out var value2))
			{
				foreach (TSkillsub_ele_value item in value2)
				{
					if (item.level == lv && item.skillId == skillId)
					{
						return item;
					}
				}
			}
			return null;
		}
		return null;
	}

	public TSkillsub_ele_value[] All()
	{
		return m_array;
	}
}
