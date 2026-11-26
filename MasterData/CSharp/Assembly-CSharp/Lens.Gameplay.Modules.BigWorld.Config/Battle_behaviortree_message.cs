using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class Battle_behaviortree_message
{
	private Dictionary<int, TBattle_behaviortree_message> m_dict;

	private TBattle_behaviortree_message[] m_array;

	public TBattle_behaviortree_message this[int index] => GetId(index);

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
		m_dict = new Dictionary<int, TBattle_behaviortree_message>();
		TBattle_behaviortree_message[] array = m_array;
		foreach (TBattle_behaviortree_message tBattle_behaviortree_message in array)
		{
			m_dict.set_Item(tBattle_behaviortree_message.id, tBattle_behaviortree_message);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TBattle_behaviortree_message GetId(int index)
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

	public Dictionary<int, TBattle_behaviortree_message>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
