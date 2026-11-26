using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.ErrorCode;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.GPUDrivenTerrain;
using YooAsset;

namespace Lens.Framework.Core;

public class GPUTerrainLoadNew
{
	private enum GPUTerrainLoadState
	{
		Loading,
		Loaded
	}

	public class AsyncLoadTextureHandle
	{
		public List<AssetHandle> LoadHandle;
	}

	public class SectorLoading
	{
		public bool completedLoaded;

		public TerrainSector[] sectors = new TerrainSector[GPUTerrainConfigBase.terrainSectorNum];

		public AsyncLoadTextureHandle[] heightFeedbacks = new AsyncLoadTextureHandle[GPUTerrainConfigBase.terrainSectorNum];

		public AsyncLoadTextureHandle[] minmaxHeightFeedbacks = new AsyncLoadTextureHandle[GPUTerrainConfigBase.terrainSectorNum];

		public AsyncLoadTextureHandle[] splatWeightFeedbacks0 = new AsyncLoadTextureHandle[GPUTerrainConfigBase.terrainSectorNum];

		public AsyncLoadTextureHandle[] splatWeightFeedbacks1 = new AsyncLoadTextureHandle[GPUTerrainConfigBase.terrainSectorNum];

		public AsyncLoadTextureHandle[] splatWeightFeedbacks2 = new AsyncLoadTextureHandle[GPUTerrainConfigBase.terrainSectorNum];

		public AsyncLoadTextureHandle[] layerIdMap = new AsyncLoadTextureHandle[GPUTerrainConfigBase.terrainSectorNum];

		public AsyncLoadTextureHandle[] holeFeedbacks = new AsyncLoadTextureHandle[GPUTerrainConfigBase.terrainSectorNum];

		public AsyncLoadTextureHandle[] grassColorFeedbacks = new AsyncLoadTextureHandle[GPUTerrainConfigBase.terrainSectorNum];

		public void CopyUsefulHandlesToTarget(SectorLoading inLoading)
		{
			if (inLoading == null)
			{
				return;
			}
			for (int i = 0; i < sectors.Length; i++)
			{
				bool flag = true;
				for (int j = 0; j < inLoading.sectors.Length; j++)
				{
					if (inLoading.sectors[j] != null && sectors[i] != null && inLoading.sectors[j].coord == sectors[i].coord)
					{
						FeedbackCleanUp(inLoading.heightFeedbacks[i]);
						FeedbackCleanUp(inLoading.minmaxHeightFeedbacks[i]);
						FeedbackCleanUp(inLoading.splatWeightFeedbacks0[i]);
						FeedbackCleanUp(inLoading.splatWeightFeedbacks1[i]);
						FeedbackCleanUp(inLoading.splatWeightFeedbacks2[i]);
						FeedbackCleanUp(inLoading.layerIdMap[i]);
						FeedbackCleanUp(inLoading.holeFeedbacks[i]);
						FeedbackCleanUp(inLoading.grassColorFeedbacks[i]);
						inLoading.heightFeedbacks[j] = heightFeedbacks[i];
						inLoading.minmaxHeightFeedbacks[j] = minmaxHeightFeedbacks[i];
						inLoading.splatWeightFeedbacks0[j] = splatWeightFeedbacks0[i];
						inLoading.splatWeightFeedbacks1[j] = splatWeightFeedbacks1[i];
						inLoading.splatWeightFeedbacks2[j] = splatWeightFeedbacks2[i];
						inLoading.layerIdMap[j] = layerIdMap[i];
						inLoading.holeFeedbacks[j] = holeFeedbacks[i];
						inLoading.grassColorFeedbacks[j] = grassColorFeedbacks[i];
						flag = false;
						heightFeedbacks[i] = null;
						minmaxHeightFeedbacks[i] = null;
						splatWeightFeedbacks0[i] = null;
						splatWeightFeedbacks1[i] = null;
						splatWeightFeedbacks2[i] = null;
						layerIdMap[i] = null;
						holeFeedbacks[i] = null;
						grassColorFeedbacks[i] = null;
						break;
					}
				}
				if (flag)
				{
					FeedbackCleanUp(heightFeedbacks[i]);
					FeedbackCleanUp(minmaxHeightFeedbacks[i]);
					FeedbackCleanUp(splatWeightFeedbacks0[i]);
					FeedbackCleanUp(splatWeightFeedbacks1[i]);
					FeedbackCleanUp(splatWeightFeedbacks2[i]);
					FeedbackCleanUp(layerIdMap[i]);
					FeedbackCleanUp(holeFeedbacks[i]);
					FeedbackCleanUp(grassColorFeedbacks[i]);
					heightFeedbacks[i] = null;
					minmaxHeightFeedbacks[i] = null;
					splatWeightFeedbacks0[i] = null;
					splatWeightFeedbacks1[i] = null;
					splatWeightFeedbacks2[i] = null;
					layerIdMap[i] = null;
					holeFeedbacks[i] = null;
					grassColorFeedbacks[i] = null;
				}
			}
		}

