using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Framework.Managers;

public class DynamicAtlasManager : Singleton<DynamicAtlasManager>
{
	private static Dictionary<EAtlasLogicType, DynamicAtlas> m_residentDict = new Dictionary<EAtlasLogicType, DynamicAtlas>();

	private static ITextureLoadProvider m_loadProvider;

	private static Dictionary<TextureFormat, Texture2D> s_masterClearTextures = new Dictionary<TextureFormat, Texture2D>();

	private static Dictionary<TextureFormat, AssetOperation> s_masterClearTexturesHandle = new Dictionary<TextureFormat, AssetOperation>();

	private static int SIZE_MAXTERTEXTURE = 256;

	private static int SIZE_PADDING = 2;

	private Action CollectGarbage;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		if (AppConfigManager.IsMobilePlatformForUI && !AppConfigManager.IsCloudGame)
		{
			SIZE_MAXTERTEXTURE = 252;
			SIZE_PADDING = 6;
		}
		else
		{
			SIZE_MAXTERTEXTURE = 256;
			SIZE_PADDING = 4;
		}
		m_loadProvider = new TextureLoadProvider();
		CreateAtlas(EAtlasLogicType.Normal, m_loadProvider);
	}

	public override void Dispose()
	{
		base.Dispose();
		foreach (DynamicAtlas value in m_residentDict.Values)
		{
			value.Dispose();
		}
	}

	public override void Update()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			Vector2 vector = Input.mousePosition;
			Shader.SetGlobalVector("PointPos", vector);
		}
	}

	public static DynamicAtlas CreateAtlas(EAtlasLogicType type, ITextureLoadProvider loader, EAtlasGear gear = EAtlasGear.Size_2048, FilterMode filterMode = FilterMode.Bilinear, bool isLinear = false)
	{
		if (!m_residentDict.TryGetValue(type, out var value))
		{
			value = new DynamicAtlas(new AtlasIdentifier
			{
				logicType = type,
				gear = gear,
				filterMode = filterMode,
				isLinear = isLinear,
				padding = SIZE_PADDING
			}, loader);
			m_residentDict.Add(type, value);
		}
		return value;
	}

	public static DynamicTextureHandle GetTextureHandle(string path)
	{
		return GetAtlas(EAtlasLogicType.Normal).GetTextureHandle(path);
	}

	public static DynamicAtlas GetAtlas(EAtlasLogicType type, bool isCreate = true)
	{
		if (!m_residentDict.TryGetValue(type, out var value) & isCreate)
		{
			return CreateAtlas(type, m_loadProvider);
		}
		return value;
	}

	public static IAtlasBinPacker CreateBinPacker(AtlasIdentifier identifier)
	{
		Vector2Int size = identifier.GetSize();
		return new BinaryBinPacker(size.x, size.y);
	}

	public static DynamicTextureHandle GetTexture(string path, Sprite sprite)
	{
		EAtlasLogicType type = EAtlasLogicType.Normal;
		return GetTexture(path, type, sprite);
	}

	public static DynamicTextureHandle GetTexture(string path, EAtlasLogicType type, Sprite sprite)
	{
		return GetAtlas(type).GetTexture(path, sprite);
	}

	public static void ReleaseTexture(DynamicTextureHandle handle)
	{
		if (handle.IsValid())
		{
			GetAtlas(handle.identifier.logicType)?.ReleaseTexture(handle);
		}
	}

	public static void ClearAtlas(EAtlasLogicType type)
	{
		if (m_residentDict.TryGetValue(type, out var value))
		{
			value.Clear();
		}
	}

	public static void ClearAll()
	{
		Singleton<DynamicAtlasManager>.Instance.CollectGarbage = null;
		foreach (DynamicAtlas value in m_residentDict.Values)
		{
			value.Clear();
		}
	}

	public static void RemoveAltlas(EAtlasLogicType logicType)
	{
		if (m_residentDict.TryGetValue(logicType, out var value))
		{
			value.ForceGarbage();
		}
		m_residentDict.Remove(logicType);
	}

	public static void ForceGarbage()
	{
		foreach (DynamicAtlas value in m_residentDict.Values)
		{
			value.ForceGarbage(dispatchEvent: false);
		}
		DispatchCollectionEvent();
	}

	public static void AddCollectListener(Action callback)
	{
		DynamicAtlasManager instance = Singleton<DynamicAtlasManager>.Instance;
		instance.CollectGarbage = (Action)System.Delegate.Combine(instance.CollectGarbage, callback);
	}

	public static void RemoveCollectListener(Action callback)
	{
		DynamicAtlasManager instance = Singleton<DynamicAtlasManager>.Instance;
		instance.CollectGarbage = (Action)System.Delegate.Remove(instance.CollectGarbage, callback);
	}

	public static void DispatchCollectionEvent()
	{
		Action collectGarbage = Singleton<DynamicAtlasManager>.Instance.CollectGarbage;
		if (collectGarbage == null)
		{
			return;
		}
		System.Delegate[] invocationList = collectGarbage.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			try
			{
				((Action)invocationList[i])();
			}
			catch (Exception ex)
			{
				MJLog.LogError("动态图集整理回调异常: {0}", ex.ToString());
			}
		}
	}

	public static Dictionary<EAtlasLogicType, DynamicAtlas> GetAllAtlas()
	{
		return m_residentDict;
	}

	public static bool HasAtlas(EAtlasLogicType type)
	{
		return m_residentDict.ContainsKey(type);
	}

	public static void SetDefaultLoadProvider(ITextureLoadProvider provider)
	{
		m_loadProvider = provider;
	}

	private static Vector2Int GetCompressionBlockSize(TextureFormat format)
	{
		switch (format)
		{
		case TextureFormat.ASTC_4x4:
			return new Vector2Int(4, 4);
		case TextureFormat.ASTC_5x5:
			return new Vector2Int(5, 5);
		case TextureFormat.ASTC_6x6:
			return new Vector2Int(6, 6);
		case TextureFormat.ASTC_8x8:
			return new Vector2Int(8, 8);
		case TextureFormat.ASTC_10x10:
			return new Vector2Int(10, 10);
		case TextureFormat.ASTC_12x12:
			return new Vector2Int(12, 12);
		case TextureFormat.DXT1:
		case TextureFormat.DXT5:
		case TextureFormat.BC6H:
		case TextureFormat.BC7:
		case TextureFormat.BC4:
		case TextureFormat.BC5:
			return new Vector2Int(4, 4);
		case TextureFormat.ETC_RGB4:
		case TextureFormat.EAC_R:
		case TextureFormat.EAC_R_SIGNED:
		case TextureFormat.EAC_RG:
		case TextureFormat.EAC_RG_SIGNED:
		case TextureFormat.ETC2_RGB:
		case TextureFormat.ETC2_RGBA1:
		case TextureFormat.ETC2_RGBA8:
			return new Vector2Int(4, 4);
		case TextureFormat.PVRTC_RGB2:
		case TextureFormat.PVRTC_RGBA2:
			return new Vector2Int(8, 4);
		case TextureFormat.PVRTC_RGB4:
		case TextureFormat.PVRTC_RGBA4:
			return new Vector2Int(4, 4);
		default:
			return new Vector2Int(1, 1);
		}
	}

	public static void ClearTextureRegion(Texture2D targetTexture, RectInt clearRect)
	{
		if (targetTexture == null)
		{
			return;
		}
		Texture2D orCreateMasterClearTexture = GetOrCreateMasterClearTexture(targetTexture.format);
		if (orCreateMasterClearTexture == null)
		{
			return;
		}
		if (clearRect.width <= SIZE_MAXTERTEXTURE && clearRect.height <= SIZE_MAXTERTEXTURE)
		{
			Graphics.CopyTexture(orCreateMasterClearTexture, 0, 0, 0, 0, clearRect.width, clearRect.height, targetTexture, 0, 0, clearRect.x, clearRect.y);
			if (AppConfigManager.Platform == EAppPlatform.Harmony)
			{
				GL.Flush();
			}
		}
		else
		{
			ClearLargeRegionByTiling(targetTexture, clearRect, orCreateMasterClearTexture);
		}
	}

	private static void ClearLargeRegionByTiling(Texture2D targetTexture, RectInt clearRect, Texture2D clearTexture)
	{
		Vector2Int compressionBlockSize = GetCompressionBlockSize(targetTexture.format);
		int x = clearRect.x;
		int y = clearRect.y;
		int num = clearRect.x + clearRect.width;
		int num2 = clearRect.y + clearRect.height;
		for (int i = y; i < num2; i += SIZE_MAXTERTEXTURE)
		{
			for (int j = x; j < num; j += SIZE_MAXTERTEXTURE)
			{
				int num3 = Mathf.Min(SIZE_MAXTERTEXTURE, num - j);
				int num4 = Mathf.Min(SIZE_MAXTERTEXTURE, num2 - i);
				num3 = num3 / compressionBlockSize.x * compressionBlockSize.x;
				num4 = num4 / compressionBlockSize.y * compressionBlockSize.y;
				if (num3 > 0 && num4 > 0)
				{
					Graphics.CopyTexture(clearTexture, 0, 0, 0, 0, num3, num4, targetTexture, 0, 0, j, i);
					if (AppConfigManager.Platform == EAppPlatform.Harmony)
					{
						GL.Flush();
					}
				}
			}
		}
	}

	private static Texture2D GetOrCreateMasterClearTexture(TextureFormat format)
	{
		if (!s_masterClearTextures.TryGetValue(format, out var value))
		{
			value = CreateMasterClearTexture(format);
			s_masterClearTextures.set_Item(format, value);
		}
		return value;
	}

	private static Texture2D CreateMasterClearTexture(TextureFormat format)
	{
		if (s_masterClearTexturesHandle.TryGetValue(format, out var value))
		{
			value.Dispose();
			s_masterClearTexturesHandle.Remove(format);
		}
		string text = $"UI/DynamicTexture/tex_{format}_{SIZE_MAXTERTEXTURE}x{SIZE_MAXTERTEXTURE}__ig.png";
		AssetOperation value2 = AssetManager.Instance.LoadAssetSync<Sprite>(text, EAssetOperationModule.UI);
		s_masterClearTexturesHandle.Add(format, value2);
		Sprite asset = value2.GetAsset<Sprite>();
		if (asset == null)
		{
			MJLog.LogError("CreateMasterClearTexture: 创建主透明纹理失败 - 资源路径: {0}", text);
			return null;
		}
		return asset.texture;
	}
}
