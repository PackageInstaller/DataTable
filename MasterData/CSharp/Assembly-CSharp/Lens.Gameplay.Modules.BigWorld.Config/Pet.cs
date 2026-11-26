using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Pet
{
	private Dictionary<int, TPet> m_dict;

	private TPet[] m_array;

	public TPet this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TPet>();
		TPet[] array = m_array;
		foreach (TPet tPet in array)
		{
			m_dict.set_Item(tPet.id, tPet);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TPet GetId(int index)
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

	public Dictionary<int, TPet>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TPet[] All()
	{
		return m_array;
	}
}
