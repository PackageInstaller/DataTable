using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class CharacterResourceManager : MonoSingleton<CharacterResourceManager>
{
	private readonly List<CharacterResource> m_characterResources = new List<CharacterResource>();

	protected override void UnInit()
	{
		base.UnInit();
		RemoveAllCharacter();
	}

	public void AddCharacter(int _1, Dictionary<string, Object> _1)
	{
		CharacterResource characterResourceItem = GetCharacterResourceItem(_1);
		if (characterResourceItem != null)
		{
			characterResourceItem.UpdateCharacterResource(_1);
			return;
		}
		characterResourceItem = new CharacterResource(_1, _1);
		m_characterResources.Add(characterResourceItem);
	}

	public bool ContainCharacter(int _1)
	{
		return GetCharacterResourceItem(_1) != null;
	}

	public void RemoveCharacter(int _1)
	{
		Debug.Log($"RemoveCharacter characterShowId:{_1}");
		CharacterResource characterResourceItem = GetCharacterResourceItem(_1);
		if (characterResourceItem != null)
		{
			characterResourceItem.Clear();
			m_characterResources.Remove(characterResourceItem);
		}
	}

	public void RemoveAllCharacter()
	{
		foreach (CharacterResource characterResource in m_characterResources)
		{
			characterResource.Clear();
		}
		m_characterResources.Clear();
	}

	public T GetResource<T>(string _1) where T : Object
	{
		T result = null;
		foreach (CharacterResource characterResource in m_characterResources)
		{
			T resource = characterResource.GetResource<T>(_1);
			if (resource != null)
			{
				result = resource;
				return result;
			}
		}
		return result;
	}

	public List<CharacterResource> GetAllCharacterResources()
	{
		return m_characterResources;
	}

	public CharacterResource GetCharacterResourceItem(int _1)
	{
		CharacterResource result = null;
		foreach (CharacterResource characterResource in m_characterResources)
		{
			if (characterResource.CharacterShowId == _1)
			{
				result = characterResource;
				break;
			}
		}
		return result;
	}
}