		public void Release()
		{
			completedLoaded = false;
			for (int i = 0; i < sectors.Length; i++)
			{
				sectors[i] = null;
			}
			FeedbackCleanUp(heightFeedbacks);
			FeedbackCleanUp(minmaxHeightFeedbacks);
			FeedbackCleanUp(holeFeedbacks);
			FeedbackCleanUp(splatWeightFeedbacks0);
			FeedbackCleanUp(splatWeightFeedbacks1);
			FeedbackCleanUp(layerIdMap);
			FeedbackCleanUp(splatWeightFeedbacks2);
			FeedbackCleanUp(grassColorFeedbacks);
		}
	}

	public struct TintSliceDebugInfo
	{
		public Vector2Int sectorCoord;

		public bool hasTintData;
	}

	private Texture2DArray m_albedoLayer;

	private Texture2DArray m_normalLayer;

	private Texture2DArray m_maskLayer;

	private Texture2D m_splatID0;

	private Texture2D m_splatID1;

	private Texture2D m_heightMapFallback;

	private Texture2D m_normalMapFallback;

	private Texture2D m_splatWeightMap0Fallback;

	private Texture2D m_splatWeightMap1Fallback;

	private Texture2D m_globalTintFallback;

	private AssetOperation m_splatID0Handle;

	private AssetOperation m_splatID1Handle;

	private AssetOperation m_heightMapFallbackHandle;

	private AssetOperation m_splatWeightMap0FallbackHandle;

	private AssetOperation m_splatWeightMap1FallbackHandle;

	private AssetOperation m_globalTintFallbackHandle;

	private AssetOperation m_albedoLayerHandle;

	private AssetOperation m_normalLayerHandle;

	private AssetOperation m_maskLayerHandle;

	private List<string> resourceName = new List<string> { "Height", "Hole", "SplatWeight0", "SplatWeight1", "SplatWeight", "LayerIdMap", "MinMaxHeight", "GrassColor" };

	private static string _defaultSuffix = ".asset";

	private static string _mobileWeightSuffix = "__igs0y0.tga";

	public GPUTerrainConfigNew ConfigNew;

	private AssetHandle m_configHandleNew;

	private AssetHandle m_vtHandle;

	private AssetHandle m_vtOverrideHandle;

	private int _maxLod;

	private int _texturesCacheSize;

	private GPUTerrainLoadState loadState = GPUTerrainLoadState.Loaded;

	private string _addressableDirectory;

	private StringBuilder _stringBuilder;

	private TerrainTextureManager textureManager;

	private SectorLoading sectorsOnGPU = new SectorLoading();

	private SectorLoading sectorsLoadingOnCPU = new SectorLoading();

	private GPUDrivenTerrainManager _manager;

	private string _platform;

	private int _terrainTintMipCount;

	private bool m_hasReportedTerrainLoadFailed;

	public static TintSliceDebugInfo[] LastAppliedTintSlices;

	public static Vector2Int LastAppliedTintWindowCoord = new Vector2Int(int.MinValue, int.MinValue);

	public static string LastAppliedTintWindowTime = "";

	private static Vector2Int LastClearedTintWindowCoord = new Vector2Int(int.MinValue, int.MinValue);

