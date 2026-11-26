using Lens.Framework.Manager;
using UnityEngine;

namespace Lens.Framework.UI;

[AddComponentMenu("LUI/LLangImage", 11)]
public class LLangImage : LImage
{
	public const string ResLangDir = "ResourcesLang";

	[SerializeField]
	[Tooltip("ResourcesLang/<lang>下的相对路径")]
	private string m_langSpritePath;

	public string langSpritePath
	{
		get
		{
			return m_langSpritePath;
		}
		set
		{
			if (!(m_langSpritePath == value))
			{
				m_langSpritePath = value;
				LoadSpriteByType(m_langSpritePath, ETextureReadType.DefaultSprite);
			}
		}
	}

	protected override void Awake()
	{
		originalImagePath = m_langSpritePath;
		base.Awake();
	}
}
