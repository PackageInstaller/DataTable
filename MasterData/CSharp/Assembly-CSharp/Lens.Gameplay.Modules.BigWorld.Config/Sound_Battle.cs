using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Sound_Battle
{
	private Dictionary<int, TSound_Battle> m_dict;

	private TSound_Battle[] m_array;

	public TSound_Battle this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TSound_Battle>();
		TSound_Battle[] array = m_array;
		foreach (TSound_Battle tSound_Battle in array)
		{
			m_dict.set_Item(tSound_Battle.battleEvent, tSound_Battle);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TSound_Battle GetId(int index)
	{
		if (m_dict == null && !Init())
		{
			for (int i = 0; i < m_array.Length; i++)
			{
				if (m_array[i].battleEvent == index)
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

	public Dictionary<int, TSound_Battle>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TSound_Battle[] All()
	{
		return m_array;
	}
}
