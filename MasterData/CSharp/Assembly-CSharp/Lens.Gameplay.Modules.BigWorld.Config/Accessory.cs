using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Accessory
{
	private Dictionary<int, TAccessory> m_dict;

	private TAccessory[] m_array;

	public TAccessory this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TAccessory>();
		TAccessory[] array = m_array;
		foreach (TAccessory tAccessory in array)
		{
			m_dict.set_Item(tAccessory.id, tAccessory);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TAccessory GetId(int index)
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

	public Dictionary<int, TAccessory>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TAccessory[] All()
	{
		return m_array;
	}
}
