using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine.Rendering;

namespace Lens.Gameplay.UI;

public class MainCityTaskUIControl
{
	private List<MainCityTaskUIType> m_ActiveUIList = new List<MainCityTaskUIType>();

	private MainCityTaskUIType m_CurrentUIType;

	private Action<MainCityTaskUIType, bool> m_UpdateUIAction;

	private readonly List<TraceTargetPrioity> m_SortedTraceTargetPriorities = new List<TraceTargetPrioity>();

	private static readonly TraceTargetPrioity[] s_DefaultTraceTargetPriorityOrder = new TraceTargetPrioity[8]
	{
		TraceTargetPrioity.TaskTarget,
		TraceTargetPrioity.BranchTarget,
		TraceTargetPrioity.ActivityTarget,
		TraceTargetPrioity.CharacterTarget,
		TraceTargetPrioity.BondTarget,
		TraceTargetPrioity.WishTarget,
		TraceTargetPrioity.ChallengingPageTarget,
		TraceTargetPrioity.JourneyTarget
	};

	private bool dirtySelectDefault;

	private static bool inited = false;

	private MainCityTaskUIType m_PendingAutoTraceCompletedUIType;

	private int m_AutoTraceRetryCount;

	private const int MaxAutoTraceRetryCount = 2;

	private bool m_skipInitialTrackedHudMutexOnce;

