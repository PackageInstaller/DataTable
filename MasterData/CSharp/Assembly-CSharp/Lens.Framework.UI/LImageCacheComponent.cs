using System;
using System.Collections.Generic;
using Lens.Framework.Manager;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Framework.UI;

public class LImageCacheComponent
{
	private List<(string, TextureHandleWrapper)> m_imgCache;

	private Action onDynamicCollect;

	private Action m_onDynamicTextureGC;

	private Action onDynamicTextureGC => m_onDynamicTextureGC ?? (m_onDynamicTextureGC = OnDynamicCollect);

	public LImageCacheComponent(int count, Action onDynamicCollect = null)
	{
		m_imgCache = new List<(string, TextureHandleWrapper)>(count);
		this.onDynamicCollect = onDynamicCollect;
		DynamicAtlasManager.AddCollectListener(onDynamicTextureGC);
	}

	public void Destroy()
	{
		ClearImgCache();
		DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
	}

	public void ClearImgCache()
	{
		for (int i = 0; i < m_imgCache.Count; i++)
		{
			TextureManager.Release(m_imgCache.get_Item(i).Item2);
		}
		m_imgCache.Clear();
	}

	public Sprite GetSprite(string path)
	{
		Sprite sprite = null;
		for (int i = 0; i < m_imgCache.Count; i++)
		{
			if (m_imgCache.get_Item(i).Item1 == path)
			{
				sprite = m_imgCache.get_Item(i).Item2.sprite;
				if (i != m_imgCache.Count - 1)
				{
					(string, TextureHandleWrapper) item = m_imgCache.get_Item(i);
					m_imgCache.RemoveAt(i);
					m_imgCache.Add(item);
				}
				break;
			}
		}
		if (sprite == null)
		{
			if (m_imgCache.Count >= m_imgCache.Capacity)
			{
				TextureManager.Release(m_imgCache.get_Item(0).Item2);
				m_imgCache.RemoveAt(0);
			}
			TextureHandleWrapper textureHandleWrapper = TextureManager.Load(path, ETextureReadType.DynamicAtlas);
			sprite = textureHandleWrapper.sprite;
			m_imgCache.Add((path, textureHandleWrapper));
		}
		return sprite;
	}

	private void OnDynamicCollect()
	{
		ClearImgCache();
		onDynamicCollect?.Invoke();
	}
}
