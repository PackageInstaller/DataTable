using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Media_pack
{
	private Dictionary<string, TMedia_pack> m_dict;

	private TMedia_pack[] m_array;

	public TMedia_pack this[string index] => GetId(index);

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
		m_dict = new Dictionary<string, TMedia_pack>();
		TMedia_pack[] array = m_array;
		foreach (TMedia_pack tMedia_pack in array)
		{
			m_dict.set_Item(tMedia_pack.mediaPackName, tMedia_pack);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TMedia_pack GetId(string index)
	{
		if (m_dict == null && !Init())
		{
			for (int i = 0; i < m_array.Length; i++)
			{
				if (m_array[i].mediaPackName == index)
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

	public Dictionary<string, TMedia_pack>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TMedia_pack[] All()
	{
		return m_array;
	}
}
