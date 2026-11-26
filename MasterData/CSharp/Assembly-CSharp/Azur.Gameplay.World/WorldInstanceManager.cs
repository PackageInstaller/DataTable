using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.World;

public class WorldInstanceManager : BasePlay
{
	private class WorldInstanceData : IClass
	{
		public uint instantiateId;

		public WorldInstance worldInstance;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			instantiateId = 0u;
			worldInstance = null;
		}
	}

	private struct DelayedCreationCallbackData
	{
		public int triggerFrame;

		public IWorldInstanceCreatedCallback callback;

		public IWorldInstance worldInstance;
	}

	private delegate int CreateWorldInstanceAction(WorldInstanceCreationData createData, LoadPriority loadPriority, out uint instantiateId);

	private delegate WorldInstance SetWorldInstanceAction(int worldInstanceId, GameObject go, uint instantiateId, WorldInstanceCreationData createData);

	protected class CreationData : IClass
	{
		public uint instantiateId;

		public int worldInstanceId;

		public WorldInstanceCreationData creationData;

		public Type worldInstanceType;

		public WorldInstance worldInstance;

		private Action<uint> m_OnPostProcessingFinished;

		public List<CreationPostProcessingBase> postProcessingList;

		private int m_PostProcessingIndex;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Initialize(uint instantiateId, int worldInstanceId, WorldInstanceCreationData creationData, Type worldInstanceType, Action<uint> onPostProcessingFinished)
		{
			this.instantiateId = instantiateId;
			this.worldInstanceId = worldInstanceId;
			this.creationData = creationData;
			this.worldInstanceType = worldInstanceType;
			m_PostProcessingIndex = 0;
			m_OnPostProcessingFinished = onPostProcessingFinished;
		}

		public void AddPostProcessing(CreationPostProcessingBase postProcessing)
		{
			if (postProcessingList == null)
			{
				postProcessingList = AzurCollectionPool<List<CreationPostProcessingBase>, CreationPostProcessingBase>.Get();
			}
			postProcessingList.Add(postProcessing);
		}

		public void StartPostProcessing(WorldInstance worldInstance)
		{
			this.worldInstance = worldInstance;
			if (postProcessingList == null || postProcessingList.Count == 0)
			{
				OnPostProcessingCompleted();
				return;
			}
			m_PostProcessingIndex = -1;
			NextPostProcessing();
		}

		public void NextPostProcessing()
		{
			m_PostProcessingIndex++;
			if (m_PostProcessingIndex < postProcessingList.Count)
			{
				postProcessingList.get_Item(m_PostProcessingIndex).StartPostProcess(this, worldInstance);
			}
			else
			{
				OnPostProcessingCompleted();
			}
		}

		private void OnPostProcessingCompleted()
		{
			m_OnPostProcessingFinished?.Invoke(instantiateId);
		}

		public void OnReset()
		{
			instantiateId = 0u;
			worldInstanceId = 0;
			creationData = default;
			worldInstanceType = null;
			worldInstance = null;
			m_OnPostProcessingFinished = null;
			if (postProcessingList != null)
			{
				for (int i = 0; i < postProcessingList.Count; i++)
				{
					ClassManager.Free(postProcessingList.get_Item(i));
				}
				AzurCollectionPool<List<CreationPostProcessingBase>, CreationPostProcessingBase>.Release(postProcessingList);
			}
			postProcessingList = null;
		}
	}

	protected abstract class CreationPostProcessingBase : IClass
	{
		protected CreationData m_Owner;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void StartPostProcess(CreationData owner, WorldInstance worldInstance)
		{
			m_Owner = owner;
			OnStartPostProcess(worldInstance);
		}

		protected abstract void OnStartPostProcess(WorldInstance worldInstance);

		protected void OnProcessingComplete()
		{
			m_Owner.NextPostProcessing();
		}

		public virtual void OnReset()
		{
			m_Owner = null;
		}
	}

	protected class PostProcessingLoadDefaultAnimGroup : CreationPostProcessingBase
	{
		private int m_StpId;

		private Action m_OnComplete;

		public override void OnReset()
		{
			m_StpId = 0;
			base.OnReset();
		}

		public void SetStpId(int stpId)
		{
			m_StpId = stpId;
		}

		protected override void OnStartPostProcess(WorldInstance worldInstance)
		{
			if (!(worldInstance is VATInstance vATInstance))
			{
				MJLog.LogError("WorldInstance加载后处理, 加载AnimGroupAsset失败, 并非VATInstance, spawnerId: {0}", m_Owner.creationData.spawnerId, ELogModule.WorldInstanceManager);
				OnProcessingComplete();
				return;
			}
			if (m_OnComplete == null)
			{
				m_OnComplete = OnLoaded;
			}
			if (!vATInstance.LoadAnimGroupAsset(m_StpId, m_OnComplete))
			{
				OnProcessingComplete();
			}
		}

		private void OnLoaded()
		{
			OnProcessingComplete();
		}
	}

	private struct PooledInstanceEntry
	{
		public uint instantiateId;

		public WorldInstance worldInstance;

		public float recycleTime;
	}

	private Dictionary<int, string> m_UnitVATPrefabPathMap;

	private int m_WorldInstanceIdRoot;

	private Dictionary<uint, CreationData> m_CachedCreationData;

	private Dictionary<int, WorldInstanceData> m_WorldInstanceMap;

	private bool m_IsInstanceMapDirty;

	private List<WorldInstanceData> m_UpdateInstances;

	private List<DelayedCreationCallbackData> m_DelayedCreationCallbacks;

	private Dictionary<int, WorldInstance> m_SyncCreatedWorldInstances;

	private Action<uint, GameObject> m_OnWorldInstanceInstantiated;

	private Action<uint> m_OnWorldInstancePostProcessingComplete;

	private int m_UpdateTimerId = -1;

	private Dictionary<Type, (CreateWorldInstanceAction, SetWorldInstanceAction)> m_CreateWorldInstanceActionMap;

	private const int k_MaxPoolCountPerSpawner = 20;

	private const float k_PoolExpireSeconds = 120f;

	private const int k_FrameDestroyBudget = 5;

	private const float k_ExpireCheckInterval = 60f;

	private const float k_FrameDestroyInterval = 0.1f;

	private Dictionary<int, List<PooledInstanceEntry>> m_InstancePool;

	private Transform m_InstancePoolRoot;

	private readonly Queue<PooledInstanceEntry> m_PendingDestroyQueue = new Queue<PooledInstanceEntry>();

	private int m_ExpireCheckTimerId = -1;

	private int m_FrameDestroyTimerId = -1;

	private void InitVATLoadData()
	{
		m_UnitVATPrefabPathMap = new Dictionary<int, string>();
	}

	private void ClearVATLoadData()
	{
		m_UnitVATPrefabPathMap.Clear();
		m_UnitVATPrefabPathMap = null;
	}

	public bool TryGetPrefabAttributeCodeBySpawnerId(int spawnerId, out string attributeCode)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			attributeCode = null;
			return false;
		}
		return TryGetPrefabAttributeCodeByUnitId(data.resourceId, out attributeCode);
	}

	public bool TryGetPrefabPathBySpawnerId(int spawnerId, out string prefabPath)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			prefabPath = null;
			return false;
		}
		return TryGetPrefabPathByUnitId(data.resourceId, out prefabPath);
	}

	private bool TryGetPrefabAttributeCodeByUnitId(int unitId, out string attributeCode)
	{
		attributeCode = null;
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
		if (data.model.Length == 0)
		{
			return false;
		}
		string text = data.model[0];
		int num = text.IndexOf('_') + 1;
		int num2 = text.LastIndexOf('.');
		attributeCode = text.Substring(num, num2 - num);
		return true;
	}

	private bool TryGetPrefabPathByUnitId(int unitId, out string prefabPath)
	{
		if (m_UnitVATPrefabPathMap.TryGetValue(unitId, out prefabPath))
		{
			return true;
		}
		if (!TryGetPrefabAttributeCodeByUnitId(unitId, out var attributeCode))
		{
			return false;
		}
		string format = (AppConfigManager.IsMobilePlatform ? "World/VATNPCMobile/{0}/pre_{1}_gpuskin.prefab" : "World/VATNPC/{0}/pre_{1}_gpuskin.prefab");
		prefabPath = ZString.Format(format, attributeCode, attributeCode);
		m_UnitVATPrefabPathMap.set_Item(unitId, prefabPath);
		return true;
	}

	protected override void OnCreate()
	{
		InitVATLoadData();
		InitPool();
		m_CachedCreationData = new Dictionary<uint, CreationData>(64);
		m_WorldInstanceMap = new Dictionary<int, WorldInstanceData>(128);
		m_UpdateInstances = new List<WorldInstanceData>(128);
		m_DelayedCreationCallbacks = new List<DelayedCreationCallbackData>(32);
		m_SyncCreatedWorldInstances = new Dictionary<int, WorldInstance>(8);
		m_OnWorldInstanceInstantiated = OnInstanceInstantiated;
		m_OnWorldInstancePostProcessingComplete = OnInstancePostProcessingComplete;
		m_CreateWorldInstanceActionMap = new Dictionary<Type, (CreateWorldInstanceAction, SetWorldInstanceAction)>
		{
			[typeof(WorldInstance)] = (CreateWorldInstance, SetWorldInstance),
			[typeof(VATInstance)] = (CreateVATInstance, SetVATInstance)
		};
		m_UpdateTimerId = AzurWorld.Instance.worldTimer.Repeat(WorldInstanceUpdate, 0f);
	}

	protected override void OnDispose()
	{
		AzurWorld.Instance.worldTimer?.Stop(m_UpdateTimerId);
		m_UpdateTimerId = -1;
		m_UpdateInstances.Clear();
		m_UpdateInstances = null;
		m_DelayedCreationCallbacks.Clear();
		m_DelayedCreationCallbacks = null;
		m_SyncCreatedWorldInstances.Clear();
		m_SyncCreatedWorldInstances = null;
		m_CachedCreationData.Clear();
		m_CachedCreationData = null;
		m_CreateWorldInstanceActionMap.Clear();
		m_CreateWorldInstanceActionMap = null;
		DisposePool();
		DestroyAllInstance();
		ClearVATLoadData();
	}

	private int GetNextInstanceId()
	{
		return ++m_WorldInstanceIdRoot;
	}

	protected void WorldInstanceUpdate(float deltaTime)
	{
		ProcessDelayedCreationCallbacks();
		TryRebuildUpdateList();
		UpdateInstances(deltaTime);
	}

	private void EnqueueDelayedCreationCallback(IWorldInstanceCreatedCallback callback, IWorldInstance worldInstance)
	{
		if (callback != null && worldInstance != null)
		{
			m_DelayedCreationCallbacks.Add(new DelayedCreationCallbackData
			{
				triggerFrame = Time.frameCount + 1,
				callback = callback,
				worldInstance = worldInstance
			});
		}
	}

	private void RemoveDelayedCreationCallback(IWorldInstance worldInstance)
	{
		if (m_DelayedCreationCallbacks == null || worldInstance == null)
		{
			return;
		}
		for (int num = m_DelayedCreationCallbacks.Count - 1; num >= 0; num--)
		{
			if (m_DelayedCreationCallbacks.get_Item(num).worldInstance == worldInstance)
			{
				int index = m_DelayedCreationCallbacks.Count - 1;
				m_DelayedCreationCallbacks.set_Item(num, m_DelayedCreationCallbacks.get_Item(index));
				m_DelayedCreationCallbacks.RemoveAt(index);
			}
		}
	}

	private void ProcessDelayedCreationCallbacks()
	{
		if (m_DelayedCreationCallbacks == null || m_DelayedCreationCallbacks.Count == 0)
		{
			return;
		}
		int frameCount = Time.frameCount;
		for (int num = m_DelayedCreationCallbacks.Count - 1; num >= 0; num--)
		{
			DelayedCreationCallbackData delayedCreationCallbackData = m_DelayedCreationCallbacks.get_Item(num);
			if (delayedCreationCallbackData.triggerFrame <= frameCount)
			{
				int index = m_DelayedCreationCallbacks.Count - 1;
				m_DelayedCreationCallbacks.set_Item(num, m_DelayedCreationCallbacks.get_Item(index));
				m_DelayedCreationCallbacks.RemoveAt(index);
				try
				{
					delayedCreationCallbackData.callback?.OnWorldInstanceCreated(delayedCreationCallbackData.worldInstance);
				}
				catch (Exception ex)
				{
					MJLog.LogError("WorldInstance延迟回调执行异常, error: {0}, stack: {1}", ex.Message, ex.StackTrace, ELogModule.WorldInstanceManager);
				}
			}
		}
	}

	private void TryRebuildUpdateList()
	{
		if (m_IsInstanceMapDirty)
		{
			m_UpdateInstances.Clear();
			m_UpdateInstances.AddRange(m_WorldInstanceMap.Values);
		}
	}

	private void UpdateInstances(float dt)
	{
		for (int i = 0; i < m_UpdateInstances.Count; i++)
		{
			WorldInstance worldInstance = m_UpdateInstances.get_Item(i).worldInstance;
			if ((bool)worldInstance && worldInstance.TryGetUpdateDeltaTime(dt, out var updateDeltaTime))
			{
				worldInstance.UpdateInstance(updateDeltaTime);
			}
		}
	}

	private void AddIntoMap(int id, WorldInstanceData data)
	{
		m_WorldInstanceMap.set_Item(id, data);
		m_IsInstanceMapDirty = true;
	}

	private void RemoveFromMap(int id)
	{
		m_WorldInstanceMap.Remove(id);
		m_IsInstanceMapDirty = true;
	}

	public bool TryCreateInstance<T>(WorldInstanceCreationData createData, out int id, LoadPriority loadPriority = LoadPriority.Low) where T : WorldInstance
	{
		Type typeFromHandle = typeof(T);
		if (m_CreateWorldInstanceActionMap.TryGetValue(typeFromHandle, out var value))
		{
			id = value.Item1(createData, loadPriority, out var instantiateId);
			if (id == int.MinValue)
			{
				MJLog.LogError("创建WorldInstance失败, spawnerId: {0}, WorldMapId: {1}", createData.spawnerId, createData.guid, ELogModule.WorldInstanceManager);
			}
			WorldInstanceData worldInstanceData = ClassManager.Get<WorldInstanceData>();
			worldInstanceData.instantiateId = instantiateId;
			if (m_SyncCreatedWorldInstances.TryGetValue(id, out var value2))
			{
				worldInstanceData.worldInstance = value2;
				m_SyncCreatedWorldInstances.Remove(id);
			}
			AddIntoMap(id, worldInstanceData);
			return true;
		}
		id = int.MinValue;
		return false;
	}

	public void DestroyInstance(int id)
	{
		if (!m_WorldInstanceMap.TryGetValue(id, out var value))
		{
			MJLog.LogError("销毁WorldInstance失败, 没有找到对应的WorldInstanceData, id: {0}", id, ELogModule.WorldInstanceManager);
		}
		if (value == null)
		{
			MJLog.LogError("销毁WorldInstance失败, WorldInstanceData为空, id: {0}", id, ELogModule.WorldInstanceManager);
			return;
		}
		WorldInstance worldInstance = value.worldInstance;
		if ((bool)worldInstance)
		{
			worldInstance.Dispose();
		}
		if (value.instantiateId != 0)
		{
			PrefabManager.Instance.RecycleByLoader(value.instantiateId);
		}
		else if ((bool)worldInstance)
		{
			GameObject gameObject = worldInstance.gameObject;
			PrefabManager.Instance.RecycleByLoader(gameObject);
		}
		RemoveFromMap(id);
		ClassManager.Free(value);
	}

	private void OnInstanceInstantiated(uint instantiateId, GameObject go)
	{
		if (!go)
		{
			MJLog.LogError("创建WorldInstance失败, 没有创建出对应GameObject, instantiateId: {0}", instantiateId, ELogModule.WorldInstanceManager);
			return;
		}
		if (!m_CachedCreationData.TryGetValue(instantiateId, out var value))
		{
			MJLog.LogError("创建WorldInstance失败, 没有找到对应的创建数据, instantiateId: {0}", instantiateId, ELogModule.WorldInstanceManager);
			return;
		}
		int worldInstanceId = value.worldInstanceId;
		Type worldInstanceType = value.worldInstanceType;
		WorldInstanceCreationData creationData = value.creationData;
		(CreateWorldInstanceAction, SetWorldInstanceAction) value3;
		if (!m_WorldInstanceMap.TryGetValue(worldInstanceId, out var value2))
		{
			MJLog.LogError("创建WorldInstance失败, 没有找到对应的WorldInstanceData, id: {0}", worldInstanceId, ELogModule.WorldInstanceManager);
		}
		else if (m_CreateWorldInstanceActionMap.TryGetValue(worldInstanceType, out value3))
		{
			WorldInstance worldInstance = (value2.worldInstance = value3.Item2(worldInstanceId, go, instantiateId, creationData));
			AzurWorld.visbleMgr.SetWorldInstanceVisible(isVisible: false, worldInstanceId, EEntityHideSource.NpcNotReady);
			worldInstance.ConvertCollidersLayer();
			value.StartPostProcessing(worldInstance);
		}
		else
		{
			MJLog.LogError("创建WorldInstance失败, 没有找到对应的创建逻辑, instanceType: {0}", worldInstanceType, ELogModule.WorldInstanceManager);
		}
	}

	private void OnInstancePostProcessingComplete(uint instantiateId)
	{
		if (!m_CachedCreationData.TryGetValue(instantiateId, out var value))
		{
			MJLog.LogError("WorldInstancePostProcessing失败, 没有找到对应的创建数据, instantiateId: {0}", instantiateId, ELogModule.WorldInstanceManager);
			return;
		}
		int worldInstanceId = value.worldInstanceId;
		if (!m_WorldInstanceMap.TryGetValue(worldInstanceId, out var _))
		{
			MJLog.LogError("WorldInstancePostProcessing失败, 没有找到对应的WorldInstanceData, id: {0}", worldInstanceId, ELogModule.WorldInstanceManager);
			return;
		}
		WorldInstance worldInstance = value.worldInstance;
		value.creationData.callback?.OnWorldInstanceCreated(worldInstance);
		ClassManager.Free(value);
		m_CachedCreationData.Remove(instantiateId);
		AzurWorld.visbleMgr.SetWorldInstanceVisible(isVisible: true, worldInstanceId, EEntityHideSource.NpcNotReady);
	}

	private void DestroyAllInstance()
	{
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.AddRange(m_WorldInstanceMap.Keys);
		for (int i = 0; i < list.Count; i++)
		{
			DestroyInstance(list.get_Item(i));
		}
		AzurCollectionPool<List<int>, int>.Release(list);
		m_WorldInstanceMap.Clear();
	}

	private int CreateWorldInstance(WorldInstanceCreationData createData, LoadPriority loadPriority, out uint instantiateId)
	{
		instantiateId = 0u;
		int spawnerId = createData.spawnerId;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			MJLog.LogError("创建WorldInstance失败, 表里没有该SpawnerId: {0}", spawnerId, ELogModule.WorldInstanceManager);
			return int.MinValue;
		}
		string empty = string.Empty;
		switch ((EWorldBasicType)data.basicType)
		{
		case EWorldBasicType.NPC:
			if (TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.resourceId) == null)
			{
				MJLog.LogError("创建WorldInstance失败, Unit表里没有该resourceId: {0}", data.resourceId, ELogModule.WorldInstanceManager);
				return int.MinValue;
			}
			empty = TDUnitTable.GetModelPath(data.resourceId);
			break;
		case EWorldBasicType.None:
		case EWorldBasicType.Item:
		{
			TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
			if (data2 == null)
			{
				MJLog.LogError("创建WorldInstance失败, WorldItem表里没有该resourceId: {0}", data.resourceId, ELogModule.WorldInstanceManager);
				return int.MinValue;
			}
			empty = data2.resPath[0];
			break;
		}
		default:
			return int.MinValue;
		}
		int nextInstanceId = GetNextInstanceId();
		PrefabManager.Instance.defaultLoader.SetMaxCacheCount(empty, 0);
		if (createData.forceSyncLoad)
		{
			GameObject gameObject = PrefabManager.Instance.Instantiate(empty, EAssetOperationModule.WorldInstance);
			if (!gameObject)
			{
				MJLog.LogError("创建WorldInstance失败, 同步加载未创建出GameObject, path: {0}", empty, ELogModule.WorldInstanceManager);
				return int.MinValue;
			}
			if (m_CreateWorldInstanceActionMap.TryGetValue(typeof(WorldInstance), out var value))
			{
				WorldInstance worldInstance = value.Item2(nextInstanceId, gameObject, 0u, createData);
				if (m_WorldInstanceMap.TryGetValue(nextInstanceId, out var value2))
				{
					value2.worldInstance = worldInstance;
				}
				else
				{
					m_SyncCreatedWorldInstances.set_Item(nextInstanceId, worldInstance);
				}
				worldInstance.ConvertCollidersLayer();
				createData.callback?.OnWorldInstanceCreated(worldInstance);
			}
		}
		else
		{
			instantiateId = PrefabManager.Instance.defaultLoader.SpawnAsync(empty, m_OnWorldInstanceInstantiated, null, defaultActive: true, EAssetOperationModule.WorldInstance, loadPriority);
			CreationData creationData = ClassManager.Get<CreationData>();
			creationData.Initialize(instantiateId, nextInstanceId, createData, typeof(WorldInstance), m_OnWorldInstancePostProcessingComplete);
			m_CachedCreationData.set_Item(instantiateId, creationData);
		}
		return nextInstanceId;
	}

	private WorldInstance SetWorldInstance(int worldInstanceId, GameObject go, uint instantiateId, WorldInstanceCreationData creationData)
	{
		WorldInstance orAddComponent = go.GetOrAddComponent<WorldInstance>();
		orAddComponent.Init(worldInstanceId);
		orAddComponent.spawnerId = creationData.spawnerId;
		orAddComponent.objectType = creationData.objectType;
		orAddComponent.transform.position = creationData.pos;
		orAddComponent.transform.rotation = creationData.rot;
		orAddComponent.transform.localScale = creationData.scale;
		orAddComponent.SetWorldUnitId(creationData.worldUnitId);
		return orAddComponent;
	}

	private int CreateVATInstance(WorldInstanceCreationData createData, LoadPriority loadPriority, out uint instantiateId)
	{
		instantiateId = 0u;
		if (!TryGetPrefabPathBySpawnerId(createData.spawnerId, out var prefabPath))
		{
			return int.MinValue;
		}
		int nextInstanceId = GetNextInstanceId();
		PrefabManager.Instance.defaultLoader.SetMaxCacheCount(prefabPath, 0);
		instantiateId = PrefabManager.Instance.defaultLoader.SpawnAsync(prefabPath, m_OnWorldInstanceInstantiated, null, defaultActive: true, EAssetOperationModule.WorldInstance, loadPriority);
		CreationData creationData = ClassManager.Get<CreationData>();
		creationData.Initialize(instantiateId, nextInstanceId, createData, typeof(VATInstance), m_OnWorldInstancePostProcessingComplete);
		m_CachedCreationData.set_Item(instantiateId, creationData);
		return nextInstanceId;
	}

	private WorldInstance SetVATInstance(int worldInstanceId, GameObject go, uint instantiateId, WorldInstanceCreationData creationData)
	{
		VATInstance orAddComponent = go.GetOrAddComponent<VATInstance>();
		orAddComponent.Init(worldInstanceId);
		orAddComponent.spawnerId = creationData.spawnerId;
		orAddComponent.objectType = creationData.objectType;
		orAddComponent.InstantiateId = instantiateId;
		orAddComponent.SetWorldUnitId(creationData.worldUnitId);
		orAddComponent.Init(in creationData);
		if (TryGetPrefabAttributeCodeBySpawnerId(creationData.spawnerId, out var attributeCode))
		{
			orAddComponent.SetAttributeCode(attributeCode);
		}
		return orAddComponent;
	}

	public bool TryGetWorldInstance<T>(int id, out T instanceComp) where T : WorldInstance
	{
		instanceComp = null;
		if (m_WorldInstanceMap.TryGetValue(id, out var value))
		{
			instanceComp = value.worldInstance as T;
			return instanceComp != null;
		}
		if (m_SyncCreatedWorldInstances.TryGetValue(id, out var value2))
		{
			instanceComp = value2 as T;
		}
		return instanceComp != null;
	}

	public List<int> GetAllInstanceIds()
	{
		if (m_WorldInstanceMap == null)
		{
			return new List<int>();
		}
		return new List<int>(m_WorldInstanceMap.Keys);
	}

	public Dictionary<int, string> GetAllInstanceNames()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		if (m_WorldInstanceMap == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<int, WorldInstanceData> item in m_WorldInstanceMap)
		{
			string value = ((item.Value.worldInstance != null) ? item.Value.worldInstance.gameObject.name : "(null)");
			dictionary.set_Item(item.Key, value);
		}
		return dictionary;
	}

	public bool AddVATNPCPostProcessing(int worldInstanceId, int stpId)
	{
		if (!m_WorldInstanceMap.TryGetValue(worldInstanceId, out var value))
		{
			return false;
		}
		if (!m_CachedCreationData.TryGetValue(value.instantiateId, out var value2))
		{
			return false;
		}
		PostProcessingLoadDefaultAnimGroup postProcessingLoadDefaultAnimGroup = ClassManager.Get<PostProcessingLoadDefaultAnimGroup>();
		postProcessingLoadDefaultAnimGroup.SetStpId(stpId);
		value2.AddPostProcessing(postProcessingLoadDefaultAnimGroup);
		return true;
	}

	private void InitPool()
	{
		m_InstancePool = new Dictionary<int, List<PooledInstanceEntry>>();
		if (!m_InstancePoolRoot)
		{
			GameObject gameObject = new GameObject("[WorldInstanceManagerPool]");
			m_InstancePoolRoot = gameObject.transform;
		}
		m_ExpireCheckTimerId = AzurWorld.Instance.worldTimer.Repeat((float dt) =>
		{
			CheckExpiredEntries();
		}, 60f);
		m_FrameDestroyTimerId = AzurWorld.Instance.worldTimer.Repeat((float dt) =>
		{
			ProcessPendingDestroyQueue();
		}, 0.1f);
	}

	private void DisposePool()
	{
		AzurWorld.Instance.worldTimer?.Stop(m_ExpireCheckTimerId);
		AzurWorld.Instance.worldTimer?.Stop(m_FrameDestroyTimerId);
		m_ExpireCheckTimerId = -1;
		m_FrameDestroyTimerId = -1;
		while (m_PendingDestroyQueue.Count > 0)
		{
			DestroyPooledEntry(m_PendingDestroyQueue.Dequeue());
		}
		if (m_InstancePool == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<PooledInstanceEntry>> item in m_InstancePool)
		{
			foreach (PooledInstanceEntry item2 in item.Value)
			{
				if (item2.worldInstance != null)
				{
					item2.worldInstance.Dispose();
				}
				PrefabManager.Instance.RecycleByLoader(item2.instantiateId);
			}
			item.Value.Clear();
		}
		m_InstancePool.Clear();
		m_InstancePool = null;
		if ((bool)m_InstancePoolRoot)
		{
			UnityEngine.Object.Destroy(m_InstancePoolRoot.gameObject);
			m_InstancePoolRoot = null;
		}
	}

	public bool RecycleInstance(int id)
	{
		if (!m_WorldInstanceMap.TryGetValue(id, out var value))
		{
			MJLog.LogError("回收WorldInstance到对象池失败, 没有找到对应的WorldInstanceData, id: {0}", id, ELogModule.WorldInstanceManager);
			return false;
		}
		if (value == null)
		{
			MJLog.LogError("回收WorldInstance到对象池失败, WorldInstanceData为空, id: {0}", id, ELogModule.WorldInstanceManager);
			return false;
		}
		WorldInstance worldInstance = value.worldInstance;
		if (worldInstance == null)
		{
			DestroyInstance(id);
			return false;
		}
		RemoveDelayedCreationCallback(worldInstance);
		int spawnerId = worldInstance.spawnerId;
		worldInstance.transform.SetParent(m_InstancePoolRoot, worldPositionStays: false);
		worldInstance.gameObject.SetActive(value: false);
		if (!m_InstancePool.TryGetValue(spawnerId, out var value2))
		{
			value2 = new List<PooledInstanceEntry>(4);
			m_InstancePool.set_Item(spawnerId, value2);
		}
		value2.Add(new PooledInstanceEntry
		{
			instantiateId = value.instantiateId,
			worldInstance = worldInstance,
			recycleTime = Time.realtimeSinceStartup
		});
		if (value2.Count > 20)
		{
			PooledInstanceEntry pooledInstanceEntry = value2.get_Item(0);
			value2.RemoveAt(0);
			m_PendingDestroyQueue.Enqueue(pooledInstanceEntry);
		}
		RemoveFromMap(id);
		ClassManager.Free(value);
		return true;
	}

	public bool TryReusePooledInstance<T>(WorldInstanceCreationData createData, out int id) where T : WorldInstance
	{
		id = int.MinValue;
		if (!m_CreateWorldInstanceActionMap.TryGetValue(typeof(T), out var value))
		{
			return false;
		}
		if (m_InstancePool != null && m_InstancePool.TryGetValue(createData.spawnerId, out var value2) && value2.Count > 0)
		{
			while (value2.Count > 0)
			{
				int index = value2.Count - 1;
				PooledInstanceEntry entry = value2.get_Item(index);
				value2.RemoveAt(index);
				if (!entry.worldInstance || !entry.worldInstance.gameObject)
				{
					continue;
				}
				if (!(entry.worldInstance is T val))
				{
					DestroyPooledEntry(in entry);
					continue;
				}
				val.transform.SetParent(null, worldPositionStays: false);
				id = GetNextInstanceId();
				WorldInstance worldInstance = value.Item2(id, entry.worldInstance.gameObject, entry.instantiateId, createData);
				if (!worldInstance)
				{
					DestroyPooledEntry(in entry);
					continue;
				}
				worldInstance.gameObject.SetActive(value: true);
				WorldInstanceData worldInstanceData = ClassManager.Get<WorldInstanceData>();
				worldInstanceData.instantiateId = entry.instantiateId;
				worldInstanceData.worldInstance = worldInstance;
				AddIntoMap(id, worldInstanceData);
				EnqueueDelayedCreationCallback(createData.callback, worldInstance);
				return true;
			}
		}
		return TryCreateInstance<T>(createData, out id);
	}

	public void ClearInstancePool(int spawnerId)
	{
		if (m_InstancePool == null || !m_InstancePool.TryGetValue(spawnerId, out var value))
		{
			return;
		}
		foreach (PooledInstanceEntry item in value)
		{
			if (item.worldInstance != null)
			{
				item.worldInstance.Dispose();
			}
			PrefabManager.Instance.RecycleByLoader(item.instantiateId);
		}
		value.Clear();
	}

	public void ClearAllInstancePool()
	{
		if (m_InstancePool == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<PooledInstanceEntry>> item in m_InstancePool)
		{
			foreach (PooledInstanceEntry item2 in item.Value)
			{
				if (item2.worldInstance != null)
				{
					item2.worldInstance.Dispose();
				}
				PrefabManager.Instance.RecycleByLoader(item2.instantiateId);
			}
			item.Value.Clear();
		}
		m_InstancePool.Clear();
	}

	public int GetPooledCount(int spawnerId)
	{
		if (m_InstancePool == null)
		{
			return 0;
		}
		if (!m_InstancePool.TryGetValue(spawnerId, out var value))
		{
			return 0;
		}
		return value.Count;
	}

	private void CheckExpiredEntries()
	{
		if (m_InstancePool == null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		foreach (KeyValuePair<int, List<PooledInstanceEntry>> item in m_InstancePool)
		{
			List<PooledInstanceEntry> value = item.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				PooledInstanceEntry pooledInstanceEntry = value.get_Item(num);
				if (realtimeSinceStartup - pooledInstanceEntry.recycleTime >= 120f)
				{
					value.RemoveAt(num);
					m_PendingDestroyQueue.Enqueue(pooledInstanceEntry);
				}
			}
		}
	}

	private void ProcessPendingDestroyQueue()
	{
		if (m_PendingDestroyQueue.Count != 0)
		{
			int num = 5;
			while (num-- > 0 && m_PendingDestroyQueue.Count > 0)
			{
				DestroyPooledEntry(m_PendingDestroyQueue.Dequeue());
			}
		}
	}

	private void DestroyPooledEntry(in PooledInstanceEntry entry)
	{
		if (entry.worldInstance != null)
		{
			entry.worldInstance.Dispose();
		}
		PrefabManager.Instance.RecycleByLoader(entry.instantiateId);
	}
}
