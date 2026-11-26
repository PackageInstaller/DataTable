using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Mount
{
	private Dictionary<int, TMount> m_dict;

	private TMount[] m_array;

	public TMount this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TMount>();
		TMount[] array = m_array;
		foreach (TMount tMount in array)
		{
			m_dict.set_Item(tMount.id, tMount);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TMount GetId(int index)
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
			MJLog.LogError("Table of {0} does not have key: {1}", GetType(), index);
			return null;
		}
		return null;
	}

	public Dictionary<int, TMount>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
