using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
public class ElementFormulaData : ScriptableObject
{
	private Dictionary<int, TElement_formula> m_dict;

	public TElement_formula[] array;

	public TElement_formula this[int index] => GetId(index);

	public bool Init()
	{
		if (m_dict != null)
		{
			return true;
		}
		if (this.array == null || this.array.Length == 0)
		{
			return false;
		}
		m_dict = new Dictionary<int, TElement_formula>();
		TElement_formula[] array = this.array;
		foreach (TElement_formula tElement_formula in array)
		{
			m_dict.set_Item(tElement_formula.id, tElement_formula);
			tElement_formula.Convert();
		}
		return true;
	}

	public void UnInit()
	{
		m_dict = null;
	}

	public TElement_formula GetId(int index)
	{
		if (m_dict == null && !Init())
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].id == index)
				{
					return array[i];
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

	public Dictionary<int, TElement_formula>.KeyCollection GetKeyList()
	{
		return m_dict.Keys;
	}
}
