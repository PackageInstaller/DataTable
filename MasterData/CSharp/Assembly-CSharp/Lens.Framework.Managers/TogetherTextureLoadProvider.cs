using System.Collections.Generic;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Framework.Managers;

public class TogetherTextureLoadProvider : ITextureLoadProvider
{
	private Dictionary<string, ResourceTogetherWrapper<Sprite>> m_togetherMap = new Dictionary<string, ResourceTogetherWrapper<Sprite>>();

	private Dictionary<Sprite, ResourceTogetherWrapper<Sprite>> m_sprMap = new Dictionary<Sprite, ResourceTogetherWrapper<Sprite>>();

	public Sprite LoadSprite(string path)
	{
		string togetherKey = GetTogetherKey(path);
		string key = null;
		if (!m_togetherMap.TryGetValue(togetherKey, out var value))
		{
			value = new ResourceTogetherWrapper<Sprite>(togetherKey);
		}
		Sprite sprite = value.Load(key);
		m_sprMap.set_Item(sprite, value);
		return sprite;
	}

	public void ReleaseSprite(Sprite sprite)
	{
		if (m_sprMap.TryGetValue(sprite, out var value))
		{
			value.Unload(sprite);
		}
	}

	private string GetTogetherKey(string path)
	{
		return AzurAssets.DefaultPackageName;
	}
}
