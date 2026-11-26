using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Buff_info
{
	private Dictionary<int, TBuff_info> m_dict;

	private TBuff_info[] m_array;

	public TBuff_info this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TBuff_info>();
		TBuff_info[] array = m_array;
		foreach (TBuff_info tBuff_info in array)
		{
			m_dict.set_Item(tBuff_info.id, tBuff_info);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TBuff_info GetId(int index)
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
			return null;
		}
		return null;
	}

	public Dictionary<int, TBuff_info>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}

	public TBuff_info[] All()
	{
		return m_array;
	}
}
