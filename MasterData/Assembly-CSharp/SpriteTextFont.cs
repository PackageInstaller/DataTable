using System;
using UnityEngine;

public class SpriteTextFont : ScriptableObject
{
	[Serializable]
	public struct CharacterInfo
	{
		public char ch;

		public Sprite sprite;

		public float offsetY;
	}

	[SerializeField]
	private Material m_material;

	[SerializeField]
	private float m_fontSize = 1f;

	[SerializeField]
	private CharacterInfo[] m_charInfos = new CharacterInfo[0];

	private float m_maxHeight;

	private Texture m_texture;

	public Material matertial => m_material;

	public float fontSize => Mathf.Max(1f, m_fontSize);

	public float maxHeight
	{
		get
		{
			if (m_maxHeight < float.Epsilon)
			{
				for (int i = 0; i < m_charInfos.Length; i++)
				{
					m_maxHeight = Mathf.Max(m_charInfos[i].sprite.textureRect.height, m_maxHeight);
				}
			}
			return m_maxHeight;
		}
	}

	public bool TryGetCharactorInfo(char _1, out CharacterInfo _1)
	{
		for (int i = 0; i < m_charInfos.Length; i++)
		{
			if (m_charInfos[i].ch == _1)
			{
				_1 = m_charInfos[i];
				return true;
			}
		}
		_1 = default;
		return false;
	}
}
