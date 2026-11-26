using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Template_soldier
{
	private Dictionary<int, TTemplate_soldier> m_dict;

	private TTemplate_soldier[] m_array;

	public TTemplate_soldier this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TTemplate_soldier>();
		TTemplate_soldier[] array = m_array;
		foreach (TTemplate_soldier tTemplate_soldier in array)
		{
			m_dict.set_Item(tTemplate_soldier.id, tTemplate_soldier);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TTemplate_soldier GetId(int index)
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

	public TTemplate_soldier GetSoldier(int level, int rank, int rare = 1)
	{
		for (int i = 0; i < m_array.Length; i++)
		{
			if (m_array[i].rank == rank && m_array[i].level == level)
			{
				return m_array[i];
			}
		}
		return null;
	}

	public Dictionary<int, TTemplate_soldier>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
