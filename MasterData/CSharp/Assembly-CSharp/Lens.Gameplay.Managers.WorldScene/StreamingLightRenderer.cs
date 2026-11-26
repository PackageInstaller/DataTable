using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Log;
using AzurEngine.Streamix;
using AzurEngine.Streamix.Core;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Jobs.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Internal;

namespace Lens.Gameplay.Managers.WorldScene;

public class StreamingLightRenderer
{
	public static readonly int HiddenLayer = LayerMask.NameToLayer("Hidden");

	private const float LightCullingDistance = 900f;

	private const ushort LightObjectPoolLimit = 10;

	private const float CameraCutPositionThreshold = 5f;

	private const float CameraCutAngleThreshold = 30f;

	private const int HiZDisableFrameCount = 3;

	private readonly int characterLayer = LayerMask.NameToLayer("Character");

	private readonly int sceneLayer = LayerMask.NameToLayer("Default");

	private StreamingLightSlicesLoader m_shadowLoader;

	private StreamingLightSlicesLoader m_cookiesLoader;

	private Dictionary<int, List<Texture2D>> m_shadowSlicesDict;

	private Dictionary<int, List<Texture2D>> m_cookieSlicesDict;

	private Transform _root;

	private List<GameObject> _lightGoPool = new List<GameObject>();

	private Dictionary<int, Light> m_gameObjectLight = new Dictionary<int, Light>();

	private NativeHashSet<int> m_batchedLights;

	private NativeHashSet<int> m_subLights;

	private NativeArray<ushort> m_incrementAddedIds;

	private NativeArray<ushort> m_incrementRemovedIds;

	private NativeArray<LightBakingInfo> m_bakingInfoArray;

	private NativeArray<ExtraLightBakingInfo> m_extraBakingInfoArray;

	private byte m_ownerId;

	private NativeHashMap<int, LightStreamixHandle> m_streamixLightHandles;

	private NativeHashSet<int> m_cookiesLights;

	private HashSet<int> lastCookieLightId;

	private HashSet<int> newCookieLightId;

	private List<int> currentCookieLightId;

	private Dictionary<int, List<int>> sameCookieTextureIds;

	private Camera m_mainCamera;

	private Vector3 m_lastCameraPos;

	private Quaternion m_lastCameraRotation;

	private int m_currentLayer = -1;

	private int m_hiZDisableFrames;

	private bool m_incrementDirty;

	private bool m_inited;

	private bool m_hasIncrementalJob;

	private bool m_hasIntensitySync;

	private bool m_enableCluster;

	private bool m_enableShadow;

	private bool m_enableCookies;

	private bool m_forceRefreshAll;

	private bool m_isMobilePipeline;

	private MultiLightInfo dummyInfo;

	private bool enableStreamix = true;

	private StreamixHandle streamixHandle;

	public bool HasIncrementalJob => m_hasIncrementalJob;

	public int IncrementAddedCount
	{
		get
		{
			if (!m_incrementAddedIds.IsCreated)
			{
				return 0;
			}
			return m_incrementAddedIds.Length;
		}
	}

	public byte OwnerId => m_ownerId;

	public bool Inited => m_inited;

	private int MakeMapKey(int lightId)
	{
		return MultiLightManager.MakeMapKey(m_ownerId, lightId);
	}

	public void Initialize(byte ownerId, string rootName, string streamingDataDir, StreamixHandle _streamixHandle, Camera camera)
	{
		m_ownerId = ownerId;
		if (_root == null)
		{
			_root = new GameObject(rootName).transform;
			_root.SetParent(UniversalRenderPipeline.rootNode);
			_root.localPosition = Vector3.zero;
			_root.rotation = Quaternion.identity;
			_root.localScale = Vector3.one;
		}
		AzurRendererData azurRendererData = UniversalRenderPipeline.asset.sceneRendererData as AzurRendererData;
		m_isMobilePipeline = azurRendererData.ismobilepipeline;
		m_enableCluster = azurRendererData.MultiLightSettings.clusterEnabled;
		m_enableShadow = !m_isMobilePipeline && azurRendererData.punctualLightSettings.allowPunctualLightsShadowCaster;
		if (m_enableShadow)
		{
			if (m_shadowSlicesDict == null)
			{
				m_shadowSlicesDict = new Dictionary<int, List<Texture2D>>();
				if (m_shadowLoader == null)
				{
					m_shadowLoader = new StreamingLightSlicesLoader(new ShadowSliceEventHandler(m_shadowSlicesDict));
				}
				PunctualLightShadowCasterPass.ShadowSlicesTextureDict = m_shadowSlicesDict;
			}
			m_shadowLoader.Init(streamingDataDir);
		}
		m_enableCookies = azurRendererData.MultiLightSettings.enableCookies;
		if (m_enableCookies)
		{
			lastCookieLightId = new HashSet<int>(MultiLightManager.MAX_COOKIES_LIGHT_COUNT);
			newCookieLightId = new HashSet<int>(MultiLightManager.MAX_COOKIES_LIGHT_COUNT);
			currentCookieLightId = new List<int>(MultiLightManager.MAX_COOKIES_LIGHT_COUNT);
			sameCookieTextureIds = new Dictionary<int, List<int>>(MultiLightManager.MAX_COOKIES_LIGHT_COUNT);
			if (m_cookieSlicesDict == null)
			{
				m_cookieSlicesDict = new Dictionary<int, List<Texture2D>>();
				if (m_cookiesLoader == null)
				{
					m_cookiesLoader = new StreamingLightSlicesLoader(new CookieSliceEventHandler(this));
				}
			}
			m_cookiesLoader.Init(streamingDataDir);
		}
		streamixHandle = _streamixHandle;
		enableStreamix = azurRendererData.MultiLightSettings.enableStreamixCulling;
		MultiLightManager.GetInstance().EnableFrustumCulling = !enableStreamix;
		m_mainCamera = camera;
	}

