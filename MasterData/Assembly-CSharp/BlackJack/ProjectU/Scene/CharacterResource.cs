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

	public CharacterResource(int _1, Dictionary<string, Object> _1)
	{
		m_characterShowId = _1;
		UpdateCharacterResource(_1);
	}

	public void UpdateCharacterResource(Dictionary<string, Object> _1)
	{
		foreach (KeyValuePair<string, Object> item in _1)
		{
			if (item.Value != null)
			{
				m_resources.set_Item(item.Key, item.Value);
			}
		}
	}

	public void GetAllResName(List<string> _1)
	{
		if (_1 == null || m_resources.IsNullOrEmpty())
		{
			return;
		}
		foreach (KeyValuePair<string, Object> resource in m_resources)
		{
			_1.Add(resource.Key);
		}
	}

	public void Clear()
	{
		m_resources.Clear();
	}

	public T GetResource<T>(string _1) where T : Object
	{
		T result = null;
		if (m_resources.ContainsKey(_1))
		{
			return m_resources.get_Item(_1) as T;
		}
		return result;
	}
}
