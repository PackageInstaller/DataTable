using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Battle_message_unitrule
{
	private Dictionary<int, TBattle_message_unitrule> m_dict;

	private TBattle_message_unitrule[] m_array;

	public TBattle_message_unitrule this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TBattle_message_unitrule>();
		TBattle_message_unitrule[] array = m_array;
		foreach (TBattle_message_unitrule tBattle_message_unitrule in array)
		{
			m_dict.set_Item(tBattle_message_unitrule.id, tBattle_message_unitrule);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TBattle_message_unitrule GetId(int index)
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

	public Dictionary<int, TBattle_message_unitrule>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TBattle_message_unitrule[] All()
	{
		return m_array;
	}
}
