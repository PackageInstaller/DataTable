using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Skill_level
{
	private Dictionary<int, Dictionary<int, TSkill_level>> m_dict;

	private TSkill_level[] m_array;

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
		m_dict = new Dictionary<int, Dictionary<int, TSkill_level>>();
		TSkill_level[] array = m_array;
		foreach (TSkill_level tSkill_level in array)
		{
			if (!m_dict.TryGetValue(tSkill_level.skillId, out var value))
			{
				value = new Dictionary<int, TSkill_level>();
				m_dict.Add(tSkill_level.skillId, value);
			}
			value.set_Item(tSkill_level.level, tSkill_level);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TSkill_level GetId(int skillId, int level)
	{
		if (m_dict == null && !Init())
		{
			m_dict = new Dictionary<int, Dictionary<int, TSkill_level>>();
			TSkill_level[] array = m_array;
			foreach (TSkill_level tSkill_level in array)
			{
				if (!m_dict.TryGetValue(tSkill_level.skillId, out var value))
				{
					value = new Dictionary<int, TSkill_level>();
					m_dict.Add(tSkill_level.skillId, value);
				}
				value.set_Item(tSkill_level.level, tSkill_level);
			}
			return null;
		}
		if (m_dict != null)
		{
			if (m_dict.TryGetValue(skillId, out var value2) && value2.TryGetValue(level, out var value3))
			{
				return value3;
			}
			return null;
		}
		return null;
	}

	public TSkill_level[] All()
	{
		return m_array;
	}
}
