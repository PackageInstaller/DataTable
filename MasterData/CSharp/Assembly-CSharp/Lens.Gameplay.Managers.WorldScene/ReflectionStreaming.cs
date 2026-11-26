using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using WorldPartition;

namespace Lens.Gameplay.Managers.WorldScene;

public class ReflectionStreaming
{
	public class ReflectionData
	{
		public ushort id;

		public Cubemap albedo;

		public Cubemap normal;

		public Cubemap worldposition;

		public Cubemap color;

		public AssetOperation albedoHandle;

		public AssetOperation normalHandle;

		public AssetOperation worldPositionHandle;

		public AssetOperation colorHandle;

		public ProbeBakingInfo probeBakingInfo;
	}

	public class SceneBlock : PoolClass<SceneBlock>
	{
		public int m_blockId;

		private int m_dataId;

		public bool allLoaded;

		private AssetOperation m_streamingHandle;

		private StreamingReflectionData m_streamingData;

		public bool streamLoaded;

		public Dictionary<int, ReflectionData> blockReflections = new Dictionary<int, ReflectionData>();

		public List<ReflectionData> needCheckData = new List<ReflectionData>();

		public List<ReflectionData> needCheckDataTemp = new List<ReflectionData>();

		static SceneBlock()
		{
			PoolClass<SceneBlock>.p_capacity = 28;
		}

		public void Init(string sceneName, int sceneBlockId, int dataId, string platformName)
		{
			m_blockId = sceneBlockId;
			m_dataId = dataId;
			streamLoaded = false;
			allLoaded = false;
			string sceneBlockFilePath = ReflectionConstants.GetSceneBlockFilePath(sceneName, dataId, platformName);
			if (AzurAssets.CheckLocationValid(sceneBlockFilePath))
			{
				m_streamingHandle = AssetManager.Instance.LoadAssetAsync<StreamingReflectionData>(sceneBlockFilePath, EAssetOperationModule.World, (AssetOperation op) =>
				{
					m_streamingData = op.GetAsset<StreamingReflectionData>();
				});
				return;
			}
			ReflectionCoordinateSystem.GetBlockCenter(sceneBlockId);
			Vector2Int blockSpans = ReflectionCoordinateSystem.GetBlockSpans(m_dataId);
			Vector3 sceneBlockSize = ReflectionCoordinateSystem.sceneBlockSize;
			new Vector2Int(blockSpans.x * (int)sceneBlockSize.z, blockSpans.y * (int)sceneBlockSize.z);
		}

		protected override void OnRelease()
		{
			m_streamingData = null;
			m_streamingHandle.Dispose();
			foreach (ReflectionData value in blockReflections.Values)
			{
				value.albedo = null;
				value.normal = null;
				value.worldposition = null;
				value.color = null;
				value.albedoHandle.Dispose();
				value.normalHandle.Dispose();
				value.worldPositionHandle.Dispose();
				value.colorHandle.Dispose();
			}
			blockReflections.Clear();
			needCheckData.Clear();
		}

		public bool CheckLoaded(ReflectionConfigData configData, bool isMobile)
		{
			if ((object)m_streamingData == null || allLoaded)
			{
				return false;
			}
			if (!streamLoaded)
			{
				streamLoaded = true;
				foreach (ushort blockAllId in m_streamingData.blockAllIds)
				{
					if (blockReflections.TryGetValue(blockAllId, out var value))
					{
						needCheckData.Add(value);
						continue;
					}
					ReflectionData reflectionCubemapData = GetReflectionCubemapData(blockAllId, configData, isMobile: false);
					blockReflections.Add(blockAllId, reflectionCubemapData);
					needCheckData.Add(reflectionCubemapData);
				}
			}
			needCheckDataTemp.Clear();
			foreach (ReflectionData needCheckDatum in needCheckData)
			{
				bool num;
				if (!isMobile && !needCheckDatum.probeBakingInfo.useColorTex)
				{
					if ((object)needCheckDatum.albedo == null || (object)needCheckDatum.normal == null)
					{
						goto IL_00f6;
					}
					num = (object)needCheckDatum.worldposition == null;
				}
				else
				{
					num = (object)needCheckDatum.color == null;
				}
				if (!num)
				{
					continue;
				}
				goto IL_00f6;
				IL_00f6:
				needCheckDataTemp.Add(needCheckDatum);
			}
			List<ReflectionData> list = needCheckDataTemp;
			List<ReflectionData> list2 = needCheckData;
			needCheckData = list;
			needCheckDataTemp = list2;
			needCheckDataTemp.Clear();
			if (needCheckData.Count <= 0)
			{
				allLoaded = true;
				return true;
			}
			return false;
		}

