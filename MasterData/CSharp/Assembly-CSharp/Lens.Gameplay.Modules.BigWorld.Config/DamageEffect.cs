using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[CreateAssetMenu(fileName = "DamageEffect.asset", menuName = "MyCustomMenu/DamageEffect")]
public class DamageEffect : ScriptableObject
{
	private Dictionary<int, TDamageEffect> m_dict;

	public List<TDamageEffect> array;

	public TDamageEffect this[int index] => GetId(index);

	public bool Init()
	{
		if (m_dict != null)
		{
			return true;
		}
		if (array == null || array.Count == 0)
		{
			return false;
		}
		m_dict = new Dictionary<int, TDamageEffect>();
		foreach (TDamageEffect item in array)
		{
			m_dict.set_Item(item.id, item);
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TDamageEffect GetId(int index)
	{
		if (m_dict == null && !Init())
		{
			for (int i = 0; i < array.Count; i++)
			{
				if (array.get_Item(i).id == index)
				{
					return array.get_Item(i);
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
			Debug.LogError($"Table of {GetType()} does not have key: {index}");
			return null;
		}
		return null;
	}

	public Dictionary<int, TDamageEffect>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
