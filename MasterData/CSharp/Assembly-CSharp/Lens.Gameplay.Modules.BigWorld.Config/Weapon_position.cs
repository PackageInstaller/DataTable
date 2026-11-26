using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Weapon_position
{
	private Dictionary<int, TWeapon_position> m_dict;

	private TWeapon_position[] m_array;

	public TWeapon_position this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TWeapon_position>();
		TWeapon_position[] array = m_array;
		foreach (TWeapon_position tWeapon_position in array)
		{
			m_dict.set_Item(tWeapon_position.id, tWeapon_position);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TWeapon_position GetId(int index)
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

	public Dictionary<int, TWeapon_position>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
