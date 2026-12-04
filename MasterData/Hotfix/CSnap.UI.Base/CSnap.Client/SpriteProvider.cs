using UnityEngine;

namespace CSnap.Client;

public class SpriteProvider : MonoBehaviour
{
	[SerializeField]
	private Sprite[] m_spriteList = new Sprite[2];

	[SerializeField]
	private string[] m_pathList = new string[2];

	public int SpriteCount => m_spriteList.Length;

	public Sprite GetSprite(int index)
	{
		if (m_spriteList != null && index >= 0 && index < m_spriteList.Length)
		{
			return m_spriteList[index];
		}
		return null;
	}

	public Sprite GetFirstSpriteByName(string name)
	{
		for (int i = 0; i < m_spriteList.Length; i++)
		{
			if (m_spriteList[i].name == name)
			{
				return m_spriteList[i];
			}
		}
		return null;
	}

	public string GetPath(int index)
	{
		if (index >= 0 && index < m_pathList.Length)
		{
			return m_pathList[index];
		}
		return null;
	}

	private void OnDestroy()
	{
		for (int i = 0; i < m_spriteList.Length; i++)
		{
			m_spriteList[i] = null;
			m_pathList[i] = null;
		}
		m_spriteList = null;
		m_pathList = null;
	}
}
