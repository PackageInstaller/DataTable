using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class AnimatorControllerManager : Singleton<AnimatorControllerManager>
{
	public delegate AssetOperation DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

	public DGLoadAssetAsync loadHandler;

	private Dictionary<long, AnimatorControllerData> m_dic = new Dictionary<long, AnimatorControllerData>();

	private Dictionary<long, AnimatorControllerData> m_avatarDic = new Dictionary<long, AnimatorControllerData>();

	private List<long> m_waitDelete = new List<long>();

	private int s_release_animator_time = 10;

	private long m_coroutineId;

	private AnimationStreamingProfile m_animationProfile;

	private List<ReferenceClipLoadTask> m_activeTaskPool = new List<ReferenceClipLoadTask>();

	private CacheQueue<ReferenceClipLoadTask> m_reusableTaskPool = new CacheQueue<ReferenceClipLoadTask>("ReferenceClipLoadTask", null, 1000, 10, 40f);

	private readonly Queue<ReferenceClipLoadTaskHandle>[] priorityBuckets = new Queue<ReferenceClipLoadTaskHandle>[5]
	{
		new Queue<ReferenceClipLoadTaskHandle>(),
		new Queue<ReferenceClipLoadTaskHandle>(),
		new Queue<ReferenceClipLoadTaskHandle>(),
		new Queue<ReferenceClipLoadTaskHandle>(),
		new Queue<ReferenceClipLoadTaskHandle>()
	};

	private readonly string[] priorityNames = new string[5] { "Battle_AniLod0", "Battle_AniLod1", "Battle_AniLod2", "Battle_AniLod3", "Battle_AniLod4" };

	private readonly HashSet<long>[] priorityExistBuckets = new HashSet<long>[5]
	{
		new HashSet<long>(),
		new HashSet<long>(),
		new HashSet<long>(),
		new HashSet<long>(),
		new HashSet<long>()
	};

	private readonly List<ReferenceClipLoadTaskHandle> loadingTasks = new List<ReferenceClipLoadTaskHandle>();

	private AssetOperation m_ProfilerAssetHandler;

	public static List<string> tempLod0StateNameList = new List<string>();

	public static List<string> tempLod1StateNameList = new List<string>();

	public static List<string> tempLod2StateNameList = new List<string>();

	public static List<string> tempLod3StateNameList = new List<string>();

	public static List<string> tempLod4StateNameList = new List<string>();

	public List<int> _debugMaxLoadGroupCountRuntime;

	private int m_avatarControllerNextIndex;

	public static float CLIP_CACHE_TIME => ResStrategyMgr.animator.clipCacheTime;

	public static StatePriorityMask PRELOAD_STATEP_RIORITY => ResStrategyMgr.animator.preloadStatePriority;

	public static bool CanPreload(StatePriority statePriority)
	{
		return ((uint)PRELOAD_STATEP_RIORITY & (uint)(1 << (int)statePriority)) != 0;
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_ProfilerAssetHandler = AssetManager.Instance.LoadAssetSync<AnimationStreamingProfile>("Config/ast_animationProfile.asset", EAssetOperationModule.Battle);
		m_animationProfile = m_ProfilerAssetHandler.GetAsset<AnimationStreamingProfile>();
	}

	public override void EnterGame()
	{
		base.EnterGame();
		m_coroutineId = CoroutineManager.Start(LoadProcess());
	}

	public override void ExitGame()
	{
		base.ExitGame();
		CoroutineManager.Stop(m_coroutineId);
	}

	public override void Reset()
	{
		base.Reset();
		foreach (KeyValuePair<long, AnimatorControllerData> item in m_dic)
		{
			item.Value.Free();
		}
		m_avatarControllerNextIndex = 0;
		m_activeTaskPool.Clear();
		m_reusableTaskPool.Clear();
		Queue<ReferenceClipLoadTaskHandle>[] array = priorityBuckets;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Clear();
		}
		HashSet<long>[] array2 = priorityExistBuckets;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].Clear();
		}
		loadingTasks.Clear();
		m_dic.Clear();
	}

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("AnimatorControllerManager::LateUpdate"))
		{
			m_waitDelete.Clear();
			foreach (KeyValuePair<long, AnimatorControllerData> item in m_dic)
			{
				if (item.Value.marks.Count <= 0)
				{
					m_waitDelete.Add(item.Key);
				}
			}
			for (int i = 0; i < m_waitDelete.Count; i++)
			{
				long key = m_waitDelete.get_Item(i);
				AnimatorControllerData animatorControllerData = m_dic.get_Item(key);
				if (animatorControllerData.handle.IsValid)
				{
					animatorControllerData.handle.Dispose();
				}
				animatorControllerData.Free();
				m_dic.Remove(m_waitDelete.get_Item(i));
			}
		}
		foreach (ReferenceClipLoadTask item2 in m_activeTaskPool)
		{
			if (item2.CanAutoFree())
			{
				item2.ManualGC();
			}
		}
	}

	public static void ManualUpdate()
	{
		Singleton<AnimatorControllerManager>.p_instance?.Update();
		Singleton<AnimatorControllerManager>.p_instance?.LateUpdate();
	}

	public void ManualGC()
	{
		bool isLoadingSceneClearPool = Macro.isLoadingSceneClearPool;
		Macro.isLoadingSceneClearPool = true;
		Singleton<AnimatorControllerManager>.p_instance?.Update();
		Singleton<AnimatorControllerManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	public static bool IsStored(long id)
	{
		return Singleton<AnimatorControllerManager>.p_instance.m_dic.ContainsKey(id);
	}

	public static void Store(int markIndex, PreloadAnimatorData preloadData, Action onStoreOver, bool loadAllClip, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, LoadPriority priority = LoadPriority.Low)
	{
		if (preloadData.controllerHash == 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		ReferenceCallback refCallback = ClassManager.Get<ReferenceCallback>();
		refCallback.onCallback = onStoreOver;
		refCallback.AddRef();
		if (preloadData.controllerType == ControllerType.AvatarController)
		{
			_StoreAvatarOne(markIndex, preloadData, () =>
			{
				refCallback.DecRef();
			}, loadAllClip, loadMode, priority);
		}
		else
		{
			_StoreOne(markIndex, preloadData, () =>
			{
				refCallback.DecRef();
			}, loadAllClip, loadMode, priority);
		}
	}

	public static void StoreOne(EntityHandle entityHandle, PreloadAnimatorData data, Action onStoreOneOver, bool loadAllClip = false, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			MJLog.LogError("ModelManager.StoreOne[{0}] EntityHandle is null", data.path, ELogModule.Asset);
		}
		else
		{
			_StoreOne(entityHandle.entity.data.entityId, data, onStoreOneOver, loadAllClip, loadMode);
		}
	}

	public static void AddPriority(long hash, int entityId, StateModeTypeMask modeTypeMask, int overrideTypeId = 0)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(hash, out var value))
		{
			value.AddPriority(entityId, modeTypeMask, overrideTypeId);
		}
	}

	public static void SetPriority(long hash, int entityId, StateModeTypeMask modeTypeMask, int overrideTypeId = 0)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(hash, out var value))
		{
			value.SetPriority(entityId, modeTypeMask, overrideTypeId);
		}
	}

	public static void UnsetPriority(long hash, int entityId, StateModeTypeMask modeTypeMask, int overrideTypeId = 0)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(hash, out var value))
		{
			value.UnsetPriority(entityId, modeTypeMask, overrideTypeId);
		}
	}

	public static void RemovePriority(long hash, int entityId)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(hash, out var value))
		{
			value.RemovePriority(entityId);
		}
	}

	public static ReferenceClipLoadTaskHandle PreloadClip(long hash, string stateName, StatePriority statePriority)
	{
		if (!CanPreload(statePriority))
		{
			return default;
		}
		if (!Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(hash, out var value))
		{
			return default;
		}
		if (value.Status == PreloadComponent.EStoreStatus.Loading)
		{
			return new ReferenceClipLoadTaskHandle(value.GetReferenceClipPreloadTask(0, stateName));
		}
		if (!value.GetUsingLoadTask(stateName, out var loadTask))
		{
			return default;
		}
		ReferenceClipLoadTaskHandle result = new ReferenceClipLoadTaskHandle(loadTask);
		if (loadTask.status == ReferenceClipLoadStatus.UnLoad)
		{
			if (statePriority == StatePriority.Lod0 || statePriority == StatePriority.Lod1)
			{
				loadTask.LoadAsync(GetPriority(statePriority));
				return result;
			}
			AddPriorityBuckets(statePriority, loadTask);
		}
		return result;
	}

	public static ReferenceClipLoadTaskHandle AsyncLoadClip(long hash, string stateName, StatePriority statePriority)
	{
		if (!Singleton<AnimatorControllerManager>.p_instance.m_dic.ContainsKey(hash) || !Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item(hash).GetUsingLoadTask(stateName, out var loadTask))
		{
			return default;
		}
		ReferenceClipLoadTaskHandle result = new ReferenceClipLoadTaskHandle(loadTask);
		if (loadTask.status == ReferenceClipLoadStatus.UnLoad)
		{
			AddPriorityBuckets(statePriority, loadTask);
		}
		return result;
	}

	public static ReferenceClipLoadTaskHandle LoadClipNoBucketsSync(long hash, string stateName, int overrideTypeId)
	{
		if (!Singleton<AnimatorControllerManager>.p_instance.m_dic.ContainsKey(hash) || !Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item(hash).GetUsingLoadTask(stateName, overrideTypeId, out var loadTask))
		{
			return default;
		}
		ReferenceClipLoadTaskHandle result = new ReferenceClipLoadTaskHandle(loadTask);
		if (loadTask.status == ReferenceClipLoadStatus.UnLoad)
		{
			loadTask.LoadSync();
		}
		return result;
	}

	public static ReferenceClipLoadTaskHandle LoadClipNoBucketsAsync(long hash, string stateName, int overrideTypeId, StatePriority statePriority)
	{
		if (!Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(hash, out var value))
		{
			return default;
		}
		if (value.Status == PreloadComponent.EStoreStatus.Loading)
		{
			return new ReferenceClipLoadTaskHandle(value.GetReferenceClipPreloadTask(overrideTypeId, stateName));
		}
		if (!value.GetUsingLoadTask(stateName, overrideTypeId, out var loadTask))
		{
			return default;
		}
		ReferenceClipLoadTaskHandle result = new ReferenceClipLoadTaskHandle(loadTask);
		if (loadTask.status == ReferenceClipLoadStatus.UnLoad)
		{
			if (statePriority != StatePriority.None)
			{
				LoadPriority priority = AssetLoadPriority.GetPriority(Singleton<AnimatorControllerManager>.p_instance.priorityNames[(int)statePriority]);
				loadTask.LoadAsync(priority);
				return result;
			}
			loadTask.LoadAsync();
		}
		return result;
	}

	public static LoadPriority GetPriority(StatePriority statePriority)
	{
		return AssetLoadPriority.GetPriority(Singleton<AnimatorControllerManager>.p_instance.priorityNames[(int)statePriority]);
	}

	public static void EnsureDicEntry(long controllerHash)
	{
		if (controllerHash != 0L && !Singleton<AnimatorControllerManager>.p_instance.m_dic.ContainsKey(controllerHash))
		{
			AnimatorControllerData animatorControllerData = new AnimatorControllerData();
			animatorControllerData.animatorController = null;
			animatorControllerData.Status = PreloadComponent.EStoreStatus.Loading;
			Singleton<AnimatorControllerManager>.p_instance.m_dic.Add(controllerHash, animatorControllerData);
		}
	}

	private static void _StoreOne(int markIndex, PreloadAnimatorData data, Action onStoreOneOver, bool loadAllClip = false, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, LoadPriority priority = LoadPriority.Low)
	{
		if (!Singleton<AnimatorControllerManager>.p_instance.m_dic.ContainsKey(data.controllerHash))
		{
			AnimatorControllerData animatorControllerData = new AnimatorControllerData();
			animatorControllerData.animatorController = null;
			Singleton<AnimatorControllerManager>.p_instance.m_dic.Add(data.controllerHash, animatorControllerData);
		}
		if (data.defaultPriorityData.isActive)
		{
			Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).AddPriority(markIndex, data.defaultPriorityData.modeTypeMask, data.defaultPriorityData.overrideTypeId);
		}
		if (data.overridePriorityData.isActive)
		{
			Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).AddPriority(markIndex, data.overridePriorityData.modeTypeMask, data.overridePriorityData.overrideTypeId);
		}
		if (data.otherStateNames != null && data.otherStateNames.Length != 0)
		{
			Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).AddOtherPriority(markIndex, data.otherStateNames);
		}
		ReferenceCallback refCallback = ClassManager.Get<ReferenceCallback>();
		refCallback.onCallback = onStoreOneOver;
		refCallback.AddRef();
		MarkReference(data.controllerHash, markIndex);
		PreloadComponent.EStoreStatus status = Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).Status;
		if (status == PreloadComponent.EStoreStatus.Success || status == PreloadComponent.EStoreStatus.Failed)
		{
			refCallback.DecRef();
			return;
		}
		Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).OnStoreEnd.TryAdd(markIndex, new EventListHandler());
		Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).OnStoreEnd.get_Item(markIndex).Add(() =>
		{
			refCallback.DecRef();
		});
		if ((status == PreloadComponent.EStoreStatus.Loading || status == PreloadComponent.EStoreStatus.ClipLoading) && Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).handle.IsValid)
		{
			_ = Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).marks.Count;
			return;
		}
		Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).Status = PreloadComponent.EStoreStatus.Loading;
		Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).handle = Singleton<AnimatorControllerManager>.p_instance.loadHandler(data.path, null, Macro.isForceSyncLoadAsset ? ExternalManager.ELoadMode.Sync : loadMode, priority);
		Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).handle.Completed += (AssetHandle handle) =>
		{
			if (Singleton<AnimatorControllerManager>.p_instance.m_dic.ContainsKey(data.controllerHash))
			{
				UnityEngine.Object obj = null;
				obj = ((!Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).handle.ReloadOperation) ? handle.AssetObject : Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).handle.GetAsset<UnityEngine.Object>());
				if (obj == null)
				{
					Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).Status = PreloadComponent.EStoreStatus.Failed;
					if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(data.controllerHash, out var value))
					{
						foreach (KeyValuePair<int, EventListHandler> item in value.OnStoreEnd)
						{
							item.Value.Invoke();
						}
					}
				}
				else
				{
					ReferenceCallback refCallback2 = ClassManager.Get<ReferenceCallback>();
					refCallback2.AddRef();
					refCallback2.onCallback = () =>
					{
						if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(data.controllerHash, out var value2))
						{
							value2.Status = PreloadComponent.EStoreStatus.Success;
							foreach (KeyValuePair<int, EventListHandler> item2 in value2.OnStoreEnd)
							{
								item2.Value.Invoke();
							}
						}
					};
					Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).animatorController = obj as AnimatorController;
					Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).Status = PreloadComponent.EStoreStatus.ClipLoading;
					Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).CollectionLoadTask(() =>
					{
						refCallback2.DecRef();
					}, syncLod0: false, priority);
				}
			}
		};
	}

	private static void _StoreAvatarOne(int markIndex, PreloadAnimatorData data, Action onStoreOneOver, bool loadAllClip = false, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, LoadPriority priority = LoadPriority.Low)
	{
		if (!Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(data.controllerHash, out var value))
		{
			value = new AnimatorControllerData();
			value.animatorController = data.controller;
			value.Status = PreloadComponent.EStoreStatus.ClipLoading;
			Singleton<AnimatorControllerManager>.p_instance.m_dic.Add(data.controllerHash, value);
		}
		if (data.defaultPriorityData.isActive)
		{
			value.AddPriority(markIndex, data.defaultPriorityData.modeTypeMask, data.defaultPriorityData.overrideTypeId);
		}
		if (data.overridePriorityData.isActive)
		{
			value.AddPriority(markIndex, data.overridePriorityData.modeTypeMask, data.overridePriorityData.overrideTypeId);
		}
		if (data.otherStateNames != null && data.otherStateNames.Length != 0)
		{
			value.AddOtherPriority(markIndex, data.otherStateNames);
		}
		MarkReference(data.controllerHash, markIndex);
		ReferenceCallback refCallback = ClassManager.Get<ReferenceCallback>();
		refCallback.onCallback = onStoreOneOver;
		refCallback.AddRef();
		PreloadComponent.EStoreStatus status = Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).Status;
		if (status == PreloadComponent.EStoreStatus.Success || status == PreloadComponent.EStoreStatus.Failed)
		{
			refCallback.DecRef();
			return;
		}
		Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).OnStoreEnd.TryAdd(markIndex, new EventListHandler());
		Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).OnStoreEnd.get_Item(markIndex).Add(() =>
		{
			refCallback.DecRef();
		});
		if ((status == PreloadComponent.EStoreStatus.Loading || status == PreloadComponent.EStoreStatus.ClipLoading) && Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).handle.IsValid)
		{
			_ = Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).marks.Count;
			return;
		}
		ReferenceCallback refCallback2 = ClassManager.Get<ReferenceCallback>();
		refCallback2.AddRef();
		refCallback2.onCallback = () =>
		{
			if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(data.controllerHash, out var value2))
			{
				value2.Status = PreloadComponent.EStoreStatus.Success;
				foreach (KeyValuePair<int, EventListHandler> item in value2.OnStoreEnd)
				{
					item.Value.Invoke();
				}
			}
		};
		Singleton<AnimatorControllerManager>.p_instance.m_dic.get_Item((long)data.controllerHash).CollectionLoadTask(() =>
		{
			refCallback2.DecRef();
		}, syncLod0: false, priority);
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(index, out var value) && !value.marks.Contains(markIndex))
		{
			value.marks.Add(markIndex);
			value.time = Time.time;
		}
	}

	public static void UnmarkReference(long index, int markIndex)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			if (value.marks.Contains(markIndex))
			{
				value.marks.Remove(markIndex);
				value.time = Time.time;
			}
			value.OnStoreEnd.Remove(markIndex);
		}
	}

	public static void ClearClips(long index, int markIndex)
	{
		if (!Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(index, out var value) || !value.marks.Contains(markIndex))
		{
			return;
		}
		foreach (ReferenceClipLoadTask value2 in value.loadTaskReferenceIdDict.Values)
		{
			value2.freeTime = 0f;
			if (value2.refCount > 0)
			{
				value2.freeMark = true;
			}
		}
	}

	public static AnimatorController Get(long controllerHash)
	{
		AnimatorControllerData value = null;
		Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(controllerHash, out value);
		if (value == null)
		{
			return null;
		}
		if (value.animatorController == null && !value.handle.IsValid)
		{
			MJLog.LogError("AnimatorManager 资源正在加载 但是有其他地方在获取 path = {0}", controllerHash, ELogModule.Asset);
		}
		return value.animatorController;
	}

	private int GetMaxLoadGroupCount(int priority)
	{
		int result = m_animationProfile.maxLoadGroupCount.get_Item(priority);
		if (true)
		{
			if (_debugMaxLoadGroupCountRuntime == null)
			{
				_debugMaxLoadGroupCountRuntime = new List<int> { 3, 3, 2, 1, 1 };
			}
			result = _debugMaxLoadGroupCountRuntime.get_Item(priority);
		}
		return result;
	}

	private IEnumerator LoadProcess()
	{
		while (true)
		{
			for (int num = loadingTasks.Count - 1; num >= 0; num--)
			{
				if (loadingTasks.get_Item(num).status == ReferenceClipLoadStatus.Completed)
				{
					loadingTasks.get_Item(num).Release();
					loadingTasks.RemoveAt(num);
				}
				else if (loadingTasks.get_Item(num).status == ReferenceClipLoadStatus.Free)
				{
					loadingTasks.get_Item(num).Release();
					loadingTasks.RemoveAt(num);
				}
			}
			for (int i = 0; i < priorityBuckets.Length; i++)
			{
				LoadPriority priority = GetPriority((StatePriority)i);
				Queue<ReferenceClipLoadTaskHandle> val = priorityBuckets[i];
				int num2 = GetMaxLoadGroupCount(i) - loadingTasks.Count;
				while (num2 > 0 && val.Count > 0)
				{
					ReferenceClipLoadTaskHandle item = val.Dequeue();
					if (!item.isValid)
					{
						continue;
					}
					if (item.loadTask != null && item.loadTask.referenceClip != null)
					{
						priorityExistBuckets[i].Remove(item.loadTask.referenceClip.referenceId);
					}
					if (item.refCount <= 0)
					{
						continue;
					}
					if (item.status == ReferenceClipLoadStatus.UnLoad)
					{
						if (m_animationProfile.useAsyncLoad && !Macro.isForceSyncLoadAsset)
						{
							item.loadTask.LoadAsync(priority);
						}
						else
						{
							item.loadTask.LoadSync();
						}
						loadingTasks.Add(item);
						num2--;
					}
					else
					{
						item.Release();
					}
				}
				if (num2 <= 0)
				{
					break;
				}
			}
			if (priorityBuckets.Length == 0)
			{
				_ = loadingTasks.Count;
			}
			yield return null;
		}
	}

	public static void LoadImmediatelyClip(long controllerHash, long referenceId, int entityId, bool isAsync)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(controllerHash, out var value) && value.GetUsingLoadTask(referenceId, out var loadTask))
		{
			string stateName = loadTask.stateName;
			EntitySampleInfoRecorder.WriteAnim(entityId, stateName, loadTask.overrideTypeId);
			if (loadTask.status == ReferenceClipLoadStatus.UnLoad)
			{
				using (new ProfilerScopeName("LoadImmediatelyClip.UnLoad.LoadSync"))
				{
					if (isAsync)
					{
						loadTask.LoadAsync(LoadPriority.High);
					}
					else
					{
						loadTask.LoadSync();
					}
					return;
				}
			}
			if (!isAsync && loadTask.status == ReferenceClipLoadStatus.Loading)
			{
				using (new ProfilerScopeName("LoadImmediatelyClip.Loading.ReleaseAsyncHandles"))
				{
					loadTask.ReleaseAsyncHandles();
				}
				using (new ProfilerScopeName("LoadImmediatelyClip.Loading.LoadSync"))
				{
					loadTask.LoadSync();
					return;
				}
			}
			if (loadTask.status == ReferenceClipLoadStatus.Completed)
			{
				loadTask.UpdateClipMotion();
			}
			return;
		}
		foreach (AnimatorControllerData value2 in Singleton<AnimatorControllerManager>.p_instance.m_avatarDic.Values)
		{
			if (!value2.GetUsingLoadTask(referenceId, out var loadTask2))
			{
				continue;
			}
			if (loadTask2.status == ReferenceClipLoadStatus.UnLoad)
			{
				if (isAsync)
				{
					loadTask2.LoadAsync(LoadPriority.High);
				}
				else
				{
					loadTask2.LoadSync();
				}
			}
			else if (!isAsync && loadTask2.status == ReferenceClipLoadStatus.Loading)
			{
				loadTask2.ReleaseAsyncHandles();
				loadTask2.LoadSync();
			}
			else if (loadTask2.status == ReferenceClipLoadStatus.Completed)
			{
				loadTask2.UpdateClipMotion();
			}
		}
	}

	public static ReferenceClipLoadTaskHandle LoadClip(long controllerHash, long referenceId)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(controllerHash, out var value) && value.GetUsingLoadTask(referenceId, out var loadTask))
		{
			ReferenceClipLoadTaskHandle result = new ReferenceClipLoadTaskHandle(loadTask);
			if (loadTask.status == ReferenceClipLoadStatus.UnLoad)
			{
				AddPriorityBuckets(StatePriority.Lod2, loadTask);
			}
			return result;
		}
		foreach (AnimatorControllerData value2 in Singleton<AnimatorControllerManager>.p_instance.m_avatarDic.Values)
		{
			if (value2.GetUsingLoadTask(referenceId, out var loadTask2))
			{
				ReferenceClipLoadTaskHandle referenceClipLoadTaskHandle = new ReferenceClipLoadTaskHandle(loadTask2);
				if (loadTask2.status == ReferenceClipLoadStatus.UnLoad)
				{
					Singleton<AnimatorControllerManager>.p_instance.priorityBuckets[2].Enqueue(referenceClipLoadTaskHandle);
					Singleton<AnimatorControllerManager>.p_instance.priorityExistBuckets[2].Add(loadTask2.referenceClip.referenceId);
				}
				return referenceClipLoadTaskHandle;
			}
		}
		return default;
	}

	public static bool CheckClipLoadedAndAsync(AnimatorController controller, ClipMotion clipMotion)
	{
		foreach (AnimatorControllerData value in Singleton<AnimatorControllerManager>.p_instance.m_dic.Values)
		{
			if (value.animatorController == controller)
			{
				if (value.GetUsingLoadTask(clipMotion.referenceClipGroup.referenceId, out var loadTask))
				{
					if (loadTask.status == ReferenceClipLoadStatus.UnLoad)
					{
						loadTask.LoadAsync(LoadPriority.High);
						return false;
					}
					if (loadTask.status == ReferenceClipLoadStatus.Loading)
					{
						return false;
					}
					if (loadTask.status == ReferenceClipLoadStatus.Completed)
					{
						return true;
					}
					break;
				}
				break;
			}
		}
		return false;
	}

	public static void AddLoadTaskBucket(StatePriority statePriority, ReferenceClipLoadTask loadTask, Action callback, bool bCollectAll = false)
	{
		if (!CanPreload(statePriority))
		{
			callback?.Invoke();
			return;
		}
		if (Singleton<AnimatorControllerManager>.p_instance.m_animationProfile.useFrameLoad && statePriority <= StatePriority.Lod3)
		{
			if (Singleton<AnimatorControllerManager>.p_instance.m_animationProfile.priority0Immediate && statePriority == StatePriority.Lod0)
			{
				loadTask.LoadSync();
			}
			else
			{
				loadTask.AddRef();
				AddPriorityBuckets(statePriority, loadTask);
			}
		}
		if (0 == 0)
		{
			callback?.Invoke();
		}
	}

	public static ReferenceClipLoadTask GetLoadTask(ReferenceClip referenceClip, string stateName, List<ClipMotion> clipMotions)
	{
		ReferenceClipLoadTask referenceClipLoadTask = ((Singleton<AnimatorControllerManager>.p_instance.m_reusableTaskPool.Count <= 0) ? new ReferenceClipLoadTask() : Singleton<AnimatorControllerManager>.p_instance.m_reusableTaskPool.Dequeue());
		referenceClipLoadTask.version++;
		referenceClipLoadTask.SetTask(referenceClip, stateName, clipMotions);
		Singleton<AnimatorControllerManager>.p_instance.m_activeTaskPool.Add(referenceClipLoadTask);
		return referenceClipLoadTask;
	}

	public static ReferenceClipLoadTask GetPreloadTask(string stateName, int overrideTypeId)
	{
		ReferenceClipLoadTask referenceClipLoadTask = ((Singleton<AnimatorControllerManager>.p_instance.m_reusableTaskPool.Count <= 0) ? new ReferenceClipLoadTask() : Singleton<AnimatorControllerManager>.p_instance.m_reusableTaskPool.Dequeue());
		referenceClipLoadTask.version++;
		referenceClipLoadTask.SetPreloadTask(stateName, overrideTypeId);
		Singleton<AnimatorControllerManager>.p_instance.m_activeTaskPool.Add(referenceClipLoadTask);
		return referenceClipLoadTask;
	}

	public static ReferenceClipLoadTaskHandle GetLoadTaskHandle(long controllerHash, long referenceId)
	{
		if (Singleton<AnimatorControllerManager>.p_instance.m_dic.TryGetValue(controllerHash, out var value) && value.GetUsingLoadTask(referenceId, out var loadTask))
		{
			return new ReferenceClipLoadTaskHandle(loadTask);
		}
		return default;
	}

	public static void AddPriorityBuckets(StatePriority statePriority, ReferenceClipLoadTask loadTask)
	{
		if (!Singleton<AnimatorControllerManager>.p_instance.priorityExistBuckets[(int)statePriority].Contains(loadTask.referenceClip.referenceId))
		{
			Singleton<AnimatorControllerManager>.p_instance.priorityBuckets[(int)statePriority].Enqueue(new ReferenceClipLoadTaskHandle(loadTask));
			Singleton<AnimatorControllerManager>.p_instance.priorityExistBuckets[(int)statePriority].Add(loadTask.referenceClip.referenceId);
		}
	}

	public static void FreeLoadTask(ReferenceClipLoadTask loadTask)
	{
		Singleton<AnimatorControllerManager>.p_instance.m_activeTaskPool.Remove(loadTask);
		Singleton<AnimatorControllerManager>.p_instance.m_reusableTaskPool.Enqueue(loadTask);
		ReleaseLoadTask(loadTask);
	}

	private static void ReleaseLoadTask(ReferenceClipLoadTask loadTask)
	{
		if (loadTask != null)
		{
			for (int i = 0; i < 5; i++)
			{
				Singleton<AnimatorControllerManager>.p_instance.priorityExistBuckets[i].Remove(loadTask.referenceClip.referenceId);
			}
			loadTask.Free();
			loadTask.version++;
		}
	}

	public static int GetAvatarAnimatorControllerId()
	{
		return Singleton<AnimatorControllerManager>.p_instance.m_avatarControllerNextIndex++;
	}

	public static void AddAvatarAnimatorController(long uuid, AnimatorController animatorController, StateModeTypeMask modeTypeMask, int overrideTypeId = 0, bool isUseLoadTaskPool = true)
	{
		AnimatorControllerData animatorControllerData = new AnimatorControllerData();
		Singleton<AnimatorControllerManager>.p_instance.m_avatarDic.Add(uuid, animatorControllerData);
		animatorControllerData.useLoadTaskPool = isUseLoadTaskPool;
		animatorControllerData.animatorController = animatorController;
		animatorControllerData.AddPriority((int)uuid, modeTypeMask, overrideTypeId);
		animatorControllerData.Status = PreloadComponent.EStoreStatus.Success;
		animatorControllerData.CollectionLoadTask(null, syncLod0: true);
	}

	public static void AddAvatarAnimatorController(long uuid, AnimatorController animatorController, string[] loadStateNames, bool isUseLoadTaskPool = true)
	{
		AnimatorControllerData animatorControllerData = new AnimatorControllerData();
		Singleton<AnimatorControllerManager>.p_instance.m_avatarDic.Add(uuid, animatorControllerData);
		animatorControllerData.useLoadTaskPool = isUseLoadTaskPool;
		animatorControllerData.animatorController = animatorController;
		animatorControllerData.AddOtherPriority(loadStateNames);
		animatorControllerData.Status = PreloadComponent.EStoreStatus.Success;
		animatorControllerData.CollectionLoadTask(null, syncLod0: true);
	}

	public static void RemoveAvatarAnimatorController(long uuid)
	{
		if (Singleton<AnimatorControllerManager>.p_instance != null && Singleton<AnimatorControllerManager>.p_instance.m_avatarDic.ContainsKey(uuid))
		{
			Singleton<AnimatorControllerManager>.p_instance.m_avatarDic.get_Item(uuid).Free();
			Singleton<AnimatorControllerManager>.p_instance.m_avatarDic.Remove(uuid);
		}
	}
}
