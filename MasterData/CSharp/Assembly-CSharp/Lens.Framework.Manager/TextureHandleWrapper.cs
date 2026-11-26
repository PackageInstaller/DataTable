using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.U2D;

namespace Lens.Framework.Manager;

public class TextureHandleWrapper
{
	internal AssetOperation spriteHandle;

	internal AssetOperation atlasHandle;

	internal AssetOperation dynamicSprHandle;

	internal DynamicTextureHandle dynamicHandle;

	private Sprite m_Sprite;

	private readonly string m_ResolvedPath;

	public string path { get; private set; }

	public Sprite sprite => GetSprite();

	public ETextureReadType textureReadType { get; private set; }

	public bool isValid => m_Sprite;

	public UniTask Task
	{
		get
		{
			if (spriteHandle.IsValid)
			{
				return spriteHandle.Task;
			}
			if (atlasHandle.IsValid)
			{
				return atlasHandle.Task;
			}
			if (dynamicHandle != null)
			{
				return UniTask.CompletedTask;
			}
			if (dynamicSprHandle.IsValid)
			{
				return dynamicSprHandle.Task;
			}
			return UniTask.CompletedTask;
		}
	}

	public bool IsLoading
	{
		get
		{
			if (spriteHandle.IsValid)
			{
				return !spriteHandle.IsDone;
			}
			if (atlasHandle.IsValid)
			{
				return !atlasHandle.IsDone;
			}
			if (dynamicSprHandle.IsValid)
			{
				return !dynamicSprHandle.IsDone;
			}
			return false;
		}
	}

	internal TextureHandleWrapper(string path, ETextureReadType textureReadType, string resolvedPath = null)
	{
		this.path = path;
		this.textureReadType = textureReadType;
		m_ResolvedPath = (string.IsNullOrEmpty(resolvedPath) ? path : resolvedPath);
		Reset();
	}

	private Sprite GetSprite()
	{
		if (m_Sprite != null)
		{
			return m_Sprite;
		}
		if (atlasHandle.IsValid)
		{
			if (atlasHandle.Success)
			{
				SpriteAtlas asset = atlasHandle.GetAsset<SpriteAtlas>();
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
				m_Sprite = asset.GetSprite(fileNameWithoutExtension);
				if (!m_Sprite)
				{
					MJLog.LogError("在图集{0}中找不到Sprite: {1}", asset.name, fileNameWithoutExtension);
				}
			}
			else if (!atlasHandle.IsDone)
			{
				MJLog.LogError("在图集加载中 {0}", path);
			}
			else
			{
				MJLog.LogError("图集加载失败，{0}", path);
			}
		}
		else if (spriteHandle.IsValid)
		{
			if (spriteHandle.Success)
			{
				m_Sprite = spriteHandle.GetAsset<Sprite>();
			}
			else if (!spriteHandle.IsDone)
			{
				MJLog.LogError("在Sprite加载中 {0}", path);
			}
			else
			{
				MJLog.LogError("Sprite加载失败，{0}", path);
			}
		}
		else if (dynamicHandle != null)
		{
			m_Sprite = dynamicHandle.ToSprite();
		}
		else if (dynamicSprHandle.IsValid)
		{
			if (dynamicSprHandle.Success)
			{
				DynamicTextureHandle texture = DynamicAtlasManager.GetTexture(m_ResolvedPath, dynamicSprHandle.GetAsset<Sprite>());
				if (texture == null)
				{
					MJLog.LogError("动态图集加载失败: {0}", path);
				}
				else
				{
					if (texture.isDynamicTexture)
					{
						dynamicSprHandle.Dispose();
					}
					if (texture != null && texture.IsValid())
					{
						dynamicHandle = texture;
						m_Sprite = dynamicHandle.ToSprite();
					}
					else
					{
						MJLog.LogError("动态图集加载失败: {0}", path);
					}
				}
			}
			else if (!dynamicSprHandle.IsDone)
			{
				MJLog.LogError("在动态纹理加载中 {0}", path);
			}
			else
			{
				MJLog.LogError("动态纹理加载失败，{0}", path);
			}
		}
		return m_Sprite;
	}

	internal void Release()
	{
		if (spriteHandle.IsValid)
		{
			spriteHandle.Dispose();
		}
		if (atlasHandle.IsValid)
		{
			atlasHandle.Dispose();
			if ((bool)m_Sprite)
			{
				Object.DestroyImmediate(m_Sprite);
			}
		}
		if (dynamicHandle != null && dynamicHandle.IsValid())
		{
			DynamicAtlasManager.ReleaseTexture(dynamicHandle);
			if ((bool)m_Sprite)
			{
				Object.DestroyImmediate(m_Sprite);
			}
		}
		if (dynamicSprHandle.IsValid)
		{
			dynamicSprHandle.Dispose();
			if ((bool)m_Sprite)
			{
				Object.DestroyImmediate(m_Sprite);
			}
		}
		Reset();
	}

	private void Reset()
	{
		spriteHandle = default;
		atlasHandle = default;
		dynamicHandle = null;
		dynamicSprHandle = default;
		m_Sprite = null;
	}
}
