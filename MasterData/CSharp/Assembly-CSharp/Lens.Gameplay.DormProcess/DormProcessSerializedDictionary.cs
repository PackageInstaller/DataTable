using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessSerializedDictionary<TKey, TValue> : ISerializationCallbackReceiver
{
	[SerializeField]
	private List<TKey> m_Keys = new List<TKey>();

	[SerializeReference]
	[SerializeField]
	private List<TValue> m_Values = new List<TValue>();

	private readonly Dictionary<TKey, TValue> m_Dict = new Dictionary<TKey, TValue>();

	public Dictionary<TKey, TValue> dict => m_Dict;

	public void OnBeforeSerialize()
	{
		m_Keys.Clear();
		m_Values.Clear();
		foreach (KeyValuePair<TKey, TValue> item in m_Dict)
		{
			m_Keys.Add(item.Key);
			m_Values.Add(item.Value);
		}
	}

	public void OnAfterDeserialize()
	{
		m_Dict.Clear();
		for (int i = 0; i < m_Keys.Count; i++)
		{
			m_Dict.Add(m_Keys.get_Item(i), m_Values.get_Item(i));
		}
	}
}