	private static Texture2D s_TintClearTexture;

	public static bool EnableTintWindowLog = true;

	private int timecount = 1;

	public Texture2D splatID0 => m_splatID0;

	public Texture2D splatID1 => m_splatID1;

	public Texture2D heightMapFallback => m_heightMapFallback;

	public Texture2D splatWeightMap0Fallback => m_splatWeightMap0Fallback;

	public Texture2D splatWeightMap1Fallback => m_splatWeightMap1Fallback;

	public Texture2D globalTintFallback => m_globalTintFallback;

	public Texture2DArray albedoLayer => m_albedoLayer;

	public Texture2DArray normalLayer => m_normalLayer;

	public Texture2DArray maskLayer => m_maskLayer;

	public GPUTerrainLoadNew(GPUDrivenTerrainManager manager, string inPlatform)
	{
		_manager = manager;
		_stringBuilder = new StringBuilder();
		_stringBuilder.EnsureCapacity(256);
		_platform = inPlatform;
	}

	private AssetOperation GetAsset<T>(ref T obj, string assetPath) where T : UnityEngine.Object
	{
		string address = _addressableDirectory + "/" + assetPath;
		AssetOperation result = AssetManager.Instance.LoadAssetSync<T>(address, EAssetOperationModule.Entity);
		if (result.Success)
		{
			obj = result.GetAsset<T>();
		}
		return result;
	}

	public static bool IsExist(string configPath)
	{
		if (AzurAssets.CheckLocationValid(configPath))
		{
			return true;
		}
		return false;
	}

	public GPUTerrainConfigNew LoadGPUTerrainConfigNew(string sceneName, string platform, bool isGPUNodeGen = false)
	{
		string text = "Scene/" + platform + "/StreamingScene/" + sceneName + "/Terrain/ast_gputerrain_config_new.asset";
		if (IsExist(text))
		{
			m_configHandleNew = AzurAssets.LoadAssetSync<GPUTerrainConfigNew>(text);
			ConfigNew = m_configHandleNew.AssetObject as GPUTerrainConfigNew;
			return ConfigNew;
		}
		return null;
	}

	public VTTerrainConfigs LoadTerrainVTConfig(string sceneName, string platform)
	{
		string text = "Scene/VT/ast_terrain_vt_config.asset";
		if (!IsExist(text))
		{
			return null;
		}
		m_vtHandle = AzurAssets.LoadAssetSync<VTTerrainConfigs>(text);
		return m_vtHandle.AssetObject as VTTerrainConfigs;
	}

	public VTTerrainConfigOverride LoadTerrainVTConfigOverride(string sceneName, string platform, bool force)
	{
		string text = VTTerrainPathUtils.GetResPath(sceneName, platform);
		if (!IsExist(text))
		{
			if (!force || platform != "Mobile")
			{
				return null;
			}
			text = "Scene/VT/ast_terrain_vt_config_Mobile.asset";
			if (!IsExist(text))
			{
				return null;
			}
		}
		m_vtOverrideHandle = AzurAssets.LoadAssetSync<VTTerrainConfigOverride>(text);
		return m_vtOverrideHandle.AssetObject as VTTerrainConfigOverride;
	}

	public void InitLoad(string Platform)
	{
		textureManager = new TerrainTextureManager(ConfigNew.texturesCacheSize);
		_addressableDirectory = ConfigNew.addressableDirectory;
		_texturesCacheSize = ConfigNew.texturesCacheSize;
		_maxLod = ConfigNew.maxLod;
		m_splatID0Handle = GetAsset(ref m_splatID0, GPUTerrainConfigBase.AlbedoFallbackName);
		m_heightMapFallbackHandle = GetAsset(ref m_heightMapFallback, GPUTerrainConfigBase.HeightFallbackName);
		m_splatWeightMap0FallbackHandle = GetAsset(ref m_splatWeightMap0Fallback, GPUTerrainConfigBase.NormalFallbackName);
		m_albedoLayerHandle = GetAsset(ref m_albedoLayer, GPUTerrainConfigBase.AlbedoLayerName);
		if (Platform == GPUTerrainRenderer.Standalone)
		{
			m_normalLayerHandle = GetAsset(ref m_normalLayer, GPUTerrainConfigBase.NormalLayerName);
			m_maskLayerHandle = GetAsset(ref m_maskLayer, GPUTerrainConfigBase.MaskLayerName);
		}
		m_globalTintFallbackHandle = GetAsset(ref m_globalTintFallback, GPUTerrainConfigBase.GlobalTintFallbackName);
		_terrainTintMipCount = (int)Mathf.Floor(Mathf.Log(ConfigNew.grassColorTextureSize, 2f)) + 1;
	}

