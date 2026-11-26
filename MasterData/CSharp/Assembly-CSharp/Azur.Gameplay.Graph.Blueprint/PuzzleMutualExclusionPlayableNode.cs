using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.ScreenUI;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("祭火之坛玩法", 0)]
[Category("世界/玩法")]
[Description("祭火之坛玩法")]
public class PuzzleMutualExclusionPlayableNode : WorldFlowNode
{
	private enum EPendingStartAction
	{
		None,
		InteractClick,
		CompleteIfReady
	}

	[Name("关联开关数量", 0)]
	public BBParameter<int> m_ValueMutualExclusionCount;

	[Name("关联开关子对象id List", 0)]
	public BBParameter<List<int>> m_ValueMutualExclusions;

	[Name("转换前-关联开关互斥参数Str", 0)]
	public BBParameter<string> m_ValueMutualExclusion;

	[Name("转换后-默认激活的的index参数Str", 0)]
	public BBParameter<string> m_DefaultActiveIndexStr;

	[Name("转换后-关联开关互斥参数", 0)]
	public BBParameter<Dictionary<int, List<int>>> m_MutualExclusionDict;

	[Name("转换后-关联开关已激活参数Dict", 0)]
	public BBParameter<Dictionary<string, int>> m_DefaultActiveIndexDict;

	[Name("关联开关已激活参数Dict(运行时)", 0)]
	public BBParameter<Dictionary<string, int>> m_CurCompleteStateDict;

	[Name("奖励子模块Index(-1=使用开关数量)", 0)]
	public BBParameter<int> m_RewardSubModuleIndex;

	[Name("奖励HUD配表Id(<=0则不显示)", 0)]
	public BBParameter<int> m_RewardTipConfigId;

	[Name("奖励HUD显示时长", 0)]
	public BBParameter<float> m_RewardTipDuration;

	[Name("交互配置Id(<=0则不注册交互，默认108与原子蓝图一致)", 0)]
	public BBParameter<int> m_InteractConfigId = 108;

	[Name("交互按钮文本Key List(可选)", 0)]
	public BBParameter<List<string>> m_InteractBtnNameList;

	private ValueInput<InteractData> m_CustomInteractData;

	private ValueInput<List<List<List<string>>>> m_InteractOverrideParamsPerIndex;

	[Name("注册时显示交互", 0)]
	public BBParameter<bool> m_InteractShowOnRegister = true;

	[Name("完成时隐藏交互", 0)]
	public BBParameter<bool> m_InteractHideOnComplete = true;

	[Name("完成时移除交互", 0)]
	public BBParameter<bool> m_InteractRemoveOnComplete;

	[Name("点击后移除交互", 0)]
	public BBParameter<bool> m_InteractRemoveAfterClick;

	[Name("玩法标识HUD配表Id(<=0则不显示)", 0)]
	public BBParameter<int> m_PlayableIndicatorConfigId;

	[Name("玩法标识HUD显示时长", 0)]
	public BBParameter<float> m_PlayableIndicatorDuration;

	[Name("玩法标识HUD类型(WorldHud=原ShowHud节点)", 0)]
	public BBParameter<bool> m_PlayableIndicatorUseWorldHud;

	[Name("完成时隐藏玩法标识", 0)]
	public BBParameter<bool> m_PlayableIndicatorHideOnComplete = true;

	private ValueInput<int> m_PlayableIndicatorOwnerIndex;

	[Name("领取过的分步奖励步数", 0)]
	[BlackboardOnly]
	public BBParameter<List<int>> obtainedStepRewardSteps;

	private ValueInput<string> m_PuzzleTimelineNameShow;

	private ValueInput<string> m_PuzzleTimelineNameHide;

	private ValueInput<float> m_PuzzleTimelineStartNormalizedTime;

	private ValueInput<float> m_PuzzleTimelineShowDelayTime;

	private ValueInput<float> m_PuzzleTimelineHideDelayTime;

	private ValueInput<bool> m_PuzzleTimelineIgnoreWorldPause;

	private readonly Dictionary<int, (int timerId, bool ignoreWorldPause)> m_PendingTimelineDelayTimerByIndex = new Dictionary<int, (int, bool)>();

	private readonly Dictionary<int, (bool ignoreWorldPause, int refCount)> m_PendingTimelineDelayTimerRefCount = new Dictionary<int, (bool, int)>();

	private bool m_IsInteractLockedByTimelineDelay;

	private int m_InteractLockReleaseTimerId;

	private bool m_InteractLockReleaseIgnoreWorldPause;

	private bool m_IsInteractLockedByDuration;

	[Name("火属性受击仅改自身(宠物解密)", 0)]
	public BBParameter<bool> m_EnableFireDamageSelfOnly = true;

	private ValueInput<EEntityType> m_FireDamageAttackerEntityType;

	private ValueInput<List<string>> m_Tags;

	private List<int> m_PlayableObjectIds = new List<int>();

	private readonly List<int> m_RegInteractSids = new List<int>();

	private readonly Dictionary<int, int> m_PlayableIdToInteractSId = new Dictionary<int, int>();

	private readonly Dictionary<int, Action<DamageRecord>> m_FireDamageListenersByIndex = new Dictionary<int, Action<DamageRecord>>();

	private readonly Dictionary<int, (bool isShow, bool seekToEndOnly)> m_PendingTimelinePlayByIndex = new Dictionary<int, (bool, bool)>();

	private readonly HashSet<int> m_FinishedLitTimelinePlayedIndices = new HashSet<int>();

	private readonly HashSet<int> m_FinishedLitTimelinePendingIndices = new HashSet<int>();

	private readonly Dictionary<int, string> m_IndexKeyCache = new Dictionary<int, string>();

	private readonly Dictionary<int, int> _defaultStateTimelineVersions = new Dictionary<int, int>();

	private static readonly HashSet<ulong> s_FirePuzzleConsumedUniqueIds = new HashSet<ulong>();

	private static readonly object s_FirePuzzleConsumedLock = new object();

	private const float s_FirePuzzleConsumedRemoveDelay = 2f;

	private readonly List<PlayableObject> m_PendingEntityCreated = new List<PlayableObject>();

	private readonly HashSet<int> m_PlayableIndicatorShownEntityIds = new HashSet<int>();

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_Complete;

	private PlayableUnit m_PlayableUnit;

	private bool m_IsWaitingPlayableStart;

	private EPendingStartAction m_PendingStartAction;

	private int m_PendingStartIndex;

	private bool m_PendingCompleteAfterStart;

	private int m_DeferredCompleteTimerId;

	private readonly HashSet<int> m_PendingFireLitIndices = new HashSet<int>();

	private readonly List<int> m_PendingFireFlushChangedIndices = new List<int>();

