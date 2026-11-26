using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.Task;

public static class TaskStoryBattleCoordinator
{
	private const int TaskStoryLockHpElementConfigId = 705283762;

	private static readonly Dictionary<long, TaskStoryBattleContext> Contexts = new Dictionary<long, TaskStoryBattleContext>();

	private static readonly HashSet<long> BattleSessionContextIds = new HashSet<long>();

	private static readonly HashSet<long> MainTaskStoryPriorityGateContextIds = new HashSet<long>();

	private static long s_NextContextId;

	private static long s_TaskStoryBattleExitRequestId;

	private static int s_CompleteTimerId = -1;

	private static int s_MainTaskStoryPriorityGateReleaseTimerId = -1;

	private static int s_TaskStoryBattleExitTimeoutTimerId = -1;

	private static int s_MainTaskStoryPriorityGateTaskId;

	private static int s_TaskStoryLockHpEntityId;

	private static ulong s_TaskStoryLockHpElementUniqueId;

	private static bool s_BattleProtectionActive;

	private static bool s_TaskStoryBattleExitConfirmed;

	private static bool s_TaskStoryBattleExitRequestPending;

	private static bool s_TaskStoryBattleForceOutStarted;

	private static bool s_PlayerFightIdle;

	private static bool s_IsBattleExitListenerRegistered;

	private static bool s_IsStoryEndListenerRegistered;

	private static bool s_IsReconnectListenerRegistered;

	private static bool s_IsHeroAllDeadListenerRegistered;

	private static bool IsAllHeroDead()
	{
		if (AzurWorld.TaskMgr != null)
		{
			return AzurWorld.TaskMgr.IsAllHeroDead;
		}
		return false;
	}

	private static void RegisterHeroAllDeadListener()
	{
		if (!s_IsHeroAllDeadListenerRegistered)
		{
			DriveManager.AddDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
			s_IsHeroAllDeadListenerRegistered = true;
		}
	}

	private static void TryUnregisterHeroAllDeadListenerIfIdle()
	{
		if (s_IsHeroAllDeadListenerRegistered && Contexts.Count <= 0)
		{
			DriveManager.RemoveDrive(EExternalDrive.HeroAllDead, OnHeroAllDead);
			s_IsHeroAllDeadListenerRegistered = false;
		}
	}

