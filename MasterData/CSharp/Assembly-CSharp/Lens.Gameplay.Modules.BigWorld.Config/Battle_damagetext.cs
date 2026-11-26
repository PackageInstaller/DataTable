using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Battle_damagetext
{
	private Dictionary<int, TBattle_damagetext> m_dict;

	private TBattle_damagetext[] m_array;

	public TBattle_damagetext this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TBattle_damagetext>();
		TBattle_damagetext[] array = m_array;
		foreach (TBattle_damagetext tBattle_damagetext in array)
		{
			m_dict.set_Item(tBattle_damagetext.id, tBattle_damagetext);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TBattle_damagetext GetId(int index)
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

	public Dictionary<int, TBattle_damagetext>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TBattle_damagetext[] All()
	{
		return m_array;
	}
}