	private bool m_HasCompleted;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_Complete = AddFlowOutput("条件达成");
		m_Tags = AddValueInput<List<string>>("TagList");
		m_CustomInteractData = AddValueInput<InteractData>("自定义交互数据");
		m_InteractOverrideParamsPerIndex = AddValueInput<List<List<List<string>>>>("交互参数(按子对象索引)");
		m_PlayableIndicatorOwnerIndex = AddValueInput<int>("祭坛显示Hud的Index");
		m_PuzzleTimelineNameShow = AddValueInput<string>("PuzzleTimeline名称(Show-火熄灭→点燃)").SetDefaultAndSerializedValue("[Playable0]");
		m_PuzzleTimelineNameHide = AddValueInput<string>("PuzzleTimeline名称(Hide-火燃烧→熄灭)").SetDefaultAndSerializedValue("[Playable0]");
		m_PuzzleTimelineStartNormalizedTime = AddValueInput<float>("PuzzleTimeline起始时间比例");
		m_PuzzleTimelineShowDelayTime = AddValueInput<float>("(Show-火熄灭→点燃)Delay时间").SetDefaultAndSerializedValue(0f);
		m_PuzzleTimelineHideDelayTime = AddValueInput<float>("(Hide-火燃烧→熄灭)Delay时间").SetDefaultAndSerializedValue(0f);
		m_PuzzleTimelineIgnoreWorldPause = AddValueInput<bool>("Timeline延迟是否无视时停").SetDefaultAndSerializedValue(v: false);
		m_FireDamageAttackerEntityType = AddValueInput<EEntityType>("火属性受击-攻击者EntityType").SetDefaultAndSerializedValue(EEntityType.Pet);
		AddValueOutput("IndexListCount", () => (m_ValueMutualExclusionCount == null) ? ((m_PlayableObjectIds != null) ? m_PlayableObjectIds.Count : 0) : m_ValueMutualExclusionCount.value);
	}

	private void OnFlowInput(Flow flow)
	{
		EnsureRuntimeCollections();
		CreatePlayableObjectEntitiesWithTag();
		if (!GetPlayableUnitFinish())
		{
			ParseMutualExclusionData();
			ParseDefaultActiveIndexStr();
			SyncCurCompleteStateFromDefault();
			SyncAllCustomDataIntFromState();
			PlayShowTimelineForActiveStates();
		}
		else
		{
			SyncFinishedStateAsAllLit();
			PrepareFinishedLitTimelinePlaybackOnce();
		}
		m_FlowOutput.Call(flow);
	}

	protected override void OnStop()
	{
		UnsubscribeAllPlayableEntityCreated();
		ClearAllRegisteredInteracts();
		m_PendingTimelinePlayByIndex.Clear();
		m_FinishedLitTimelinePlayedIndices.Clear();
		m_FinishedLitTimelinePendingIndices.Clear();
		StopAllPendingTimelineDelayTimers();
		StopInteractLockReleaseTimer();
		m_IsInteractLockedByDuration = false;
		m_IsInteractLockedByTimelineDelay = false;
		m_PlayableIndicatorShownEntityIds.Clear();
		UnregisterPlayableStartCallback();
		m_IsWaitingPlayableStart = false;
		m_PendingStartAction = EPendingStartAction.None;
		m_PendingCompleteAfterStart = false;
		StopDeferredCompleteTimer();
		m_PendingFireLitIndices.Clear();
		m_PendingFireFlushChangedIndices.Clear();
		foreach (int item in _defaultStateTimelineVersions.Keys.ToList())
		{
			InvalidateDefaultStateTimeline(item);
		}
		base.OnStop();
	}

	private void EnsureRuntimeCollections()
	{
		if (m_DefaultActiveIndexDict != null && m_DefaultActiveIndexDict.value == null)
		{
			m_DefaultActiveIndexDict.value = new Dictionary<string, int>();
		}
		if (m_CurCompleteStateDict != null && m_CurCompleteStateDict.value == null)
		{
			m_CurCompleteStateDict.value = new Dictionary<string, int>();
		}
		if (m_MutualExclusionDict != null && m_MutualExclusionDict.value == null)
		{
			m_MutualExclusionDict.value = new Dictionary<int, List<int>>();
		}
		if (m_ValueMutualExclusions != null && m_ValueMutualExclusions.value == null)
		{
			m_ValueMutualExclusions.value = new List<int>();
		}
	}

	private string GetIndexKey(int index)
	{
		if (!m_IndexKeyCache.TryGetValue(index, out var value))
		{
			value = index.ToString();
			m_IndexKeyCache.set_Item(index, value);
		}
		return value;
	}

	private bool TryConfigIndexToListIndex(int configIndex, out int listIndex)
	{
		listIndex = -1;
		if (m_PlayableObjectIds == null || m_PlayableObjectIds.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < m_PlayableObjectIds.Count; i++)
		{
			if (m_PlayableObjectIds.get_Item(i) == configIndex)
			{
				listIndex = i;
				return true;
			}
		}
		return false;
	}

	private void StopAllPendingTimelineDelayTimers()
	{
		foreach (KeyValuePair<int, (bool, int)> item in m_PendingTimelineDelayTimerRefCount)
		{
			int key = item.Key;
			if (item.Value.Item1)
			{
				TimerMgr.instance.Stop(key);
			}
			else
			{
				AzurWorld.Instance.worldTimer.Stop(key);
			}
		}
		m_PendingTimelineDelayTimerRefCount.Clear();
		m_PendingTimelineDelayTimerByIndex.Clear();
		UpdateInteractLockByPendingTimeline();
	}

	private void AddPendingTimelineDelayTimerRef(int timerId, bool ignoreWorldPause)
	{
		if (timerId != 0)
		{
			if (m_PendingTimelineDelayTimerRefCount.TryGetValue(timerId, out (bool, int) value))
			{
				m_PendingTimelineDelayTimerRefCount.set_Item(timerId, (value.Item1, value.Item2 + 1));
			}
			else
			{
				m_PendingTimelineDelayTimerRefCount.set_Item(timerId, (ignoreWorldPause, 1));
			}
		}
	}

	private void ReleasePendingTimelineDelayTimerRef(int timerId, bool stopTimerIfNoRef)
	{
		if (timerId == 0 || !m_PendingTimelineDelayTimerRefCount.TryGetValue(timerId, out (bool, int) value))
		{
			return;
		}
		int num = value.Item2 - 1;
		if (num > 0)
		{
			m_PendingTimelineDelayTimerRefCount.set_Item(timerId, (value.Item1, num));
			return;
		}
		m_PendingTimelineDelayTimerRefCount.Remove(timerId);
		if (stopTimerIfNoRef)
		{
			if (value.Item1)
			{
				TimerMgr.instance.Stop(timerId);
			}
			else
			{
				AzurWorld.Instance.worldTimer.Stop(timerId);
			}
		}
	}

	private void StopInteractLockReleaseTimer()
	{
		if (m_InteractLockReleaseTimerId != 0)
		{
			if (m_InteractLockReleaseIgnoreWorldPause)
			{
				TimerMgr.instance.Stop(m_InteractLockReleaseTimerId);
			}
			else
			{
				AzurWorld.Instance.worldTimer.Stop(m_InteractLockReleaseTimerId);
			}
			m_InteractLockReleaseTimerId = 0;
		}
	}

	private void StartInteractLockByDelay(float maxDelay)
	{
		float interval = Mathf.Max(0f, maxDelay) + 1f;
		bool flag = m_PuzzleTimelineIgnoreWorldPause != null && m_PuzzleTimelineIgnoreWorldPause.value;
		m_IsInteractLockedByDuration = true;
		StopInteractLockReleaseTimer();
		if (flag)
		{
			m_InteractLockReleaseTimerId = TimerMgr.instance.Once((float _) =>
			{
				m_InteractLockReleaseTimerId = 0;
				m_IsInteractLockedByDuration = false;
				UpdateInteractLockByPendingTimeline();
			}, interval);
		}
		else
		{
			m_InteractLockReleaseTimerId = AzurWorld.Instance.worldTimer.Once((float _) =>
			{
				m_InteractLockReleaseTimerId = 0;
				m_IsInteractLockedByDuration = false;
				UpdateInteractLockByPendingTimeline();
			}, interval);
		}
		m_InteractLockReleaseIgnoreWorldPause = flag;
		UpdateInteractLockByPendingTimeline();
	}

	private void StopPendingTimelineDelayTimerByIndex(int index)
	{
		if (m_PendingTimelineDelayTimerByIndex.TryGetValue(index, out (int, bool) value))
		{
			m_PendingTimelineDelayTimerByIndex.Remove(index);
			ReleasePendingTimelineDelayTimerRef(value.Item1, stopTimerIfNoRef: true);
			UpdateInteractLockByPendingTimeline();
		}
	}

	private void ReplacePendingTimelineDelayTimerBinding(int index, int timerId, bool ignoreWorldPause)
	{
		if (m_PendingTimelineDelayTimerByIndex.TryGetValue(index, out (int, bool) value))
		{
			m_PendingTimelineDelayTimerByIndex.Remove(index);
			ReleasePendingTimelineDelayTimerRef(value.Item1, stopTimerIfNoRef: true);
		}
		m_PendingTimelineDelayTimerByIndex.set_Item(index, (timerId, ignoreWorldPause));
		AddPendingTimelineDelayTimerRef(timerId, ignoreWorldPause);
	}

	private void ClearPendingTimelineDelayTimerBinding(int index, int timerId, bool stopTimerIfNoRef)
	{
		if (m_PendingTimelineDelayTimerByIndex.TryGetValue(index, out (int, bool) value) && value.Item1 == timerId)
		{
			m_PendingTimelineDelayTimerByIndex.Remove(index);
			ReleasePendingTimelineDelayTimerRef(timerId, stopTimerIfNoRef);
		}
	}

	private void RegisterPendingTimelineDelayTimerByIndex(int index, int timerId, bool ignoreWorldPause)
	{
		ReplacePendingTimelineDelayTimerBinding(index, timerId, ignoreWorldPause);
		UpdateInteractLockByPendingTimeline();
	}

	private void RegisterPendingTimelineDelayTimerForIndices(List<int> indices, int timerId, bool ignoreWorldPause)
	{
		if (indices == null || indices.Count == 0)
		{
			return;
		}
		foreach (int index in indices)
		{
			ReplacePendingTimelineDelayTimerBinding(index, timerId, ignoreWorldPause);
		}
		UpdateInteractLockByPendingTimeline();
	}

	private void ClearPendingTimelineDelayTimerByIndex(int index, int timerId)
	{
		ClearPendingTimelineDelayTimerBinding(index, timerId, stopTimerIfNoRef: false);
		UpdateInteractLockByPendingTimeline();
	}

	private void ClearPendingTimelineDelayTimerByIndices(List<int> indices, int timerId)
	{
		if (indices != null)
		{
			foreach (int index in indices)
			{
				ClearPendingTimelineDelayTimerBinding(index, timerId, stopTimerIfNoRef: false);
			}
		}
		UpdateInteractLockByPendingTimeline();
	}

	private void UpdateInteractLockByPendingTimeline()
	{
		bool flag = m_PendingTimelineDelayTimerByIndex.Count > 0 || m_IsInteractLockedByDuration;
		if (m_IsInteractLockedByTimelineDelay != flag)
		{
			m_IsInteractLockedByTimelineDelay = flag;
			if (m_HasCompleted)
			{
				SetAllRegisteredInteractsVisible(visible: false);
				return;
			}
			bool flag2 = m_InteractShowOnRegister == null || m_InteractShowOnRegister.value;
			SetAllRegisteredInteractsVisible(!flag && flag2);
		}
	}

	private void SetAllRegisteredInteractsVisible(bool visible)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || m_PlayableObjectIds == null)
		{
			return;
		}
		for (int i = 0; i < m_PlayableObjectIds.Count; i++)
		{
			if (m_PlayableIdToInteractSId.ContainsKey(i))
			{
				EntityHandle entityHandle = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(i))?.entityHandle;
				if (entityHandle != null && entityHandle.entity != null)
				{
					AzurWorld.InteractMgr.TrySetWorldInteractComponentVisible(entityHandle, visible);
				}
			}
		}
	}

	private bool CheckAllIndicesComplete()
	{
		Dictionary<string, int> dictionary = m_CurCompleteStateDict?.value;
		if (dictionary == null)
		{
			return false;
		}
		int num = ((m_ValueMutualExclusionCount != null) ? m_ValueMutualExclusionCount.value : (m_PlayableObjectIds?.Count ?? 0));
		if (num <= 0)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (!dictionary.TryGetValue(GetIndexKey(i), out var value) || value != 1)
			{
				return false;
			}
		}
		return true;
	}

	private void TryCompleteIfReady(Flow flow, bool useGivenFlow)
	{
		if (m_HasCompleted || !CheckAllIndicesComplete() || m_PendingTimelineDelayTimerByIndex.Count > 0)
		{
			return;
		}
		PlayableUnit curPlayableUnit = GetCurPlayableUnit();
		if (curPlayableUnit != null && !AzurWorld.PlayableUnitMgr.IsPlayableRunning(curPlayableUnit.id))
		{
			m_PendingCompleteAfterStart = true;
			if (!m_IsWaitingPlayableStart)
			{
				EnsurePlayableUnitRunning(EPendingStartAction.CompleteIfReady, -1);
			}
		}
		else
		{
			m_HasCompleted = true;
			HideOrRemoveInteractsAndIndicatorOnComplete();
			InvokeCompleteFlowDeferred();
		}
	}

	private void StopDeferredCompleteTimer()
	{
		if (m_DeferredCompleteTimerId != 0)
		{
			TimerMgr.instance.Stop(m_DeferredCompleteTimerId);
			m_DeferredCompleteTimerId = 0;
		}
	}

	private void InvokeCompleteFlowDeferred()
	{
		if (m_DeferredCompleteTimerId != 0)
		{
			return;
		}
		m_DeferredCompleteTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_DeferredCompleteTimerId = 0;
			if (m_HasCompleted)
			{
				m_Complete.Call(Flow.New);
			}
		}, 0f);
	}

	private void SyncCurCompleteStateFromDefault()
	{
		if (m_DefaultActiveIndexDict != null && m_DefaultActiveIndexDict.value != null && m_CurCompleteStateDict != null)
		{
			if (m_CurCompleteStateDict.value == null)
			{
				m_CurCompleteStateDict.value = new Dictionary<string, int>();
			}
			if (m_CurCompleteStateDict.value.Count <= 0)
			{
				m_CurCompleteStateDict.value = new Dictionary<string, int>(m_DefaultActiveIndexDict.value);
			}
		}
	}

	private void SyncFinishedStateAsAllLit()
	{
		if (m_CurCompleteStateDict == null)
		{
			return;
		}
		if (m_CurCompleteStateDict.value == null)
		{
			m_CurCompleteStateDict.value = new Dictionary<string, int>();
		}
		if (m_PlayableObjectIds != null && m_PlayableObjectIds.Count > 0)
		{
			for (int i = 0; i < m_PlayableObjectIds.Count; i++)
			{
				m_CurCompleteStateDict.value.set_Item(GetIndexKey(i), 1);
			}
			SyncAllCustomDataIntFromState();
		}
	}

	private void PrepareFinishedLitTimelinePlaybackOnce()
	{
		if (GetPlayableUnitFinish() && m_PlayableObjectIds != null && m_PlayableObjectIds.Count > 0)
		{
			for (int i = 0; i < m_PlayableObjectIds.Count; i++)
			{
				TryPlayFinishedLitTimelineOnce(i, "FinishedOnFlowInput");
			}
		}
	}

	private void TryPlayFinishedLitTimelineOnce(int index, string source)
	{
		if (m_FinishedLitTimelinePlayedIndices.Contains(index) || m_PlayableObjectIds == null || index < 0 || index >= m_PlayableObjectIds.Count)
		{
			return;
		}
		ValueInput<string> puzzleTimelineNameShow = m_PuzzleTimelineNameShow;
		if (puzzleTimelineNameShow == null || string.IsNullOrEmpty(puzzleTimelineNameShow.value))
		{
			return;
		}
		if (!((PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _)?.FindPlayableObject(m_PlayableObjectIds.get_Item(index)))?.entityHandle?.entity is WorldEntity worldEntity))
		{
			m_FinishedLitTimelinePendingIndices.Add(index);
			return;
		}
		if (!worldEntity.worldData.TimelineBehavior)
		{
			worldEntity.AddSystem(ClassManager.Get<WorldTimelineSystem>());
		}
		WorldTimelineHandler timelineHandler = worldEntity.worldData.TimelineBehavior.GetTimelineHandler(puzzleTimelineNameShow.value);
		if (timelineHandler == null)
		{
			m_FinishedLitTimelinePendingIndices.Add(index);
			return;
		}
		m_FinishedLitTimelinePendingIndices.Remove(index);
		m_FinishedLitTimelinePlayedIndices.Add(index);
		worldEntity.MarkManualSystemDirty<WorldTimelineSystem>(resetTime: true);
		timelineHandler.SetTimeEndBySecond(0f);
		timelineHandler.SetTimeBySecond(0f);
		timelineHandler.CancleTimelineEvent();
		timelineHandler.SetTimeByRatio(0f);
		timelineHandler.SetSpeed(1f);
		timelineHandler.Play();
	}

	private void PlayShowTimelineForActiveStates()
	{
		if (m_CurCompleteStateDict?.value == null || m_PlayableObjectIds == null || m_PlayableObjectIds.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < m_PlayableObjectIds.Count; i++)
		{
			if (m_CurCompleteStateDict.value.TryGetValue(GetIndexKey(i), out var value) && value == 1)
			{
				TryPlayPuzzleTimeline(i, isShow: true, seekToEndOnly: true);
			}
			else
			{
				ApplyHideTimelineToOffState(i);
			}
		}
	}

	private void ApplyHideTimelineToOffState(int index)
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || m_PlayableObjectIds == null || index < 0 || index >= m_PlayableObjectIds.Count)
		{
			return;
		}
		PlayableObject playableObject2 = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(index));
		if (playableObject2?.entityHandle?.entity == null)
		{
			m_PendingTimelinePlayByIndex.set_Item(index, (false, true));
		}
		else
		{
			if (!(playableObject2.entityHandle.entity is WorldEntity worldEntity))
			{
				return;
			}
			if (!worldEntity.worldData.TimelineBehavior)
			{
				worldEntity.AddSystem(ClassManager.Get<WorldTimelineSystem>());
			}
			ValueInput<string> puzzleTimelineNameHide = m_PuzzleTimelineNameHide;
			if (puzzleTimelineNameHide != null && !string.IsNullOrEmpty(puzzleTimelineNameHide.value))
			{
				WorldTimelineHandler timelineHandler = worldEntity.worldData.TimelineBehavior.GetTimelineHandler(puzzleTimelineNameHide.value);
				if (timelineHandler != null)
				{
					timelineHandler.Stop();
					timelineHandler.SetTimeByRatio(1f);
					timelineHandler.SetSpeed(1f);
				}
			}
		}
	}

	private void InternalSwitch(int index, bool newValue, Flow flow)
	{
		SyncCurCompleteStateFromDefault();
		List<int> list = HandleMutualExclusion(index, newValue);
		SyncAllCustomDataIntFromState();
		float num = ((!newValue) ? (m_PuzzleTimelineHideDelayTime?.value ?? 0f) : (m_PuzzleTimelineShowDelayTime?.value ?? 0f));
		if (list != null)
		{
			Dictionary<float, List<(int, bool)>> dictionary = new Dictionary<float, List<(int, bool)>>();
			foreach (int item2 in list)
			{
				if (m_CurCompleteStateDict.value.TryGetValue(GetIndexKey(item2), out var value))
				{
					bool item = value == 1;
					float num2 = ((value != 1) ? (m_PuzzleTimelineHideDelayTime?.value ?? 0f) : (m_PuzzleTimelineShowDelayTime?.value ?? 0f));
					if (num2 > num)
					{
						num = num2;
					}
					if (!dictionary.TryGetValue(num2, out var value2))
					{
						value2 = new List<(int, bool)>();
						dictionary.set_Item(num2, value2);
					}
					value2.Add((item2, item));
				}
			}
			foreach (KeyValuePair<float, List<(int, bool)>> item3 in dictionary)
			{
				float key = item3.Key;
				List<(int, bool)> value3 = item3.Value;
				if (key <= 0f)
				{
					foreach (var item4 in value3)
					{
						TryPlayPuzzleTimeline(item4.Item1, item4.Item2, seekToEndOnly: false, allowDelay: false);
					}
					continue;
				}
				bool flag = m_PuzzleTimelineIgnoreWorldPause != null && m_PuzzleTimelineIgnoreWorldPause.value;
				int timerId = 0;
				List<(int index, bool isShow)> batchEntries = new List<(int, bool)>(value3);
				List<int> batchIndices = new List<int>(batchEntries.Count);
				foreach (var item5 in batchEntries)
				{
					batchIndices.Add(item5.index);
				}
				if (flag)
				{
					timerId = TimerMgr.instance.Once((float _) =>
					{
						ClearPendingTimelineDelayTimerByIndices(batchIndices, timerId);
						foreach (var item6 in batchEntries)
						{
							TryPlayPuzzleTimelineInternal(item6.index, item6.isShow, "DelayBatch");
						}
						TryCompleteIfReady(Flow.New, useGivenFlow: false);
					}, key);
				}
				else
				{
					timerId = AzurWorld.Instance.worldTimer.Once((float _) =>
					{
						ClearPendingTimelineDelayTimerByIndices(batchIndices, timerId);
						foreach (var item7 in batchEntries)
						{
							TryPlayPuzzleTimelineInternal(item7.index, item7.isShow, "DelayBatch");
						}
						TryCompleteIfReady(Flow.New, useGivenFlow: false);
					}, key);
				}
				RegisterPendingTimelineDelayTimerForIndices(batchIndices, timerId, flag);
			}
		}
		StartInteractLockByDelay(num);
		HidePlayableIndicatorHud();
		TryCompleteIfReady(flow, useGivenFlow: true);
	}

	private void InternalSwitchSelfOnly(int index, bool newValue, Flow flow)
	{
		SyncCurCompleteStateFromDefault();
		if (m_CurCompleteStateDict.value == null)
		{
			m_CurCompleteStateDict.value = new Dictionary<string, int>();
		}
		int num = ((m_ValueMutualExclusionCount != null) ? m_ValueMutualExclusionCount.value : (m_PlayableObjectIds?.Count ?? 0));
		for (int i = 0; i < num; i++)
		{
			string indexKey = GetIndexKey(i);
			if (!m_CurCompleteStateDict.value.ContainsKey(indexKey))
			{
				m_CurCompleteStateDict.value.set_Item(indexKey, 0);
			}
		}
		m_CurCompleteStateDict.value.set_Item(GetIndexKey(index), newValue ? 1 : 0);
		SyncAllCustomDataIntFromState();
		TryPlayPuzzleTimeline(index, newValue, seekToEndOnly: false, allowDelay: false);
		float maxDelay = ((!newValue) ? (m_PuzzleTimelineHideDelayTime?.value ?? 0f) : (m_PuzzleTimelineShowDelayTime?.value ?? 0f));
		StartInteractLockByDelay(maxDelay);
		HidePlayableIndicatorHud();
		TryCompleteIfReady(flow, useGivenFlow: true);
	}

	private void HidePlayableIndicatorHud()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || m_PlayableObjectIds == null || m_PlayableObjectIds.Count <= 0)
		{
			return;
		}
		int num = ((m_PlayableIndicatorOwnerIndex != null) ? m_PlayableIndicatorOwnerIndex.value : 0);
		if (num < 0 || num >= m_PlayableObjectIds.Count)
		{
			return;
		}
		PlayableObject playableObject2 = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(num));
		if (playableObject2?.entityHandle?.entity != null)
		{
			if (m_PlayableIndicatorUseWorldHud != null && m_PlayableIndicatorUseWorldHud.value)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.Blueprint);
				playableObject2.entityHandle.entity.Transmit(ETransmitType.HideAllHud, commonArgs);
				ClassManager.Free(commonArgs);
			}
			else
			{
				int entityId = playableObject2.entityHandle.entity.data.entityId;
				AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entityId);
			}
		}
	}

	private void HideOrRemoveInteractsAndIndicatorOnComplete()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		for (int i = 0; i < m_PlayableObjectIds.Count; i++)
		{
			PlayableObject playableObject2 = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(i));
			if (playableObject2?.entityHandle?.entity != null)
			{
				EntityHandle entityHandle = playableObject2.entityHandle;
				GameObject gameObject = playableObject2.entityHandle.entity.transform.gameObject;
				if (m_InteractHideOnComplete != null && m_InteractHideOnComplete.value)
				{
					AzurWorld.InteractMgr.TrySetWorldInteractComponentVisible(entityHandle, visible: false);
				}
				if (m_InteractRemoveOnComplete != null && m_InteractRemoveOnComplete.value && m_PlayableIdToInteractSId.TryGetValue(i, out var value))
				{
					AzurWorld.InteractMgr.RemoveMonoInteractBySId(gameObject, value);
					m_RegInteractSids.Remove(value);
					m_PlayableIdToInteractSId.Remove(i);
				}
			}
		}
		if (m_InteractRemoveOnComplete != null && m_InteractRemoveOnComplete.value)
		{
			m_PlayableIdToInteractSId.Clear();
		}
		if (m_PlayableIndicatorHideOnComplete != null && m_PlayableIndicatorHideOnComplete.value)
		{
			HidePlayableIndicatorHud();
		}
	}

	private List<int> HandleMutualExclusion(int index, bool newValue)
	{
		if (m_CurCompleteStateDict == null)
		{
			return null;
		}
		if (m_CurCompleteStateDict.value == null)
		{
			m_CurCompleteStateDict.value = new Dictionary<string, int>();
		}
		m_CurCompleteStateDict.value.set_Item(GetIndexKey(index), newValue ? 1 : 0);
		if (m_MutualExclusionDict == null || m_MutualExclusionDict.value == null)
		{
			return null;
		}
		if (!m_MutualExclusionDict.value.TryGetValue(index, out var value))
		{
			return null;
		}
		foreach (int item in value)
		{
			string indexKey = GetIndexKey(item);
			if (!m_CurCompleteStateDict.value.ContainsKey(indexKey))
			{
				m_CurCompleteStateDict.value.set_Item(indexKey, 0);
			}
			m_CurCompleteStateDict.value.set_Item(indexKey, (m_CurCompleteStateDict.value.get_Item(indexKey) != 1) ? 1 : 0);
		}
		return value;
	}

	private void SyncAllCustomDataIntFromState()
	{
		if (m_CurCompleteStateDict == null || m_CurCompleteStateDict.value == null)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		int num = ((m_ValueMutualExclusionCount != null) ? m_ValueMutualExclusionCount.value : 0);
		if (m_PlayableObjectIds == null || m_PlayableObjectIds.Count < num)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			string indexKey = GetIndexKey(i);
			if (m_CurCompleteStateDict.value.TryGetValue(indexKey, out var value))
			{
				int index = m_PlayableObjectIds.get_Item(i);
				PlayableObject playableObject2 = playableUnit.FindPlayableObject(index);
				if (playableObject2 != null && playableObject2.CustomDataInt != value)
				{
					playableObject2.CustomDataInt = value;
				}
			}
		}
	}

	private void CreateRewardAndShowHud()
	{
		if (m_RewardTipConfigId == null && m_RewardSubModuleIndex == null && m_RewardTipDuration == null)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		int num = -1;
		if (m_RewardSubModuleIndex == null || m_RewardSubModuleIndex.value < 0)
		{
			num = ((m_ValueMutualExclusionCount != null) ? m_ValueMutualExclusionCount.value : (-1));
		}
		else
		{
			num = m_RewardSubModuleIndex.value;
		}
		if (num < 0)
		{
			return;
		}
		PlayableObject playableObject2 = playableUnit.FindPlayableObject(num);
		if (playableObject2 == null)
		{
			return;
		}
		if (playableObject2.entity == null)
		{
			playableObject2.PreloadHide = false;
			playableObject2.CreateEntity();
		}
		int entityId = playableObject2.entityId;
		if (entityId == 0 && playableObject2.entity != null)
		{
			entityId = playableObject2.entity.data.entityId;
		}
		if (entityId == 0)
		{
			return;
		}
		EntityHandle entityHandle = EntityManager.GetEntity(entityId);
		if (entityHandle != null && entityHandle.entity != null && entityHandle.entity.data != null && m_RewardTipConfigId != null && m_RewardTipConfigId.value > 0)
		{
			float num2 = ((m_RewardTipDuration != null) ? m_RewardTipDuration.value : 0f);
			if (num2 <= 0f)
			{
				num2 = 5f;
			}
			AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Time, num2, m_RewardTipConfigId.value);
		}
	}

	private void OnClickInternalInteract(int index)
	{
		EnsurePlayableUnitRunning(EPendingStartAction.InteractClick, index);
	}

	private void ExecuteClickInteract(int index)
	{
		if (GetPlayableUnitFinish() || m_HasCompleted || m_IsInteractLockedByTimelineDelay || m_CurCompleteStateDict == null)
		{
			return;
		}
		if (m_CurCompleteStateDict.value == null)
		{
			m_CurCompleteStateDict.value = new Dictionary<string, int>();
		}
		string indexKey = GetIndexKey(index);
		m_CurCompleteStateDict.value.TryGetValue(indexKey, out var value);
		bool flag = value != 1;
		TryPlayPuzzleTimeline(index, flag, seekToEndOnly: false, allowDelay: false);
		if (m_InteractRemoveAfterClick != null && m_InteractRemoveAfterClick.value && m_PlayableIdToInteractSId.TryGetValue(index, out var value2))
		{
			PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			PlayableObject playableObject2 = ((playableUnit != null && index >= 0 && index < m_PlayableObjectIds.Count) ? playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(index)) : null);
			if (playableObject2?.entityHandle?.entity != null)
			{
				GameObject gameObject = playableObject2.entityHandle.entity.transform.gameObject;
				AzurWorld.InteractMgr.RemoveMonoInteractBySId(gameObject, value2);
				m_RegInteractSids.Remove(value2);
				m_PlayableIdToInteractSId.Remove(index);
			}
		}
		Flow flow = Flow.New;
		InternalSwitch(index, flag, flow);
	}

	private void OnFireDamageForPuzzleSelfOnly(int listIndex, DamageRecord record)
	{
		if (GetPlayableUnitFinish() || record == null || record.damageElementalType != EDamageElementalType.Fire || record.attacker == null || !record.attacker.IsValid() || record.attacker.entity == null || record.attacker.entity.data == null)
		{
			return;
		}
		EEntityType eEntityType = ((m_FireDamageAttackerEntityType != null) ? m_FireDamageAttackerEntityType.value : EEntityType.Pet);
		if (record.attacker.entity.data.entityType == eEntityType)
		{
			ulong uniqueId = record.uniqueId;
			if (TryConsumeFireDamageUniqueId(uniqueId))
			{
				ScheduleFireDamageConsumeCleanup(uniqueId);
				HandleFireDamageIntent(listIndex);
			}
		}
	}

	private bool TryConsumeFireDamageUniqueId(ulong uniqueId)
	{
		if (uniqueId == 0L)
		{
			return true;
		}
		lock (s_FirePuzzleConsumedLock)
		{
			return s_FirePuzzleConsumedUniqueIds.Add(uniqueId);
		}
	}

	private void ScheduleFireDamageConsumeCleanup(ulong uniqueId)
	{
		if (uniqueId == 0L)
		{
			return;
		}
		TimerMgr.instance.Once((float _) =>
		{
			lock (s_FirePuzzleConsumedLock)
			{
				s_FirePuzzleConsumedUniqueIds.Remove(uniqueId);
			}
		}, 2f);
	}

	private void HandleFireDamageIntent(int listIndex)
	{
		if (GetPlayableUnitFinish() || m_HasCompleted || !IsValidFireLitIndex(listIndex) || IsFireTargetAlreadyLit(listIndex))
		{
			return;
		}
		PlayableUnit curPlayableUnit = GetCurPlayableUnit();
		if (curPlayableUnit != null)
		{
			if (curPlayableUnit.isRunning)
			{
				ApplyFireLitSelfOnly(listIndex);
				return;
			}
			m_PendingFireLitIndices.Add(listIndex);
			EnsurePlayableUnitRunningForFire();
		}
	}

	private bool IsValidFireLitIndex(int listIndex)
	{
		if (listIndex >= 0)
		{
			return listIndex < (m_PlayableObjectIds?.Count ?? 0);
		}
		return false;
	}

	private bool IsFireTargetAlreadyLit(int listIndex)
	{
		if (m_PendingFireLitIndices.Contains(listIndex))
		{
			return true;
		}
		SyncCurCompleteStateFromDefault();
		if (m_CurCompleteStateDict?.value == null)
		{
			return false;
		}
		if (m_CurCompleteStateDict.value.TryGetValue(GetIndexKey(listIndex), out var value))
		{
			return value == 1;
		}
		return false;
	}

	private void EnsurePlayableUnitRunningForFire()
	{
		if (m_IsWaitingPlayableStart)
		{
			return;
		}
		PlayableUnit curPlayableUnit = GetCurPlayableUnit();
		if (curPlayableUnit == null)
		{
			m_PendingFireLitIndices.Clear();
			return;
		}
		if (curPlayableUnit.isRunning)
		{
			OnPlayableRunningReady(fireOnly: true);
			return;
		}
		m_IsWaitingPlayableStart = true;
		if (!PlayableUnitHelper.TryStartPlayable(curPlayableUnit, OnPlayableRealStart))
		{
			m_IsWaitingPlayableStart = false;
			m_PendingFireLitIndices.Clear();
		}
		else if (curPlayableUnit.isRunning)
		{
			m_IsWaitingPlayableStart = false;
			OnPlayableRunningReady(fireOnly: true);
		}
	}

	private void ApplyFireLitSelfOnly(int listIndex)
	{
		if (!GetPlayableUnitFinish() && !m_HasCompleted && IsValidFireLitIndex(listIndex))
		{
			SyncCurCompleteStateFromDefault();
			if (m_CurCompleteStateDict?.value != null && (!m_CurCompleteStateDict.value.TryGetValue(GetIndexKey(listIndex), out var value) || value != 1))
			{
				InternalSwitchSelfOnly(listIndex, newValue: true, Flow.New);
			}
		}
	}

	private void FlushPendingFireState()
	{
		if (m_PendingFireLitIndices.Count <= 0)
		{
			return;
		}
		SyncCurCompleteStateFromDefault();
		if (m_CurCompleteStateDict?.value == null)
		{
			m_CurCompleteStateDict.value = new Dictionary<string, int>();
		}
		EnsureStateDictHasAllIndexKeys();
		m_PendingFireFlushChangedIndices.Clear();
		foreach (int pendingFireLitIndex in m_PendingFireLitIndices)
		{
			if (IsValidFireLitIndex(pendingFireLitIndex))
			{
				string indexKey = GetIndexKey(pendingFireLitIndex);
				if (!m_CurCompleteStateDict.value.TryGetValue(indexKey, out var value) || value != 1)
				{
					m_CurCompleteStateDict.value.set_Item(indexKey, 1);
					m_PendingFireFlushChangedIndices.Add(pendingFireLitIndex);
				}
			}
		}
		m_PendingFireLitIndices.Clear();
		if (m_PendingFireFlushChangedIndices.Count <= 0)
		{
			return;
		}
		SyncAllCustomDataIntFromState();
		float num = 0f;
		for (int i = 0; i < m_PendingFireFlushChangedIndices.Count; i++)
		{
			int index = m_PendingFireFlushChangedIndices.get_Item(i);
			TryPlayPuzzleTimeline(index, isShow: true, seekToEndOnly: false, allowDelay: false);
			float num2 = m_PuzzleTimelineShowDelayTime?.value ?? 0f;
			if (num2 > num)
			{
				num = num2;
			}
		}
		StartInteractLockByDelay(num);
		HidePlayableIndicatorHud();
		TryCompleteIfReady(Flow.New, useGivenFlow: true);
	}

	private void EnsureStateDictHasAllIndexKeys()
	{
		int num = ((m_ValueMutualExclusionCount != null) ? m_ValueMutualExclusionCount.value : (m_PlayableObjectIds?.Count ?? 0));
		for (int i = 0; i < num; i++)
		{
			string indexKey = GetIndexKey(i);
			if (!m_CurCompleteStateDict.value.ContainsKey(indexKey))
			{
				m_CurCompleteStateDict.value.set_Item(indexKey, 0);
			}
		}
	}

	private void OnPlayableRunningReady(bool fireOnly = false)
	{
		if (!fireOnly && m_PendingStartAction == EPendingStartAction.InteractClick)
		{
			ExecuteClickInteract(m_PendingStartIndex);
			m_PendingStartAction = EPendingStartAction.None;
		}
		FlushPendingFireState();
		TryCompleteAfterStartIfNeeded();
	}

	private void EnsurePlayableUnitRunning(EPendingStartAction action, int index)
	{
		if (m_IsWaitingPlayableStart)
		{
			switch (action)
			{
			case EPendingStartAction.CompleteIfReady:
				m_PendingCompleteAfterStart = true;
				break;
			case EPendingStartAction.InteractClick:
				m_PendingStartAction = action;
				m_PendingStartIndex = index;
				break;
			}
			return;
		}
		PlayableUnit curPlayableUnit = GetCurPlayableUnit();
		if (curPlayableUnit == null)
		{
			return;
		}
		m_PendingStartAction = action;
		m_PendingStartIndex = index;
		if (curPlayableUnit.isRunning)
		{
			OnPlayableRunningReady();
			m_PendingStartAction = EPendingStartAction.None;
			return;
		}
		m_IsWaitingPlayableStart = true;
		if (!PlayableUnitHelper.TryStartPlayable(curPlayableUnit, OnPlayableRealStart))
		{
			m_IsWaitingPlayableStart = false;
			m_PendingStartAction = EPendingStartAction.None;
		}
		else if (curPlayableUnit.isRunning)
		{
			m_IsWaitingPlayableStart = false;
			OnPlayableRunningReady();
			m_PendingStartAction = EPendingStartAction.None;
		}
	}

	private void OnPlayableRealStart(PlayableUnit playableUnit)
	{
		if (playableUnit != null && playableUnit.node != null && playableUnit == m_PlayableUnit)
		{
			playableUnit.node.OnPlayableStartEvent -= OnPlayableRealStart;
			m_IsWaitingPlayableStart = false;
			OnPlayableRunningReady();
			m_PendingStartAction = EPendingStartAction.None;
		}
	}

	private void TryCompleteAfterStartIfNeeded()
	{
		if (m_PendingCompleteAfterStart)
		{
			m_PendingCompleteAfterStart = false;
			TryCompleteIfReady(Flow.New, useGivenFlow: true);
		}
	}

	private void UnregisterPlayableStartCallback()
	{
		if (m_PlayableUnit?.node != null)
		{
			m_PlayableUnit.node.OnPlayableStartEvent -= OnPlayableRealStart;
		}
	}

	private void TryPlayPuzzleTimeline(int index, bool isShow, bool seekToEndOnly = false, bool allowDelay = true)
	{
		ValueInput<string> valueInput = (isShow ? m_PuzzleTimelineNameShow : m_PuzzleTimelineNameHide);
		if (valueInput == null || string.IsNullOrEmpty(valueInput.value))
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || index < 0 || index >= m_PlayableObjectIds.Count)
		{
			return;
		}
		StopPendingTimelineDelayTimerByIndex(index);
		PlayableObject playableObject2 = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(index));
		if (playableObject2?.entityHandle?.entity == null)
		{
			m_PendingTimelinePlayByIndex.set_Item(index, (isShow, seekToEndOnly));
		}
		else
		{
			if (!(playableObject2.entityHandle.entity is WorldEntity worldEntity))
			{
				return;
			}
			if (!worldEntity.worldData.TimelineBehavior)
			{
				worldEntity.AddSystem(ClassManager.Get<WorldTimelineSystem>());
			}
			string value = valueInput.value;
			WorldTimelineHandler timelineHandler = worldEntity.worldData.TimelineBehavior.GetTimelineHandler(value);
			if (timelineHandler == null)
			{
				Entity entity = worldEntity;
				if (entity == null)
				{
					return;
				}
				int defaultStateVersion = InvalidateDefaultStateTimeline(index);
				if (seekToEndOnly)
				{
					entity.Invoke((float _) =>
					{
						ApplyDefaultStateTimeline(index, isShow, defaultStateVersion);
					}, 0.05f);
				}
				else if (!allowDelay)
				{
					entity.Invoke((float _) =>
					{
						TryPlayPuzzleTimelineInternal(index, isShow, "RetryNoHandler");
					}, 0.05f);
				}
				return;
			}
			timelineHandler.CancleTimelineEvent();
			if (seekToEndOnly)
			{
				float timeByRatio = (isShow ? 1f : 0f);
				timelineHandler.Stop();
				timelineHandler.SetTimeByRatio(timeByRatio);
				timelineHandler.SetSpeed(1f);
				Entity entity2 = worldEntity;
				if (entity2 != null)
				{
					int defaultStateVersion2 = InvalidateDefaultStateTimeline(index);
					entity2.Invoke((float _) =>
					{
						ApplyDefaultStateTimeline(index, isShow, defaultStateVersion2);
					}, 0.1f);
				}
				return;
			}
			if (!allowDelay)
			{
				TryPlayPuzzleTimelineInternal(index, isShow, "Immediate");
				return;
			}
			float num = ((!isShow) ? (m_PuzzleTimelineHideDelayTime?.value ?? 0f) : (m_PuzzleTimelineShowDelayTime?.value ?? 0f));
			if (num > 0f)
			{
				bool flag = m_PuzzleTimelineIgnoreWorldPause != null && m_PuzzleTimelineIgnoreWorldPause.value;
				int timerId = 0;
				if (flag)
				{
					timerId = TimerMgr.instance.Once((float _) =>
					{
						ClearPendingTimelineDelayTimerByIndex(index, timerId);
						TryPlayPuzzleTimelineInternal(index, isShow, "DelayTimer");
						TryCompleteIfReady(Flow.New, useGivenFlow: false);
					}, num);
				}
				else
				{
					timerId = AzurWorld.Instance.worldTimer.Once((float _) =>
					{
						ClearPendingTimelineDelayTimerByIndex(index, timerId);
						TryPlayPuzzleTimelineInternal(index, isShow, "DelayTimer");
						TryCompleteIfReady(Flow.New, useGivenFlow: false);
					}, num);
				}
				RegisterPendingTimelineDelayTimerByIndex(index, timerId, flag);
			}
			else
			{
				TryPlayPuzzleTimelineInternal(index, isShow, "NoDelayConfig");
			}
		}
	}

	private void TryPlayPuzzleTimelineInternal(int index, bool isShow, string source = "Unknown")
	{
		ValueInput<string> valueInput = (isShow ? m_PuzzleTimelineNameShow : m_PuzzleTimelineNameHide);
		if (valueInput == null || string.IsNullOrEmpty(valueInput.value))
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || index < 0 || index >= m_PlayableObjectIds.Count)
		{
			return;
		}
		WorldEntity worldEntity = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(index))?.entityHandle?.entity as WorldEntity;
		if (!(worldEntity?.worldData?.TimelineBehavior == null))
		{
			WorldTimelineHandler timelineHandler = worldEntity.worldData.TimelineBehavior.GetTimelineHandler(valueInput.value);
			if (timelineHandler != null)
			{
				InvalidateDefaultStateTimeline(index);
				worldEntity.MarkManualSystemDirty<WorldTimelineSystem>(resetTime: true);
				timelineHandler.SetTimeEndBySecond(0f);
				timelineHandler.SetTimeBySecond(0f);
				timelineHandler.CancleTimelineEvent();
				float timeByRatio = 0f;
				timelineHandler.SetTimeByRatio(timeByRatio);
				timelineHandler.SetSpeed(1f);
				timelineHandler.Play();
			}
		}
	}

	private int InvalidateDefaultStateTimeline(int index)
	{
		_defaultStateTimelineVersions.TryGetValue(index, out var value);
		value++;
		_defaultStateTimelineVersions.set_Item(index, value);
		return value;
	}

	private void ApplyDefaultStateTimeline(int index, bool isShow, int expectedVersion)
	{
		if (!_defaultStateTimelineVersions.TryGetValue(index, out var value) || value != expectedVersion)
		{
			return;
		}
		ValueInput<string> valueInput = (isShow ? m_PuzzleTimelineNameShow : m_PuzzleTimelineNameHide);
		if (valueInput == null || string.IsNullOrEmpty(valueInput.value))
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null || index < 0 || index >= m_PlayableObjectIds.Count)
		{
			return;
		}
		WorldEntity worldEntity = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(index))?.entityHandle?.entity as WorldEntity;
		if (!(worldEntity?.worldData?.TimelineBehavior == null))
		{
			WorldTimelineHandler timelineHandler = worldEntity.worldData.TimelineBehavior.GetTimelineHandler(valueInput.value);
			if (timelineHandler != null)
			{
				timelineHandler.Stop();
				timelineHandler.SetTimeByRatio(1f);
				timelineHandler.SetSpeed(1f);
			}
		}
	}

	private void ClearAllRegisteredInteracts()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		foreach (KeyValuePair<int, Action<DamageRecord>> item in m_FireDamageListenersByIndex)
		{
			int key = item.Key;
			Action<DamageRecord> value = item.Value;
			if (playableUnit != null && key >= 0 && key < m_PlayableObjectIds.Count && value != null)
			{
				AliveEntity aliveEntity = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(key))?.entityHandle?.entity as AliveEntity;
				if (aliveEntity?.handler != null)
				{
					aliveEntity.handler.onCommonDamageRecordHandler.Remove(value);
				}
			}
		}
		m_FireDamageListenersByIndex.Clear();
		if (m_RegInteractSids.Count <= 0 || playableUnit == null)
		{
			return;
		}
		for (int i = 0; i < m_PlayableObjectIds.Count; i++)
		{
			PlayableObject playableObject2 = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(i));
			if (playableObject2 == null || playableObject2.entityHandle == null || playableObject2.entityHandle.entity == null)
			{
				continue;
			}
			GameObject gameObject = playableObject2.entityHandle.entity.transform.gameObject;
			foreach (int regInteractSid in m_RegInteractSids)
			{
				AzurWorld.InteractMgr.RemoveMonoInteractBySId(gameObject, regInteractSid);
			}
		}
		m_RegInteractSids.Clear();
		m_PlayableIdToInteractSId.Clear();
	}

	private PlayableUnit GetCurPlayableUnit()
	{
		if (m_PlayableUnit == null)
		{
			m_PlayableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			if (obtainedStepRewardSteps?.value != null && m_PlayableUnit != null)
			{
				List<int> rewardSteps = obtainedStepRewardSteps.value;
				StoreManager.GetStore<PlayableStore>().CheckStepRewardClaimed((uint)m_PlayableUnit.id, ref rewardSteps);
			}
		}
		return m_PlayableUnit;
	}

	private void ParseDefaultActiveIndexStr()
	{
		string text = ((m_DefaultActiveIndexStr != null) ? m_DefaultActiveIndexStr.value : string.Empty);
		if (string.IsNullOrEmpty(text) || m_DefaultActiveIndexDict == null)
		{
			return;
		}
		if (m_DefaultActiveIndexDict.value == null)
		{
			m_DefaultActiveIndexDict.value = new Dictionary<string, int>();
		}
		if (m_DefaultActiveIndexDict.value.Count > 0)
		{
			return;
		}
		if (m_ValueMutualExclusions?.value != null && m_ValueMutualExclusions.value.Count > 0)
		{
			foreach (int item in m_ValueMutualExclusions.value)
			{
				m_DefaultActiveIndexDict.value.set_Item(GetIndexKey(item), 0);
			}
		}
		else
		{
			int num = ((m_ValueMutualExclusionCount != null) ? m_ValueMutualExclusionCount.value : 0);
			for (int i = 0; i < num; i++)
			{
				m_DefaultActiveIndexDict.value.set_Item(GetIndexKey(i), 0);
			}
		}
		string[] array = text.Split(',');
		for (int j = 0; j < array.Length; j++)
		{
			if (int.TryParse(array[j].Trim(), out var result) && TryConfigIndexToListIndex(result, out var listIndex))
			{
				m_DefaultActiveIndexDict.value.set_Item(GetIndexKey(listIndex), 1);
			}
		}
	}

	private void SubscribePlayableEntityCreated(PlayableObject playableObject)
	{
		if (playableObject != null)
		{
			playableObject.OnEntityCreated -= OnPlayableEntityCreated;
			playableObject.OnEntityCreated += OnPlayableEntityCreated;
		}
	}

	private void UnsubscribeAllPlayableEntityCreated()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && m_PlayableObjectIds != null && m_PlayableObjectIds.Count > 0)
		{
			for (int i = 0; i < m_PlayableObjectIds.Count; i++)
			{
				PlayableObject playableObject2 = playableUnit.FindPlayableObject(m_PlayableObjectIds.get_Item(i));
				if (playableObject2 != null)
				{
					playableObject2.OnEntityCreated -= OnPlayableEntityCreated;
				}
			}
		}
		for (int j = 0; j < m_PendingEntityCreated.Count; j++)
		{
			PlayableObject playableObject3 = m_PendingEntityCreated.get_Item(j);
			if (playableObject3 != null)
			{
				playableObject3.OnEntityCreated -= OnPlayableEntityCreated;
			}
		}
		m_PendingEntityCreated.Clear();
	}

	private void CreatePlayableObjectEntitiesWithTag()
	{
		if (m_Tags.value == null)
		{
			return;
		}
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		UnsubscribeAllPlayableEntityCreated();
		m_PlayableObjectIds.Clear();
		m_PendingTimelinePlayByIndex.Clear();
		foreach (string item in m_Tags.value)
		{
			if (string.IsNullOrEmpty(item))
			{
				continue;
			}
			List<PlayableObject> list = playableUnit.FindPlayableObjects(item);
			if (list == null || list.Count == 0)
			{
				continue;
			}
			foreach (PlayableObject item2 in list)
			{
				m_PlayableObjectIds.Add(item2.id);
				int listIndex = m_PlayableObjectIds.Count - 1;
				if (item2.entity != null)
				{
					item2.SetVisible(show: true, EEntityHideSource.PlayablePreloadHide);
					SubscribePlayableEntityCreated(item2);
					RegisterInteractAndIndicatorForOne(playableUnit, item2, listIndex);
				}
				else
				{
					SubscribePlayableEntityCreated(item2);
					m_PendingEntityCreated.Add(item2);
					item2.CreateEntity();
				}
			}
		}
		if (m_ValueMutualExclusionCount != null)
		{
			m_ValueMutualExclusionCount.value = m_PlayableObjectIds.Count;
		}
	}

	private void OnPlayableEntityCreated(PlayableObject playableObject)
	{
		m_PendingEntityCreated.Remove(playableObject);
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return;
		}
		int num = m_PlayableObjectIds.IndexOf(playableObject.id);
		if (num < 0)
		{
			return;
		}
		RegisterInteractAndIndicatorForOne(playableUnit, playableObject, num);
		if (GetPlayableUnitFinish())
		{
			TryPlayFinishedLitTimelineOnce(num, m_FinishedLitTimelinePendingIndices.Contains(num) ? "FinishedEntityCreatedPending" : "FinishedEntityCreated");
		}
		else
		{
			if (!m_PendingTimelinePlayByIndex.TryGetValue(num, out (bool, bool) value))
			{
				return;
			}
			m_PendingTimelinePlayByIndex.Remove(num);
			if (value.Item2)
			{
				if (value.Item1)
				{
					TryPlayPuzzleTimeline(num, isShow: true, seekToEndOnly: true);
				}
				else
				{
					ApplyHideTimelineToOffState(num);
				}
			}
			else
			{
				TryPlayPuzzleTimelineInternal(num, value.Item1, "PendingEntityCreatedRuntime");
			}
		}
	}

	private string GetInteractOverrideParam(int playableIndex, List<List<string>> customOverrideParams)
	{
		List<List<List<string>>> list = m_InteractOverrideParamsPerIndex?.value;
		if (list != null && playableIndex < list.Count)
		{
			List<List<string>> list2 = list.get_Item(playableIndex);
			if (list2 != null && list2.Count > 0 && list2.get_Item(0) != null && list2.get_Item(0).Count > 0)
			{
				return list2.get_Item(0).get_Item(0);
			}
		}
		if (customOverrideParams != null && customOverrideParams.Count > 0)
		{
			List<string> list3 = customOverrideParams.get_Item(0);
			if (list3 != null && list3.Count > 0)
			{
				return list3.SafeGetDataSlient(0);
			}
		}
		return string.Empty;
	}

	private void RegisterInteractAndIndicatorForOne(PlayableUnit unit, PlayableObject playableObject, int listIndex)
	{
		EntityHandle entityHandle = playableObject.entityHandle;
		if (entityHandle == null || entityHandle.entity == null)
		{
			return;
		}
		bool playableUnitFinish = GetPlayableUnitFinish();
		InteractData interactData = m_CustomInteractData?.value;
		int num = (interactData?.id?.value).GetValueOrDefault();
		if (num <= 0)
		{
			num = ((m_InteractConfigId != null) ? m_InteractConfigId.value : 0);
		}
		if (!playableUnitFinish)
		{
			_ = 0;
		}
		if (!playableUnitFinish && num > 0)
		{
			GameObject gameObject = entityHandle.entity.transform.gameObject;
			string interactOverrideParam = GetInteractOverrideParam(listIndex, interactData?.overrideParams);
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddMonoInteractByConfigId(gameObject, num, entityHandle, interactOverrideParam);
			if (worldInteractObject != null)
			{
				WorldInteractData data = worldInteractObject.GetData();
				if (interactData != null)
				{
					if (!string.IsNullOrEmpty(interactData.btnName?.value))
					{
						TDWords data2 = TDWordsTable.GetData(interactData.btnName.value);
						if (data2 != null)
						{
							data.SetLangString(data2.words);
						}
						else
						{
							data.SetCustomBtnName(interactData.btnName.value);
						}
					}
					else if (m_InteractBtnNameList?.value != null && listIndex < m_InteractBtnNameList.value.Count)
					{
						string text = m_InteractBtnNameList.value.get_Item(listIndex);
						if (!string.IsNullOrEmpty(text))
						{
							TDWords data3 = TDWordsTable.GetData(text);
							if (data3 != null)
							{
								data.SetLangString(data3.words);
							}
							else
							{
								data.SetCustomBtnName(text);
							}
						}
					}
					if (!string.IsNullOrEmpty(interactData.btnIcon?.value))
					{
						data.OverrideBtnIcon = interactData.btnIcon.value;
					}
					data.playAnimation = interactData.playAnim?.value ?? false;
					if ((interactData.range?.value ?? 0f) > 0.01f)
					{
						worldInteractObject.UpdateCheckRange(interactData.range.value);
					}
				}
				else if (m_InteractBtnNameList?.value != null && listIndex < m_InteractBtnNameList.value.Count)
				{
					string text2 = m_InteractBtnNameList.value.get_Item(listIndex);
					if (!string.IsNullOrEmpty(text2))
					{
						TDWords data4 = TDWordsTable.GetData(text2);
						if (data4 != null)
						{
							data.SetLangString(data4.words);
						}
						else
						{
							data.SetCustomBtnName(text2);
						}
					}
				}
				worldInteractObject.SetInteractionAction(() =>
				{
					OnClickInternalInteract(listIndex);
				});
				m_RegInteractSids.Add(data.sId);
				m_PlayableIdToInteractSId.set_Item(listIndex, data.sId);
				if (m_InteractShowOnRegister != null && m_InteractShowOnRegister.value)
				{
					AzurWorld.InteractMgr.TrySetWorldInteractComponentVisible(entityHandle, visible: true);
				}
			}
		}
		if (!playableUnitFinish && m_EnableFireDamageSelfOnly != null && m_EnableFireDamageSelfOnly.value && entityHandle.entity is AliveEntity { handler: not null } aliveEntity)
		{
			Action<DamageRecord> action = (DamageRecord r) =>
			{
				OnFireDamageForPuzzleSelfOnly(listIndex, r);
			};
			aliveEntity.handler.onCommonDamageRecordHandler.Add(action);
			m_FireDamageListenersByIndex.set_Item(listIndex, action);
		}
		if (m_CurCompleteStateDict?.value != null && m_CurCompleteStateDict.value.TryGetValue(GetIndexKey(listIndex), out var value) && !playableUnitFinish)
		{
			if (value == 1)
			{
				TryPlayPuzzleTimeline(listIndex, isShow: true, seekToEndOnly: true);
			}
			else
			{
				ApplyHideTimelineToOffState(listIndex);
			}
		}
		int num2 = ((m_PlayableIndicatorOwnerIndex != null) ? m_PlayableIndicatorOwnerIndex.value : 0);
		bool flag = m_PlayableIndicatorUseWorldHud != null && m_PlayableIndicatorUseWorldHud.value;
		int num3 = ((entityHandle.entity.data != null) ? entityHandle.entity.data.entityId : 0);
		if (playableUnitFinish)
		{
			if (num > 0)
			{
				AzurWorld.InteractMgr.TrySetWorldInteractComponentVisible(entityHandle, visible: false);
				if (m_PlayableIdToInteractSId.TryGetValue(listIndex, out var value2))
				{
					AzurWorld.InteractMgr.RemoveMonoInteractBySId(entityHandle.entity.transform.gameObject, value2);
					m_RegInteractSids.Remove(value2);
					m_PlayableIdToInteractSId.Remove(listIndex);
				}
			}
			if (flag)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.Puzzle);
				entityHandle.entity.Transmit(ETransmitType.UnRegisterHud, commonArgs);
				ClassManager.Free(commonArgs);
				CommonArgs commonArgs2 = ClassManager.Get<CommonArgs>();
				commonArgs2.SetValue("reason", WorldHudDefine.EHudHideReason.Blueprint);
				entityHandle.entity.Transmit(ETransmitType.HideAllHud, commonArgs2);
				ClassManager.Free(commonArgs2);
			}
			else if (m_PlayableIndicatorConfigId != null && m_PlayableIndicatorConfigId.value > 0)
			{
				AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(num3);
				m_PlayableIndicatorShownEntityIds.Remove(num3);
			}
		}
		else if (flag)
		{
			CommonArgs commonArgs3 = ClassManager.Get<CommonArgs>();
			commonArgs3.SetValue("hudType", WorldHudDefine.EWorldHudType.Puzzle);
			entityHandle.entity.Transmit(ETransmitType.UnRegisterHud, commonArgs3);
			ClassManager.Free(commonArgs3);
			CommonArgs commonArgs4 = ClassManager.Get<CommonArgs>();
			commonArgs4.SetValue("reason", WorldHudDefine.EHudHideReason.Blueprint);
			bool flag2 = listIndex == num2;
			entityHandle.entity.Transmit(flag2 ? ETransmitType.ShowAllHud : ETransmitType.HideAllHud, commonArgs4);
			ClassManager.Free(commonArgs4);
		}
		else
		{
			if (m_PlayableIndicatorConfigId == null || m_PlayableIndicatorConfigId.value <= 0)
			{
				return;
			}
			if (listIndex == num2)
			{
				int entityId = entityHandle.entity.data.entityId;
				if (m_PlayableIndicatorShownEntityIds.Add(entityId))
				{
					float duration = ((m_PlayableIndicatorDuration != null && m_PlayableIndicatorDuration.value > 0f) ? m_PlayableIndicatorDuration.value : 999999f);
					AzurWorld.ScreenUIMgr.CreateScreenUI(entityHandle, ScreenUIDefine.EHideType.Time, duration, m_PlayableIndicatorConfigId.value);
				}
			}
			else
			{
				int entityId2 = entityHandle.entity.data.entityId;
				AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(entityId2);
				m_PlayableIndicatorShownEntityIds.Remove(entityId2);
			}
		}
	}

	private void ParseMutualExclusionData()
	{
		string text = ((m_ValueMutualExclusion != null) ? m_ValueMutualExclusion.value : string.Empty);
		if (string.IsNullOrEmpty(text) || m_MutualExclusionDict == null)
		{
			return;
		}
		if (m_MutualExclusionDict.value == null)
		{
			m_MutualExclusionDict.value = new Dictionary<int, List<int>>();
		}
		if (m_MutualExclusionDict.value.Count > 0)
		{
			return;
		}
		string[] array = text.Split('-');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':');
			if (array2.Length != 2 || !int.TryParse(array2[0].Trim(), out var result))
			{
				continue;
			}
			string[] array3 = array2[1].Split(',');
			if (!TryConfigIndexToListIndex(result, out var listIndex))
			{
				continue;
			}
			List<int> list = new List<int>(array3.Length);
			string[] array4 = array3;
			for (int j = 0; j < array4.Length; j++)
			{
				if (int.TryParse(array4[j].Trim(), out var result2) && TryConfigIndexToListIndex(result2, out var listIndex2))
				{
					list.Add(listIndex2);
				}
			}
			if (list.Count > 0)
			{
				m_MutualExclusionDict.value.set_Item(listIndex, list);
			}
		}
	}

	private bool GetPlayableUnitFinish()
	{
		PlayableUnit curPlayableUnit = GetCurPlayableUnit();
		if (curPlayableUnit != null)
		{
			return StoreManager.GetStore<PlayableStore>().CheckIsFinish((uint)curPlayableUnit.id);
		}
		return false;
	}
}
