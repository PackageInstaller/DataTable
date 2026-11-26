using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Pet_home_talent
{
	private Dictionary<int, TPet_home_talent> m_dict;

	private TPet_home_talent[] m_array;

	public TPet_home_talent this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TPet_home_talent>();
		TPet_home_talent[] array = m_array;
		foreach (TPet_home_talent tPet_home_talent in array)
		{
			m_dict.set_Item(tPet_home_talent.id, tPet_home_talent);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TPet_home_talent GetId(int index)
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

	public Dictionary<int, TPet_home_talent>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TPet_home_talent[] All()
	{
		return m_array;
	}
}