	private string GetTerrainResourceName(int name, int x, int y, int mipNum = -1)
	{
		_stringBuilder.Length = 0;
		_stringBuilder = _stringBuilder.Append(_addressableDirectory).Append("/").Append(resourceName.get_Item(name))
			.Append("/ast_")
			.Append(x)
			.Append("_")
			.Append(y);
		if (mipNum != -1)
		{
			_stringBuilder.Append("_").Append(mipNum);
		}
		if (GPUTerrainRenderer.EnableIDMap && name == 4)
		{
			_stringBuilder.Append(_mobileWeightSuffix);
		}
		else
		{
			_stringBuilder.Append(".asset");
		}
		return _stringBuilder.ToString().ToLower();
	}

	private void AppendLoadHandle(int name, TerrainSector sector, AsyncLoadTextureHandle[] feedbacks, int mipCount = -1, bool needInit = false)
	{
		int num = ((mipCount == -1) ? 1 : mipCount);
		int index = sector.GetIndex();
		AsyncLoadTextureHandle asyncLoadTextureHandle = new AsyncLoadTextureHandle();
		if (asyncLoadTextureHandle.LoadHandle == null)
		{
			asyncLoadTextureHandle.LoadHandle = new List<AssetHandle>(num);
		}
		for (int i = 0; i < num; i++)
		{
			string terrainResourceName = GetTerrainResourceName(name, sector.coord.x, sector.coord.y, (mipCount == -1) ? (-1) : i);
			LoadPriority priority = AssetLoadPriority.GetPriority("Terrain");
			AssetHandle item = AzurAssets.LoadAssetAsync<Texture2D>(terrainResourceName, priority);
			asyncLoadTextureHandle.LoadHandle.Add(item);
		}
		feedbacks[index] = asyncLoadTextureHandle;
	}

