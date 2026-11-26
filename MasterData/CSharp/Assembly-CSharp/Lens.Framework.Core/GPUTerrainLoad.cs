using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Framework.Core;

public class GPUTerrainLoad
{
	private struct AsyncLoadTextureHandle
	{
		public AssetHandle LoadHandle;

		public int Slot;
	}

	private Dictionary<int, int> _slotLoadingCount = new Dictionary<int, int>();

	private Dictionary<int, int> _slotCompletedCount = new Dictionary<int, int>();

	private List<AsyncLoadTextureHandle> heightFeedbacks = new List<AsyncLoadTextureHandle>();

	private List<AsyncLoadTextureHandle> normalFeedbacks = new List<AsyncLoadTextureHandle>();

	private List<AsyncLoadTextureHandle> splatWeightFeedbacks0 = new List<AsyncLoadTextureHandle>();

	private List<AsyncLoadTextureHandle> splatWeightFeedbacks1 = new List<AsyncLoadTextureHandle>();

	private List<AsyncLoadTextureHandle> splatWeightFeedbacks2 = new List<AsyncLoadTextureHandle>();

	private List<AsyncLoadTextureHandle> layerIdMap = new List<AsyncLoadTextureHandle>();

	private List<TerrainMapSlotAndId> _fillLoadDetailSlotAndId = new List<TerrainMapSlotAndId>();

	private List<string> resourceName = new List<string> { "Height", "Hole", "SplatWeight0", "SplatWeight1", "SplatWeight", "LayerIdMap" };

	private static string _mobileWeightSuffix = "__igs0y0.tga";

	private Texture2DArray m_albedoLayer;

	private Texture2DArray m_normalLayer;

	private Texture2DArray m_maskLayer;

	private Texture2D m_splatID0;

	private Texture2D m_heightMapFallback;

	private Texture2D m_splatWeightMap0Fallback;

	private AssetOperation m_splatID0Handle;

	private AssetOperation m_heightMapFallbackHandle;

	private AssetOperation m_splatWeightMap0FallbackHandle;

	private AssetOperation m_albedoLayerHandle;

	private AssetOperation m_normalLayerHandle;

	private AssetOperation m_maskLayerHandle;

	private AssetOperation m_configHandle;

	public GPUTerrainConfig Config;

	private List<Texture2D> _heightMapLists = new List<Texture2D>();

	private string _addressableDirectory;

	private StringBuilder _stringBuilder;

	private HashSet<Vector2Int> _requestTerrainDetailIDs = new HashSet<Vector2Int>();

	private HashSet<Vector2Int> fallbackIDs = new HashSet<Vector2Int>();

	private TerrainTextureManager textureManager;

	private int _texturesCacheSize;

	private int _maxLod;

	private GPUTerrainMono _mono;

	public Texture2D splatID0 => m_splatID0;

	public Texture2D heightMapFallback => m_heightMapFallback;

	public Texture2D splatWeightMap0Fallback => m_splatWeightMap0Fallback;

	public Texture2DArray albedoLayer => m_albedoLayer;

	public Texture2DArray normalLayer => m_normalLayer;

	public Texture2DArray maskLayer => m_maskLayer;

	public GPUTerrainLoad(GPUTerrainMono mono)
	{
		_mono = mono;
		_stringBuilder = new StringBuilder();
		_stringBuilder.EnsureCapacity(256);
	}

	private AssetOperation GetAsset<T>(ref T obj, string assetPath) where T : Object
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

	public GPUTerrainConfig LoadGPUTerrainConfig(string sceneName, string platform)
	{
		string text = "Scene/" + platform + "/StreamingScene/" + sceneName + "/Terrain/ast_gputerrain_config.asset";
		if (IsExist(text))
		{
			m_configHandle = AssetManager.Instance.LoadAssetSync<GPUTerrainConfig>(text, EAssetOperationModule.Entity);
			Config = m_configHandle.GetAsset<GPUTerrainConfig>();
			return Config;
		}
		return null;
	}

