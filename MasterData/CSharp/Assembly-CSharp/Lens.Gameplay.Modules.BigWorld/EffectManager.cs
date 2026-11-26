using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldElapse;
using Azur.Perf;
using Gameplay.Modules.BigWorld.Core.Effect;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectManager : Singleton<EffectManager>
{
	public enum EGroupPriority
	{
		INVALID = -1,
		S,
		A,
		B,
		C,
		MAX
	}

	public class Group
	{
		public EGroupPriority priority;

		public int capacity;

		private int usingCount;

		public bool AddRef()
		{
			if (usingCount < capacity)
			{
				usingCount++;
				return true;
			}
			return false;
		}

		public void DelRef()
		{
			usingCount--;
			_ = usingCount;
			_ = 0;
		}

		public int GetRef()
		{
			return usingCount;
		}
	}

	public const string tag = "EffectManager";

	private Group[] m_group = new Group[4];

	private const float s_release_effect_time = 10f;

	private bool m_pause;

	private int m_randomEffectId = 500000000;

	public static EffectGlobalConfigData globalConfig = new EffectGlobalConfigData();

	public static float s_effectCostLimit = float.MaxValue;

	private readonly LiteTimer timer = new LiteTimer();

	private readonly LiteTimer unscaledTimer = new LiteTimer();

	private Dictionary<long, EffectPool> m_effectPools = new Dictionary<long, EffectPool>(256);

	private List<EffectPool.EffectHandle> m_waitFreeStartList = new List<EffectPool.EffectHandle>(36);

	private List<EffectPool.EffectHandle> m_waitFreeEndList = new List<EffectPool.EffectHandle>(36);

	private List<long> m_removeEffectPoolList = new List<long>(16);

	private EffectTag m_hiddenEffectTags;

	private int m_effect_handle = 10000;

	public static Transform parent { get; private set; }

	public static float EffectCost { get; private set; }

	public static int EffectNumS { get; private set; }

	public static int EffectNumA { get; private set; }

	public static int EffectNumB { get; private set; }

	public static int EffectNumC { get; private set; }

	public static bool isHighEffectPerfomance => EffectCost > s_effectCostLimit;

	public static Dictionary<long, EffectPool> dic => Singleton<EffectManager>.p_instance.m_effectPools;

	public int[] GetGroupCapacity()
	{
		int[] array = new int[4];
		if (m_group == null)
		{
			return array;
		}
		for (int i = 0; i < 4; i++)
		{
			array[i] = m_group[i]?.capacity ?? 0;
		}
		return array;
	}

	public void SetGroupCapacity(int[] capacity)
	{
		for (int i = 0; i < 4; i++)
		{
			if (m_group[i] != null)
			{
				m_group[i].capacity = capacity[i];
			}
		}
	}

	private Group GetOrCreateGroup(EGroupPriority priority)
	{
		if (priority < EGroupPriority.S || (int)priority >= m_group.Length)
		{
			return null;
		}
		if (m_group[(int)priority] == null)
		{
			Group obj = new Group();
			obj.priority = priority;
			bool isMobilePlatform = Application.isMobilePlatform;
			switch (obj.priority)
			{
			case EGroupPriority.S:
				obj.capacity = (isMobilePlatform ? 2 : 6);
				break;
			case EGroupPriority.A:
				obj.capacity = (isMobilePlatform ? 5 : 12);
				break;
			case EGroupPriority.B:
				obj.capacity = (isMobilePlatform ? 8 : 20);
				break;
			case EGroupPriority.C:
				obj.capacity = (isMobilePlatform ? 10 : 30);
				break;
			}
			if (!Mathf.Approximately(Macro.EFFECT_OPTPERCENT, 1f))
			{
				Singleton<WorldSceneManager>.Instance.SetEffectGroupCapacity((int)priority, obj.capacity);
				obj.capacity = (int)((float)obj.capacity * Macro.EFFECT_OPTPERCENT);
			}
			m_group[(int)priority] = obj;
		}
		return m_group[(int)priority];
	}

	private static int GetPriorityRef(EGroupPriority priority)
	{
		int result = 0;
		Group orCreateGroup = Singleton<EffectManager>.p_instance.GetOrCreateGroup(priority);
		if (orCreateGroup != null)
		{
			result = orCreateGroup.GetRef();
		}
		return result;
	}

	public static void SetEffectCostLimit(int limit)
	{
		s_effectCostLimit = ((limit <= 0) ? float.MaxValue : ((float)limit));
	}

	public static void InitEffectCostLimit()
	{
		BattleUIAgent battleUIAgent = AzurQualityIDs.BattleUI?.Data;
		if (battleUIAgent != null)
		{
			SetEffectCostLimit(battleUIAgent.EffectScoreCountLimit.Value);
		}
	}

	public override void Initialize(Options options = null)
	{
		parent = new GameObject("[EffectManager]").transform;
		parent.gameObject.SetActive(value: false);
		globalConfig.Reset();
	}

	public static int GetEffectId()
	{
		return GetEffectHandleIndex();
	}

	public override void EnterGame()
	{
		base.EnterGame();
		InitEffectCostLimit();
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.EWorldElapseStateChange, WorldElapseStateChange);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		globalConfig.Reset();
		ClearAll();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.EWorldElapseStateChange, WorldElapseStateChange);
		m_randomEffectId = 500000000;
	}

	public override void Dispose()
	{
		if (parent != null)
		{
			UnityEngine.Object.Destroy(parent.gameObject);
		}
		parent = null;
		Singleton<EffectManager>.p_instance = null;
	}

	public override void Update()
	{
		OnUpdate();
	}

	public void UpdateEveryFrame()
	{
		timer.Update(TimeManager.globalTimeAsDouble);
		unscaledTimer.Update(Time.unscaledTimeAsDouble);
		OnUpdateEveryFrame();
	}

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("EffectManager::LateUpdate"))
		{
			base.LateUpdate();
			OnLateUpdate();
		}
	}

	public void LateUpdateEveryFrame()
	{
		OnLateUpdateEveryFrame();
	}

	public void ManualGC()
	{
		bool isLoadingSceneClearPool = Macro.isLoadingSceneClearPool;
		Macro.isLoadingSceneClearPool = true;
		if (Singleton<EffectManager>.p_instance == null)
		{
			return;
		}
		m_removeEffectPoolList.Clear();
		foreach (KeyValuePair<long, EffectPool> effectPool in m_effectPools)
		{
			EffectPool value = effectPool.Value;
			value.UpdateFreeList();
			if (!value.IsUsing() && value.markList.Count == 0)
			{
				m_removeEffectPoolList.Add(effectPool.Key);
				value.Clear();
			}
		}
		for (int i = 0; i < m_removeEffectPoolList.Count; i++)
		{
			m_effectPools.Remove(m_removeEffectPoolList.get_Item(i));
		}
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	public static void StoreAnimatorTimelineEffect(List<int> indexList, AnimatorStateTimeLineConfigPreloadData config, int markIndex)
	{
		for (int i = 0; i < indexList.Count; i++)
		{
			int index = indexList.get_Item(i);
			TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(config.resourceMap.effects.get_Item(index));
			string vfxPrefab = mediaPack.GetVfxPrefab(0);
			if (!(mediaPack == null) && !string.IsNullOrEmpty(vfxPrefab) && AzurAssets.CheckLocationValid(vfxPrefab))
			{
				int hashCode = vfxPrefab.GetHashCode();
				EGroupPriority priorityByPath = TDEffectPriorityTable.GetPriorityByPath(vfxPrefab);
				EffectStoreData sourceData = new EffectStoreData
				{
					index = hashCode,
					path = vfxPrefab,
					count = 1,
					priority = priorityByPath,
					loadPriority = LoadPriority.Low,
					streamLoadPriority = EStreamLoadPriority.PriorityLow,
					streamLoadSubPriority = EStreamLoadSubPriority.Priority1
				};
				UnpreloadComponent.AddEffectMark(hashCode, markIndex);
				StoreOneByPath(sourceData);
				MarkReference(hashCode, markIndex);
			}
		}
	}

	public static void Store(Dictionary<long, EffectStoreData> list, Action onStoreOver = null, Dictionary<long, int> extraPreloadCounts = null)
	{
		int count = list.Count;
		if (count <= 0)
		{
			onStoreOver?.Invoke();
		}
		Action action = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		bool flag = ResStrategyMgr.memoryLevel == MemoryLevel.ExtremelyHigh;
		foreach (EffectStoreData value2 in list.Values)
		{
			EffectStoreData current = value2;
			int value = 0;
			if (flag && extraPreloadCounts != null && extraPreloadCounts.TryGetValue(current.index, out value) && value > 0)
			{
				long num = (long)current.count + (long)value;
				current.count = (int)((num > int.MaxValue) ? int.MaxValue : num);
			}
			StoreOneByPath(current, (onStoreOver != null) ? action : null);
		}
	}

	public static void StoreOneByPath(EffectStoreData sourceData, Action onStoreHandler = null)
	{
		StoreEffectByPath(sourceData, onStoreHandler);
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<EffectManager>.p_instance.m_effectPools.TryGetValue(index, out var value))
		{
			value.MarkReference(markIndex);
		}
	}

	public static void UnmarkReference(long index, int markIndex)
	{
		if (Singleton<EffectManager>.p_instance.m_effectPools.TryGetValue(index, out var value))
		{
			value.UnmarkReference(markIndex);
		}
	}

	public static void UnloadEffect(long sourceId)
	{
		OnUnLoadEffect(sourceId);
	}

	public static void ClearAll()
	{
		Singleton<EffectManager>.p_instance.m_hiddenEffectTags = EffectTag.None;
		for (int i = 0; i < Singleton<EffectManager>.p_instance.m_waitFreeStartList.Count; i++)
		{
			FreeComplete(Singleton<EffectManager>.p_instance.m_waitFreeStartList.get_Item(i));
		}
		Singleton<EffectManager>.p_instance.m_waitFreeStartList.Clear();
		for (int j = 0; j < Singleton<EffectManager>.p_instance.m_waitFreeEndList.Count; j++)
		{
			FreeComplete(Singleton<EffectManager>.p_instance.m_waitFreeEndList.get_Item(j));
		}
		Singleton<EffectManager>.p_instance.m_waitFreeEndList.Clear();
		foreach (EffectPool value in Singleton<EffectManager>.p_instance.m_effectPools.Values)
		{
			value.Clear();
		}
		Singleton<EffectManager>.p_instance.m_effectPools.Clear();
	}

	private void WorldElapseStateChange(EWorldEvent id, VarList args)
	{
		if (AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.Effect))
		{
			Pause();
		}
		else if (Singleton<EffectManager>.p_instance.m_pause)
		{
			Resume();
		}
	}

	public static void StartStreamLoadImmediate(long index)
	{
		if (Singleton<EffectManager>.p_instance.m_effectPools.TryGetValue(index, out var value))
		{
			value.StartLoad();
		}
	}

	private static void Pause()
	{
		Singleton<EffectManager>.p_instance.m_pause = true;
		OnPause();
	}

	private static void Resume()
	{
		Singleton<EffectManager>.p_instance.m_pause = false;
		OnResume();
	}

	public static List<EffectPool.EffectHandle> GetWaitFreeList()
	{
		return Singleton<EffectManager>.p_instance.m_waitFreeStartList;
	}

	public static int GetUsingCount()
	{
		if (Singleton<EffectManager>.p_instance.m_effectPools == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<long, EffectPool> effectPool in Singleton<EffectManager>.p_instance.m_effectPools)
		{
			num += effectPool.Value.usingList.Count;
			num += effectPool.Value.waitList.Count;
		}
		return num;
	}

	public static int GetFreeCount()
	{
		if (Singleton<EffectManager>.p_instance.m_effectPools == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<long, EffectPool> effectPool in Singleton<EffectManager>.p_instance.m_effectPools)
		{
			num += effectPool.Value.freeList.Count;
		}
		return num;
	}

	public static void SetEffectLowState(bool state)
	{
		foreach (EffectPool value in Singleton<EffectManager>.p_instance.m_effectPools.Values)
		{
			foreach (EffectPool.EffectHandle @using in value.usingList)
			{
				if (@using.IsDone)
				{
					EffectLODTool componentInChildren = @using.effectGo.gameObject.GetComponentInChildren<EffectLODTool>();
					if (state)
					{
						componentInChildren.HidenLow();
					}
					else
					{
						componentInChildren.ShowLow();
					}
				}
			}
		}
	}

	public static void SetEffectMidState(bool state)
	{
		foreach (EffectPool value in Singleton<EffectManager>.p_instance.m_effectPools.Values)
		{
			foreach (EffectPool.EffectHandle @using in value.usingList)
			{
				if (@using.IsDone)
				{
					EffectLODTool componentInChildren = @using.effectGo.gameObject.GetComponentInChildren<EffectLODTool>();
					if (state)
					{
						componentInChildren.HidenMid();
					}
					else
					{
						componentInChildren.ShowMid();
					}
				}
			}
		}
	}

	public static void SetEffectHighState(bool state)
	{
		foreach (EffectPool value in Singleton<EffectManager>.p_instance.m_effectPools.Values)
		{
			foreach (EffectPool.EffectHandle @using in value.usingList)
			{
				if (@using.IsDone)
				{
					EffectLODTool componentInChildren = @using.effectGo.gameObject.GetComponentInChildren<EffectLODTool>();
					if (state)
					{
						componentInChildren.HidenHigh();
					}
					else
					{
						componentInChildren.ShowHigh();
					}
				}
			}
		}
	}

	public static void SetEffectPrefState(bool state)
	{
		foreach (EffectPool value in Singleton<EffectManager>.p_instance.m_effectPools.Values)
		{
			foreach (EffectPool.EffectHandle @using in value.usingList)
			{
				if (@using.IsDone)
				{
					EffectLODTool componentInChildren = @using.effectGo.gameObject.GetComponentInChildren<EffectLODTool>();
					if (state)
					{
						componentInChildren.HidenPref();
					}
					else
					{
						componentInChildren.ShowPref();
					}
				}
			}
		}
	}

	public static IEffect GetDebugExist(long index)
	{
		if (Singleton<EffectManager>.p_instance.m_effectPools.TryGetValue(index, out var value))
		{
			foreach (EffectPool.EffectHandle @using in value.usingList)
			{
				if (@using.IsDone)
				{
					return @using.effectGo;
				}
			}
			foreach (EffectPool.EffectHandle free in value.freeList)
			{
				if (free.IsDone)
				{
					return free.effectGo;
				}
			}
		}
		return null;
	}

	public static void UpdateEffectCost(bool isAdd, float cost, EGroupPriority priority)
	{
		if (isAdd)
		{
			EffectCost += cost;
			switch (priority)
			{
			case EGroupPriority.S:
				EffectNumS++;
				break;
			case EGroupPriority.A:
				EffectNumA++;
				break;
			case EGroupPriority.B:
				EffectNumB++;
				break;
			case EGroupPriority.C:
				EffectNumC++;
				break;
			}
		}
		else
		{
			EffectCost -= cost;
			switch (priority)
			{
			case EGroupPriority.S:
				EffectNumS--;
				break;
			case EGroupPriority.A:
				EffectNumA--;
				break;
			case EGroupPriority.B:
				EffectNumB--;
				break;
			case EGroupPriority.C:
				EffectNumC--;
				break;
			}
		}
	}

	public static void SetEffectShowByTag(EffectTag tags, bool show)
	{
		if (tags == EffectTag.None)
		{
			return;
		}
		EffectTag effectTag = (show ? (Singleton<EffectManager>.p_instance.m_hiddenEffectTags & ~tags) : (Singleton<EffectManager>.p_instance.m_hiddenEffectTags | tags));
		if (effectTag == Singleton<EffectManager>.p_instance.m_hiddenEffectTags)
		{
			return;
		}
		Singleton<EffectManager>.p_instance.m_hiddenEffectTags = effectTag;
		foreach (EffectPool value in Singleton<EffectManager>.p_instance.m_effectPools.Values)
		{
			ApplyEffectShowByTag(value.usingList);
			ApplyEffectShowByTag(value.waitList);
		}
	}

	private static void ApplyEffectShowByTag(List<EffectPool.EffectHandle> effectHandles)
	{
		for (int i = 0; i < effectHandles.Count; i++)
		{
			ApplyEffectShowByTag(effectHandles.get_Item(i));
		}
	}

	internal static void ApplyEffectShowByTag(EffectPool.EffectHandle effectHandle)
	{
		if (effectHandle != null && effectHandle.effectTag != EffectTag.None)
		{
			bool show = (effectHandle.effectTag & Singleton<EffectManager>.p_instance.m_hiddenEffectTags) == 0;
			effectHandle.Agent.SetShow(show, EffectConst.Sign.EffectTag);
		}
	}

	internal static void InitializeEffectTag(EffectPool.EffectHandle effectHandle, EffectTag effectTag)
	{
		effectHandle.SetEffectTag(effectTag);
		if (effectTag != EffectTag.None)
		{
			ApplyEffectShowByTag(effectHandle);
		}
	}

	public static EffectPool.EffectHandleRef GetEffectHandleRef(string effectPath, bool isAsync, Action<IEffect, EffectPool.EffectHandleRef> onComplete, Macro.EffectIgnoreFlag ignore = Macro.EffectIgnoreFlag.None, bool forceLowQuality = false, EffectTag effectTag = EffectTag.None)
	{
		EffectPool orCreateEffectPool = Singleton<EffectManager>.p_instance.GetOrCreateEffectPool(new EffectStoreData
		{
			path = effectPath,
			index = effectPath.GetHashCode(),
			ignoreFlag = ignore
		});
		if (orCreateEffectPool != null)
		{
			EffectPool.EffectHandle effectHandle = orCreateEffectPool.Get(isAsync, onComplete, ignore, 0, forceLowQuality, effectTag);
			if (effectHandle != null)
			{
				return effectHandle.GetHandleRef();
			}
		}
		return EffectPool.EffectHandleRef.s_null;
	}

	public static EffectPool.EffectHandleRef GetEffectHandleRef(string effectPath, int handleIndex, bool isAsync, Action<IEffect, EffectPool.EffectHandleRef> onComplete, Macro.EffectIgnoreFlag ignore = Macro.EffectIgnoreFlag.None, bool forceLowQuality = false, EffectTag effectTag = EffectTag.None, LoadPriority requestPriority = LoadPriority.Low)
	{
		EffectPool orCreateEffectPool = Singleton<EffectManager>.p_instance.GetOrCreateEffectPool(new EffectStoreData
		{
			path = effectPath,
			index = effectPath.GetHashCode(),
			ignoreFlag = ignore,
			loadPriority = requestPriority
		});
		if (orCreateEffectPool != null)
		{
			EffectPool.EffectHandle effectHandle = orCreateEffectPool.Get(isAsync, onComplete, ignore, handleIndex, forceLowQuality, effectTag, requestPriority);
			if (effectHandle != null)
			{
				return effectHandle.GetHandleRef();
			}
		}
		return EffectPool.EffectHandleRef.s_null;
	}

	public static void CancelEffectHandleRef(EffectPool.EffectHandleRef handleRef)
	{
		if (handleRef.IsValid() && Singleton<EffectManager>.p_instance.m_effectPools.TryGetValue(handleRef.effectHandle.effectPath.GetHashCode(), out var value))
		{
			value.Cancel(handleRef.effectHandle);
		}
	}

	public static int GetEffectHandleIndex()
	{
		Singleton<EffectManager>.p_instance.m_effect_handle++;
		if (Singleton<EffectManager>.p_instance.m_effect_handle >= int.MaxValue)
		{
			Singleton<EffectManager>.p_instance.m_effect_handle = 10000;
		}
		return Singleton<EffectManager>.p_instance.m_effect_handle;
	}

	public static void FreeEffectHandleRef(EffectPool.EffectHandleRef effectHandleRef, int freeTime = 0)
	{
		if (!effectHandleRef.IsValid())
		{
			return;
		}
		if (effectHandleRef.effectHandle.state != EffectPool.EffectHandle.EState.Using)
		{
			if (effectHandleRef.effectHandle.state == EffectPool.EffectHandle.EState.FreeStart)
			{
				effectHandleRef.effectHandle.SetFreeTime(0);
			}
			return;
		}
		EffectPool.EffectHandle effectHandle = effectHandleRef.effectHandle;
		if (freeTime > 0)
		{
			FreeStart(effectHandle, freeTime);
		}
		else if (freeTime == 0)
		{
			if (effectHandle.IsDone && effectHandle.effectGo.freeTime > 0)
			{
				ToFree(effectHandle);
			}
			else
			{
				FreeComplete(effectHandle);
			}
		}
		else
		{
			FreeComplete(effectHandle);
		}
	}

	public static void FreeEffectHandleRefImmediately(EffectPool.EffectHandleRef effectHandleRef)
	{
		if (!effectHandleRef.IsValid())
		{
			return;
		}
		if (effectHandleRef.effectHandle.state == EffectPool.EffectHandle.EState.FreeStart)
		{
			if (Singleton<EffectManager>.p_instance.m_waitFreeStartList.Contains(effectHandleRef.effectHandle))
			{
				Singleton<EffectManager>.p_instance.m_waitFreeStartList.Remove(effectHandleRef.effectHandle);
			}
			if (Singleton<EffectManager>.p_instance.m_waitFreeEndList.Contains(effectHandleRef.effectHandle))
			{
				Singleton<EffectManager>.p_instance.m_waitFreeEndList.Remove(effectHandleRef.effectHandle);
			}
		}
		FreeComplete(effectHandleRef.effectHandle);
	}

	public static void ClearAllFreeingEffects()
	{
		if (Singleton<EffectManager>.p_instance != null)
		{
			for (int i = 0; i < Singleton<EffectManager>.p_instance.m_waitFreeStartList.Count; i++)
			{
				FreeComplete(Singleton<EffectManager>.p_instance.m_waitFreeStartList.get_Item(i));
			}
			Singleton<EffectManager>.p_instance.m_waitFreeStartList.Clear();
			for (int j = 0; j < Singleton<EffectManager>.p_instance.m_waitFreeEndList.Count; j++)
			{
				FreeComplete(Singleton<EffectManager>.p_instance.m_waitFreeEndList.get_Item(j));
			}
			Singleton<EffectManager>.p_instance.m_waitFreeEndList.Clear();
		}
	}

	public static void StoreEffectByPath(EffectStoreData sourceData, Action onStoreHandler = null)
	{
		if (Macro.OPEN_MAINCONTROL_BLOCKEFFECT && sourceData.path.Contains("Characters/1"))
		{
			onStoreHandler?.Invoke();
		}
		else if (Macro.OPEN_PET_BLOCKEFFECT && sourceData.path.Contains("Monster/5"))
		{
			onStoreHandler?.Invoke();
		}
		else
		{
			Singleton<EffectManager>.p_instance.GetOrCreateEffectPool(sourceData).StartLoad(onStoreHandler);
		}
	}

	private void OnUpdate()
	{
	}

	private void UpdateWaitFreeStartList()
	{
		for (int i = 0; i < m_waitFreeStartList.Count; i++)
		{
			EffectPool.EffectHandle effectHandle = m_waitFreeStartList.get_Item(i);
			float num = 1f;
			float num2 = 1f;
			if (effectHandle.IsDone)
			{
				num = effectHandle.effectGo.timeScale;
				num2 = (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION ? effectHandle.basePlaySpeed : effectHandle.effectGo.playSpeed);
			}
			float num3 = (effectHandle.ignorePause ? unscaledTimer.deltaTime : timer.deltaTime);
			int freeTime = effectHandle.freeTime - (int)(num3 * num * 1000f * num2);
			effectHandle.SetFreeTime(freeTime);
			if (effectHandle.freeTime <= 0)
			{
				m_waitFreeStartList.Remove(effectHandle);
				if (effectHandle.IsDone && effectHandle.effectGo.freeTime > 0)
				{
					ToFree(effectHandle);
				}
				else
				{
					FreeComplete(effectHandle);
				}
				i--;
			}
		}
	}

	private void UpdateWaitFreeEndList()
	{
		for (int i = 0; i < m_waitFreeEndList.Count; i++)
		{
			EffectPool.EffectHandle effectHandle = m_waitFreeEndList.get_Item(i);
			float num = 1f;
			float num2 = 1f;
			if (effectHandle.IsDone)
			{
				num = effectHandle.effectGo.timeScale;
				num2 = (Macro.EFFECT_AUTO_PLAY_OPTIMIZATION ? effectHandle.basePlaySpeed : effectHandle.effectGo.playSpeed);
			}
			float num3 = (effectHandle.ignorePause ? unscaledTimer.deltaTime : timer.deltaTime);
			int freeTime = effectHandle.freeTime - (int)(num3 * num * 1000f * num2);
			effectHandle.SetFreeTime(freeTime);
			if (effectHandle.freeTime <= 0)
			{
				m_waitFreeEndList.Remove(effectHandle);
				FreeComplete(effectHandle);
				i--;
			}
		}
	}

	private static void OnUnLoadEffect(long sourceId)
	{
		if (Singleton<EffectManager>.p_instance.m_effectPools.TryGetValue(sourceId, out var value) && !value.IsUsing())
		{
			value.UnLoad();
		}
	}

	private static void OnPause()
	{
		foreach (EffectPool value in Singleton<EffectManager>.p_instance.m_effectPools.Values)
		{
			value.Pause();
		}
	}

	private static void OnResume()
	{
		foreach (EffectPool value in Singleton<EffectManager>.p_instance.m_effectPools.Values)
		{
			value.Resume();
		}
		ResumeFreeingEffects();
	}

	private static void ResumeFreeingEffects()
	{
		ResumeWaitFreeList(Singleton<EffectManager>.p_instance.m_waitFreeStartList);
		ResumeWaitFreeList(Singleton<EffectManager>.p_instance.m_waitFreeEndList);
	}

	private static void ResumeWaitFreeList(List<EffectPool.EffectHandle> waitFreeList)
	{
		for (int i = 0; i < waitFreeList.Count; i++)
		{
			EffectPool.EffectHandle effectHandle = waitFreeList.get_Item(i);
			if (effectHandle.IsDone && effectHandle.effectGo != null && !effectHandle.ignorePause)
			{
				effectHandle.Agent.SetPause(pause: false, EffectConst.Sign.EffectManager);
				effectHandle.Agent.SetPause(pause: false, EffectConst.Sign.EffectSystem);
				effectHandle.effectGo.ResumeManualPlayback();
			}
		}
	}

	private void OnUpdateEveryFrame()
	{
		UpdateWaitFreeStartList();
		UpdateWaitFreeEndList();
		foreach (KeyValuePair<long, EffectPool> effectPool in m_effectPools)
		{
			effectPool.Value.Update(timer.deltaTime);
		}
	}

	private void OnLateUpdate()
	{
		if (m_pause || Singleton<EffectManager>.p_instance == null)
		{
			return;
		}
		m_removeEffectPoolList.Clear();
		foreach (KeyValuePair<long, EffectPool> effectPool in m_effectPools)
		{
			EffectPool value = effectPool.Value;
			value.UpdateFreeList();
			if (value.IsFree())
			{
				m_removeEffectPoolList.Add(effectPool.Key);
				value.Clear();
			}
		}
		for (int i = 0; i < m_removeEffectPoolList.Count; i++)
		{
			m_effectPools.Remove(m_removeEffectPoolList.get_Item(i));
		}
	}

	private void OnLateUpdateEveryFrame()
	{
		foreach (EffectPool value in m_effectPools.Values)
		{
			value.LateUpdate();
		}
	}

	private static void FreeStart(EffectPool.EffectHandle effectHandle, int freeTime)
	{
		effectHandle.SetFree(EffectPool.EffectHandle.EState.FreeStart);
		if (effectHandle.IsDone)
		{
			effectHandle.SetBasePlaySpeed(effectHandle.effectGo.playSpeed);
		}
		effectHandle.SetFreeTime(freeTime);
		effectHandle.SetStartFreeTime(TimeManager.globalTime);
		Singleton<EffectManager>.p_instance.m_waitFreeStartList.Add(effectHandle);
		EffectLifecycleRecorder.OnFreeStart(effectHandle.handleIndex);
	}

	private static void ToFree(EffectPool.EffectHandle effectHandle)
	{
		IEffect effectGo = effectHandle.effectGo;
		effectHandle.SetFree(EffectPool.EffectHandle.EState.FreeStart);
		if (effectHandle.IsDone)
		{
			effectHandle.SetBasePlaySpeed(effectGo.playSpeed);
		}
		effectGo.ToFree();
		effectHandle.SetFreeTime(effectGo.freeTime);
		effectHandle.SetEndFreeTime(TimeManager.globalTime);
		Singleton<EffectManager>.p_instance.m_waitFreeEndList.Add(effectHandle);
		EffectLifecycleRecorder.OnToFree(effectHandle.handleIndex);
	}

	private static void FreeComplete(EffectPool.EffectHandle effectHandle)
	{
		if (!Singleton<EffectManager>.p_instance.m_effectPools.TryGetValue(effectHandle.effectPath.GetHashCode(), out var value))
		{
			return;
		}
		if (effectHandle.isDestroyed)
		{
			if (effectHandle.isUsing)
			{
				UpdateEffectCost(isAdd: false, effectHandle.effectCost, effectHandle.groupPriority);
			}
			value.Free(effectHandle);
			return;
		}
		effectHandle.SetFree(EffectPool.EffectHandle.EState.Free);
		if (effectHandle.IsDone)
		{
			try
			{
				effectHandle.effectGo.OnFree();
			}
			catch (Exception arg)
			{
				MJLog.LogError("IEffect.OnFree error: {0} err={1}", effectHandle.effectPath, arg, ELogModule.Effect);
			}
			effectHandle.effectGo.transform.SetParent(parent);
			GameObject gameObject = effectHandle.effectGo.gameObject;
			if (gameObject != null && !gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
		}
		EffectLifecycleRecorder.OnFreeComplete(effectHandle.handleIndex);
		value.Free(effectHandle);
	}

	private static int GetScaledPreloadCount(int rawCount)
	{
		double val = Math.Ceiling((double)rawCount * (double)ResStrategyMgr.effect.PreloadPercent / 100.0);
		return (int)Math.Min(2147483647.0, Math.Max(0.0, val));
	}

	public static Group TryGetOrCreateGroup(EGroupPriority priority)
	{
		return Singleton<EffectManager>.p_instance.GetOrCreateGroup(priority);
	}

	private EffectPool GetOrCreateEffectPool(EffectStoreData storeData)
	{
		string path = storeData.path;
		if (Macro.OPEN_BLOCKEFFECTGET && !ACF.HasFlag((int)storeData.ignoreFlag, 4) && !ACF.HasFlag((int)storeData.ignoreFlag, 8) && !ACF.HasFlag((int)storeData.ignoreFlag, 16))
		{
			return null;
		}
		if (Macro.OPEN_MAINCONTROL_BLOCKEFFECT && path.Contains("Characters/1"))
		{
			return null;
		}
		if (Macro.OPEN_PET_BLOCKEFFECT && path.Contains("Monster/5"))
		{
			return null;
		}
		int hashCode = path.GetHashCode();
		int scaledPreloadCount = GetScaledPreloadCount(storeData.count);
		if (m_effectPools.TryGetValue(hashCode, out var value))
		{
			return value;
		}
		EGroupPriority priorityByPath = TDEffectPriorityTable.GetPriorityByPath(path);
		float costByPath = TDEffectPriorityTable.GetCostByPath(path);
		value = new EffectPool();
		value.SetPoolIndex(hashCode);
		value.SetEffectPath(path);
		value.SetGroupPriority(priorityByPath);
		value.SetEffectCost(costByPath);
		value.SetEffectStoreData(storeData);
		value.SetPreloadCount(scaledPreloadCount);
		value.SetLoadPriority(storeData.loadPriority);
		value.Initialize();
		m_effectPools.Add(hashCode, value);
		return value;
	}
}