	public void Clear()
	{
		if (_root != null)
		{
			CoreUtils.Destroy(_root.gameObject);
		}
		_root = null;
		foreach (GameObject item in _lightGoPool)
		{
			UnityEngine.Object.Destroy(item);
		}
		_lightGoPool.Clear();
		foreach (KeyValuePair<int, Light> item2 in m_gameObjectLight)
		{
			if (item2.Value != null)
			{
				UnityEngine.Object.Destroy(item2.Value.gameObject);
			}
		}
		m_gameObjectLight.Clear();
		if (m_bakingInfoArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_bakingInfoArray);
		}
		if (m_extraBakingInfoArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_extraBakingInfoArray);
		}
		if (m_streamixLightHandles.IsCreated)
		{
			ClearSteamixHandle(m_streamixLightHandles);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_streamixLightHandles);
		}
		if (m_cookiesLights.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_cookiesLights);
		}
		if (m_batchedLights.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_batchedLights);
		}
		if (m_subLights.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_subLights);
		}
		m_incrementDirty = false;
		m_hasIncrementalJob = false;
		m_hasIntensitySync = false;
		m_inited = false;
		m_shadowLoader?.Clear();
		m_cookiesLoader?.Clear();
		m_shadowSlicesDict?.Clear();
		m_cookieSlicesDict?.Clear();
		lastCookieLightId?.Clear();
		newCookieLightId?.Clear();
		m_currentLayer = -1;
		MultiLightManager.GetInstance()?.ClearLight();
		m_mainCamera = null;
		m_lastCameraPos = Vector3.zero;
		m_lastCameraRotation = Quaternion.identity;
	}

	public void UpdateInMainThread(Transform _transmit, NativeArray<float> weatherMaxGroupLightArray)
	{
		if (m_inited && !(m_mainCamera == null))
		{
			UpdateBatchedLight(_transmit.position, weatherMaxGroupLightArray);
			if (m_enableShadow)
			{
				m_shadowLoader.Update();
			}
			if (m_enableCookies)
			{
				m_cookiesLoader.Update();
			}
			Transform transform = m_mainCamera.transform;
			if (IsCameraCut(transform))
			{
				m_hiZDisableFrames = 3;
			}
			if (RefreshStreamixVisible())
			{
				MultiLightManager.GetInstance()?.SetNeedRefresh();
			}
			m_lastCameraPos = transform.position;
			m_lastCameraRotation = transform.rotation;
		}
	}

	public void InitNativeList(List<LightBakingInfo> lightBakingInfos, List<ExtraLightBakingInfo> extraBakingInfos)
	{
		m_inited = true;
		if (m_bakingInfoArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_bakingInfoArray);
		}
		m_bakingInfoArray = NativeTagFactory.CreateArray<LightBakingInfo>(lightBakingInfos.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory, NativeTagId.LightStreaming);
		m_bakingInfoArray.CopyFrom(lightBakingInfos.ToArray());
		if (m_extraBakingInfoArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_extraBakingInfoArray);
		}
		m_extraBakingInfoArray = NativeTagFactory.CreateArray<ExtraLightBakingInfo>(extraBakingInfos.Count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory, NativeTagId.LightStreaming);
		m_extraBakingInfoArray.CopyFrom(extraBakingInfos.ToArray());
		if (!m_streamixLightHandles.IsCreated)
		{
			m_streamixLightHandles = NativeTagFactory.CreateHashMap<int, LightStreamixHandle>(Math.Max(1, lightBakingInfos.Count / 2), Allocator.Persistent, NativeTagId.LightStreaming);
		}
		if (!m_cookiesLights.IsCreated)
		{
			m_cookiesLights = NativeTagFactory.CreateHashSet<int>(MultiLightManager.MAX_COOKIES_LIGHT_COUNT, Allocator.Persistent, NativeTagId.LightStreaming);
		}
		if (!m_batchedLights.IsCreated)
		{
			m_batchedLights = NativeTagFactory.CreateHashSet<int>(Math.Max(1, lightBakingInfos.Count), Allocator.Persistent, NativeTagId.LightStreaming);
		}
		if (!m_subLights.IsCreated)
		{
			m_subLights = NativeTagFactory.CreateHashSet<int>(Math.Max(1, lightBakingInfos.Count), Allocator.Persistent, NativeTagId.LightStreaming);
		}
	}

	public void RegisterIncrementLights(NativeArray<ushort> newLightIds, NativeArray<ushort> newRemovedIds)
	{
		m_incrementAddedIds = newLightIds;
		m_incrementRemovedIds = newRemovedIds;
		m_incrementDirty = true;
	}

	public int CurrentLayer()
	{
		return m_currentLayer;
	}

	public void SetLayer(int targetLayer)
	{
		m_currentLayer = targetLayer;
		foreach (KeyValuePair<int, Light> item in m_gameObjectLight)
		{
			item.Value.gameObject.layer = targetLayer;
		}
	}

	public void ResetLayer()
	{
		m_currentLayer = -1;
	}

	public JobHandle ScheduleIncrementalJobs(JobHandle dependsOn, NativeArray<float> weatherMaxGroupLightArray)
	{
		if (!m_incrementDirty)
		{
			return dependsOn;
		}
		RemoveSteamixHandle(m_incrementRemovedIds);
		JobHandle depJob = ScheduleIncrementalBuildJob(dependsOn);
		depJob = ScheduleMultiLightInfoBuildJob(depJob, weatherMaxGroupLightArray);
		m_hasIncrementalJob = true;
		m_incrementDirty = false;
		return depJob;
	}

	public JobHandle ScheduleIntensityUpdateJob(JobHandle dependsOn, NativeArray<float> weatherMaxGroupLightArray)
	{
		NativeList<MultiLightInfo> unifiedLightInfoListInWriteBuffer = MultiLightManager.GetInstance().GetUnifiedLightInfoListInWriteBuffer();
		if (!unifiedLightInfoListInWriteBuffer.IsCreated)
		{
			return dependsOn;
		}
		m_hasIntensitySync = true;
		LightIntensityUpdateJob jobData = new LightIntensityUpdateJob
		{
			WeatherMaxGroupLightArray = weatherMaxGroupLightArray,
			LightInfoList = unifiedLightInfoListInWriteBuffer
		};
		return IJobParallelForDeferExtensions.ScheduleByRef(ref jobData, unifiedLightInfoListInWriteBuffer, 64, dependsOn);
	}

	public void NotifyIntensitySync()
	{
		m_hasIntensitySync = true;
	}

	public void OnJobCompleted()
	{
		if (!m_hasIncrementalJob && !m_hasIntensitySync)
		{
			return;
		}
		MultiLightManager instance = MultiLightManager.GetInstance();
		if (m_hasIncrementalJob)
		{
			CreateGameObjectLight();
			if (m_enableShadow)
			{
				m_shadowLoader.OnLightListChanged(instance.ShadowLightSpan, m_bakingInfoArray.Length);
			}
			if (m_enableCookies)
			{
				List<int> lightIds = BatchRegisterCookieLight(instance, ref m_cookiesLights);
				m_cookiesLoader.OnLightListChanged(lightIds, m_bakingInfoArray.Length, 1);
			}
			RefreshStreamixHandleLightIndex();
			AddStreamixHandle(m_incrementAddedIds);
		}
		if (m_hasIncrementalJob || m_hasIntensitySync)
		{
			UpdateGameObjectLight();
		}
		m_hasIncrementalJob = false;
		m_hasIntensitySync = false;
	}

	private void CreateGameObjectLight()
	{
		foreach (int batchedLight in m_batchedLights)
		{
			if (!m_gameObjectLight.ContainsKey(batchedLight))
			{
				LightBakingInfo lightBakingInfo = m_bakingInfoArray.get_Item(batchedLight);
				m_gameObjectLight.Add(batchedLight, InitLightComponent(batchedLight, ref lightBakingInfo, LightRenderTypeGroup.Batched));
			}
		}
		foreach (int subLight in m_subLights)
		{
			if (!m_gameObjectLight.ContainsKey(subLight))
			{
				LightBakingInfo lightBakingInfo2 = m_bakingInfoArray.get_Item(subLight);
				m_gameObjectLight.Add(subLight, InitLightComponent(subLight, ref lightBakingInfo2, LightRenderTypeGroup.Batched));
			}
		}
		int[] array = m_gameObjectLight.Keys.ToArray();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			int num2 = array[num];
			if (!m_batchedLights.Contains(num2) && !m_subLights.Contains(num2))
			{
				Light light = m_gameObjectLight.get_Item(num2);
				ReturnLightObject(light.gameObject);
				m_gameObjectLight.Remove(num2);
			}
		}
	}

	private void UpdateGameObjectLight()
	{
		MultiLightManager instance = MultiLightManager.GetInstance();
		foreach (KeyValuePair<int, Light> item in m_gameObjectLight)
		{
			Light value = item.Value;
			ref MultiLightInfo lightInfo = ref GetLightInfo(instance, item.Key, out var valid);
			if (valid)
			{
				value.gameObject.layer = ((m_currentLayer == -1) ? m_bakingInfoArray.get_Item(item.Key).layer : m_currentLayer);
				value.intensity = lightInfo.intensity;
				value.enabled = value.intensity > 0f;
			}
		}
	}

	public void OnCookieAdded(int cookielightId, Texture2D cookie)
	{
		MultiLightManager instance = MultiLightManager.GetInstance();
		if (!sameCookieTextureIds.TryGetValue(cookielightId, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			LightIndexEntry lightEntry = GetLightEntry(item);
			ref MultiLightInfo lightInfo = ref GetLightInfo(instance, ref lightEntry, out var valid);
			if (valid)
			{
				int cookieIndex = instance.GetCookieManager().AddCookieLight(item, ref lightInfo, cookie);
				lightInfo.SetCookieIndex(cookieIndex);
				instance.GetLightInfoListBuffer().ManuallySyncData(isRead2Write: true, lightEntry.LightIndex);
				lightEntry.CookieIndex = cookieIndex;
				NativeHashMap<int, LightIndexEntry> lightInfoMap = instance.GetLightInfoMap();
				if (lightInfoMap.IsCreated)
				{
					lightInfoMap.set_Item(MakeMapKey(item), lightEntry);
				}
				instance.SetNeedRefresh();
			}
		}
	}

	private List<int> BatchRegisterCookieLight(MultiLightManager manager, ref NativeHashSet<int> cookieLights)
	{
		sameCookieTextureIds.Clear();
		currentCookieLightId.Clear();
		foreach (int cookieLight in cookieLights)
		{
			ref MultiLightInfo lightInfo = ref GetLightInfo(manager, cookieLight, out var valid);
			if (valid)
			{
				int extraLightInfoIndex = m_bakingInfoArray.get_Item(lightInfo.lightId).extraLightInfoIndex;
				int cookieLightId = m_extraBakingInfoArray.get_Item(extraLightInfoIndex).cookieLightId;
				newCookieLightId.Add(lightInfo.lightId);
				if (!sameCookieTextureIds.TryGetValue(cookieLightId, out var value))
				{
					value = new List<int>();
					sameCookieTextureIds.Add(cookieLightId, value);
					currentCookieLightId.Add(cookieLightId);
				}
				value.Add(cookieLight);
			}
		}
		foreach (int item in lastCookieLightId)
		{
			if (!newCookieLightId.Contains(item))
			{
				manager.GetCookieManager().RemoveCookieLight(item);
			}
		}
		lastCookieLightId.Clear();
		HashSet<int> hashSet = lastCookieLightId;
		HashSet<int> hashSet2 = newCookieLightId;
		newCookieLightId = hashSet;
		lastCookieLightId = hashSet2;
		return currentCookieLightId;
	}

	private ref MultiLightInfo GetLightInfo(MultiLightManager manager, int lightId, out bool valid)
	{
		NativeHashMap<int, LightIndexEntry> lightInfoMap = manager.GetLightInfoMap();
		LightIndexEntry item = default;
		if (lightInfoMap.IsCreated && lightInfoMap.TryGetValue(MakeMapKey(lightId), out item))
		{
			NativeList<MultiLightInfo> unifiedLightInfoList = manager.GetUnifiedLightInfoList();
			if (item.LightIndex >= 0 && item.LightIndex < unifiedLightInfoList.Length)
			{
				valid = true;
				return ref unifiedLightInfoList.ElementAt(item.LightIndex);
			}
		}
		MJLog.LogError("[LightStreaming] 非阻断：GetLightInfo not found id: {0}, index: {1}, infoList length: {2}  ", lightId, item.LightIndex, manager.GetUnifiedLightInfoList().Length);
		valid = false;
		return ref dummyInfo;
	}

	public ref MultiLightInfo GetLightInfo(MultiLightManager manager, ref LightIndexEntry lightEntry, out bool valid)
	{
		NativeList<MultiLightInfo> unifiedLightInfoList = manager.GetUnifiedLightInfoList();
		if (lightEntry.LightIndex >= 0 && lightEntry.LightIndex < unifiedLightInfoList.Length)
		{
			valid = true;
			return ref unifiedLightInfoList.ElementAt(lightEntry.LightIndex);
		}
		MJLog.LogError("[LightStreaming] 非阻断：GetLightInfo not found, index: {0}, infoList length: {1}  ", lightEntry.LightIndex, manager.GetUnifiedLightInfoList().Length);
		valid = false;
		return ref dummyInfo;
	}

	public LightIndexEntry GetLightEntry(int lightId)
	{
		NativeHashMap<int, LightIndexEntry> lightInfoMap = MultiLightManager.GetInstance().GetLightInfoMap();
		LightIndexEntry item = default;
		if (lightInfoMap.IsCreated)
		{
			lightInfoMap.TryGetValue(MakeMapKey(lightId), out item);
		}
		return item;
	}

	public bool TryGetLightEntry(int lightId, out LightIndexEntry lightEntry)
	{
		NativeHashMap<int, LightIndexEntry> lightInfoMap = MultiLightManager.GetInstance().GetLightInfoMap();
		if (!lightInfoMap.IsCreated)
		{
			lightEntry = default;
			return false;
		}
		return lightInfoMap.TryGetValue(MakeMapKey(lightId), out lightEntry);
	}

	private void SetGoLayer(GameObject go, int id, int bakedLayer)
	{
		int num = ((m_currentLayer == -1) ? bakedLayer : m_currentLayer);
		if (num >= 0 && num < 32)
		{
			go.layer = num;
		}
	}

	private LightJobCommon CreateLightJobCommon(MultiLightManager manager)
	{
		return new LightJobCommon
		{
			BakingInfoArray = m_bakingInfoArray,
			ExtraBakingInfoArray = m_extraBakingInfoArray,
			GlobalShadowEnabled = m_enableShadow,
			GlobalClusterEnabled = m_enableCluster,
			OwnerId = m_ownerId,
			LightInfoMap = manager.GetLightInfoMap(),
			CookiesLights = m_cookiesLights,
			BatchedLights = m_batchedLights,
			SubLights = m_subLights,
			ClusterIndices = manager.GetGroupIndicesWriteBuffer(LightRenderTypeGroup.Cluster),
			StencilIndices = manager.GetGroupIndicesWriteBuffer(LightRenderTypeGroup.Stencil),
			ShadowIndices = manager.GetGroupIndicesWriteBuffer(LightRenderTypeGroup.Shadow),
			BatchedIndices = manager.GetGroupIndicesWriteBuffer(LightRenderTypeGroup.Batched)
		};
	}

	private JobHandle ScheduleIncrementalBuildJob(JobHandle depJob)
	{
		MultiLightManager instance = MultiLightManager.GetInstance();
		instance.EnsureGroupIndices();
		return new LightIncrementalIndexJob
		{
			AddedLightIds = m_incrementAddedIds,
			RemovedLightIds = m_incrementRemovedIds,
			Common = CreateLightJobCommon(instance),
			UnifiedLightInfoList = instance.GetUnifiedLightInfoListInWriteBuffer()
		}.Schedule(depJob);
	}

	private JobHandle ScheduleMultiLightInfoBuildJob(JobHandle depJob, NativeArray<float> weatherMaxGroupLightArray)
	{
		int num = (m_incrementAddedIds.IsCreated ? m_incrementAddedIds.Length : 0);
		if (num == 0)
		{
			return depJob;
		}
		MultiLightManager instance = MultiLightManager.GetInstance();
		return IJobParallelForBatchExtensions.Schedule(new MultiLightInfoBuildJob
		{
			LightIds = m_incrementAddedIds,
			BakingInfoArray = m_bakingInfoArray,
			ExtraBakingInfoArray = m_extraBakingInfoArray,
			LightInfoMap = instance.GetLightInfoMap(),
			OwnerId = m_ownerId,
			WeatherMaxGroupLightArray = weatherMaxGroupLightArray,
			UnifiedLightInfoList = instance.GetUnifiedLightInfoListInWriteBuffer()
		}, num, GetBatchNum(num), depJob);
	}

	private int GetBatchNum(int length)
	{
		return Math.Max(1, length / JobsUtility.JobWorkerCount / 4);
	}

	private GameObject GetLightObject(int id, LightRenderTypeGroup renderGroup)
	{
		GameObject gameObject = null;
		if (_lightGoPool.Count > 0)
		{
			gameObject = _lightGoPool.get_Item(_lightGoPool.Count - 1);
			_lightGoPool.RemoveAt(_lightGoPool.Count - 1);
			gameObject.SetActive(value: true);
		}
		else
		{
			gameObject = new GameObject();
			gameObject.transform.SetParent(_root);
			gameObject.AddComponent<Light>();
		}
		gameObject.name = id.ToString();
		return gameObject;
	}

	private void ReturnLightObject(GameObject go)
	{
		go.SetActive(value: false);
		if (_lightGoPool.Count >= 10)
		{
			UnityEngine.Object.Destroy(go);
		}
		else
		{
			_lightGoPool.Add(go);
		}
	}

	private Light InitLightComponent(int lightId, ref LightBakingInfo lightBakingInfo, LightRenderTypeGroup renderGroup)
	{
		GameObject lightObject = GetLightObject(lightId, renderGroup);
		Light component = lightObject.GetComponent<Light>();
		SetGoLayer(lightObject, lightId, lightBakingInfo.layer);
		component.transform.localPosition = lightBakingInfo.position;
		component.transform.eulerAngles = lightBakingInfo.eulerAngles;
		component.transform.localScale = lightBakingInfo.lossyScale;
		component.type = lightBakingInfo.type;
		component.range = lightBakingInfo.range;
		component.color = lightBakingInfo.color;
		component.intensity = lightBakingInfo.intensity;
		component.shadows = lightBakingInfo.shadows;
		if (lightBakingInfo.type == LightType.Spot)
		{
			ExtraLightBakingInfo extraLightBakingInfo = m_extraBakingInfoArray.get_Item(lightBakingInfo.extraLightInfoIndex);
			component.spotAngle = extraLightBakingInfo.spotAngle;
			component.innerSpotAngle = extraLightBakingInfo.innerSpotAngle;
		}
		if (lightBakingInfo.cullingMask != 0)
		{
			component.cullingMask = lightBakingInfo.cullingMask;
		}
		else
		{
			component.cullingMask &= ~characterLayer;
		}
		return component;
	}

	private void UpdateBatchedLight(Vector3 position, NativeArray<float> weatherMaxGroupLightArray)
	{
		MultiLightManager instance = MultiLightManager.GetInstance();
		if (!instance.GetUnifiedLightInfoList().IsCreated)
		{
			return;
		}
		foreach (int batchedLight in m_batchedLights)
		{
			ref MultiLightInfo lightInfo = ref GetLightInfo(instance, batchedLight, out var valid);
			if (valid && m_gameObjectLight.TryGetValue(batchedLight, out var value))
			{
				UpdateBatchedLight(position, ref lightInfo, value, weatherMaxGroupLightArray);
			}
		}
		foreach (int subLight in m_subLights)
		{
			ref MultiLightInfo lightInfo2 = ref GetLightInfo(instance, subLight, out var valid2);
			if (valid2 && m_gameObjectLight.TryGetValue(subLight, out var value2))
			{
				UpdateSubLight(position, ref lightInfo2, value2, weatherMaxGroupLightArray);
			}
		}
	}

	private bool UpdateSubLight(Vector3 position, ref MultiLightInfo lightInfo, Light SubLight, NativeArray<float> weatherMaxGroupLightArray)
	{
		int lightId = lightInfo.lightId;
		LightBakingInfo lightBakingInfo = m_bakingInfoArray.get_Item(lightId);
		ExtraLightBakingInfo extraLightBakingInfo = m_extraBakingInfoArray.get_Item(lightBakingInfo.extraLightInfoIndex);
		float distance = Vector3.Distance(position, lightBakingInfo.position);
		float num = 1f - GetDistanceFade(distance, lightBakingInfo.range, extraLightBakingInfo.subLightShowDistance);
		lightInfo.adjustedIntensity = lightInfo.bakedIntensity * num;
		bool flag = LightIntensityUpdateJob.UpdateFinalIntensity(ref lightInfo, lightBakingInfo.lightGroupId, (int)lightBakingInfo.lossyScale.x, weatherMaxGroupLightArray.get_Item(lightBakingInfo.lightGroupId));
		if (flag)
		{
			SubLight.intensity = lightInfo.intensity;
			SubLight.enabled = SubLight.intensity > 0f;
		}
		return flag;
	}

	private bool UpdateBatchedLight(Vector3 position, ref MultiLightInfo lightInfo, Light batchedLight, NativeArray<float> weatherMaxGroupLightArray)
	{
		int lightId = lightInfo.lightId;
		LightBakingInfo bakingInfo = m_bakingInfoArray.get_Item(lightId);
		if (bakingInfo.extraLightInfoIndex < 0 || bakingInfo.extraLightInfoIndex >= m_extraBakingInfoArray.Length)
		{
			MJLog.LogError("[LightStreaming] 非阻断：bakingInfo.extraLightInfoIndex is Invalid. id: {0}, extraLightInfoIndex: {1}", lightId, bakingInfo.extraLightInfoIndex);
			return false;
		}
		ExtraLightBakingInfo extraInfo = m_extraBakingInfoArray.get_Item(bakingInfo.extraLightInfoIndex);
		float distance = Vector3.Distance(position, batchedLight.transform.position);
		float batchedLightPeakDistance = GetBatchedLightPeakDistance(extraInfo.nearDistance, extraInfo.farDistance);
		SetBatchedLightColor(batchedLight, ref bakingInfo, distance, batchedLightPeakDistance);
		SetAdjustedIntensity(ref lightInfo, ref extraInfo, distance, batchedLightPeakDistance);
		bool flag = LightIntensityUpdateJob.UpdateFinalIntensity(ref lightInfo, bakingInfo.lightGroupId, (int)bakingInfo.lossyScale.x, weatherMaxGroupLightArray.get_Item(bakingInfo.lightGroupId));
		if (flag)
		{
			batchedLight.intensity = lightInfo.intensity;
			batchedLight.enabled = batchedLight.intensity > 0f;
		}
		return flag;
	}

	private float GetDistanceFade(float distance, float near, float far)
	{
		return Mathf.Lerp(0f, 1f, Mathf.Clamp01((distance - near) / (far - near)));
	}

	private float GetBatchedLightPeakDistance(float nearDistance, float farDistance)
	{
		float num = 100f;
		if (farDistance <= 900f - num)
		{
			return farDistance;
		}
		if (farDistance <= 900f + num)
		{
			return 900f - num;
		}
		return nearDistance + (900f - nearDistance) * (900f - nearDistance) / (farDistance - nearDistance);
	}

	private void SetBatchedLightColor(Light batchedLight, ref LightBakingInfo bakingInfo, float distance, float peakDistance)
	{
		ExtraLightBakingInfo extraLightBakingInfo = m_extraBakingInfoArray.get_Item(bakingInfo.extraLightInfoIndex);
		if (distance > peakDistance)
		{
			batchedLight.color = extraLightBakingInfo.farColor;
			return;
		}
		if (distance < extraLightBakingInfo.nearDistance)
		{
			batchedLight.color = extraLightBakingInfo.nearColor;
			return;
		}
		float t = Mathf.Clamp01((distance - extraLightBakingInfo.nearDistance) / (peakDistance - extraLightBakingInfo.nearDistance));
		batchedLight.color = Color.Lerp(extraLightBakingInfo.nearColor, extraLightBakingInfo.farColor, t);
	}

	private void SetAdjustedIntensity(ref MultiLightInfo lightInfo, ref ExtraLightBakingInfo extraInfo, float distance, float peakDistance)
	{
		float num = lightInfo.bakedIntensity * (peakDistance - extraInfo.nearDistance) / (extraInfo.farDistance - extraInfo.nearDistance);
		if (distance > peakDistance)
		{
			lightInfo.adjustedIntensity = num * (900f - distance) / (900f - peakDistance);
			return;
		}
		if (distance < extraInfo.nearDistance)
		{
			lightInfo.adjustedIntensity = 0f;
			return;
		}
		float t = Mathf.Clamp01((distance - extraInfo.nearDistance) / (peakDistance - extraInfo.nearDistance));
		lightInfo.adjustedIntensity = Mathf.Lerp(0f, num, t);
	}

	private bool IsCameraCut(Transform cameraTransform)
	{
		float magnitude = (cameraTransform.position - m_lastCameraPos).magnitude;
		float num = Quaternion.Angle(cameraTransform.rotation, m_lastCameraRotation);
		if (!(magnitude > 5f))
		{
			return num > 30f;
		}
		return true;
	}

	private void RemoveSteamixHandle(NativeArray<ushort> lightIds)
	{
		if (!enableStreamix)
		{
			return;
		}
		foreach (ushort item2 in lightIds)
		{
			if (m_streamixLightHandles.TryGetValue(item2, out var item))
			{
				streamixHandle.UnregisterInstance(in item.instanceHandle);
				streamixHandle.UnregisterArchetype(in item.archetypeHandle);
				m_streamixLightHandles.Remove(item2);
			}
		}
	}

	private void ClearSteamixHandle(NativeHashMap<int, LightStreamixHandle> stremixDict)
	{
		if (!enableStreamix)
		{
			return;
		}
		foreach (KVPair<int, LightStreamixHandle> item in stremixDict)
		{
			if (item.Value.instanceHandle.IsValid)
			{
				streamixHandle.UnregisterInstance(in item.Value.instanceHandle);
			}
			if (item.Value.archetypeHandle.IsValid)
			{
				streamixHandle.UnregisterArchetype(in item.Value.archetypeHandle);
			}
		}
		stremixDict.Clear();
	}

	private void AddStreamixHandle(NativeArray<ushort> lightIds)
	{
		if (!enableStreamix)
		{
			return;
		}
		NativeHashMap<int, LightIndexEntry> lightInfoMap = MultiLightManager.GetInstance().GetLightInfoMap();
		if (!lightInfoMap.IsCreated)
		{
			return;
		}
		foreach (ushort item2 in lightIds)
		{
			if (lightInfoMap.TryGetValue(MakeMapKey(item2), out var item))
			{
				LightStreamixHandle value = default;
				Bounds bounds = m_bakingInfoArray.get_Item((int)item2).bounds;
				if (bounds.size.x == 0f || bounds.size.y == 0f)
				{
					bounds.center = m_bakingInfoArray.get_Item((int)item2).position;
					bounds.size = Vector3.one * m_bakingInfoArray.get_Item((int)item2).range * 2f;
				}
				value.archetypeHandle = streamixHandle.RegisterArchetype(bounds);
				value.instanceHandle = streamixHandle.RegisterInstance(in value.archetypeHandle, new TransformData
				{
					position = Vector3.zero,
					quaternion = Quaternion.identity,
					scale = Vector3.one
				});
				value.lightIndex = item.LightIndex;
				m_streamixLightHandles.set_Item((int)item2, value);
			}
		}
	}

	private void RefreshStreamixHandleLightIndex()
	{
		if (!enableStreamix || m_incrementRemovedIds.Length == 0)
		{
			return;
		}
		NativeHashMap<int, LightIndexEntry> lightInfoMap = MultiLightManager.GetInstance().GetLightInfoMap();
		if (!lightInfoMap.IsCreated)
		{
			return;
		}
		using NativeArray<int> nativeArray = m_streamixLightHandles.GetKeyArray(Allocator.Temp);
		foreach (int item2 in nativeArray)
		{
			if (lightInfoMap.TryGetValue(MakeMapKey(item2), out var item))
			{
				LightStreamixHandle value = m_streamixLightHandles.get_Item(item2);
				value.lightIndex = item.LightIndex;
				m_streamixLightHandles.set_Item(item2, value);
			}
		}
	}

	private bool RefreshStreamixVisible()
	{
		if (!enableStreamix)
		{
			return false;
		}
		MultiLightManager instance = MultiLightManager.GetInstance();
		NativeList<MultiLightInfo> unifiedLightInfoList = instance.GetUnifiedLightInfoList();
		if (!unifiedLightInfoList.IsCreated)
		{
			return false;
		}
		NativeList<MultiLightInfo> unifiedLightInfoListInWriteBuffer = instance.GetUnifiedLightInfoListInWriteBuffer();
		bool result = false;
		if (m_hiZDisableFrames > 0)
		{
			if (m_hiZDisableFrames == 3)
			{
				foreach (KVPair<int, LightStreamixHandle> streamixLightHandle in m_streamixLightHandles)
				{
					if (streamixLightHandle.Value.lightIndex >= 0 && streamixLightHandle.Value.lightIndex < unifiedLightInfoList.Length)
					{
						ref MultiLightInfo reference = ref unifiedLightInfoList.ElementAt(streamixLightHandle.Value.lightIndex);
						if (reference.IsCulled)
						{
							reference.IsCulled = false;
							unifiedLightInfoListInWriteBuffer.ElementAt(streamixLightHandle.Value.lightIndex).IsCulled = false;
							result = true;
						}
					}
				}
			}
			m_hiZDisableFrames--;
			return result;
		}
		foreach (KVPair<int, LightStreamixHandle> streamixLightHandle2 in m_streamixLightHandles)
		{
			if (streamixLightHandle2.Value.lightIndex >= 0 && streamixLightHandle2.Value.lightIndex < unifiedLightInfoList.Length)
			{
				ref MultiLightInfo reference2 = ref unifiedLightInfoList.ElementAt(streamixLightHandle2.Value.lightIndex);
				streamixHandle.TryGetVisibility(in streamixLightHandle2.Value.instanceHandle, out var _, out var viewportVisible, out var _);
				if (viewportVisible == reference2.IsCulled)
				{
					reference2.IsCulled = !viewportVisible;
					unifiedLightInfoListInWriteBuffer.ElementAt(streamixLightHandle2.Value.lightIndex).IsCulled = !viewportVisible;
					result = true;
				}
			}
		}
		return result;
	}
}