	public void InitLoad(string platform)
	{
		textureManager = new TerrainTextureManager(Config.texturesCacheSize);
		_addressableDirectory = Config.addressableDirectory;
		_texturesCacheSize = Config.texturesCacheSize;
		_maxLod = Config.maxLod;
		m_splatID0Handle = GetAsset(ref m_splatID0, GPUTerrainConfigBase.AlbedoFallbackName);
		m_splatWeightMap0FallbackHandle = GetAsset(ref m_splatWeightMap0Fallback, GPUTerrainConfigBase.NormalFallbackName);
		m_heightMapFallbackHandle = GetAsset(ref m_heightMapFallback, GPUTerrainConfigBase.HeightFallbackName);
		m_albedoLayerHandle = GetAsset(ref m_albedoLayer, GPUTerrainConfigBase.AlbedoLayerName);
		if (platform == GPUTerrainRenderer.Standalone)
		{
			m_normalLayerHandle = GetAsset(ref m_normalLayer, GPUTerrainConfigBase.NormalLayerName);
			m_maskLayerHandle = GetAsset(ref m_maskLayer, GPUTerrainConfigBase.MaskLayerName);
		}
	}

	private string GetTerrainResourceName(int name, int x, int y)
	{
		_stringBuilder.Length = 0;
		_stringBuilder = _stringBuilder.Append(_addressableDirectory).Append("/").Append(resourceName.get_Item(name))
			.Append("/ast_")
			.Append(x)
			.Append("_")
			.Append(y);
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

	private void AppendLoadHandle(int name, TerrainMapSlotAndId f, List<AsyncLoadTextureHandle> feedbacks)
	{
		AssetHandle loadHandle = AzurAssets.LoadAsset<Texture2D>(GetTerrainResourceName(name, f.ID.x, f.ID.y), priority: AssetLoadPriority.GetPriority("Terrain"), isAsync: !Macro.isForceSyncLoadAsset);
		feedbacks.Add(new AsyncLoadTextureHandle
		{
			Slot = f.Slot,
			LoadHandle = loadHandle
		});
		if (!_slotLoadingCount.ContainsKey(f.Slot))
		{
			_slotLoadingCount.set_Item(f.Slot, 0);
			_slotCompletedCount.set_Item(f.Slot, 0);
		}
		_slotLoadingCount.get_Item(f.Slot)++;
	}

	private void AppendHeightLoadHandle(int name, TerrainMapSlotAndId f, List<AsyncLoadTextureHandle> feedbacks)
	{
		AssetHandle loadHandle = AzurAssets.LoadAsset<Texture2D>(GetTerrainResourceName(name, f.ID.x, f.ID.y), !Macro.isForceSyncLoadAsset, LoadPriority.High);
		feedbacks.Add(new AsyncLoadTextureHandle
		{
			Slot = f.Slot,
			LoadHandle = loadHandle
		});
		_mono.GPUTerrainRenderer.GPUTextureIsValid[f.Slot] = 0f;
		if (!_slotLoadingCount.ContainsKey(f.Slot))
		{
			_slotLoadingCount.set_Item(f.Slot, 0);
			_slotCompletedCount.set_Item(f.Slot, 0);
		}
		_slotLoadingCount.get_Item(f.Slot)++;
	}

	private void ApplyFeedbacks(List<AsyncLoadTextureHandle> feedbacks, Texture2DArray texArr, bool isHeight = false)
	{
		for (int num = feedbacks.Count - 1; num >= 0; num--)
		{
			AsyncLoadTextureHandle asyncLoadTextureHandle = feedbacks.get_Item(num);
			if (asyncLoadTextureHandle.Slot == -1)
			{
				asyncLoadTextureHandle.LoadHandle?.Release();
				feedbacks.RemoveAt(num);
			}
			else
			{
				AssetHandle loadHandle = asyncLoadTextureHandle.LoadHandle;
				if (!loadHandle.IsValid)
				{
					feedbacks.RemoveAt(num);
				}
				else if (loadHandle.IsDone)
				{
					if (loadHandle.Status == EOperationStatus.Succeed)
					{
						Texture2D assetObject = loadHandle.GetAssetObject<Texture2D>();
						if (assetObject != null)
						{
							Graphics.CopyTexture(assetObject, 0, 0, texArr, asyncLoadTextureHandle.Slot, 0);
							if (_slotCompletedCount.ContainsKey(asyncLoadTextureHandle.Slot))
							{
								_slotCompletedCount.get_Item(asyncLoadTextureHandle.Slot)++;
								if (_slotCompletedCount.get_Item(asyncLoadTextureHandle.Slot) >= _slotLoadingCount.get_Item(asyncLoadTextureHandle.Slot))
								{
									_mono.GPUTerrainRenderer.GPUTextureIsValid[asyncLoadTextureHandle.Slot] = 1f;
									_slotLoadingCount.Remove(asyncLoadTextureHandle.Slot);
									_slotCompletedCount.Remove(asyncLoadTextureHandle.Slot);
								}
							}
						}
						loadHandle.Release(15);
					}
					else
					{
						loadHandle.Release();
					}
					feedbacks.RemoveAt(num);
				}
			}
		}
	}

	public void Update()
	{
		GpuUpLoadedTextures();
		CheckToLoad();
		AppendLoad();
	}

	public void GpuUpLoadedTextures()
	{
		ApplyFeedbacks(heightFeedbacks, _mono.GPUTerrainRenderer.heightMapArray, isHeight: true);
		ApplyFeedbacks(normalFeedbacks, _mono.GPUTerrainRenderer.normalMapArray);
		if (GPUTerrainRenderer.EnableIDMap)
		{
			if (GPUTerrainMono.Platform == GPUTerrainRenderer.Standalone)
			{
				ApplyFeedbacks(splatWeightFeedbacks2, _mono.GPUTerrainRenderer.splatWeightMap2Array);
			}
			ApplyFeedbacks(layerIdMap, _mono.GPUTerrainRenderer.layerIdMapArray);
		}
		else
		{
			ApplyFeedbacks(splatWeightFeedbacks0, _mono.GPUTerrainRenderer.splatWeightMap0Array);
			ApplyFeedbacks(splatWeightFeedbacks1, _mono.GPUTerrainRenderer.splatWeightMap1Array);
		}
	}

	private void CheckToLoad()
	{
		_fillLoadDetailSlotAndId.Clear();
		_requestTerrainDetailIDs.Clear();
		fallbackIDs.Clear();
		_mono.GetTerrainId(_requestTerrainDetailIDs, fallbackIDs);
		textureManager.RequestDetailTexture(_requestTerrainDetailIDs, _fillLoadDetailSlotAndId);
		foreach (GPUTerrain.Node culledList in _mono.GPUTerrainRenderer.culledLists)
		{
			Vector2Int terrainID = Config.GetTerrainID(culledList);
			culledList.basicIndex = textureManager.GetTerrainSlot(terrainID, culledList.lod, _maxLod);
		}
	}

	private void AppendLoad()
	{
		foreach (TerrainMapSlotAndId item in _fillLoadDetailSlotAndId)
		{
			if (item.Slot == -1)
			{
				continue;
			}
			AppendHeightLoadHandle(0, item, heightFeedbacks);
			AppendLoadHandle(1, item, normalFeedbacks);
			if (GPUTerrainRenderer.EnableIDMap)
			{
				if (GPUTerrainMono.Platform == GPUTerrainRenderer.Standalone)
				{
					AppendLoadHandle(4, item, splatWeightFeedbacks2);
				}
				AppendLoadHandle(5, item, layerIdMap);
			}
			else
			{
				AppendLoadHandle(2, item, splatWeightFeedbacks0);
				AppendLoadHandle(3, item, splatWeightFeedbacks1);
			}
		}
	}

	private static void FeedbackCleanUp(List<AsyncLoadTextureHandle> feedbacks)
	{
		foreach (AsyncLoadTextureHandle feedback in feedbacks)
		{
			feedback.LoadHandle.Release();
		}
		feedbacks.Clear();
	}

	public void Clear()
	{
		FeedbackCleanUp(heightFeedbacks);
		FeedbackCleanUp(normalFeedbacks);
		FeedbackCleanUp(splatWeightFeedbacks0);
		FeedbackCleanUp(splatWeightFeedbacks1);
		FeedbackCleanUp(layerIdMap);
		FeedbackCleanUp(splatWeightFeedbacks2);
		m_splatID0Handle.Dispose();
		m_heightMapFallbackHandle.Dispose();
		m_splatWeightMap0FallbackHandle.Dispose();
		m_albedoLayerHandle.Dispose();
		m_normalLayerHandle.Dispose();
		m_maskLayerHandle.Dispose();
		m_configHandle.Dispose();
		m_splatWeightMap0Fallback = null;
		m_heightMapFallback = null;
		m_albedoLayer = null;
		m_normalLayer = null;
		m_maskLayer = null;
		m_splatID0 = null;
		textureManager.Clear();
	}
}
