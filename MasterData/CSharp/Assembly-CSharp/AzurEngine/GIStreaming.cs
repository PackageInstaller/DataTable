using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;

namespace AzurEngine;

public class GIStreaming
{
	private GIConfig _giConfig;

	private string _giRootPath;

	private AssetOperation _operation;

	private GILoader _loader;

	private GIOctreeAsset _octreeAsset;

	private Vector3 _lastCameraPosition;

	private Plane[] _cachedFrustumPlanes;

	private bool _giWasEnabled;

	private bool _initialize;

	private string _platformName;

	private string _sceneName;

	private GIConfig _giConfigWP;

	private string _giRootPathWP;

	private AssetOperation _operationWP;

	private GILoader _loaderWP;

	private GIOctreeAsset _octreeAssetWP;

	private bool _wpInitialized;

	public void Initialize(string sceneName, string platformName)
	{
		_platformName = platformName;
		_sceneName = sceneName;
		_giRootPath = "Scene/" + platformName + "/StreamingScene/" + sceneName + "/GI";
		string text = _giRootPath + "/ast_gi_config.asset";
		if (!AzurAssets.CheckLocationValid(text))
		{
			return;
		}
		_operation = AssetManager.Instance.LoadAssetSync<GIConfig>(text, EAssetOperationModule.World);
		if (_operation.Success)
		{
			_giConfig = _operation.GetAsset<GIConfig>();
			SkyLightData.BakeIrradianceMap = _giConfig.irradianceMap;
			if (platformName == "Mobile")
			{
				_initialize = true;
				return;
			}
			_octreeAsset = _giConfig.octreeAsset;
			AzurRendererData azurData = UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData;
			float loadDistance = GetLoadDistance(azurData, _giConfig);
			GILoader.LoaderSettings loaderSettings = new GILoader.LoaderSettings
			{
				loadDistance = loadDistance,
				unloadDistance = loadDistance + 32f,
				maxConcurrentLoads = 2
			};
			_cachedFrustumPlanes = new Plane[6];
			PrtDataManager.Instance.SetGIConfig(0, _giConfig);
			_loader = new GILoader(_giConfig, _octreeAsset, loaderSettings);
			_initialize = true;
			InitializeWP(sceneName, platformName);
		}
	}

	private void InitializeWP(string sceneName, string platformName)
	{
		_giRootPathWP = "Scene/" + platformName + "/StreamingScene/" + sceneName + "/GI/WP";
		string text = _giRootPathWP + "/ast_gi_config.asset";
		if (AzurAssets.CheckLocationValid(text))
		{
			_operationWP = AssetManager.Instance.LoadAssetSync<GIConfig>(text, EAssetOperationModule.World);
			if (_operationWP.Success)
			{
				_giConfigWP = _operationWP.GetAsset<GIConfig>();
				_octreeAssetWP = _giConfigWP.octreeAsset;
				AzurRendererData azurData = UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData;
				float loadDistance = GetLoadDistance(azurData, _giConfigWP);
				GILoader.LoaderSettings loaderSettings = new GILoader.LoaderSettings
				{
					loadDistance = loadDistance,
					unloadDistance = loadDistance + 32f,
					maxConcurrentLoads = 2
				};
				PrtDataManager.Instance.SetGIConfig(1, _giConfigWP);
				_loaderWP = new GILoader(_giConfigWP, _octreeAssetWP, loaderSettings, 1);
				_wpInitialized = true;
			}
		}
	}

	public void Update(Transform streamingSource, Camera mainCamera)
	{
		RealWeatherController currentWeatherController = RealWeather.getCurrentWeatherController();
		if (currentWeatherController != null)
		{
			SkyLightData.UiScene = currentWeatherController.groupType == EWeatherGroup.UI;
		}
		if (!_initialize || _platformName == "Mobile")
		{
			return;
		}
		AzurRendererData azurRendererData = UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData;
		PrtGiLighting.GIUpdate = SkyLightData.GlobalAmbientValid && UISceneManager.GetSceneActive();
		if (azurRendererData.giSettings.Agent.Quality != EAzurQuality.Disabled)
		{
			GeometryUtility.CalculateFrustumPlanes(mainCamera, _cachedFrustumPlanes);
			if (_wpInitialized && _giConfigWP != null)
			{
				Vector3 position = streamingSource.position;
				Vector3 origin = _giConfigWP.origin;
				Vector3 vector = origin + new Vector3(_giConfigWP.size.x, _giConfigWP.size.y, _giConfigWP.size.z);
				if (position.x >= origin.x && position.x <= vector.x && position.y >= origin.y && position.y <= vector.y && position.z >= origin.z && position.z <= vector.z)
				{
					if (!PrtDataManager.Instance.IsLayerLoadEnabled(1))
					{
						PrtDataManager.Instance.EnableLayerLoad(1);
					}
					PrtDataManager.Instance.ActiveLayer = 1;
				}
				else
				{
					PrtDataManager.Instance.ActiveLayer = 0;
				}
			}
			if (_loader != null)
			{
				float loadDistance = GetLoadDistance(azurRendererData, _giConfig);
				_loader.Settings.loadDistance = loadDistance;
				_loader.Settings.unloadDistance = loadDistance + 32f;
				_loader.UpdateLoading(streamingSource.position, _cachedFrustumPlanes);
			}
			if (_wpInitialized && _loaderWP != null && PrtDataManager.Instance.IsLayerLoadEnabled(1))
			{
				float loadDistance2 = GetLoadDistance(azurRendererData, _giConfigWP);
				_loaderWP.Settings.loadDistance = loadDistance2;
				_loaderWP.Settings.unloadDistance = loadDistance2 + 32f;
				_loaderWP.UpdateLoading(streamingSource.position, _cachedFrustumPlanes);
			}
			_giWasEnabled = true;
		}
		else if (_giWasEnabled)
		{
			_giWasEnabled = false;
			_loader?.ClearLoad();
			_loaderWP?.ClearLoad();
		}
	}

	public void Clear()
	{
		PrtGiLighting.GIUpdate = false;
		SkyLightData.ResetGlobalAmbient();
		if (_initialize)
		{
			_operation.Dispose();
			_loader?.ClearLoad();
			PrtDataManager.Instance?.DisposeLayer(0);
			if (_wpInitialized)
			{
				_operationWP.Dispose();
				_loaderWP?.ClearLoad();
				PrtDataManager.Instance?.DisposeLayer(1);
				PrtDataManager.Instance?.DisableLayerLoad(1);
				_wpInitialized = false;
			}
			_initialize = false;
		}
	}

	private float GetLoadDistance(AzurRendererData azurData, GIConfig config)
	{
		float num = azurData.giSettings.loadDistance;
		if (config.placeProbeScene == PlaceProbeScene.InDoor)
		{
			num /= 2f;
		}
		return num;
	}
}
