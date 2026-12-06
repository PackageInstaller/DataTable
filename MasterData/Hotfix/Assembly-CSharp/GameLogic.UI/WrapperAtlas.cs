using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;
using UnityEngine.U2D;

namespace GameLogic.UI;

public class WrapperAtlas
{
	private static Dictionary<string, List<string>> _dictManualLoadSpriteInfo = new Dictionary<string, List<string>>();

	private string _atlasName = "";

	public WrapperAtlas(string in_atlasName)
	{
		_atlasName = in_atlasName;
	}

	public Sprite GetSprite(string in_spriteName)
	{
		Dictionary<string, string> localizationSprites = Singleton<LocalizationManager>.Get().LocalizationSprites;
		if (localizationSprites.ContainsKey(in_spriteName))
		{
			string path = Singleton<LocalizationManager>.Get().SpritePath + localizationSprites.get_Item(in_spriteName);
			return Singleton<AssetsManager>.Get().Load<Sprite>(path);
		}
		SpriteAtlas spriteAtlas = UIAtlasMgr.LoadAtlas(_atlasName);
		if (spriteAtlas != null)
		{
			Sprite sprite = spriteAtlas.GetSprite(in_spriteName);
			if (sprite != null && sprite.texture != null)
			{
				string name = sprite.texture.name;
				if (!_dictManualLoadSpriteInfo.ContainsKey(name))
				{
					_dictManualLoadSpriteInfo.Add(name, new List<string>());
				}
				List<string> list = _dictManualLoadSpriteInfo.get_Item(name);
				if (!list.Contains(in_spriteName))
				{
					list.Add(in_spriteName);
				}
				return sprite;
			}
		}
		return null;
	}

	public static bool IsSpriteManualLoad(string in_atlasName, string in_spriteName)
	{
		if (_dictManualLoadSpriteInfo.ContainsKey(in_atlasName))
		{
			return _dictManualLoadSpriteInfo.get_Item(in_atlasName).Contains(in_spriteName.Replace("(Clone)", ""));
		}
		return false;
	}
}
