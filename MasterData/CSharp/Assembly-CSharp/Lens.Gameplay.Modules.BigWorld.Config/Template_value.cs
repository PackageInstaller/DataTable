using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Template_value
{
	private Dictionary<int, TTemplate_value> m_dict;

	private TTemplate_value[] m_array;

	public TTemplate_value this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TTemplate_value>();
		TTemplate_value[] array = m_array;
		foreach (TTemplate_value tTemplate_value in array)
		{
			m_dict.set_Item(tTemplate_value.id, tTemplate_value);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TTemplate_value GetId(int index)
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

	public Dictionary<int, TTemplate_value>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
