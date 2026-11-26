using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Summoned
{
	private Dictionary<int, TSummoned> m_dict;

	private TSummoned[] m_array;

	public TSummoned this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TSummoned>();
		TSummoned[] array = m_array;
		foreach (TSummoned tSummoned in array)
		{
			m_dict.set_Item(tSummoned.id, tSummoned);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TSummoned GetId(int index)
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

	public Dictionary<int, TSummoned>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