		public List<ushort> GetProbeIds()
		{
			if (!(m_streamingData == null))
			{
				return m_streamingData.blockAllIds;
			}
			return null;
		}
	}

	private Dictionary<int, SceneBlock> m_streamBlocks = new Dictionary<int, SceneBlock>();

	private Dictionary<int, SceneBlock> m_tempBlocks = new Dictionary<int, SceneBlock>();

	private Dictionary<int, ReflectionProbeUpdateFeature.ReflectionParam> m_reflectionParams = new Dictionary<int, ReflectionProbeUpdateFeature.ReflectionParam>();

	private Dictionary<int, ReflectionProbeUpdateFeature.ReflectionParam> m_tempParams = new Dictionary<int, ReflectionProbeUpdateFeature.ReflectionParam>();

	private static Stack<ReflectionProbe> m_cachedReflections = new Stack<ReflectionProbe>();

	private string m_currentSceneName;

	private string m_currentPlatformName;

	private int m_currentBlockId;

	private const string Mobile = "Mobile";

	private bool m_isMobile;

	private int updateCount;

	private int updateInterval = 60;

	private Transform m_reflectionRoot;

	private AssetOperation m_reflectionConfigHandle;

	private ReflectionConfigData m_reflectionConfig;

	private Dictionary<int, int> m_existBlocks;

	private Transform m_globalReflection;

	private int m_globalProbeIndex;

	private ReflectionProbeUpdateFeature.ReflectionParam m_globalReflectionParam;

	private ReflectionData m_globalReflectionData;

	private WPController m_wpController;

	private ReflectionCellModuleRuntime m_wpReflectionModule;

	private string m_sceneName;

	private string m_platformName_stored;

	public void Initialize(string sceneName, string platformName)
	{
		string sceneConfigPath = ReflectionConstants.GetSceneConfigPath(sceneName, platformName);
		if (AzurAssets.CheckLocationValid(sceneConfigPath))
		{
			m_currentSceneName = sceneName;
			m_currentPlatformName = platformName;
			m_sceneName = sceneName;
			m_platformName_stored = platformName;
			m_currentBlockId = -1;
			m_existBlocks = null;
			m_isMobile = m_currentPlatformName == "Mobile";
			if (m_reflectionRoot == null)
			{
				m_reflectionRoot = new GameObject("[Bigworld-Runtime-ReflectionProbes]").transform;
				m_reflectionRoot.SetParent(UniversalRenderPipeline.rootNode);
				m_reflectionRoot.localPosition = Vector3.zero;
				m_reflectionRoot.localRotation = Quaternion.identity;
				m_reflectionRoot.localScale = Vector3.one;
			}
			m_reflectionConfigHandle = AssetManager.Instance.LoadAssetAsync<ReflectionConfigData>(sceneConfigPath, EAssetOperationModule.World, (AssetOperation op) =>
			{
				m_reflectionConfig = op.GetAsset<ReflectionConfigData>();
				InitGlobalReflection();
				InitializeWPReflection();
			});
		}
	}

