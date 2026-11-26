using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Formation_arrangement
{
	private Dictionary<int, TFormation_arrangement> m_dict;

	private TFormation_arrangement[] m_array;

	public TFormation_arrangement this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TFormation_arrangement>();
		TFormation_arrangement[] array = m_array;
		foreach (TFormation_arrangement tFormation_arrangement in array)
		{
			m_dict.set_Item(tFormation_arrangement.id, tFormation_arrangement);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TFormation_arrangement GetId(int index)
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

	public Dictionary<int, TFormation_arrangement>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
