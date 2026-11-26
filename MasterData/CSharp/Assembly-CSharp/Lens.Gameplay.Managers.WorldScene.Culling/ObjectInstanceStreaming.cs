using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using AzurEngine.Streaming.Utils;
using AzurEngine.Streamix;
using Lens.Gameplay.Managers.WorldScene.WP;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene.Culling;

public class ObjectInstanceStreaming
{
	private bool enableStreaming;

	private Dictionary<string, WrapData<GameObject>> m_lightWrapDic = new Dictionary<string, WrapData<GameObject>>();

	private List<LightInfo> m_needLoadLightInfoList = new List<LightInfo>();

	private List<int> m_needRemoveLightIdList = new List<int>();

	private int m_lightId;

	private PrefabStreaming m_prefabStreaming = new PrefabStreaming();

	private PrefabStreaming m_wpPrefabStreaming = new PrefabStreaming();

	private bool m_isProcessLightInfo;

	private TileGridVisibilityProvider m_tileGridProvider;

	private PrefabCellModuleRuntime m_wpCellModule;

	public PrefabStreaming PrefabStreaming => m_prefabStreaming;

	public PrefabStreaming WpPrefabStreaming => m_wpPrefabStreaming;

	public TileGridVisibilityProvider TileGridProvider => m_tileGridProvider;

	public PrefabCellModuleRuntime WpCellModule => m_wpCellModule;

	public void Initialize(string sceneName, Camera camera, string platformName, StreamixHandle streamixHandle)
	{
		m_isProcessLightInfo = false;
		m_tileGridProvider = new TileGridVisibilityProvider(new PrefabTileGridContainer());
		m_prefabStreaming.Initialize(sceneName, camera, platformName, streamixHandle, m_tileGridProvider);
		m_wpCellModule = new PrefabCellModuleRuntime();
		m_wpPrefabStreaming.Initialize(sceneName, camera, platformName, streamixHandle, m_wpCellModule);
	}

	public void Clear()
	{
		m_prefabStreaming.Clear();
		m_wpPrefabStreaming.Clear();
		m_tileGridProvider?.Dispose();
		m_wpCellModule?.Dispose();
		m_tileGridProvider = null;
		m_wpCellModule = null;
		m_lightWrapDic.Clear();
		m_needLoadLightInfoList.Clear();
		m_needRemoveLightIdList.Clear();
	}

	public void Update(Transform transmit)
	{
		if (LoaderConfigs.LoadScenePrefabs && !(transmit == null))
		{
			m_prefabStreaming.Update();
			m_wpPrefabStreaming.Update();
		}
	}

	public void HideToLayer(int _targetLayer)
	{
		m_prefabStreaming.SetLayer(_targetLayer);
		m_wpPrefabStreaming.SetLayer(_targetLayer);
	}

	public void ResetLayer()
	{
		m_prefabStreaming.ResetLayer();
		m_wpPrefabStreaming.ResetLayer();
	}

	public void SetSettingsActive(bool isActive)
	{
		m_prefabStreaming.SetSettingsActive(isActive);
	}

	public RealWeatherController GetSceneWeatherController()
	{
		return m_prefabStreaming.GetSceneWeatherController();
	}

	public void TogglePrefabDebugPanel(LightStreaming ls)
	{
		m_prefabStreaming.ToggleDebugPanel(ls);
	}

	public void SetWPController(WPController controller)
	{
		if (m_wpCellModule == null)
		{
			if (controller != null)
			{
				MJLog.LogError("[PrefabStreaming] SetWPController Failed, m_wpCellModule is null");
			}
		}
		else if (controller == null)
		{
			m_wpCellModule.Clear();
		}
		else
		{
			controller.RegisterModule(m_wpCellModule);
		}
	}

	public void ShowLevel(string levelName, bool visible, Action<bool, string> callback)
	{
		if (!(PrefabStreaming.VisibilityProvider is TileGridVisibilityProvider tileGridVisibilityProvider))
		{
			callback?.Invoke(arg1: false, levelName);
			return;
		}
		bool arg = tileGridVisibilityProvider.SetLevelVisible(levelName, visible);
		callback?.Invoke(arg, levelName);
	}
}
