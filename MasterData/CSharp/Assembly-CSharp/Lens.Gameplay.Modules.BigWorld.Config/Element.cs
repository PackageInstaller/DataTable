using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Element
{
	private Dictionary<int, TElementParams> m_dict;

	private TElementParams[] m_array;

	public TElementParams this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TElementParams>();
		TElementParams[] array = m_array;
		foreach (TElementParams tElementParams in array)
		{
			m_dict.set_Item(tElementParams.elementConfigId, tElementParams);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TElementParams GetId(int index)
	{
		if (m_dict == null && !Init())
		{
			for (int i = 0; i < m_array.Length; i++)
			{
				if (m_array[i].elementConfigId == index)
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
			MJLog.LogError("Table of {0} does not have key: {1}", GetType(), index, ELogModule.Element);
			return null;
		}
		return null;
	}

	public Dictionary<int, TElementParams>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
