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

	public void AddCharacter(int p1, Dictionary<string, Object> p2)
	{
		CharacterResource characterResourceItem = GetCharacterResourceItem(p1);
		if (characterResourceItem != null)
		{
			characterResourceItem.UpdateCharacterResource(p2);
			return;
		}
		characterResourceItem = new CharacterResource(p1, p2);
		m_characterResources.Add(characterResourceItem);
	}

	public bool ContainCharacter(int p1)
	{
		return GetCharacterResourceItem(p1) != null;
	}

	public void RemoveCharacter(int p1)
	{
		Debug.Log($"RemoveCharacter characterShowId:{p1}");
		CharacterResource characterResourceItem = GetCharacterResourceItem(p1);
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

	public T GetResource<T>(string p1) where T : Object
	{
		T result = null;
		foreach (CharacterResource characterResource in m_characterResources)
		{
			T resource = characterResource.GetResource<T>(p1);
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

	public CharacterResource GetCharacterResourceItem(int p1)
	{
		CharacterResource result = null;
		foreach (CharacterResource characterResource in m_characterResources)
		{
			if (characterResource.CharacterShowId == p1)
			{
				result = characterResource;
				break;
			}
		}
		return result;
	}
}
