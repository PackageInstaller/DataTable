using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.BigWorld.Config.Data;

[Serializable]
public class Pet_catchitem
{
	private Dictionary<int, TPet_catchitem> m_dict;

	private TPet_catchitem[] m_array;

	public TPet_catchitem this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TPet_catchitem>();
		TPet_catchitem[] array = m_array;
		foreach (TPet_catchitem tPet_catchitem in array)
		{
			m_dict.set_Item(tPet_catchitem.type, tPet_catchitem);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TPet_catchitem GetId(int index)
	{
		if (m_dict == null && !Init())
		{
			for (int i = 0; i < m_array.Length; i++)
			{
				if (m_array[i].type == index)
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

	public Dictionary<int, TPet_catchitem>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TPet_catchitem[] All()
	{
		return m_array;
	}
}