	private bool CheckFeedbacksOptional(AsyncLoadTextureHandle[] feedbacks)
	{
		foreach (AsyncLoadTextureHandle asyncLoadTextureHandle in feedbacks)
		{
			if (asyncLoadTextureHandle == null)
			{
				continue;
			}
			List<AssetHandle> loadHandle = asyncLoadTextureHandle.LoadHandle;
			if (loadHandle == null)
			{
				continue;
			}
			for (int j = 0; j < loadHandle.Count; j++)
			{
				if (loadHandle.get_Item(j) != null && loadHandle.get_Item(j).IsValid && loadHandle.get_Item(j).Status != EOperationStatus.Succeed && loadHandle.get_Item(j).Status != EOperationStatus.Failed)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool CheckFeedbacks(AsyncLoadTextureHandle[] feedbacks)
	{
		bool result = true;
		foreach (AsyncLoadTextureHandle asyncLoadTextureHandle in feedbacks)
		{
			if (asyncLoadTextureHandle == null)
			{
				continue;
			}
			List<AssetHandle> loadHandle = asyncLoadTextureHandle.LoadHandle;
			if (loadHandle == null)
			{
				ReportTerrainLoadFailed("terrain loadTextureHandle is null");
				result = false;
				break;
			}
			for (int j = 0; j < loadHandle.Count; j++)
			{
				AssetHandle assetHandle = loadHandle.get_Item(j);
				if (assetHandle == null || !assetHandle.IsValid)
				{
					ReportTerrainLoadFailed($"地形贴图Handle无效 mip:{j}");
					result = false;
					break;
				}
				if (assetHandle.Status == EOperationStatus.Failed)
				{
					ReportTerrainLoadFailed($"地形贴图加载失败 mip:{j}");
					result = false;
					break;
				}
				if (assetHandle.Status != EOperationStatus.Succeed)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	private void ReportTerrainLoadFailed(string msg)
	{
		if (!m_hasReportedTerrainLoadFailed)
		{
			m_hasReportedTerrainLoadFailed = true;
			ClientErrorCodeManager.Throw(EClientErrorCode.LoadSceneTerrainFailed, "GPU地形关键资源加载失败 path:" + _addressableDirectory + " reason:" + msg, _pasue: true);
		}
	}

	private void ApplyFeedbacks(TerrainSector[] sectors, AsyncLoadTextureHandle[] feedbacks, Texture2DArray texArr, bool autoCopyMipmap)
	{
		for (int i = 0; i < sectors.Length; i++)
		{
			if (sectors[i] == null || feedbacks[i] == null)
			{
				continue;
			}
			int index = sectors[i].GetIndex();
			List<AssetHandle> loadHandle = feedbacks[i].LoadHandle;
			if (loadHandle == null)
			{
				continue;
			}
			if (autoCopyMipmap)
			{
				if (loadHandle.get_Item(0) != null && loadHandle.get_Item(0).Status == EOperationStatus.Succeed)
				{
					Texture2D assetObject = loadHandle.get_Item(0).GetAssetObject<Texture2D>();
					for (int j = 0; j < assetObject.mipmapCount; j++)
					{
						Graphics.CopyTexture(assetObject, 0, j, texArr, index, j);
					}
				}
				continue;
			}
			for (int k = 0; k < loadHandle.Count; k++)
			{
				if (loadHandle.get_Item(k).Status == EOperationStatus.Succeed)
				{
					Graphics.CopyTexture(loadHandle.get_Item(k).GetAssetObject<Texture2D>(), 0, 0, texArr, index, k);
				}
			}
		}
	}

	private void ApplyTintFeedbacks(TerrainSector[] sectors, AsyncLoadTextureHandle[] feedbacks, Texture2DArray texArr)
	{
		TintSliceDebugInfo[] array = new TintSliceDebugInfo[sectors.Length];
		for (int i = 0; i < sectors.Length; i++)
		{
			array[i].sectorCoord = ((sectors[i] != null) ? sectors[i].coord : TerrainSector.DefaultValue);
			array[i].hasTintData = false;
		}
		bool enableTintWindowLog = EnableTintWindowLog;
		Vector2Int lastAppliedTintWindowCoord = LastAppliedTintWindowCoord;
		for (int j = 0; j < sectors.Length; j++)
		{
			if (sectors[j] == null || feedbacks[j] == null)
			{
				continue;
			}
			int index = sectors[j].GetIndex();
			List<AssetHandle> loadHandle = feedbacks[j].LoadHandle;
			if (loadHandle == null || loadHandle.Count == 0 || loadHandle.get_Item(0) == null || !loadHandle.get_Item(0).IsValid || loadHandle.get_Item(0).Status != EOperationStatus.Succeed)
			{
				continue;
			}
			Texture2D assetObject = loadHandle.get_Item(0).GetAssetObject<Texture2D>();
			if (!(assetObject == null))
			{
				for (int k = 0; k < assetObject.mipmapCount; k++)
				{
					Graphics.CopyTexture(assetObject, 0, k, texArr, index, k);
				}
				array[j].hasTintData = true;
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int l = 0; l < array.Length; l++)
		{
			if (array[l].sectorCoord == TerrainSector.DefaultValue)
			{
				ClearTintSlice(texArr, l);
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(l);
			}
		}
		LastClearedTintWindowCoord = TerrainSector.CameraCoord;
		LastAppliedTintSlices = array;
		LastAppliedTintWindowCoord = TerrainSector.CameraCoord;
		LastAppliedTintWindowTime = DateTime.Now.ToString("HH:mm:ss.fff");
		if (enableTintWindowLog && lastAppliedTintWindowCoord != LastAppliedTintWindowCoord)
		{
			for (int m = 0; m < array.Length; m++)
			{
			}
		}
	}

	private static Texture2D GetTintClearTexture(int width, int height)
	{
		if (s_TintClearTexture != null && (s_TintClearTexture.width != width || s_TintClearTexture.height != height))
		{
			CoreUtils.Destroy(s_TintClearTexture);
			s_TintClearTexture = null;
		}
		if (s_TintClearTexture == null)
		{
			s_TintClearTexture = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: true, linear: true);
			s_TintClearTexture.SetPixels32(new Color32[width * height]);
			s_TintClearTexture.Apply(updateMipmaps: true, makeNoLongerReadable: false);
			s_TintClearTexture.name = "GPUTerrainTintClear";
		}
		return s_TintClearTexture;
	}

	private void ClearTintSlice(Texture2DArray texArr, int slice)
	{
		if (!(texArr == null) && slice >= 0 && slice < texArr.depth)
		{
			Texture2D tintClearTexture = GetTintClearTexture(texArr.width, texArr.height);
			for (int i = 0; i < tintClearTexture.mipmapCount && i < texArr.mipmapCount; i++)
			{
				Graphics.CopyTexture(tintClearTexture, 0, i, texArr, slice, i);
			}
		}
	}

	private void ClearStaleTintSlices()
	{
		if (!GPUTerrainManagerBase.EnableTerrainTint || ConfigNew == null || !ConfigNew.hasTintColor || _manager?.TerrainAsset?.tintMapArray == null || !TerrainSector.NeedUpdateNode || !(LastClearedTintWindowCoord != TerrainSector.CameraCoord))
		{
			return;
		}
		Texture2DArray tintMapArray = _manager.TerrainAsset.tintMapArray;
		List<TerrainSector> renderSectors = _manager.RenderSectors;
		TintSliceDebugInfo[] array = new TintSliceDebugInfo[GPUTerrainConfigBase.terrainSectorNum];
		for (int i = 0; i < array.Length; i++)
		{
			array[i].sectorCoord = TerrainSector.DefaultValue;
			array[i].hasTintData = false;
		}
		if (renderSectors != null)
		{
			for (int j = 0; j < renderSectors.Count; j++)
			{
				int index = renderSectors.get_Item(j).GetIndex();
				if (index >= 0 && index < array.Length)
				{
					array[index].sectorCoord = renderSectors.get_Item(j).coord;
					array[index].hasTintData = true;
				}
			}
		}
		for (int k = 0; k < array.Length; k++)
		{
			if (!array[k].hasTintData)
			{
				ClearTintSlice(tintMapArray, k);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int l = 0; l < array.Length; l++)
		{
			if (!array[l].hasTintData)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(l);
			}
		}
		for (int m = 0; m < array.Length; m++)
		{
		}
		LastAppliedTintSlices = array;
		LastClearedTintWindowCoord = TerrainSector.CameraCoord;
		LastAppliedTintWindowCoord = TerrainSector.CameraCoord;
		LastAppliedTintWindowTime = DateTime.Now.ToString("HH:mm:ss.fff");
	}

	public void RequestTerrainTextureRes(List<TerrainSector> sectors)
	{
		LoadingNewSector(sectors);
		AppendLoadHandles();
	}

	public void LoadingNewSector(List<TerrainSector> inSectors)
	{
		loadState = GPUTerrainLoadState.Loading;
		SectorLoading sectorLoading = new SectorLoading();
		foreach (TerrainSector inSector in inSectors)
		{
			int index = inSector.GetIndex();
			if (index >= 0 && index < GPUTerrainConfigBase.terrainSectorNum)
			{
				sectorLoading.sectors[index] = inSector;
			}
		}
		sectorsLoadingOnCPU.CopyUsefulHandlesToTarget(sectorLoading);
		sectorsLoadingOnCPU.Release();
		sectorsLoadingOnCPU = sectorLoading;
		sectorsOnGPU.CopyUsefulHandlesToTarget(sectorsLoadingOnCPU);
	}

	public void RefreshLoadedDataState()
	{
		if (loadState != GPUTerrainLoadState.Loading)
		{
			ClearStaleTintSlices();
			return;
		}
		bool flag = true;
		flag &= CheckFeedbacks(sectorsLoadingOnCPU.heightFeedbacks);
		flag &= CheckFeedbacks(sectorsLoadingOnCPU.minmaxHeightFeedbacks);
		flag &= CheckFeedbacks(sectorsLoadingOnCPU.holeFeedbacks);
		if (GPUTerrainManagerBase.EnableTerrainTint && ConfigNew.hasTintColor)
		{
			flag &= CheckFeedbacksOptional(sectorsLoadingOnCPU.grassColorFeedbacks);
		}
		if (_manager.EnableIDMap)
		{
			flag &= CheckFeedbacks(sectorsLoadingOnCPU.layerIdMap);
			if (_platform == GPUTerrainRenderer.Standalone)
			{
				flag &= CheckFeedbacks(sectorsLoadingOnCPU.splatWeightFeedbacks2);
			}
		}
		else
		{
			flag &= CheckFeedbacks(sectorsLoadingOnCPU.splatWeightFeedbacks0);
			flag &= CheckFeedbacks(sectorsLoadingOnCPU.splatWeightFeedbacks1);
		}
		if (flag)
		{
			ApplyFeedbacks(sectorsLoadingOnCPU.sectors, sectorsLoadingOnCPU.heightFeedbacks, _manager.TerrainAsset.heightMapArray, autoCopyMipmap: false);
			ApplyFeedbacks(sectorsLoadingOnCPU.sectors, sectorsLoadingOnCPU.minmaxHeightFeedbacks, _manager.TerrainAsset.minmaxHeightMapArray, autoCopyMipmap: false);
			ApplyFeedbacks(sectorsLoadingOnCPU.sectors, sectorsLoadingOnCPU.holeFeedbacks, _manager.TerrainAsset.holeMapArray, autoCopyMipmap: false);
			if (_manager.EnableIDMap)
			{
				if (_platform == GPUTerrainRenderer.Standalone)
				{
					ApplyFeedbacks(sectorsLoadingOnCPU.sectors, sectorsLoadingOnCPU.splatWeightFeedbacks2, _manager.TerrainAsset.splatWeightMap2Array, autoCopyMipmap: false);
				}
				ApplyFeedbacks(sectorsLoadingOnCPU.sectors, sectorsLoadingOnCPU.layerIdMap, _manager.TerrainAsset.layerIdMapArray, autoCopyMipmap: false);
			}
			else
			{
				ApplyFeedbacks(sectorsLoadingOnCPU.sectors, sectorsLoadingOnCPU.splatWeightFeedbacks0, _manager.TerrainAsset.splatWeightMap0Array, autoCopyMipmap: false);
				ApplyFeedbacks(sectorsLoadingOnCPU.sectors, sectorsLoadingOnCPU.splatWeightFeedbacks1, _manager.TerrainAsset.splatWeightMap1Array, autoCopyMipmap: false);
			}
			if (GPUTerrainManagerBase.EnableTerrainTint && ConfigNew.hasTintColor)
			{
				ApplyTintFeedbacks(sectorsLoadingOnCPU.sectors, sectorsLoadingOnCPU.grassColorFeedbacks, _manager.TerrainAsset.tintMapArray);
			}
			sectorsOnGPU.Release();
			sectorsLoadingOnCPU.Release();
		}
		loadState = (flag ? GPUTerrainLoadState.Loaded : GPUTerrainLoadState.Loading);
	}

	public bool CheckGpuTerrainLoadFinished()
	{
		return loadState == GPUTerrainLoadState.Loaded;
	}

	public void AppendLoadHandles()
	{
		for (int i = 0; i < sectorsLoadingOnCPU.sectors.Length; i++)
		{
			TerrainSector terrainSector = sectorsLoadingOnCPU.sectors[i];
			if (terrainSector == null)
			{
				continue;
			}
			AppendLoadHandle(0, terrainSector, sectorsLoadingOnCPU.heightFeedbacks, -1, needInit: true);
			AppendLoadHandle(1, terrainSector, sectorsLoadingOnCPU.holeFeedbacks, -1, needInit: true);
			AppendLoadHandle(6, terrainSector, sectorsLoadingOnCPU.minmaxHeightFeedbacks, ConfigNew.minmaxHeightMipmapCount);
			if (_manager.EnableIDMap)
			{
				if (_platform == GPUTerrainRenderer.Standalone)
				{
					AppendLoadHandle(4, terrainSector, sectorsLoadingOnCPU.splatWeightFeedbacks2);
				}
				AppendLoadHandle(5, terrainSector, sectorsLoadingOnCPU.layerIdMap);
			}
			else
			{
				AppendLoadHandle(2, terrainSector, sectorsLoadingOnCPU.splatWeightFeedbacks0);
				AppendLoadHandle(3, terrainSector, sectorsLoadingOnCPU.splatWeightFeedbacks1);
			}
			if (GPUTerrainManagerBase.EnableTerrainTint && ConfigNew.hasTintColor)
			{
				AppendLoadHandle(7, terrainSector, sectorsLoadingOnCPU.grassColorFeedbacks);
			}
		}
	}

	private static void FeedbackCleanUp(AsyncLoadTextureHandle feedback)
	{
		if (feedback == null || feedback.LoadHandle == null || feedback == null || feedback.LoadHandle == null)
		{
			return;
		}
		for (int i = 0; i < feedback.LoadHandle.Count; i++)
		{
			for (int j = 0; j < feedback.LoadHandle.Count; j++)
			{
				feedback.LoadHandle.get_Item(j)?.Release();
				feedback.LoadHandle.set_Item(j, (AssetHandle)null);
			}
		}
	}

	private static void FeedbackCleanUp(AsyncLoadTextureHandle[] feedbacks)
	{
		if (feedbacks == null)
		{
			return;
		}
		foreach (AsyncLoadTextureHandle asyncLoadTextureHandle in feedbacks)
		{
			if (asyncLoadTextureHandle == null || asyncLoadTextureHandle.LoadHandle == null || asyncLoadTextureHandle == null || asyncLoadTextureHandle.LoadHandle == null)
			{
				continue;
			}
			for (int j = 0; j < asyncLoadTextureHandle.LoadHandle.Count; j++)
			{
				for (int k = 0; k < asyncLoadTextureHandle.LoadHandle.Count; k++)
				{
					asyncLoadTextureHandle.LoadHandle.get_Item(k)?.Release();
					asyncLoadTextureHandle.LoadHandle.set_Item(k, (AssetHandle)null);
				}
			}
		}
	}

	public void Clear()
	{
		loadState = GPUTerrainLoadState.Loaded;
		m_hasReportedTerrainLoadFailed = false;
		sectorsOnGPU.Release();
		sectorsLoadingOnCPU.Release();
		if (m_vtHandle != null)
		{
			m_vtHandle.Release();
			m_vtHandle = null;
		}
		if (m_vtOverrideHandle != null)
		{
			m_vtOverrideHandle.Release();
			m_vtOverrideHandle = null;
		}
		if (m_vtHandle != null)
		{
			m_vtHandle.Release();
			m_vtHandle = null;
		}
		if (m_vtOverrideHandle != null)
		{
			m_vtOverrideHandle.Release();
			m_vtOverrideHandle = null;
		}
		m_configHandleNew.Release();
		m_splatID0Handle.Dispose();
		m_splatID1Handle.Dispose();
		m_heightMapFallbackHandle.Dispose();
		m_splatWeightMap0FallbackHandle.Dispose();
		m_splatWeightMap1FallbackHandle.Dispose();
		m_globalTintFallbackHandle.Dispose();
		m_albedoLayerHandle.Dispose();
		m_normalLayerHandle.Dispose();
		m_maskLayerHandle.Dispose();
		ConfigNew = null;
		m_splatWeightMap0Fallback = null;
		m_splatWeightMap1Fallback = null;
		m_heightMapFallback = null;
		m_normalMapFallback = null;
		m_globalTintFallback = null;
		m_albedoLayer = null;
		m_normalLayer = null;
		m_maskLayer = null;
		m_splatID0 = null;
		m_splatID1 = null;
		if (textureManager != null)
		{
			textureManager.Clear();
		}
	}
}
