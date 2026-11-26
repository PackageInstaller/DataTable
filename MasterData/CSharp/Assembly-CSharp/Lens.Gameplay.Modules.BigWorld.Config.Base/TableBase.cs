using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config.Base;

[Serializable]
public class TableBase<T> where T : class, ITable, new()
{
	protected Dictionary<int, T> m_dict;

	protected T[] m_array;

	public T this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, T>();
		T[] array = m_array;
		foreach (T val in array)
		{
			m_dict.set_Item(val.id, val);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public T GetConfig(int index)
	{
		return GetId(index, showError: false);
	}

	public T GetId(int index, bool showError = true)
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
			if (showError)
			{
				Debug.LogError($"Table of {GetType()} does not have key: {index}");
			}
			return null;
		}
		return null;
	}

	public Dictionary<int, T>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public T[] All()
	{
		return m_array;
	}
}