	private static void OnHeroAllDead(BaseDriveArgs args)
	{
		List<TaskStoryBattleContext> list = new List<TaskStoryBattleContext>();
		foreach (TaskStoryBattleContext value in Contexts.Values)
		{
			if (value.State == ETaskStoryBattleContextState.Prepared || value.State == ETaskStoryBattleContextState.BreakingBattle)
			{
				list.Add(value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			Cancel(list.get_Item(i), ETaskStoryBattleCancelReason.HeroAllDead);
		}
	}

	public static TaskStoryBattleDecision EvaluateAndPrepare(int taskId, int storyId, bool triggerTaskConfigValid, TaskStoryTriggerSource triggerSource, out TaskStoryBattleContext context)
	{
		if (IsAllHeroDead())
		{
			context = null;
			return new TaskStoryBattleDecision(ETaskStoryBattleAction.Block, ETaskStoryBattleDecisionReason.HeroAllDead);
		}
		TaskStoryBattleSnapshot taskStoryBattleSnapshot = TaskStoryBattleSnapshot.Capture();
		int taskType = GetTaskType(taskId);
		TaskStoryBattleDecision result = TaskStoryBattlePolicy.Evaluate(new TaskStoryBattleFacts(taskStoryBattleSnapshot.HasBattleRelation, triggerTaskConfigValid, taskType, taskStoryBattleSnapshot.MainTaskBattleOwnerTaskId, IsMainTaskStoryPriorityGateActive()));
		if (!triggerTaskConfigValid || result.Action == ETaskStoryBattleAction.Block)
		{
			context = null;
			return result;
		}
		context = Prepare(taskId, storyId, triggerSource, taskStoryBattleSnapshot);
		TryRegisterMainTaskStoryPriorityGateContext(context, taskType, taskStoryBattleSnapshot.MainTaskBattleOwnerTaskId);
		return result;
	}

	public static bool ExecuteOrDeferStory(TaskStoryBattleContext context, Action playAction, Action cancelAction = null)
	{
		if (playAction == null)
		{
			return false;
		}
		if (context == null)
		{
			if (IsAllHeroDead())
			{
				return false;
			}
			playAction();
			return true;
		}
		if (!TryGetRegisteredContext(context, out var registeredContext))
		{
			return false;
		}
		if (IsAllHeroDead())
		{
			if (registeredContext.TrySetPendingPlayAction(playAction, cancelAction))
			{
				Cancel(registeredContext, ETaskStoryBattleCancelReason.HeroAllDead);
			}
			return false;
		}
		if (!registeredContext.BattleSnapshot.HasBattleRelation)
		{
			if (!registeredContext.TrySetPendingPlayAction(playAction, cancelAction))
			{
				return false;
			}
			Action action = registeredContext.TakePendingPlayAction();
			try
			{
				action();
			}
			catch (Exception arg)
			{
				MJLog.LogError("[TaskExec][StoryBattleCoordinator] 执行任务剧情异常 TaskId:{0} StoryId:{1} Exception:{2}", registeredContext.TaskId, registeredContext.StoryId, arg);
				Cancel(registeredContext);
				return false;
			}
			return true;
		}
		if (!registeredContext.TryChangeState(ETaskStoryBattleContextState.BreakingBattle) || !registeredContext.TrySetPendingPlayAction(playAction, cancelAction))
		{
			return false;
		}
		BattleSessionContextIds.Add(registeredContext.ContextId);
		BeginBattleBreak();
		return true;
	}

	public static void HandleStoryStartResult(TaskStoryBattleContext context, bool started)
	{
		if (context != null)
		{
			if (started)
			{
				ConfirmStoryStarted(context);
				return;
			}
			ETaskStoryBattleCancelReason reason = (IsAllHeroDead() ? ETaskStoryBattleCancelReason.HeroAllDead : ETaskStoryBattleCancelReason.None);
			Cancel(context, reason);
		}
	}

	public static bool CanStartStory(TaskStoryBattleContext context)
	{
		if (context == null)
		{
			return true;
		}
		if (TryGetRegisteredContext(context, out var registeredContext) && !IsAllHeroDead())
		{
			if (registeredContext.State != ETaskStoryBattleContextState.Prepared)
			{
				return registeredContext.State == ETaskStoryBattleContextState.BreakingBattle;
			}
			return true;
		}
		return false;
	}

	private static TaskStoryBattleContext Prepare(int taskId, int storyId, TaskStoryTriggerSource triggerSource, TaskStoryBattleSnapshot battleSnapshot)
	{
		RegisterReconnectListener();
		RegisterHeroAllDeadListener();
		long nextContextId = GetNextContextId();
		TaskStoryBattleContext taskStoryBattleContext = new TaskStoryBattleContext(nextContextId, taskId, storyId, triggerSource, battleSnapshot);
		Contexts.Add(nextContextId, taskStoryBattleContext);
		if (battleSnapshot.HasBattleRelation || s_BattleProtectionActive)
		{
			BattleSessionContextIds.Add(nextContextId);
		}
		return taskStoryBattleContext;
	}

	private static void InvokeCancelAction(Action cancelAction, TaskStoryBattleContext context)
	{
		if (cancelAction == null)
		{
			return;
		}
		try
		{
			cancelAction();
		}
		catch (Exception arg)
		{
			MJLog.LogError("[TaskExec][StoryBattleCoordinator] 取消待播任务剧情回调异常 TaskId:{0} StoryId:{1} Exception:{2}", context.TaskId, context.StoryId, arg);
		}
	}

	internal static bool TryGetRegisteredContext(TaskStoryBattleContext context, out TaskStoryBattleContext registeredContext)
	{
		registeredContext = null;
		if (context == null || !Contexts.TryGetValue(context.ContextId, out var value) || context != value)
		{
			return false;
		}
		registeredContext = value;
		return true;
	}

	private static long GetNextContextId()
	{
		do
		{
			s_NextContextId++;
			if (s_NextContextId <= 0)
			{
				s_NextContextId = 1L;
			}
		}
		while (Contexts.ContainsKey(s_NextContextId));
		return s_NextContextId;
	}

	public static bool ShouldSuppressNormalBattleEscapeRequest(out bool requestPending, out bool requestConfirmed)
	{
		requestPending = s_TaskStoryBattleExitRequestPending;
		requestConfirmed = s_TaskStoryBattleExitConfirmed;
		if (s_BattleProtectionActive)
		{
			return requestPending | requestConfirmed;
		}
		return false;
	}

	private static void BeginBattleBreak()
	{
		bool flag = !s_BattleProtectionActive;
		bool flag2 = !s_TaskStoryBattleExitRequestPending && !s_TaskStoryBattleExitConfirmed;
		if (!s_BattleProtectionActive)
		{
			s_BattleProtectionActive = true;
			WorldHelper.AddForbidBattleSourceType(EForbidBattleSourceType.TaskStory);
		}
		RegisterBattleExitListener();
		if (flag)
		{
			s_PlayerFightIdle = !BattleManager.IsInFieldBattle();
		}
		if (flag2 && (!AddTaskStoryLockHpElement() || !RequestTaskStoryBattleExit()))
		{
			CancelPendingBattleStories();
		}
		else if (flag)
		{
			s_TaskStoryBattleForceOutStarted = true;
			BattleManager.ForceOutBattle();
		}
	}

	private static bool RequestTaskStoryBattleExit()
	{
		if (s_TaskStoryBattleExitRequestPending || s_TaskStoryBattleExitConfirmed)
		{
			return true;
		}
		FightSetInfo fightSetInfo = AzurWorld.playerMgr.myPlayerData.FightSetInfo;
		long requestId = ++s_TaskStoryBattleExitRequestId;
		s_TaskStoryBattleExitRequestPending = true;
		if (!WorldHelper.RequestExitBattleWithAllForTaskStory(fightSetInfo, (int errorCode, object data) =>
		{
			OnTaskStoryBattleExitResponse(requestId, errorCode);
		}))
		{
			s_TaskStoryBattleExitRequestPending = false;
			return false;
		}
		if (s_TaskStoryBattleExitRequestPending)
		{
			s_TaskStoryBattleExitTimeoutTimerId = TimerMgr.instance.Once((float deltaTime) =>
			{
				OnTaskStoryBattleExitTimeout(requestId);
			}, 10f, "TaskStoryBattleExitTimeout");
		}
		if (!s_TaskStoryBattleExitRequestPending)
		{
			return s_TaskStoryBattleExitConfirmed;
		}
		return true;
	}

	private static void OnTaskStoryBattleExitResponse(long requestId, int errorCode)
	{
		if (requestId == s_TaskStoryBattleExitRequestId && s_TaskStoryBattleExitRequestPending)
		{
			s_TaskStoryBattleExitRequestPending = false;
			StopTaskStoryBattleExitTimeout();
			if (errorCode != 0)
			{
				RequestNormalBattleExitFallback(requestId, "Error");
				CancelPendingBattleStories();
			}
			else
			{
				s_TaskStoryBattleExitConfirmed = true;
				TryExecutePendingStories();
			}
		}
	}

	private static void OnTaskStoryBattleExitTimeout(long requestId)
	{
		if (requestId == s_TaskStoryBattleExitRequestId && s_TaskStoryBattleExitRequestPending)
		{
			s_TaskStoryBattleExitTimeoutTimerId = -1;
			s_TaskStoryBattleExitRequestPending = false;
			RequestNormalBattleExitFallback(requestId, "Timeout");
			CancelPendingBattleStories();
		}
	}

	private static void RequestNormalBattleExitFallback(long requestId, string reason)
	{
		if (s_TaskStoryBattleForceOutStarted)
		{
			WorldHelper.RequestExitBattleWithAll(AzurWorld.playerMgr.myPlayerData.FightSetInfo);
		}
	}

	private static void CancelPendingBattleStories()
	{
		List<TaskStoryBattleContext> list = new List<TaskStoryBattleContext>();
		foreach (TaskStoryBattleContext value in Contexts.Values)
		{
			if (value.State == ETaskStoryBattleContextState.BreakingBattle && value.HasPendingPlayAction)
			{
				list.Add(value);
			}
		}
		_ = list.Count;
		_ = 0;
		for (int i = 0; i < list.Count; i++)
		{
			Cancel(list.get_Item(i));
		}
	}

	private static void RegisterBattleExitListener()
	{
		if (!s_IsBattleExitListenerRegistered)
		{
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
			EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.MyBattleRelationChanged, OnMyBattleRelationChanged);
			s_IsBattleExitListenerRegistered = true;
		}
	}

	private static void OnPlayerFightStateChange(EPlayerEvent id, VarList args)
	{
		if (args != null && args.count > 0 && args.GetInt(0) == 1)
		{
			s_PlayerFightIdle = true;
			TryExecutePendingStories();
		}
	}

	private static void OnMyBattleRelationChanged(EBattleEvents id, VarList args)
	{
		TryExecutePendingStories();
	}

	private static void TryExecutePendingStories()
	{
		if (IsAllHeroDead())
		{
			return;
		}
		if (!s_PlayerFightIdle && !BattleManager.IsInFieldBattle())
		{
			s_PlayerFightIdle = true;
		}
		if (!s_TaskStoryBattleExitConfirmed || !s_PlayerFightIdle || TaskStoryBattleSnapshot.Capture().HasBattleRelation)
		{
			return;
		}
		List<TaskStoryBattleContext> list = new List<TaskStoryBattleContext>();
		foreach (long battleSessionContextId in BattleSessionContextIds)
		{
			if (Contexts.TryGetValue(battleSessionContextId, out var value) && value.State == ETaskStoryBattleContextState.BreakingBattle && value.HasPendingPlayAction)
			{
				list.Add(value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			TaskStoryBattleContext taskStoryBattleContext = list.get_Item(i);
			Action action = taskStoryBattleContext.TakePendingPlayAction();
			if (action != null)
			{
				try
				{
					action();
				}
				catch (Exception arg)
				{
					MJLog.LogError("[TaskExec][StoryBattleCoordinatorBattle] 脱战后播放任务剧情异常 TaskId:{0} StoryId:{1} Exception:{2}", taskStoryBattleContext.TaskId, taskStoryBattleContext.StoryId, arg);
					Cancel(taskStoryBattleContext);
				}
			}
		}
		TryUnregisterBattleExitListenerIfIdle();
	}

	private static void TryUnregisterBattleExitListenerIfIdle()
	{
		if (!s_IsBattleExitListenerRegistered)
		{
			return;
		}
		foreach (TaskStoryBattleContext value in Contexts.Values)
		{
			if (value.State == ETaskStoryBattleContextState.BreakingBattle && value.HasPendingPlayAction)
			{
				return;
			}
		}
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.MyBattleRelationChanged, OnMyBattleRelationChanged);
		s_IsBattleExitListenerRegistered = false;
		s_PlayerFightIdle = false;
	}

	private static void UnregisterBattleExitListener()
	{
		if (s_IsBattleExitListenerRegistered)
		{
			AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
			EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.MyBattleRelationChanged, OnMyBattleRelationChanged);
			s_IsBattleExitListenerRegistered = false;
			s_PlayerFightIdle = false;
		}
	}

	private static void ReleaseBattleProtection(bool removeLockHpElement)
	{
		ResetTaskStoryBattleExitRequest();
		if (removeLockHpElement)
		{
			RemoveTaskStoryLockHpElement();
		}
		else
		{
			ClearTaskStoryLockHpElementRecord();
		}
		if (s_BattleProtectionActive)
		{
			s_BattleProtectionActive = false;
			WorldHelper.RemoveForbidBattleSourceType(EForbidBattleSourceType.TaskStory);
		}
	}

	private static bool AddTaskStoryLockHpElement()
	{
		if (s_TaskStoryLockHpElementUniqueId != 0L)
		{
			return true;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid() || SkillConfigManager.GetElement(705283762) == null)
		{
			return false;
		}
		AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
		if (entity == null || !entity.IsValid() || !entity.data.isMainControl)
		{
			return false;
		}
		int entityId = entity.data.entityId;
		ulong elementIndex = ServiceProxy.Instance.Get<BuffService>().GetElementIndex();
		CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
		{
			skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem
		};
		AliveElementSystem.InjectElement(705283762, 0, entityId, entityId, new AddElementStruct(1, isRemote: false, removeOnSwitchClient: false, elementIndex, 0uL, default, default, -1f, 0uL), verifyInfo, null, 0, null, 0, 0uL);
		BaseElement existByUniqueId = entity.data.elementProperty.GetExistByUniqueId(elementIndex);
		if (existByUniqueId == null || existByUniqueId.free)
		{
			return false;
		}
		s_TaskStoryLockHpEntityId = entityId;
		s_TaskStoryLockHpElementUniqueId = elementIndex;
		return true;
	}

	private static void RemoveTaskStoryLockHpElement()
	{
		if (s_TaskStoryLockHpElementUniqueId != 0L)
		{
			AliveElementSystem.FreeElementByUniqueID(s_TaskStoryLockHpElementUniqueId, s_TaskStoryLockHpEntityId);
		}
		ClearTaskStoryLockHpElementRecord();
	}

	private static void ClearTaskStoryLockHpElementRecord()
	{
		s_TaskStoryLockHpEntityId = 0;
		s_TaskStoryLockHpElementUniqueId = 0uL;
	}

	private static void ResetTaskStoryBattleExitRequest()
	{
		s_TaskStoryBattleExitRequestPending = false;
		s_TaskStoryBattleExitConfirmed = false;
		s_TaskStoryBattleForceOutStarted = false;
		StopTaskStoryBattleExitTimeout();
	}

	private static void StopTaskStoryBattleExitTimeout()
	{
		if (s_TaskStoryBattleExitTimeoutTimerId >= 0)
		{
			TimerMgr.instance.Stop(s_TaskStoryBattleExitTimeoutTimerId);
			s_TaskStoryBattleExitTimeoutTimerId = -1;
		}
	}

	public static bool ConfirmStoryStarted(TaskStoryBattleContext context)
	{
		if (!TryGetRegisteredContext(context, out var registeredContext) || !registeredContext.TryChangeState(ETaskStoryBattleContextState.Started))
		{
			return false;
		}
		registeredContext.ClearPendingPlayAction();
		RegisterStoryEndListener();
		if (s_BattleProtectionActive)
		{
			BattleSessionContextIds.Add(registeredContext.ContextId);
		}
		return true;
	}

	public static bool Cancel(TaskStoryBattleContext context, ETaskStoryBattleCancelReason reason = ETaskStoryBattleCancelReason.None)
	{
		if (!TryGetRegisteredContext(context, out var registeredContext) || !registeredContext.TryChangeState(ETaskStoryBattleContextState.Cancelled))
		{
			return false;
		}
		registeredContext.SetCancelReason(reason);
		Action cancelAction = registeredContext.TakePendingCancelAction();
		Contexts.Remove(registeredContext.ContextId);
		BattleSessionContextIds.Remove(registeredContext.ContextId);
		InvokeCancelAction(cancelAction, registeredContext);
		TryScheduleMainTaskStoryPriorityGateRelease();
		TryUnregisterBattleExitListenerIfIdle();
		TryScheduleSessionCompletion();
		TryUnregisterStoryEndListenerIfIdle();
		TryUnregisterReconnectListenerIfIdle();
		TryUnregisterHeroAllDeadListenerIfIdle();
		return true;
	}

	public static bool ConfirmStoryEnded(TaskStoryBattleContext context)
	{
		if (!TryGetRegisteredContext(context, out var registeredContext) || !registeredContext.TryChangeState(ETaskStoryBattleContextState.EndReceived))
		{
			return false;
		}
		TryScheduleMainTaskStoryPriorityGateRelease();
		if (!BattleSessionContextIds.Contains(registeredContext.ContextId))
		{
			CompleteContextWithoutBattle(registeredContext);
			TryUnregisterStoryEndListenerIfIdle();
			TryUnregisterReconnectListenerIfIdle();
			TryUnregisterHeroAllDeadListenerIfIdle();
			return true;
		}
		TryScheduleSessionCompletion();
		return true;
	}

	private static void OnStoryRealEnd(EStoryEvent id, VarList args)
	{
		if (args == null || args.count <= 0)
		{
			return;
		}
		int num = args.GetInt(0);
		List<TaskStoryBattleContext> list = new List<TaskStoryBattleContext>();
		foreach (TaskStoryBattleContext value in Contexts.Values)
		{
			if (value.State == ETaskStoryBattleContextState.Started && value.StoryId == num)
			{
				list.Add(value);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			ConfirmStoryEnded(list.get_Item(i));
		}
	}

	private static void TryScheduleSessionCompletion()
	{
		if (s_BattleProtectionActive && s_CompleteTimerId < 0 && !HasPendingBattleSessionContext())
		{
			s_CompleteTimerId = TimerMgr.instance.Once(OnCompleteTimer, 0f, "TaskStoryBattleComplete");
		}
	}

	private static void OnCompleteTimer(float deltaTime)
	{
		s_CompleteTimerId = -1;
		if (!HasPendingBattleSessionContext())
		{
			CompleteBattleSession();
		}
	}

	private static void CompleteBattleSession()
	{
		long[] array = new long[BattleSessionContextIds.Count];
		BattleSessionContextIds.CopyTo(array);
		for (int i = 0; i < array.Length; i++)
		{
			if (Contexts.TryGetValue(array[i], out var value) && value.State == ETaskStoryBattleContextState.EndReceived)
			{
				value.TryChangeState(ETaskStoryBattleContextState.Completed);
			}
			Contexts.Remove(array[i]);
		}
		BattleSessionContextIds.Clear();
		ReleaseBattleProtection(removeLockHpElement: true);
		TryUnregisterStoryEndListenerIfIdle();
		TryUnregisterReconnectListenerIfIdle();
		TryUnregisterHeroAllDeadListenerIfIdle();
	}

	private static bool HasPendingBattleSessionContext()
	{
		foreach (long battleSessionContextId in BattleSessionContextIds)
		{
			if (Contexts.TryGetValue(battleSessionContextId, out var value) && (value.State == ETaskStoryBattleContextState.Prepared || value.State == ETaskStoryBattleContextState.BreakingBattle || value.State == ETaskStoryBattleContextState.Started))
			{
				return true;
			}
		}
		return false;
	}

	private static void CompleteContextWithoutBattle(TaskStoryBattleContext context)
	{
		context.TryChangeState(ETaskStoryBattleContextState.Completed);
		Contexts.Remove(context.ContextId);
	}

	private static int GetTaskType(int taskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (!(data != null))
		{
			return 0;
		}
		return data.type;
	}

	private static void TryRegisterMainTaskStoryPriorityGateContext(TaskStoryBattleContext context, int taskType, int mainTaskBattleOwnerTaskId)
	{
		if (context == null || taskType != 1)
		{
			return;
		}
		bool flag = mainTaskBattleOwnerTaskId == context.TaskId;
		bool flag2 = IsMainTaskStoryPriorityGateActive() && s_MainTaskStoryPriorityGateTaskId == context.TaskId;
		if (flag || flag2)
		{
			if (!IsMainTaskStoryPriorityGateActive())
			{
				s_MainTaskStoryPriorityGateTaskId = context.TaskId;
			}
			if (s_MainTaskStoryPriorityGateTaskId == context.TaskId)
			{
				MainTaskStoryPriorityGateContextIds.Add(context.ContextId);
			}
		}
	}

	private static bool IsMainTaskStoryPriorityGateActive()
	{
		if (s_MainTaskStoryPriorityGateTaskId > 0)
		{
			return MainTaskStoryPriorityGateContextIds.Count > 0;
		}
		return false;
	}

	private static void TryScheduleMainTaskStoryPriorityGateRelease()
	{
		if (IsMainTaskStoryPriorityGateActive() && s_MainTaskStoryPriorityGateReleaseTimerId < 0 && !HasPendingMainTaskStoryPriorityGateContext())
		{
			s_MainTaskStoryPriorityGateReleaseTimerId = TimerMgr.instance.Once(OnMainTaskStoryPriorityGateReleaseTimer, 0f, "TaskStoryMainPriorityGateRelease");
		}
	}

	private static void OnMainTaskStoryPriorityGateReleaseTimer(float deltaTime)
	{
		s_MainTaskStoryPriorityGateReleaseTimerId = -1;
		if (!HasPendingMainTaskStoryPriorityGateContext())
		{
			ReleaseMainTaskStoryPriorityGate();
		}
	}

	private static bool HasPendingMainTaskStoryPriorityGateContext()
	{
		foreach (long mainTaskStoryPriorityGateContextId in MainTaskStoryPriorityGateContextIds)
		{
			if (Contexts.TryGetValue(mainTaskStoryPriorityGateContextId, out var value) && (value.State == ETaskStoryBattleContextState.Prepared || value.State == ETaskStoryBattleContextState.BreakingBattle || value.State == ETaskStoryBattleContextState.Started))
			{
				return true;
			}
		}
		return false;
	}

	private static void ReleaseMainTaskStoryPriorityGate()
	{
		MainTaskStoryPriorityGateContextIds.Clear();
		s_MainTaskStoryPriorityGateTaskId = 0;
	}

	private static void RegisterStoryEndListener()
	{
		if (!s_IsStoryEndListenerRegistered)
		{
			EventAdapter<EStoryEvent>.instance.RegisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
			s_IsStoryEndListenerRegistered = true;
		}
	}

	private static void TryUnregisterStoryEndListenerIfIdle()
	{
		if (!s_IsStoryEndListenerRegistered)
		{
			return;
		}
		foreach (TaskStoryBattleContext value in Contexts.Values)
		{
			if (value.State == ETaskStoryBattleContextState.Prepared || value.State == ETaskStoryBattleContextState.BreakingBattle || value.State == ETaskStoryBattleContextState.Started)
			{
				return;
			}
		}
		EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
		s_IsStoryEndListenerRegistered = false;
	}

	private static void RegisterReconnectListener()
	{
		if (!s_IsReconnectListenerRegistered)
		{
			NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
			s_IsReconnectListenerRegistered = true;
		}
	}

	private static void TryUnregisterReconnectListenerIfIdle()
	{
		if (s_IsReconnectListenerRegistered && Contexts.Count <= 0)
		{
			NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
			s_IsReconnectListenerRegistered = false;
		}
	}

	private static void OnStartFullReconnect(EGameConnectStatus status, VarList args)
	{
		AbortBattleSession();
	}

	private static void AbortBattleSession()
	{
		if (s_CompleteTimerId >= 0)
		{
			TimerMgr.instance.Stop(s_CompleteTimerId);
			s_CompleteTimerId = -1;
		}
		if (s_MainTaskStoryPriorityGateReleaseTimerId >= 0)
		{
			TimerMgr.instance.Stop(s_MainTaskStoryPriorityGateReleaseTimerId);
			s_MainTaskStoryPriorityGateReleaseTimerId = -1;
		}
		List<TaskStoryBattleContext> list = new List<TaskStoryBattleContext>(Contexts.Values);
		for (int i = 0; i < list.Count; i++)
		{
			TaskStoryBattleContext taskStoryBattleContext = list.get_Item(i);
			InvokeCancelAction(taskStoryBattleContext.TakePendingCancelAction(), taskStoryBattleContext);
		}
		Contexts.Clear();
		BattleSessionContextIds.Clear();
		ReleaseMainTaskStoryPriorityGate();
		UnregisterBattleExitListener();
		ReleaseBattleProtection(removeLockHpElement: false);
		if (s_IsStoryEndListenerRegistered)
		{
			EventAdapter<EStoryEvent>.instance.UnregisterEvent(EStoryEvent.StoryRealEnd, OnStoryRealEnd);
			s_IsStoryEndListenerRegistered = false;
		}
		TryUnregisterReconnectListenerIfIdle();
		TryUnregisterHeroAllDeadListenerIfIdle();
	}
}