	public void Regist()
	{
		EventAdapter<EMainCityEvents>.instance?.Listen(EMainCityEvents.ChangeTaskHud, UpdateUI);
		EventAdapter<EMainCityEvents>.instance?.Listen(EMainCityEvents.EndCurrTrace, EndCurrenTraceUI);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskMainCityUITraceRefresh, OnChangeTraceTask);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
	}

	public void UnRegist()
	{
		EventAdapter<EMainCityEvents>.instance?.Cancel(EMainCityEvents.ChangeTaskHud, UpdateUI);
		EventAdapter<EMainCityEvents>.instance?.Cancel(EMainCityEvents.EndCurrTrace, EndCurrenTraceUI);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskMainCityUITraceRefresh, OnChangeTraceTask);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
	}

	public void Init(Action<MainCityTaskUIType, bool> action)
	{
		m_UpdateUIAction = action;
		StoreManager.GetStore<MainCityTaskUIControlStore>().ClearAutoTraceState();
		m_AutoTraceRetryCount = 0;
		InitTraceTargetPriorityOrder();
		MainCityTaskUIType mainCityTaskUIType = InitFirstType();
		m_skipInitialTrackedHudMutexOnce = IsInitialTrackedHudType(mainCityTaskUIType);
		try
		{
			ChangeUI(mainCityTaskUIType);
		}
		finally
		{
			m_skipInitialTrackedHudMutexOnce = false;
		}
		if (StoreManager.GetStore<MainCityTaskUIControlStore>().TryConsumePendingCompletedTask(out var taskId))
		{
			TryAutoTraceNext(MainCityTaskUIType.Task, taskId);
		}
		if (mainCityTaskUIType == MainCityTaskUIType.None && StoreManager.GetStore<MainCityTaskUIControlStore>().GetLoginMark() && !inited)
		{
			StoreManager.GetStore<MainCityTaskUIControlStore>().SetLoginMark(isLogin: false);
			if (AzurWorld.Instance != null && AzurWorld.Instance.WorldStarted)
			{
				TryAutoTraceNext(MainCityTaskUIType.None);
			}
			else
			{
				dirtySelectDefault = true;
			}
		}
		inited = true;
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (dirtySelectDefault)
		{
			dirtySelectDefault = false;
			TryAutoTraceNext(MainCityTaskUIType.None);
		}
		else if (IsLostJourneyTraceAfterCutWorld())
		{
			m_AutoTraceRetryCount = 0;
			TryAutoTraceNext(MainCityTaskUIType.None);
		}
	}

	private bool IsLostJourneyTraceAfterCutWorld()
	{
		JourneyStore store = StoreManager.GetStore<JourneyStore>();
		if (store != null && store.GetLastTraceTargetId() > 0 && store.GetCurrentTraceTargetId() <= 0)
		{
			return !HasAnyActiveTraceHud();
		}
		return false;
	}

	private bool IsLostJourneyTraceAfterChallengeClose()
	{
		JourneyStore store = StoreManager.GetStore<JourneyStore>();
		if (store != null && store.GetLastTraceTargetId() > 0 && store.GetCurrentTraceTargetId() <= 0)
		{
			return !HasAnyActiveTraceHud();
		}
		return false;
	}

	public void Destroy()
	{
		SetCurrentUIType(MainCityTaskUIType.None);
		m_ActiveUIList.Clear();
		m_SortedTraceTargetPriorities.Clear();
		StoreManager.GetStore<MainCityTaskUIControlStore>().ClearAutoTraceState();
	}

	public bool TryAutoTraceNext(MainCityTaskUIType completedUIType, int completedTaskId = 0)
	{
		bool flag = HasAnyActiveTraceHud(completedUIType, completedTaskId);
		bool flag2 = HasDungeonTaskContext();
		if (IsDungeonTaskHudFilterScene() | flag2)
		{
			HideAllBlockedDungeonTaskUI();
			if (completedUIType != MainCityTaskUIType.None && completedUIType != MainCityTaskUIType.Task)
			{
				RemoveSingle(completedUIType);
			}
			return false;
		}
		if (flag)
		{
			return false;
		}
		m_PendingAutoTraceCompletedUIType = completedUIType;
		for (int i = 0; i < m_SortedTraceTargetPriorities.Count; i++)
		{
			if (TryAutoTraceByPriority(m_SortedTraceTargetPriorities.get_Item(i), out var _, completedTaskId))
			{
				m_PendingAutoTraceCompletedUIType = MainCityTaskUIType.None;
				return true;
			}
		}
		m_PendingAutoTraceCompletedUIType = MainCityTaskUIType.None;
		return false;
	}

	private MainCityTaskUIType InitFirstType()
	{
		List<int> value;
		using (ListPool<int>.Get(out value))
		{
			value = AzurWorld.TaskMgr.GetNowTransTaskIdList();
			SetCurrentUIType(MainCityTaskUIType.None);
			MainCityTaskUIType mainCityTaskUIType = MainCityTaskUIType.None;
			int currentTraceTargetId = StoreManager.GetStore<JourneyStore>().GetCurrentTraceTargetId();
			bool flag = HasDungeonTaskContext();
			mainCityTaskUIType = (HasSubTask(value) ? MainCityTaskUIType.Task : ((AchievementStore.GetStore().GetAchieveTrackID() != 0) ? MainCityTaskUIType.Achievement : (AzurWorld.HomeMgr.WishModule.TryGetCurTraceItem(out var _) ? MainCityTaskUIType.Wish : (TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(currentTraceTargetId) ? MainCityTaskUIType.Journey : MainCityTaskUIType.None))));
			if (flag)
			{
				mainCityTaskUIType = MainCityTaskUIType.None;
			}
			return mainCityTaskUIType;
		}
	}

	private static bool IsInitialTrackedHudType(MainCityTaskUIType uiType)
	{
		if (uiType != MainCityTaskUIType.Journey && uiType != MainCityTaskUIType.Achievement)
		{
			return uiType == MainCityTaskUIType.Wish;
		}
		return true;
	}

	private void SetCurrentUIType(MainCityTaskUIType uiType)
	{
		m_CurrentUIType = uiType;
		StoreManager.GetStore<MainCityTaskUIControlStore>().SetCurrentTraceUIType(uiType);
	}

	private bool HasSubTask(List<int> taskIds, int ignoreTaskId = 0)
	{
		for (int i = 0; i < taskIds.Count; i++)
		{
			if (taskIds.get_Item(i) != ignoreTaskId)
			{
				TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskIds.get_Item(i));
				if (data != null && data.type != 1 && data.type != 11)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool HasAnyActiveTraceHud(MainCityTaskUIType ignoreUIType = MainCityTaskUIType.None, int ignoreTaskId = 0)
	{
		if (ignoreUIType != MainCityTaskUIType.Task)
		{
			List<int> value;
			using (ListPool<int>.Get(out value))
			{
				value = (IsDungeonTaskHudFilterScene() ? AzurWorld.TaskMgr.GetShowTraceTaskHudList() : AzurWorld.TaskMgr.GetShowTraceTaskList());
				if (IsDungeonTaskHudFilterScene() ? (value.Count > 0) : HasSubTask(value, ignoreTaskId))
				{
					return true;
				}
			}
		}
		if (ignoreUIType != MainCityTaskUIType.Achievement && AchievementStore.GetStore().GetAchieveTrackID() != 0)
		{
			return true;
		}
		if (ignoreUIType != MainCityTaskUIType.Wish && AzurWorld.HomeMgr.WishModule.TryGetCurTraceItem(out var _))
		{
			return true;
		}
		if (ignoreUIType != MainCityTaskUIType.Journey)
		{
			int currentTraceTargetId = StoreManager.GetStore<JourneyStore>().GetCurrentTraceTargetId();
			if (TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(currentTraceTargetId))
			{
				return true;
			}
		}
		if (ignoreUIType != MainCityTaskUIType.ChallengingPage && AzurWorld.ChallengeMgr != null)
		{
			return AzurWorld.ChallengeMgr.HasActiveChallengeContent();
		}
		return false;
	}

	private void RemovePendingCompletedUIForAutoTrace()
	{
		if (m_PendingAutoTraceCompletedUIType != MainCityTaskUIType.None)
		{
			RemoveSingle(m_PendingAutoTraceCompletedUIType);
			m_PendingAutoTraceCompletedUIType = MainCityTaskUIType.None;
		}
	}

	private void InitTraceTargetPriorityOrder()
	{
		m_SortedTraceTargetPriorities.Clear();
		List<int> traceTargetPriorityConfig = GetTraceTargetPriorityConfig();
		if (traceTargetPriorityConfig != null)
		{
			for (int i = 0; i < traceTargetPriorityConfig.Count; i++)
			{
				if (Enum.IsDefined(typeof(TraceTargetPrioity), traceTargetPriorityConfig.get_Item(i)))
				{
					TraceTargetPrioity item = (TraceTargetPrioity)traceTargetPriorityConfig.get_Item(i);
					if (!m_SortedTraceTargetPriorities.Contains(item))
					{
						m_SortedTraceTargetPriorities.Add(item);
					}
				}
			}
		}
		for (int j = 0; j < s_DefaultTraceTargetPriorityOrder.Length; j++)
		{
			TraceTargetPrioity item2 = s_DefaultTraceTargetPriorityOrder[j];
			if (!m_SortedTraceTargetPriorities.Contains(item2))
			{
				m_SortedTraceTargetPriorities.Add(item2);
			}
		}
	}

	private List<int> GetTraceTargetPriorityConfig()
	{
		return TDGameTable.GetData("TASK_TRACK_PRIORITY").listVal.ToList();
	}

	private bool TryAutoTraceByPriority(TraceTargetPrioity priority, out MainCityTaskUIType tracedUIType, int completedTaskId = 0)
	{
		tracedUIType = MainCityTaskUIType.None;
		switch (priority)
		{
		case TraceTargetPrioity.TaskTarget:
		case TraceTargetPrioity.BranchTarget:
			tracedUIType = MainCityTaskUIType.Task;
			return TryAutoTraceTask(2, completedTaskId);
		case TraceTargetPrioity.ActivityTarget:
			tracedUIType = MainCityTaskUIType.Task;
			return TryAutoTraceTask(4, completedTaskId);
		case TraceTargetPrioity.CharacterTarget:
			tracedUIType = MainCityTaskUIType.Task;
			return TryAutoTraceTask(5, completedTaskId);
		case TraceTargetPrioity.BondTarget:
			tracedUIType = MainCityTaskUIType.Task;
			return TryAutoTraceTask(10, completedTaskId);
		case TraceTargetPrioity.WishTarget:
			tracedUIType = MainCityTaskUIType.Wish;
			return TryAutoTraceWish();
		case TraceTargetPrioity.ChallengingPageTarget:
			tracedUIType = MainCityTaskUIType.ChallengingPage;
			return TryAutoTraceChallengingPage();
		case TraceTargetPrioity.JourneyTarget:
			tracedUIType = MainCityTaskUIType.Journey;
			return TryAutoTraceJourney(completedTaskId);
		default:
			return false;
		}
	}

	private bool TryAutoTraceTask(int typeId, int completedTaskId = 0)
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(14))
		{
			return false;
		}
		if (HasAnyActiveTraceHud(MainCityTaskUIType.None, completedTaskId))
		{
			return false;
		}
		List<int> curTaskIdsByTabType = AzurWorld.TaskMgr.GetTaskUIModule().GetCurTaskIdsByTabType(typeId);
		if (curTaskIdsByTabType != null && curTaskIdsByTabType.Count > 0)
		{
			int num = 0;
			for (int i = 0; i < curTaskIdsByTabType.Count; i++)
			{
				if (curTaskIdsByTabType.get_Item(i) != completedTaskId)
				{
					num = curTaskIdsByTabType.get_Item(i);
					break;
				}
			}
			if (num <= 0)
			{
				return false;
			}
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetData(num).newShow == 0)
			{
				return false;
			}
			if (AzurWorld.TaskMgr.CheckTaskKiboTransfer(num))
			{
				return false;
			}
			RemovePendingCompletedUIForAutoTrace();
			int autoTraceVersion = StoreManager.GetStore<MainCityTaskUIControlStore>().BeginAutoTrace(MainCityTaskUIType.Task);
			AzurWorld.TaskMgr.ReqTaskClientTrace(num, isTrace: true, (int _code, object _obj) =>
			{
				CompleteAutoTraceRequest(MainCityTaskUIType.Task, _code == 0, autoTraceVersion);
			});
			return true;
		}
		return false;
	}

	private bool TryAutoTraceAchievement()
	{
		if (!StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(12))
		{
			return false;
		}
		List<int> allUnfinishedAchievementIds = AchievementStore.GetStore().GetAllUnfinishedAchievementIds();
		if (allUnfinishedAchievementIds.Count > 0)
		{
			int achieveTrackId = allUnfinishedAchievementIds.get_Item(0);
			AchievementStore.GetStore().SetAchieveTrackId(achieveTrackId);
		}
		return allUnfinishedAchievementIds.Count > 0;
	}

	private bool TryAutoTraceWish()
	{
		StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(1504);
		return false;
	}

	private bool TryAutoTraceChallengingPage()
	{
		return false;
	}

	private bool TryAutoTraceJourney(int completedTaskId = 0)
	{
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(57);
		bool flag = HasAnyActiveTraceHud(MainCityTaskUIType.None, completedTaskId);
		int prioityJourneyTargetTask = StoreManager.GetStore<JourneyStore>().GetPrioityJourneyTargetTask();
		if (!systemIsOpen)
		{
			return false;
		}
		if (flag)
		{
			return false;
		}
		if (!StoreManager.GetStore<JourneyStore>().CanSetJourneyTrace(prioityJourneyTargetTask))
		{
			return false;
		}
		RemovePendingCompletedUIForAutoTrace();
		int autoTraceVersion = StoreManager.GetStore<MainCityTaskUIControlStore>().BeginAutoTrace(MainCityTaskUIType.Journey);
		StoreManager.GetStore<JourneyStore>().SetTraceJourneyTask(prioityJourneyTargetTask, (int errorCode, object data) =>
		{
			CompleteAutoTraceRequest(MainCityTaskUIType.Journey, errorCode == 0, autoTraceVersion);
		});
		return true;
	}

	private void ChangeUI(MainCityTaskUIType uiType)
	{
		if (IsDungeonTaskHudFilterScene())
		{
			HideAllBlockedDungeonTaskUI();
			if (m_CurrentUIType == MainCityTaskUIType.ChallengingPage && uiType != MainCityTaskUIType.ChallengingPage)
			{
				return;
			}
			if (uiType != MainCityTaskUIType.Task && uiType != MainCityTaskUIType.ChallengingPage)
			{
				HideBlockedDungeonTaskUI(uiType);
				return;
			}
			if (uiType == MainCityTaskUIType.ChallengingPage)
			{
				SetCurrentUIType(MainCityTaskUIType.ChallengingPage);
				m_UpdateUIAction?.Invoke(uiType, arg2: true);
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskAllExecuteOver);
				return;
			}
			if (AzurWorld.TaskMgr.GetShowTraceTaskHudList().Count == 0)
			{
				HideBlockedDungeonTaskUI(MainCityTaskUIType.Task);
				return;
			}
			if (m_CurrentUIType != MainCityTaskUIType.Task)
			{
				m_UpdateUIAction?.Invoke(m_CurrentUIType, arg2: false);
				SetCurrentUIType(MainCityTaskUIType.Task);
			}
			m_UpdateUIAction?.Invoke(MainCityTaskUIType.Task, arg2: true);
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskAllExecuteOver);
		}
		else
		{
			if (m_CurrentUIType == MainCityTaskUIType.ChallengingPage)
			{
				return;
			}
			if (uiType != MainCityTaskUIType.ChallengingPage)
			{
				MainCityTaskUIType currentUIType = m_CurrentUIType;
				SetCurrentUIType(uiType);
				if (currentUIType != uiType)
				{
					m_UpdateUIAction?.Invoke(currentUIType, arg2: false);
					RemoveTarget(currentUIType);
				}
			}
			m_UpdateUIAction?.Invoke(uiType, arg2: true);
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskAllExecuteOver);
		}
	}

	private void RemoveSingle(MainCityTaskUIType uiType)
	{
		bool flag = uiType == MainCityTaskUIType.ChallengingPage && m_CurrentUIType == MainCityTaskUIType.ChallengingPage && IsDungeonTaskHudFilterScene();
		if (m_CurrentUIType == uiType)
		{
			SetCurrentUIType(MainCityTaskUIType.None);
			m_UpdateUIAction?.Invoke(uiType, arg2: false);
		}
		if (uiType == MainCityTaskUIType.ChallengingPage)
		{
			m_UpdateUIAction?.Invoke(uiType, arg2: false);
			if (flag)
			{
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskAllExecuteOver);
			}
		}
	}

	private void RemoveTarget(MainCityTaskUIType uiType)
	{
		List<int> value;
		using (ListPool<int>.Get(out value))
		{
			switch (uiType)
			{
			case MainCityTaskUIType.Task:
				value = AzurWorld.TaskMgr.GetShowTraceTaskHudList();
				if (value.Count >= 2 && value.get_Item(1) != 0)
				{
					StoreManager.GetStore<TaskStore>().DisposeTraceTask(value.get_Item(1), null, forceDispose: true);
				}
				break;
			case MainCityTaskUIType.Achievement:
				AchievementStore.GetStore().ClearAchieveTrack();
				break;
			case MainCityTaskUIType.Wish:
			{
				if (AzurWorld.HomeMgr.WishModule.TryGetCurTraceItem(out var wishItem))
				{
					AzurWorld.HomeMgr.WishModule.UntraceWishItem(wishItem.uid);
				}
				break;
			}
			case MainCityTaskUIType.Journey:
				StoreManager.GetStore<JourneyStore>().CancelTraceJourneyTask();
				break;
			case MainCityTaskUIType.ChallengingPage:
				break;
			}
		}
	}

	private void EndCurrenTraceUI(EMainCityEvents id, VarList varList)
	{
		MainCityTaskUIType completedUIType = (MainCityTaskUIType)varList.GetInt(0);
		int num = varList.GetInt(1);
		StoreManager.GetStore<MainCityTaskUIControlStore>().ClearPendingCompletedTask(num);
		m_AutoTraceRetryCount = 0;
		TryAutoTraceNext(completedUIType, num);
	}

	private void UpdateUI(EMainCityEvents id, VarList varList)
	{
		bool flag = varList.GetBool(1);
		MainCityTaskUIType mainCityTaskUIType = (MainCityTaskUIType)varList.GetInt(0);
		if (!flag && m_CurrentUIType != mainCityTaskUIType && mainCityTaskUIType != MainCityTaskUIType.ChallengingPage)
		{
			return;
		}
		if ((m_skipInitialTrackedHudMutexOnce & flag) && mainCityTaskUIType == MainCityTaskUIType.Task && IsInitialTrackedHudType(m_CurrentUIType))
		{
			m_skipInitialTrackedHudMutexOnce = false;
			return;
		}
		HandleChangeTaskHud(mainCityTaskUIType, flag);
		if (!flag && mainCityTaskUIType == MainCityTaskUIType.ChallengingPage && IsLostJourneyTraceAfterChallengeClose())
		{
			m_AutoTraceRetryCount = 0;
			TryAutoTraceNext(MainCityTaskUIType.None);
		}
	}

	private void HandleChangeTaskHud(MainCityTaskUIType uiType, bool isAdd)
	{
		MainCityTaskUIControlStore store = StoreManager.GetStore<MainCityTaskUIControlStore>();
		if (store.IsAutoTracingDirty())
		{
			if (store.IsCurrentAutoTraceHud(uiType, isAdd))
			{
				return;
			}
			store.InvalidateAutoTrace();
		}
		ApplyChangeTaskHud(uiType, isAdd);
	}

	private void ApplyChangeTaskHud(MainCityTaskUIType uiType, bool isAdd)
	{
		if (isAdd)
		{
			ChangeUI(uiType);
		}
		else
		{
			RemoveSingle(uiType);
		}
	}

	private void CompleteAutoTraceRequest(MainCityTaskUIType autoTraceUIType, bool isSuccess, int autoTraceVersion)
	{
		MainCityTaskUIControlStore store = StoreManager.GetStore<MainCityTaskUIControlStore>();
		if (!store.IsValidAutoTrace(autoTraceVersion, autoTraceUIType))
		{
			if (isSuccess)
			{
				RemoveTarget(autoTraceUIType);
				if (m_AutoTraceRetryCount < 2)
				{
					m_AutoTraceRetryCount++;
					TryAutoTraceNext(MainCityTaskUIType.None);
				}
			}
			return;
		}
		store.CompleteAutoTrace(autoTraceVersion, autoTraceUIType);
		if (isSuccess)
		{
			if (HasAnyActiveTraceHud(autoTraceUIType))
			{
				RemoveTarget(autoTraceUIType);
			}
			else if (isSuccess)
			{
				ChangeUI(autoTraceUIType);
			}
		}
	}

	private void OnChangeTraceTask(ETaskEvent id, VarList args)
	{
		List<int> value;
		using (ListPool<int>.Get(out value))
		{
			bool flag = IsDungeonTaskHudFilterScene();
			if (flag)
			{
				HideAllBlockedDungeonTaskUI();
			}
			value = (flag ? AzurWorld.TaskMgr.GetShowTraceTaskHudList() : AzurWorld.TaskMgr.GetShowTraceTaskList());
			if (flag ? (value.Count > 0) : HasSubTask(value))
			{
				HandleChangeTaskHud(MainCityTaskUIType.Task, isAdd: true);
			}
			else
			{
				HandleChangeTaskHud(MainCityTaskUIType.Task, isAdd: false);
			}
		}
	}

	private static bool IsDungeonTaskHudFilterScene()
	{
		if (AzurWorld.DungeonMgr != null)
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene();
		}
		return false;
	}

	private static bool HasDungeonTaskContext()
	{
		DungeonManager dungeonMgr = AzurWorld.DungeonMgr;
		if (dungeonMgr != null && dungeonMgr.CheckIsDungeonScene())
		{
			if (!dungeonMgr.IsInDungeonTask())
			{
				TDDungeonTask dungeonTask;
				if (dungeonMgr.GetCurrentDungeonStatus() == CampaignStatusType.CstStart && dungeonMgr.DungeonID != 0)
				{
					return TDDungeonTaskTable.TryGetDungeonTask(dungeonMgr.DungeonID, out dungeonTask);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void HideBlockedDungeonTaskUI(MainCityTaskUIType uiType)
	{
		if (m_CurrentUIType == uiType)
		{
			RemoveSingle(uiType);
		}
		else
		{
			m_UpdateUIAction?.Invoke(uiType, arg2: false);
		}
	}

	private void HideAllBlockedDungeonTaskUI()
	{
		HideBlockedDungeonTaskUI(MainCityTaskUIType.Achievement);
		HideBlockedDungeonTaskUI(MainCityTaskUIType.Wish);
		HideBlockedDungeonTaskUI(MainCityTaskUIType.Journey);
	}
}
