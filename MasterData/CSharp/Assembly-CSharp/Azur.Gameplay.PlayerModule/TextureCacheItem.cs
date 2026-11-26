using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

internal sealed class TextureCacheItem : IDisposable
{
	private readonly string m_texturePath;

	private AssetOperation m_handle;

	private Texture m_texture;

	public TextureCacheItem(string texturePath)
	{
		m_texturePath = texturePath;
	}

	public Texture LoadTexture()
	{
		if (m_texture != null)
		{
			return m_texture;
		}
		if (string.IsNullOrEmpty(m_texturePath))
		{
			return null;
		}
		if (Application.isPlaying && Define.projectType == EProjectType.Bundle)
		{
			m_handle = AssetManager.Instance.LoadAssetSync<Texture>(m_texturePath, EAssetOperationModule.Battle);
			m_texture = (m_handle.Success ? m_handle.GetAsset<Texture>() : null);
		}
		if (m_texture == null)
		{
			ReleaseHandle();
		}
		return m_texture;
	}

	public void Dispose()
	{
		m_texture = null;
		ReleaseHandle();
	}

	private void ReleaseHandle()
	{
		if (m_handle.IsValid)
		{
			m_handle.Dispose();
		}
		m_handle = default;
	}
}
