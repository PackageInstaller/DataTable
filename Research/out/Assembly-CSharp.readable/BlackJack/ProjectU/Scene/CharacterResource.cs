using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CharacterResource
{
	[SerializeField]
	private readonly int m_characterShowId;

	private readonly Dictionary<string, Object> m_resources = new Dictionary<string, Object>();

	public int CharacterShowId => m_characterShowId;

	public int ResourceCount => m_resources.Count;

	public CharacterResource(int p1, Dictionary<string, Object> p2)
	{
		m_characterShowId = p1;
		UpdateCharacterResource(p2);
	}

	public void UpdateCharacterResource(Dictionary<string, Object> p1)
	{
		foreach (KeyValuePair<string, Object> item in p1)
		{
			if (item.Value != null)
			{
				m_resources.set_Item(item.Key, item.Value);
			}
		}
	}

	public void GetAllResName(List<string> p1)
	{
		if (p1 == null || m_resources.IsNullOrEmpty())
		{
			return;
		}
		foreach (KeyValuePair<string, Object> resource in m_resources)
		{
			p1.Add(resource.Key);
		}
	}

	public void Clear()
	{
		m_resources.Clear();
	}

	public T GetResource<T>(string p1) where T : Object
	{
		T result = null;
		if (m_resources.ContainsKey(p1))
		{
			return m_resources.get_Item(p1) as T;
		}
		return result;
	}
}
