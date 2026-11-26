using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Manager;
using Lens.Framework.Managers;
using UnityEngine;
using YooAsset;

namespace Lens.Framework.UI;

public class LFrameAnimSpriteImage : LImage
{
	[SerializeField]
	private bool m_AllSync;

	[SerializeField]
	private List<Sprite> m_FrameSprites = new List<Sprite>();

	[SerializeField]
	private float m_FrameInterval = 0.1f;

	private bool m_IsPlaying;

	private bool m_IsLoading;

	private int m_FrameIndex;

	private float m_Timer;

	private readonly List<TextureHandleWrapper> m_TextureHandles = new List<TextureHandleWrapper>();

	private readonly List<string> m_FramePaths = new List<string>();

	private uint m_AsyncVersion;

	private Action m_onDynamicTextureGC;

	public float FrameInterval
	{
		get
		{
			return m_FrameInterval;
		}
		set
		{
			m_FrameInterval = value;
			if (m_FrameInterval <= 0f)
			{
				m_FrameInterval = 0.1f;
			}
		}
	}

	public bool IsPlaying => m_IsPlaying;

	private Action onDynamicTextureGC => m_onDynamicTextureGC ?? (m_onDynamicTextureGC = OnDynamicTextureGC);

	public void SetSprites(string pathFormat, int count, Action callback = null, ELImageLoadType loadType = ELImageLoadType.None)
	{
		List<string> list = new List<string>();
		for (int i = 1; i <= count; i++)
		{
			list.Add(string.Format(pathFormat, i));
		}
		SetSprites(list, callback, loadType);
	}

	public void SetSprites(List<string> spritePaths, Action callback = null, ELImageLoadType loadType = ELImageLoadType.None)
	{
		LoadSprites(spritePaths, callback, loadType);
	}

	public void Play()
	{
		m_IsPlaying = true;
		ResetFrame();
	}

	public void Stop()
	{
		m_IsPlaying = false;
		ResetFrame();
	}

	public void SetFrame(int index)
	{
		if (m_FrameSprites.Count > index)
		{
			m_FrameIndex = index;
			InternalSetSprite(m_FrameSprites.get_Item(index));
		}
	}

	public void ResetFrame()
	{
		SetFrame(0);
	}

	private async UniTaskVoid LoadSprites(List<string> paths, Action callback = null, ELImageLoadType loadType = ELImageLoadType.None)
	{
		ClearFrameSprites();
		m_FrameSprites.Clear();
		m_FramePaths.AddRange(paths);
		if (m_AllSync)
		{
			for (int i = 0; i < paths.Count; i++)
			{
				TextureHandleWrapper textureHandleWrapper = TextureManager.Load(paths.get_Item(i), resourceType);
				m_TextureHandles.Add(textureHandleWrapper);
				m_FrameSprites.Add(textureHandleWrapper.sprite);
			}
			sprite = m_TextureHandles.get_Item(0).sprite;
			RefreshDynamicCollectListener();
		}
		else
		{
			bool num = loadType == ELImageLoadType.ForceAsync || (m_isAsync && loadType == ELImageLoadType.None);
			m_IsLoading = true;
			uint version = m_AsyncVersion;
			TextureHandleWrapper firstHandle = ((!num) ? TextureManager.Load(paths.get_Item(0), resourceType) : TextureManager.LoadAsync(paths.get_Item(0), resourceType, AssetLoadPriority.GetPriority("UI_Page")));
			m_TextureHandles.Add(firstHandle);
			for (int j = 1; j < paths.Count; j++)
			{
				TextureHandleWrapper item = TextureManager.LoadAsync(paths.get_Item(j), resourceType, m_AllSync ? AssetLoadPriority.GetPriority("UI_Page") : LoadPriority.Low);
				m_TextureHandles.Add(item);
			}
			await firstHandle.Task;
			if (version != m_AsyncVersion)
			{
				return;
			}
			if (firstHandle.sprite != null)
			{
				sprite = firstHandle.sprite;
				m_FrameSprites.Add(sprite);
			}
			RefreshDynamicCollectListener();
			for (int k = 1; k < m_TextureHandles.Count; k++)
			{
				await m_TextureHandles.get_Item(k).Task;
				if (version != m_AsyncVersion)
				{
					return;
				}
				m_FrameSprites.Add(m_TextureHandles.get_Item(k).sprite);
			}
			m_IsLoading = false;
			RefreshDynamicCollectListener();
		}
		callback?.Invoke();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_AsyncVersion = 0u;
	}

	public override void ClearBindings()
	{
		base.ClearBindings();
		ClearFrameSprites();
	}

	public void ClearFrameSprites()
	{
		m_AsyncVersion++;
		m_FrameIndex = 0;
		m_FramePaths.Clear();
		if (m_TextureHandles.Count > 0)
		{
			m_FrameSprites.Clear();
		}
		foreach (TextureHandleWrapper textureHandle in m_TextureHandles)
		{
			TextureManager.Release(textureHandle);
		}
		m_TextureHandles.Clear();
		DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
		SetSprite(null);
	}

	protected override void OnDynamicTextureGC()
	{
		if (this == null || m_FramePaths.Count == 0)
		{
			base.OnDynamicTextureGC();
			return;
		}
		List<string> list = new List<string>(m_FramePaths);
		int frameIndex = m_FrameIndex;
		ClearFrameSprites();
		m_FrameSprites.Clear();
		m_FramePaths.AddRange(list);
		for (int i = 0; i < list.Count; i++)
		{
			TextureHandleWrapper textureHandleWrapper = TextureManager.Load(list.get_Item(i), resourceType);
			m_TextureHandles.Add(textureHandleWrapper);
			m_FrameSprites.Add(textureHandleWrapper.sprite);
		}
		m_IsLoading = false;
		RefreshDynamicCollectListener();
		if (m_FrameSprites.Count > 0)
		{
			SetFrame(Mathf.Clamp(frameIndex, 0, m_FrameSprites.Count - 1));
		}
	}

	private void RefreshDynamicCollectListener()
	{
		DynamicAtlasManager.RemoveCollectListener(onDynamicTextureGC);
		if (HasDynamicAtlasFrame())
		{
			DynamicAtlasManager.AddCollectListener(onDynamicTextureGC);
		}
	}

	private bool HasDynamicAtlasFrame()
	{
		for (int i = 0; i < m_TextureHandles.Count; i++)
		{
			if (m_TextureHandles.get_Item(i)?.dynamicHandle != null)
			{
				return true;
			}
		}
		return false;
	}

	private void Update()
	{
		if (m_IsPlaying && !m_IsLoading)
		{
			m_Timer += Time.deltaTime;
			if (m_Timer >= m_FrameInterval)
			{
				m_Timer = 0f;
				NextFrame();
			}
		}
	}

	public void NextFrame()
	{
		m_FrameIndex++;
		if (m_FrameIndex >= m_FrameSprites.Count)
		{
			m_FrameIndex = 0;
		}
		sprite = m_FrameSprites.get_Item(m_FrameIndex);
	}

	public void SetGray(bool isGray)
	{
		if (isGray)
		{
			color = Color.gray;
		}
		else
		{
			color = Color.white;
		}
	}
}
