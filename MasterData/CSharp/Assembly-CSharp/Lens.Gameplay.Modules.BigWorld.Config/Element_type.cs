using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Element_type
{
	private Dictionary<int, TElement_type> m_dict;

	private TElement_type[] m_array;

	public TElement_type this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TElement_type>();
		TElement_type[] array = m_array;
		foreach (TElement_type tElement_type in array)
		{
			m_dict.set_Item(tElement_type.id, tElement_type);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TElement_type GetId(int index)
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

	public Dictionary<int, TElement_type>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TElement_type[] All()
	{
		return m_array;
	}
}
