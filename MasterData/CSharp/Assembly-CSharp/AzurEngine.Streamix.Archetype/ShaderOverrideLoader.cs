using System.Collections.Generic;
using AzurEngine.Streamix.Bake;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace AzurEngine.Streamix.Archetype;

public sealed class ShaderOverrideLoader
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("ShaderOverrideLoader");

	private AssetHandle m_CommonPreloadHandle;

	private AssetHandle m_PlatformPreloadHandle;

	private Dictionary<string, Shader> m_ByName = new Dictionary<string, Shader>();

	private bool m_Initialized;

	private Platform m_Platform;

	public bool IsReady => m_Initialized;

	public int Count => m_ByName.Count;

	public void SetPlatform(Platform platform)
	{
		if (m_Platform != platform)
		{
			Reset();
			m_Platform = platform;
		}
		EnsureInitialized();
	}

	public bool TryResolve(string shaderName, out Shader shader)
	{
		EnsureInitialized();
		if (string.IsNullOrEmpty(shaderName))
		{
			shader = null;
			return false;
		}
		if (m_ByName.TryGetValue(shaderName, out shader))
		{
			return shader != null;
		}
		return false;
	}

	private void EnsureInitialized()
	{
		if (!m_Initialized)
		{
			Init();
		}
	}

	private void Init()
	{
		m_ByName = new Dictionary<string, Shader>();
		string shaderOverridePreloadPath = BakeConst.GetShaderOverridePreloadPath(Platform.Common);
		if (!LoadAndMerge(shaderOverridePreloadPath, ref m_CommonPreloadHandle))
		{
			sLog.Warn("ShaderOverridePreload Common not loaded at '{0}'", shaderOverridePreloadPath);
		}
		if (m_Platform != Platform.Common)
		{
			string shaderOverridePreloadPath2 = BakeConst.GetShaderOverridePreloadPath(m_Platform);
			if (!LoadAndMerge(shaderOverridePreloadPath2, ref m_PlatformPreloadHandle))
			{
				sLog.Warn("ShaderOverridePreload {0} not loaded at '{1}'", m_Platform, shaderOverridePreloadPath2);
			}
		}
		m_Initialized = true;
		sLog.Info("ShaderOverridePreload initialized with {0} shaders (Common + {1})", m_ByName.Count, m_Platform);
	}

	private bool LoadAndMerge(string preloadPath, ref AssetHandle handle)
	{
		handle = AzurAssets.LoadAssetSync<ShaderOverridePreload>(preloadPath);
		if (handle == null || !handle.IsValid)
		{
			return false;
		}
		ShaderOverridePreload assetObject = handle.GetAssetObject<ShaderOverridePreload>();
		if (assetObject == null || assetObject.PreloadShaders == null)
		{
			sLog.Warn("ShaderOverridePreload or PreloadShaders is null at '{0}'", preloadPath);
			return false;
		}
		for (int i = 0; i < assetObject.PreloadShaders.Count; i++)
		{
			Shader shader = assetObject.PreloadShaders.get_Item(i);
			if (!(shader == null))
			{
				m_ByName.set_Item(shader.name, shader);
			}
		}
		return true;
	}

	private void Reset()
	{
		if (m_CommonPreloadHandle != null && m_CommonPreloadHandle.IsValid)
		{
			m_CommonPreloadHandle.Release();
			m_CommonPreloadHandle = null;
		}
		if (m_PlatformPreloadHandle != null && m_PlatformPreloadHandle.IsValid)
		{
			m_PlatformPreloadHandle.Release();
			m_PlatformPreloadHandle = null;
		}
		m_ByName?.Clear();
		m_Initialized = false;
	}

	public void Dispose()
	{
		Reset();
		m_ByName = null;
		sLog.Info("ShaderOverridePreload disposed");
	}
}
