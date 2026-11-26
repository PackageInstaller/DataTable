using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Unit_property
{
	private Dictionary<int, TUnit_property> m_dict;

	private TUnit_property[] m_array;

	public TUnit_property this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TUnit_property>();
		TUnit_property[] array = m_array;
		foreach (TUnit_property tUnit_property in array)
		{
			m_dict.set_Item(tUnit_property.id, tUnit_property);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TUnit_property GetId(int index)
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
			Debug.LogError($"Table of {GetType()} does not have key: {index}");
			return null;
		}
		return null;
	}

	public Dictionary<int, TUnit_property>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TUnit_property[] All()
	{
		return m_array;
	}
}
