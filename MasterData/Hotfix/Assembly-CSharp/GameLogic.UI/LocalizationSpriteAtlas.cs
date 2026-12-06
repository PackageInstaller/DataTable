using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;
using UnityEngine.U2D;

namespace GameLogic.UI;

public class LocalizationSpriteAtlas
{
	private SpriteAtlas _atlas;

	public SpriteAtlas Atlas => _atlas;

	public LocalizationSpriteAtlas(SpriteAtlas atlas)
	{
		_atlas = atlas;
	}

	public void Term()
	{
		_atlas = null;
	}

	public Sprite GetSprite(string spriteName)
	{
		if (string.IsNullOrEmpty(spriteName))
		{
			return null;
		}
		Dictionary<string, string> localizationSprites = Singleton<LocalizationManager>.Get().LocalizationSprites;
		if (localizationSprites != null && localizationSprites.ContainsKey(spriteName))
		{
			string path = Singleton<LocalizationManager>.Get().SpritePath + localizationSprites.get_Item(spriteName);
			return Singleton<AssetsManager>.Get().Load<Sprite>(path);
		}
		if (_atlas != null)
		{
			return _atlas.GetSprite(spriteName);
		}
		return null;
	}
}