	public void Clear()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		m_wpReflectionModule?.Dispose();
		m_wpReflectionModule = null;
		m_reflectionConfig = null;
		m_reflectionConfigHandle.Dispose();
		foreach (SceneBlock value in m_streamBlocks.Values)
		{
			PoolClass<SceneBlock>.Release(value);
		}
		m_streamBlocks.Clear();
		ReflectionProbeUpdateFeature.ClearReflections();
		foreach (ReflectionProbeUpdateFeature.ReflectionParam value2 in m_reflectionParams.Values)
		{
			ReleaseReflectionObject(value2.probe);
		}
		m_reflectionParams.Clear();
		Enumerator<ReflectionProbe> enumerator3 = m_cachedReflections.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				ReflectionProbe current = enumerator3.Current;
				if (current != null)
				{
					CoreUtils.Destroy(current.gameObject);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
		}
		m_cachedReflections.Clear();
		ClearGlobalReflection();
		if (m_reflectionRoot != null)
		{
			CoreUtils.Destroy(m_reflectionRoot.gameObject);
			m_reflectionRoot = null;
		}
	}

	public void Update(Transform _transmit)
	{
		if ((object)m_reflectionConfig == null)
		{
			return;
		}
		if (m_wpReflectionModule != null)
		{
			if (++updateCount >= updateInterval)
			{
				ReflectionProbeUpdateFeature.TriggerReflectionUpdate();
				updateCount = 0;
			}
			return;
		}
		if (m_existBlocks == null)
		{
			InitExistBlocks(m_reflectionConfig);
		}
		if (m_isMobile)
		{
			UpdateReflectionMobile(m_reflectionConfig);
		}
		else
		{
			UpdateReflectionStandalone(_transmit, m_reflectionConfig);
		}
		if (++updateCount >= updateInterval)
		{
			ReflectionProbeUpdateFeature.TriggerReflectionUpdate();
			updateCount = 0;
		}
	}

	public void SetLayer(int targetLayer)
	{
		foreach (ReflectionProbeUpdateFeature.ReflectionParam value in m_reflectionParams.Values)
		{
			value.probe.enabled = false;
		}
		if (m_globalReflectionParam != null)
		{
			m_globalReflectionParam.probe.enabled = false;
		}
		ReflectionProbeUpdateFeature.TriggerReflectionUpdate();
	}

	public void ResetLayer()
	{
		foreach (ReflectionProbeUpdateFeature.ReflectionParam value in m_reflectionParams.Values)
		{
			value.probe.enabled = true;
		}
		if (m_globalReflectionParam != null)
		{
			m_globalReflectionParam.probe.enabled = true;
		}
		ReflectionProbeUpdateFeature.TriggerReflectionUpdate();
	}

	private void InitExistBlocks(ReflectionConfigData reflectionConfigData)
	{
		int count = reflectionConfigData.existBlocks.Count;
		m_existBlocks = new Dictionary<int, int>(count);
		for (int i = 0; i < reflectionConfigData.existBlocks.Count; i++)
		{
			m_existBlocks.Add(reflectionConfigData.existBlocks.get_Item(i), reflectionConfigData.resultBlocks.get_Item(i));
		}
	}

	private void InitGlobalReflection()
	{
		if (m_reflectionConfig == null)
		{
			return;
		}
		m_globalProbeIndex = m_reflectionConfig.globalProbeIndex;
		if (m_globalProbeIndex < 0 || m_globalProbeIndex >= m_reflectionConfig.probeBakingInfos.Count)
		{
			return;
		}
		m_globalReflectionData = new ReflectionData
		{
			id = (ushort)m_globalProbeIndex,
			probeBakingInfo = m_reflectionConfig.probeBakingInfos.get_Item(m_globalProbeIndex)
		};
		ProbeBakingInfo probeBakingInfo = m_globalReflectionData.probeBakingInfo;
		ReflectionData globalReflectionData = m_globalReflectionData;
		if (m_isMobile || probeBakingInfo.useColorTex)
		{
			if (probeBakingInfo.extra.colorTex != null)
			{
				string cubemapPath = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.colorTex);
				if (AzurAssets.CheckLocationValid(cubemapPath))
				{
					globalReflectionData.colorHandle = AssetManager.Instance.LoadAssetSync<Cubemap>(cubemapPath, EAssetOperationModule.World);
					globalReflectionData.color = globalReflectionData.colorHandle.GetAsset<Cubemap>();
				}
			}
		}
		else if (probeBakingInfo.extra.albedoTex != null && probeBakingInfo.extra.normalTex != null && probeBakingInfo.extra.worldPositionTex != null)
		{
			string cubemapPath2 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.albedoTex);
			string cubemapPath3 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.normalTex);
			string cubemapPath4 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.worldPositionTex);
			if (AzurAssets.CheckLocationValid(cubemapPath2) && AzurAssets.CheckLocationValid(cubemapPath3) && AzurAssets.CheckLocationValid(cubemapPath4))
			{
				globalReflectionData.albedoHandle = AssetManager.Instance.LoadAssetSync<Cubemap>(cubemapPath2, EAssetOperationModule.World);
				globalReflectionData.albedo = globalReflectionData.albedoHandle.GetAsset<Cubemap>();
				globalReflectionData.normalHandle = AssetManager.Instance.LoadAssetSync<Cubemap>(cubemapPath3, EAssetOperationModule.World);
				globalReflectionData.normal = globalReflectionData.normalHandle.GetAsset<Cubemap>();
				globalReflectionData.worldPositionHandle = AssetManager.Instance.LoadAssetSync<Cubemap>(cubemapPath4, EAssetOperationModule.World);
				globalReflectionData.worldposition = globalReflectionData.worldPositionHandle.GetAsset<Cubemap>();
			}
		}
		ReflectionProbe probe = CreateGlobalReflectionProbe(m_globalReflectionData.probeBakingInfo);
		m_globalReflectionParam = new ReflectionProbeUpdateFeature.ReflectionParam
		{
			probe = probe,
			isGlobal = true
		};
		if (m_isMobile || globalReflectionData.probeBakingInfo.useColorTex)
		{
			m_globalReflectionParam.texColor = m_globalReflectionData.color;
			m_globalReflectionParam.useColorTex = globalReflectionData.probeBakingInfo.useColorTex;
		}
		else
		{
			m_globalReflectionParam.texNormal = m_globalReflectionData.normal;
			m_globalReflectionParam.texAlbedo = m_globalReflectionData.albedo;
			m_globalReflectionParam.texWorldPosition = m_globalReflectionData.worldposition;
		}
		if (m_isMobile)
		{
			ReflectionProbeUpdateFeature.MobileReflectionProbe = m_globalReflectionParam.texColor;
		}
		else
		{
			ReflectionProbeUpdateFeature.RegisterReflection(m_globalProbeIndex, m_globalReflectionParam);
		}
	}

	private void ClearGlobalReflection()
	{
		if (m_isMobile)
		{
			ReflectionProbeUpdateFeature.MobileReflectionProbe = null;
		}
		else
		{
			ReflectionProbeUpdateFeature.UnregisterReflection(m_globalProbeIndex);
		}
		m_globalProbeIndex = -1;
		if (m_globalReflection != null)
		{
			CoreUtils.Destroy(m_globalReflection.gameObject);
			m_globalReflection = null;
			m_globalReflectionParam = null;
			m_globalReflectionData.albedo = null;
			m_globalReflectionData.normal = null;
			m_globalReflectionData.worldposition = null;
			m_globalReflectionData.color = null;
			m_globalReflectionData.albedoHandle.Dispose();
			m_globalReflectionData.normalHandle.Dispose();
			m_globalReflectionData.worldPositionHandle.Dispose();
			m_globalReflectionData.colorHandle.Dispose();
		}
		m_globalReflectionData = null;
	}

	private void UpdateReflectionStandalone(Transform _transmit, ReflectionConfigData reflectionConfigData)
	{
		bool flag = false;
		int blockId = ReflectionCoordinateSystem.GetBlockId(_transmit.position);
		if (blockId != m_currentBlockId)
		{
			m_currentBlockId = blockId;
			flag = true;
		}
		if (flag)
		{
			UpdateStreamBlocks();
		}
		foreach (SceneBlock value in m_streamBlocks.Values)
		{
			if (value.CheckLoaded(reflectionConfigData, m_isMobile))
			{
				flag = true;
			}
		}
		if (flag)
		{
			ProcessBlockToReflections();
		}
	}

	private void UpdateReflectionMobile(ReflectionConfigData reflectionConfigData)
	{
	}

	private static void SetReflectionParas(ReflectionProbe probe, ProbeBakingInfo bakingInfo)
	{
		probe.importance = bakingInfo.importance;
		probe.intensity = bakingInfo.intensity;
		probe.boxProjection = bakingInfo.boxProjection;
		probe.blendDistance = bakingInfo.blendDistance;
		probe.center = bakingInfo.center.ToVector3();
		probe.size = bakingInfo.size.ToVector3();
	}

	private static ReflectionProbe GetReflectionProbe(ReflectionData data, Transform root)
	{
		Stack<ReflectionProbe> cachedReflections = m_cachedReflections;
		ReflectionProbe reflectionProbe;
		if (cachedReflections.Count == 0)
		{
			GameObject gameObject = new GameObject("StreamingReflectionProbe");
			gameObject.transform.SetParent(root);
			reflectionProbe = gameObject.AddComponent<ReflectionProbe>();
		}
		else
		{
			reflectionProbe = cachedReflections.Pop();
		}
		reflectionProbe.mode = ReflectionProbeMode.Custom;
		SetReflectionParas(reflectionProbe, data.probeBakingInfo);
		reflectionProbe.enabled = true;
		return reflectionProbe;
	}

	private void ProcessBlockToReflections()
	{
		m_tempParams.Clear();
		foreach (SceneBlock value4 in m_streamBlocks.Values)
		{
			if (!value4.allLoaded)
			{
				continue;
			}
			foreach (ushort probeId in value4.GetProbeIds())
			{
				if (probeId != m_globalProbeIndex && !m_tempParams.ContainsKey(probeId))
				{
					ReflectionData value2;
					if (m_reflectionParams.TryGetValue(probeId, out var value))
					{
						m_tempParams.Add(probeId, value);
						m_reflectionParams.Remove(probeId);
					}
					else if (value4.blockReflections.TryGetValue(probeId, out value2))
					{
						ReflectionProbeUpdateFeature.ReflectionParam reflectionParam = new ReflectionProbeUpdateFeature.ReflectionParam
						{
							probe = GetReflectionProbe(value2, m_reflectionRoot),
							texAlbedo = value2.albedo,
							texNormal = value2.normal,
							texWorldPosition = value2.worldposition,
							texColor = value2.color,
							useColorTex = value2.probeBakingInfo.useColorTex
						};
						ReflectionProbeUpdateFeature.RegisterReflection(probeId, reflectionParam);
						m_tempParams.Add(probeId, reflectionParam);
					}
					else
					{
						Debug.LogError($"[ReflectionStreaming] : ProcessBlockToReflections : {m_currentBlockId} blockReflections not contain probeId {probeId}");
					}
				}
			}
		}
		foreach (KeyValuePair<int, ReflectionProbeUpdateFeature.ReflectionParam> reflectionParam2 in m_reflectionParams)
		{
			int key = reflectionParam2.Key;
			ReflectionProbeUpdateFeature.ReflectionParam value3 = reflectionParam2.Value;
			ReflectionProbeUpdateFeature.UnregisterReflection(key);
			ReleaseReflectionObject(value3.probe);
		}
		m_reflectionParams.Clear();
		Dictionary<int, ReflectionProbeUpdateFeature.ReflectionParam> tempParams = m_tempParams;
		Dictionary<int, ReflectionProbeUpdateFeature.ReflectionParam> reflectionParams = m_reflectionParams;
		m_reflectionParams = tempParams;
		m_tempParams = reflectionParams;
	}

	private void UpdateStreamBlocks()
	{
		m_tempBlocks.Clear();
		int[] sceneOffset = ReflectionCoordinateSystem.sceneOffset9;
		foreach (int num in sceneOffset)
		{
			int num2 = m_currentBlockId + num;
			if (!m_tempBlocks.ContainsKey(num2))
			{
				int value2;
				if (m_streamBlocks.TryGetValue(num2, out var value))
				{
					m_tempBlocks.Add(num2, value);
					m_streamBlocks.Remove(num2);
				}
				else if (m_existBlocks.TryGetValue(num2, out value2))
				{
					value = PoolClass<SceneBlock>.Get();
					value.Init(m_currentSceneName, num2, value2, m_currentPlatformName);
					m_tempBlocks.Add(num2, value);
				}
			}
		}
		foreach (SceneBlock value3 in m_streamBlocks.Values)
		{
			PoolClass<SceneBlock>.Release(value3);
		}
		m_streamBlocks.Clear();
		Dictionary<int, SceneBlock> tempBlocks = m_tempBlocks;
		Dictionary<int, SceneBlock> streamBlocks = m_streamBlocks;
		m_streamBlocks = tempBlocks;
		m_tempBlocks = streamBlocks;
	}

	private ReflectionProbe CreateGlobalReflectionProbe(ProbeBakingInfo info)
	{
		if (m_globalReflection == null)
		{
			m_globalReflection = new GameObject("GlobalReflectionProbe").transform;
			m_globalReflection.SetParent(m_reflectionRoot);
			m_globalReflection.localPosition = Vector3.zero;
			m_globalReflection.localRotation = Quaternion.identity;
			m_globalReflection.localScale = Vector3.one;
		}
		ReflectionProbe reflectionProbe = m_globalReflection.gameObject.AddComponent<ReflectionProbe>();
		SetReflectionParas(reflectionProbe, info);
		reflectionProbe.mode = ReflectionProbeMode.Custom;
		reflectionProbe.enabled = true;
		return reflectionProbe;
	}

	private static void ReleaseReflectionObject(ReflectionProbe probe)
	{
		if (!(probe == null))
		{
			if (probe != null)
			{
				probe.enabled = false;
			}
			m_cachedReflections.Push(probe);
		}
	}

	private static ReflectionData GetReflectionCubemapData(ushort probeId, ReflectionConfigData configData, bool isMobile)
	{
		ProbeBakingInfo probeBakingInfo = configData.probeBakingInfos.get_Item((int)probeId);
		ReflectionData reflectionData = new ReflectionData
		{
			id = probeId,
			probeBakingInfo = probeBakingInfo
		};
		if (isMobile || probeBakingInfo.useColorTex)
		{
			string cubemapPath = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.colorTex);
			reflectionData.colorHandle = AssetManager.Instance.LoadAssetAsync<Cubemap>(cubemapPath, EAssetOperationModule.World, (AssetOperation operation) =>
			{
				reflectionData.color = operation.GetAsset<Cubemap>();
			});
		}
		else
		{
			if (probeBakingInfo.extra.albedoTex == null || probeBakingInfo.extra.normalTex == null || probeBakingInfo.extra.worldPositionTex == null)
			{
				return reflectionData;
			}
			string cubemapPath2 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.albedoTex);
			string cubemapPath3 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.normalTex);
			string cubemapPath4 = ReflectionConstants.GetCubemapPath(probeBakingInfo.extra.worldPositionTex);
			if (!AzurAssets.CheckLocationValid(cubemapPath2) || !AzurAssets.CheckLocationValid(cubemapPath3) || !AzurAssets.CheckLocationValid(cubemapPath4))
			{
				return reflectionData;
			}
			reflectionData.albedoHandle = AssetManager.Instance.LoadAssetAsync<Cubemap>(cubemapPath2, EAssetOperationModule.World, (AssetOperation handle) =>
			{
				reflectionData.albedo = handle.GetAsset<Cubemap>();
			});
			reflectionData.normalHandle = AssetManager.Instance.LoadAssetAsync<Cubemap>(cubemapPath3, EAssetOperationModule.World, (AssetOperation handle) =>
			{
				reflectionData.normal = handle.GetAsset<Cubemap>();
			});
			reflectionData.worldPositionHandle = AssetManager.Instance.LoadAssetAsync<Cubemap>(cubemapPath4, EAssetOperationModule.World, (AssetOperation handle) =>
			{
				reflectionData.worldposition = handle.GetAsset<Cubemap>();
			});
		}
		return reflectionData;
	}

	public void SetWPController(WPController controller)
	{
		m_wpController = controller;
		if (controller == null)
		{
			m_wpReflectionModule?.Dispose();
			m_wpReflectionModule = null;
		}
		else if (m_reflectionRoot != null)
		{
			InitializeWPReflection();
		}
	}

	private void InitializeWPReflection()
	{
		if (m_wpController == null)
		{
			return;
		}
		RuntimeContext runtimeContext = m_wpController.RuntimeContext;
		string text = WorldPartitionConstants.GetSceneFolder(runtimeContext.SceneName, runtimeContext.Platform) + "Reflection/ast_wp_reflection.asset";
		if (!AzurAssets.CheckLocationValid(text))
		{
			return;
		}
		string text2 = WorldPartitionConstants.GetSceneFolder(runtimeContext.SceneName, runtimeContext.Platform) + "Reflection/ast_wp_reflection_config.asset";
		if (!AzurAssets.CheckLocationValid(text2))
		{
			return;
		}
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<ReflectionWPBakeData>(text, EAssetOperationModule.World);
		ReflectionWPBakeData asset = assetOperation.GetAsset<ReflectionWPBakeData>();
		if (asset == null)
		{
			assetOperation.Dispose();
			return;
		}
		AssetOperation assetOperation2 = AssetManager.Instance.LoadAssetSync<ReflectionConfigData>(text2, EAssetOperationModule.World);
		ReflectionConfigData asset2 = assetOperation2.GetAsset<ReflectionConfigData>();
		if (asset2 == null)
		{
			assetOperation.Dispose();
			assetOperation2.Dispose();
			return;
		}
		ClearGlobalReflection();
		m_wpReflectionModule = new ReflectionCellModuleRuntime();
		m_wpReflectionModule.Initialize(asset, asset2, m_reflectionRoot, m_isMobile, m_wpController.CellMgr);
		m_wpController.RegisterModule(m_wpReflectionModule);
	}
}
