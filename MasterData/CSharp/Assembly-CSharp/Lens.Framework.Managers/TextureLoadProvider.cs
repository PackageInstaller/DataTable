using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Framework.Managers;

public class TextureLoadProvider : ITextureLoadProvider
{
	private class InternalData : IClass
	{
		public string path;

		public int refCount;

		public AssetOperation handle;

		public Texture2D t2d;

		public Sprite spr;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			path = null;
			refCount = 0;
			handle.Dispose();
			t2d = null;
			spr = null;
		}
	}

	private Dictionary<string, InternalData> m_dic = new Dictionary<string, InternalData>();

	private Dictionary<Sprite, InternalData> m_map = new Dictionary<Sprite, InternalData>();

	public Sprite LoadSprite(string path)
	{
		if (!m_dic.TryGetValue(path, out var value))
		{
			AssetOperation handle = AssetManager.Instance.LoadAssetSync<Sprite>(path, EAssetOperationModule.UI);
			value = ClassManager.Get<InternalData>();
			value.path = path;
			value.handle = handle;
			value.spr = handle.GetAsset<Sprite>();
			m_dic.Add(path, value);
			m_map.Add(value.spr, value);
		}
		value.refCount++;
		return value.spr;
	}

	public void ReleaseSprite(Sprite sprite)
	{
		if (!(sprite == null) && m_map.TryGetValue(sprite, out var value))
		{
			value.refCount--;
			if (value.refCount == 0)
			{
				value.handle.Dispose();
				m_dic.Remove(value.path);
				m_map.Remove(sprite);
				ClassManager.Free(value);
			}
		}
	}
}
