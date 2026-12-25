using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[Serializable]
public class CharacterPoolItem
{
	private readonly int m_characterShowId;

	private readonly List<GameObject> m_prefabs = new List<GameObject>();

	public int CharacterShowId => m_characterShowId;

	public int PrefabCount => m_prefabs.Count;

	public CharacterPoolItem(int p1)
	{
		m_characterShowId = p1;
	}

	public void Clear()
	{
		foreach (GameObject prefab in m_prefabs)
		{
			UnityEngine.Object.Destroy(prefab);
		}
		m_prefabs.Clear();
	}

	public void AddPrefab(GameObject p1)
	{
		m_prefabs.Add(p1);
	}

	public GameObject GetPrefab()
	{
		GameObject result = null;
		if (m_prefabs.Count > 0)
		{
			result = m_prefabs.get_Item(0);
			m_prefabs.RemoveAt(0);
		}
		return result;
	}
}
