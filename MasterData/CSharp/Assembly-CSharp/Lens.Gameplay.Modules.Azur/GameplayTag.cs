using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public struct GameplayTag
{
	[SerializeField]
	private string m_tag;

	[SerializeField]
	private int m_hashCode;

	public string Tag => m_tag;

	public int HashCode => m_hashCode;

	public override bool Equals(object obj)
	{
		if (obj is GameplayTag gameplayTag)
		{
			return m_hashCode == gameplayTag.m_hashCode;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return m_hashCode;
	}

	public override string ToString()
	{
		if (string.IsNullOrEmpty(m_tag))
		{
			return string.Empty;
		}
		return m_tag;
	}

	public GameplayTag(string tag)
	{
		m_tag = tag;
		m_hashCode = ((!string.IsNullOrEmpty(tag)) ? tag.GetHashCode() : 0);
	}

	public bool EqualsTag(GameplayTag tagToCheck)
	{
		return m_hashCode == tagToCheck.m_hashCode;
	}

	public bool HasTag(GameplayTag tagToCheck)
	{
		return GameplayTagManager.Instance.GetTagNode(this)?.HasTag(tagToCheck.HashCode) ?? false;
	}

	public bool IsEmpty()
	{
		return string.IsNullOrEmpty(m_tag);
	}
}
