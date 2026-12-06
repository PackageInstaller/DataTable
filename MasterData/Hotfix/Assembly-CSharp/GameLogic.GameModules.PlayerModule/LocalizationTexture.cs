using Framework.Helper;
using Framework.Resource;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class LocalizationTexture : MonoBehaviour
{
	private void Start()
	{
		ReplaceTexture();
		ReplaceSprite();
	}

	private void ReplaceTexture()
	{
		UITexture component = gameObject.GetComponent<UITexture>();
		string texturePath = Singleton<LocalizationManager>.Get().TexturePath;
		if (component != null && component.mainTexture != null)
		{
			string key = component.mainTexture.name;
			if (Singleton<LocalizationManager>.Get().LocalizationTextures.TryGetValue(key, out var value))
			{
				component.mainTexture = Singleton<AssetsManager>.Get().Load<Texture>(texturePath + value);
			}
		}
	}

	private void ReplaceSprite()
	{
		UI2DSprite component = gameObject.GetComponent<UI2DSprite>();
		string spritePath = Singleton<LocalizationManager>.Get().SpritePath;
		if (component != null && component.sprite2D != null)
		{
			string key = component.sprite2D.name;
			if (Singleton<LocalizationManager>.Get().LocalizationSprites.TryGetValue(key, out var value))
			{
				component.sprite2D = Singleton<AssetsManager>.Get().Load<Sprite>(spritePath + value);
			}
		}
	}
}
