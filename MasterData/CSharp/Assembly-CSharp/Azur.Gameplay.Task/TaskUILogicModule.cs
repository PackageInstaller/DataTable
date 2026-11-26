using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BlackMask;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.Task;

public class TaskUILogicModule
{
	public enum TaskAudioType
	{
		Finished = 1,
		NodeChange,
		Accept
	}

	private class PageType
	{
		public const int main = 1;

		public const int SubTask = 2;

		public const int guide = 3;

		public const int Activity = 4;
	}

	private const string MenuTaskOptionalTaskWordKey = "menu_task_optionalTask";

	private const string PageTaskOptionalTaskWordKey = "task_task_optionalTask";

	private const string MapTaskOptionalTaskWordKey = "task_map_optionalTask";

	private const int TradingStationGuideTaskId = 402001;

	private const int InitialPlayerTaskId = 106001;

	private bool m_isInitialTaskLoadCompleted;

	private bool m_hasHandledTradingStationGuideTrace;

	private bool m_hasCapturedInitialServerTaskIds;

	private readonly HashSet<int> m_initialServerTaskIds = new HashSet<int>();

	private readonly HashSet<int> m_realAcceptedTaskIds = new HashSet<int>();

	private readonly HashSet<int> m_serverConfirmedNewTaskIds = new HashSet<int>();

	private readonly HashSet<int> m_consumedRealTaskTraceStarts = new HashSet<int>();

	private readonly HashSet<int> m_initialPlayerTaskTraceStarts = new HashSet<int>();

	public string TaskNewAudioSFX = "Play_SFX_System_UI_Task_New";

	public string TaskNodeCompleteAudioSFX = "Play_SFX_System_UI_Task_NodeCompletion";

	public string TaskFinishedAudioSFX = "Play_SFX_System_UI_Task_Completion";

	private const string TaskTargetCompletedAudioSFX = "Play_SFX_System_HUD_Mission_PartFinish";

	private AudioSourceWrap m_PlayingWrap;

	private TaskStateMachine taskStateMachine;

	private Dictionary<int, Lens.Gameplay.UI.TaskItem> taskPropNum = new Dictionary<int, Lens.Gameplay.UI.TaskItem>();

	private bool _init;

	private Action photographFinish;

	private Action<string> hidePage;

	private Action<string> onEvent_hidePage;

	private Action transmitCallBack;

	private bool hasNewTask;

	private bool isAnimBlock;

	private Dictionary<long, Action> callBackList = new Dictionary<long, Action>();

	private Dictionary<long, Action<string>> paramFuncList = new Dictionary<long, Action<string>>();

	private Dictionary<long, Action<string>> pageOpenFuncList = new Dictionary<long, Action<string>>();

	private Dictionary<int, object> conditionDic = new Dictionary<int, object>();

	private Dictionary<int, int> conditionNPCCount = new Dictionary<int, int>();

	private Dictionary<int, Dictionary<long, object>> taskSubData = new Dictionary<int, Dictionary<long, object>>();

	private int currentSelectedTaskId = -1;

	private ETaskSelectedType currentSelectedTraceType = ETaskSelectedType.MainTask;

	private int m_pendingTraceStartNonMainTaskId = -1;

	private List<int> isTraceingTask = new List<int>();

	public List<int> waitNewTaskIds = new List<int>();

	private List<string> m_reddotTree = new List<string>();

	private LuaTable m_gameEventStore;

	private const int TaskTraceStartDiagnosisTaskId = 106009;

	private const int TaskTargetChangeDiagnosisTaskId = 106015;

	private List<(int, int, List<TaskInfoData>)> moduleTaskData = new List<(int, int, List<TaskInfoData>)>();

	private List<TraceTaskModuleChangeData> moduleShowData = new List<TraceTaskModuleChangeData>();

	private TaskItemUIRefreshData curMainTaskItemUIRefreshData = new TaskItemUIRefreshData();

	private TaskItemUIRefreshData curSubTaskItemUIRefreshData = new TaskItemUIRefreshData();

	private TaskItemUIRefreshData curDungeonTaskItemUIRefreshData = new TaskItemUIRefreshData();

	private List<TaskItemUIRefreshData> mainTaskNodeChange = new List<TaskItemUIRefreshData>();

	private List<TaskItemUIRefreshData> subTaskNodeChange = new List<TaskItemUIRefreshData>();

	private List<TaskItemUIRefreshData> dungeonTaskNodeChange = new List<TaskItemUIRefreshData>();

	private bool m_isDungeonTaskHud;

	private bool m_isDungeonTaskEnding;

	private bool m_isReconnectTaskHudRebuild;

	private List<int> nodeIds = new List<int>();

	private List<int> taskIds = new List<int>();

	private List<List<TaskInfoData>> updateTaskInfoDatas = new List<List<TaskInfoData>>();

	private List<TaskInfoData> taskInfoDatas = new List<TaskInfoData>();

	public void OnCreate()
	{
		taskStateMachine = new TaskStateMachine();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskFinished, OnEventTaskFinished);
	}

	public void OnInit()
	{
		if (!_init)
		{
			_init = true;
			callBackList.Clear();
			paramFuncList.Clear();
			pageOpenFuncList.Clear();
			conditionDic.Clear();
			conditionNPCCount.Clear();
			isTraceingTask.Clear();
			m_isInitialTaskLoadCompleted = false;
			m_hasHandledTradingStationGuideTrace = false;
			m_hasCapturedInitialServerTaskIds = false;
			m_initialServerTaskIds.Clear();
			m_realAcceptedTaskIds.Clear();
			m_serverConfirmedNewTaskIds.Clear();
			m_consumedRealTaskTraceStarts.Clear();
			m_initialPlayerTaskTraceStarts.Clear();
			UIManager.RegisterEvent(EUIStatus.Opened, OnEventOpenedPage);
			UIManager.RegisterEvent(EUIStatus.Closed, OnEventClosedPage);
			LuaShitManager.PhotoManager.DoMgrAddListenerFunc("photoCaptureFinish", OnEvent_photographFinish);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.SetCurrentTracedTask, OnEventSetCurrentTracedTask);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventTaskAllExecuteOver);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnEventTaskAllExecuteOver);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerTaskDeleteSync, OnEventTaskAllExecuteOver);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LoadAllTaskOver, OnEventTaskLoadOver);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskFinished, OnEventTaskRealFinished);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAccepted, OnEventTaskAccepted);
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnStoryStart, OnEventStopTaskAudio);
		}
	}

	public void OnDispose()
	{
		if (_init)
		{
			_init = false;
			callBackList.Clear();
			paramFuncList.Clear();
			pageOpenFuncList.Clear();
			taskSubData.Clear();
			conditionDic.Clear();
			conditionNPCCount.Clear();
			isTraceingTask.Clear();
			m_isInitialTaskLoadCompleted = false;
			m_hasHandledTradingStationGuideTrace = false;
			m_hasCapturedInitialServerTaskIds = false;
			m_initialServerTaskIds.Clear();
			m_realAcceptedTaskIds.Clear();
			m_serverConfirmedNewTaskIds.Clear();
			m_consumedRealTaskTraceStarts.Clear();
			m_initialPlayerTaskTraceStarts.Clear();
			m_reddotTree.Clear();
			photographFinish = null;
			hidePage = null;
			onEvent_hidePage = null;
			transmitCallBack = null;
			AzurWorld.TaskMgr.ClearAllTaskTraceInfos();
			UIManager.UnregisterEvent(EUIStatus.Opened, OnEventOpenedPage);
			UIManager.UnregisterEvent(EUIStatus.Closed, OnEventClosedPage);
			LuaShitManager.PhotoManager.DoMgrRemoveListenerFunc("photoCaptureFinish", OnEvent_photographFinish);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.SetCurrentTracedTask, OnEventSetCurrentTracedTask);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnEventTaskAllExecuteOver);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerTaskDeleteSync, OnEventTaskAllExecuteOver);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LoadAllTaskOver, OnEventTaskLoadOver);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnEventTaskAllExecuteOver);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskFinished, OnEventTaskRealFinished);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAccepted, OnEventTaskAccepted);
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnStoryStart, OnEventStopTaskAudio);
		}
		ClearTaskHudCache();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskFinished, OnEventTaskFinished);
	}

	public bool IsControlingJourney()
	{
		return AzurWorld.JourneyMgr.IsCurrentMainTaskNeedFinishJourneyReward();
	}

	public bool IsTaskInLimitStep(int taskId)
	{
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		if (excuteNode > 0 && TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(AzurWorld.TaskMgr.GetTaskStepId(taskId, excuteNode)).isLimitStep == 1)
		{
			foreach (TaskInfoData item in AzurWorld.TaskMgr.GetNodeInfoParam(taskId, excuteNode))
			{
				if (!item.isComplate)
				{
					return true;
				}
			}
		}
		return false;
	}

	public (bool hasLimit, string limitTxt) TryGetTaskShortLimitTxt(int taskId)
	{
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		if (excuteNode < 0)
		{
			return (hasLimit: false, limitTxt: string.Empty);
		}
		long taskStepId = AzurWorld.TaskMgr.GetTaskStepId(taskId, excuteNode);
		if (!TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(taskStepId))
		{
			return (hasLimit: false, limitTxt: string.Empty);
		}
		if (TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(taskStepId).isLimitStep == 0)
		{
			return (hasLimit: false, limitTxt: string.Empty);
		}
		List<TaskInfoData> nodeInfoParam = AzurWorld.TaskMgr.GetNodeInfoParam(taskId, excuteNode);
		for (int i = 0; i < nodeInfoParam.Count; i++)
		{
			TaskInfoData taskInfoData = nodeInfoParam.get_Item(i);
			if (!taskInfoData.isComplate)
			{
				long conditionInfoId = taskInfoData.conditionInfoId;
				if (!TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().HasKey(conditionInfoId))
				{
					return (hasLimit: false, limitTxt: string.Empty);
				}
				return (hasLimit: true, limitTxt: TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(conditionInfoId).shortLockText.value);
			}
		}
		return (hasLimit: false, limitTxt: string.Empty);
	}

	public List<int> GetCurTaskIdsByTabType(int tabType)
	{
		List<int> list = new List<int>();
		List<int> taskExecuteTaskId = AzurWorld.TaskMgr.GetTaskExecuteTaskId();
		for (int i = 0; i < taskExecuteTaskId.Count; i++)
		{
			int num = taskExecuteTaskId.get_Item(i);
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num) && TDBaseTable<TDTaskTable, TDTask, int>.GetData(num).tabType == tabType)
			{
				if (AzurWorld.TaskMgr.GetIsTraceTask(num))
				{
					list.Insert(0, num);
				}
				else
				{
					list.Add(num);
				}
			}
		}
		if (tabType == 1 && list.Count == 0)
		{
			int nextTaskId = AzurWorld.TaskMgr.GetTaskUIModule().GetNextTaskId();
			if (nextTaskId > 0)
			{
				list.Add(nextTaskId);
			}
		}
		return list;
	}

	public string GetTaskNodeTargetText(TaskInfoData taskInfoData, bool showProgress)
	{
		return GetTaskNodeTargetText(taskInfoData, showProgress, "menu_task_optionalTask");
	}

	public string GetPageTaskNodeTargetText(TaskInfoData taskInfoData, bool showProgress)
	{
		return GetTaskNodeTargetText(taskInfoData, showProgress, "task_task_optionalTask");
	}

	public string GetMapTaskNodeTargetText(TaskInfoData taskInfoData, bool showProgress)
	{
		return GetTaskNodeTargetText(taskInfoData, showProgress, "task_map_optionalTask");
	}

	private string GetTaskNodeTargetText(TaskInfoData taskInfoData, bool showProgress, string optionalTaskWordKey)
	{
		List<TaskMapTriggerData> customTriggerDatas = AzurWorld.TaskMgr.GetCustomTriggerDatas(taskInfoData.taskId, taskInfoData.nodeId);
		if (customTriggerDatas != null && customTriggerDatas.Count > 0)
		{
			object customTriggerRelativeData = AzurWorld.TaskMgr.GetCustomTriggerRelativeData(customTriggerDatas.get_Item(0));
			if (customTriggerRelativeData != null && customTriggerRelativeData is TaskEntityOpenStory)
			{
				string text = TDWordsTable.Get("ui_task_playstory");
				return ApplyOptionalTaskPrefix(taskInfoData, text, optionalTaskWordKey);
			}
		}
		if (taskInfoData.conditionInfoId == 0L)
		{
			return string.Empty;
		}
		long conditionInfoId = taskInfoData.conditionInfoId;
		if (!TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().HasKey(conditionInfoId))
		{
			return string.Empty;
		}
		TDTaskTarget data = TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(conditionInfoId);
		string text2 = data.desc.value;
		if (taskInfoData.hasTime)
		{
			int nowHour = GameTime.GetNowHour();
			if (taskInfoData.startTime > nowHour || nowHour >= taskInfoData.endTime || taskInfoData.isJumpDay)
			{
				string arg = TDWordsTable.Get("ui_taskcondition_today", Mathf.FloorToInt(taskInfoData.startTime), Mathf.FloorToInt(taskInfoData.endTime));
				text2 = $"{data.desc.value} ({arg})";
			}
			else if (taskInfoData.startTime >= taskInfoData.endTime)
			{
				return TDWordsTable.Get("task_invalid_interaction_time");
			}
		}
		if (taskInfoData.sceneId == AzurWorld.Instance.CurWorldId)
		{
			bool flag = !(taskInfoData.npcShowTime <= 0f) || !(taskInfoData.npcHideTime >= 24f);
			if (!taskInfoData.canTraceNpc & flag)
			{
				string arg2 = TDWordsTable.Get("ui_taskcondition_today", Mathf.FloorToInt(taskInfoData.npcShowTime), Mathf.FloorToInt(taskInfoData.npcHideTime));
				text2 = $"{data.desc.value} ({arg2})";
				if (taskInfoData.hasTime && !((!(taskInfoData.npcShowTime < taskInfoData.npcHideTime)) ? (((float)taskInfoData.startTime <= taskInfoData.npcShowTime && taskInfoData.npcHideTime <= 24f) || (0f <= taskInfoData.npcShowTime && taskInfoData.npcHideTime <= taskInfoData.npcHideTime)) : ((float)taskInfoData.startTime <= taskInfoData.npcShowTime && taskInfoData.npcHideTime <= taskInfoData.npcHideTime)))
				{
					return TDWordsTable.Get("task_interaction_time_error");
				}
			}
		}
		if (TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(data.stepId))
		{
			TDTaskStep data2 = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(data.stepId);
			List<int> mutexSpawnerIdList = data2.mutexSpawnerIdList;
			if (mutexSpawnerIdList != null)
			{
				for (int i = 0; i < mutexSpawnerIdList.Count; i++)
				{
					int spawnerId = mutexSpawnerIdList.get_Item(i);
					if (AzurWorld.TaskMgr.CheckObjectIsOccupied(spawnerId, data2.taskId))
					{
						int taskEntityMutex = AzurWorld.TaskMgr.GetTaskEntityMutex(spawnerId);
						if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskEntityMutex) && TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskEntityMutex).type == 1)
						{
							text2 = TDWordsTable.Get("task_occupied_tips");
						}
					}
				}
			}
		}
		if (showProgress && data.param == 1 && data.descCount == 0)
		{
			int maxValue = taskInfoData.maxValue;
			if (maxValue > 0)
			{
				int num = (taskInfoData.isComplate ? maxValue : taskInfoData.nowValue);
				text2 = $"{text2}  {num}/{maxValue}";
			}
		}
		if (showProgress && data.descCount == 1)
		{
			int mergeTargetCount = taskInfoData.mergeTargetCount;
			if (mergeTargetCount > 0)
			{
				int mergeTargetFinish = taskInfoData.mergeTargetFinish;
				text2 = $"{text2}  {mergeTargetFinish}/{mergeTargetCount}";
			}
		}
		return ApplyOptionalTaskPrefix(taskInfoData, text2, optionalTaskWordKey);
	}

	private static string ApplyOptionalTaskPrefix(TaskInfoData taskInfoData, string text, string optionalTaskWordKey)
	{
		string text2 = TDWordsTable.Get(optionalTaskWordKey);
		if (!taskInfoData.isUnneed || string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2) || text.StartsWith(text2, StringComparison.Ordinal))
		{
			return text;
		}
		return text2 + text;
	}

	public bool CheckIsDisableInteractTransfer(WorldEntity csEntity)
	{
		if (csEntity != null && csEntity.worldData != null)
		{
			int num = AzurWorld.TaskMgr.CheckTaskDisableInteractTransfer(csEntity.worldData.worldMapId, csEntity.worldData.worldType);
			if (num != 0)
			{
				ShowDisableTransferMsg(num);
				return true;
			}
		}
		return false;
	}

	public bool CheckIsDisableMapTransfer()
	{
		int num = AzurWorld.TaskMgr.CheckTaskDisableMapTransfer();
		if (num != 0)
		{
			ShowDisableTransferMsg(num);
			return true;
		}
		if (LuaShitManager.PlayerManager.DoFunc<bool>("inKiBoTransformMainControl"))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_transform_06"));
			return true;
		}
		return false;
	}

	private void ShowDisableTransferMsg(int taskId)
	{
		string arg = string.Empty;
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			arg = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).name.value;
		}
		AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_task_disabletransfer", arg));
	}

	public bool CheckIsDisableSystem(int systemId, bool noTip = false)
	{
		if (AzurWorld.FeatureControlMgr.CheckFunctionDisable(systemId))
		{
			if (!noTip)
			{
				string arg = systemId.ToString();
				if (TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetInstance().HasKey(systemId))
				{
					arg = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).name.value;
				}
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_task_disablesystemfunction", arg));
			}
			return true;
		}
		return false;
	}

	public void UnregisterCallBack(long registerId)
	{
		if (callBackList != null)
		{
			callBackList.Remove(registerId);
		}
	}

	public void RegisterParamCallBack(long registerId, Action<string> callBack)
	{
		if (paramFuncList != null)
		{
			paramFuncList.set_Item(registerId, callBack);
		}
	}

	public void UnregisterParamCallBack(long registerId)
	{
		if (paramFuncList != null)
		{
			paramFuncList.Remove(registerId);
		}
	}

	public void RegisterPageOpenCallBack(long registerId, Action<string> callBack)
	{
		if (pageOpenFuncList != null)
		{
			pageOpenFuncList.set_Item(registerId, callBack);
		}
	}

	public void UnregisterPageOpenCallBack(long registerId)
	{
		if (pageOpenFuncList != null)
		{
			pageOpenFuncList.Remove(registerId);
		}
	}

	public void OpenTaskPhotoPage(TaskCondPhotoSceneData insetData, Vector3 oriPos, Vector3 targetPos, int targetEntity, Action<bool> callBack)
	{
		if (insetData == null)
		{
			callBack?.Invoke(obj: false);
			return;
		}
		long targetNpcId = insetData.targetNpcId;
		int targetRange = insetData.targetRange;
		long npcId = insetData.npcId;
		bool isSuccess = false;
		bool isPhotoFinish = false;
		Vector3 value = new Vector3(oriPos.x, oriPos.y, oriPos.z);
		Vector3 value2 = new Vector3(targetPos.x, targetPos.y, targetPos.z);
		LuaUIOptions luaUIOptions = ClassManager.Get<LuaUIOptions>();
		luaUIOptions.table = LuaManager.GetLuaEnv().NewTable();
		luaUIOptions.table.Set("isPhotoTask", value: true);
		UIManager.Open("pagePhoto", luaUIOptions);
		if (targetNpcId != 0L || targetRange != 0)
		{
			LuaUIOptions luaUIOptions2 = ClassManager.Get<LuaUIOptions>();
			luaUIOptions2.table = LuaManager.GetLuaEnv().NewTable();
			luaUIOptions2.table.Set<string, Action<bool>>("callback", (bool tempOver) =>
			{
				isSuccess = tempOver;
			});
			luaUIOptions2.table.Set("targetEntityId", targetEntity);
			luaUIOptions2.table.Set("targetRange", targetRange);
			luaUIOptions2.table.Set("npcId", npcId);
			luaUIOptions2.table.Set("oriPos", value);
			luaUIOptions2.table.Set("targetPos", value2);
			UIManager.Open("pagePhotographScene", luaUIOptions2);
		}
		photographFinish = () =>
		{
			if (isSuccess)
			{
				isPhotoFinish = true;
				callBack?.Invoke(isPhotoFinish);
				UIManager.Close("pagePhoto");
				photographFinish = null;
			}
		};
		onEvent_hidePage = (string pageName) =>
		{
			if (pageName == "pagePhoto")
			{
				callBack?.Invoke(isPhotoFinish);
				if (UIManager.GetPage("pagePhotographScene") != null)
				{
					UIManager.Close("pagePhotographScene");
				}
			}
		};
		hidePage = onEvent_hidePage;
	}

	public void RemovePhotographFinish()
	{
		photographFinish = null;
	}

	public void TransmitSceneEnd(int sceneId)
	{
		transmitCallBack?.Invoke();
	}

	public void SetIsNewTaskRunnning(bool hasNew)
	{
		_ = hasNewTask;
		hasNewTask = hasNew;
	}

	public bool GetIsNewTaskRunnning()
	{
		return hasNewTask;
	}

	public void SetModuleAnimBlock(bool isBlock)
	{
		isAnimBlock = true;
	}

	public bool GetModuleAnimBlock()
	{
		return isAnimBlock;
	}

	public Dictionary<int, Lens.Gameplay.UI.TaskItem> GetTaskPropDic()
	{
		taskPropNum.Clear();
		List<Lens.Gameplay.UI.TaskItem> taskItems = AzurWorld.TaskMgr.GetTaskItems();
		for (int i = 0; i < taskItems.Count; i++)
		{
			taskPropNum.Add(taskItems.get_Item(i).itemId, taskItems.get_Item(i));
		}
		return taskPropNum;
	}

	public int GetTaskPropNum(int propId)
	{
		List<Lens.Gameplay.UI.TaskItem> taskItems = AzurWorld.TaskMgr.GetTaskItems();
		for (int i = 0; i < taskItems.Count; i++)
		{
			if (taskItems.get_Item(i).itemId == propId)
			{
				return taskItems.get_Item(i).itemNum;
			}
		}
		return 0;
	}

	private void OnEvent_photographFinish()
	{
		if (UIManager.IsPageShowed("pagePhotographScene") && photographFinish != null)
		{
			photographFinish();
		}
	}

	private void OnEventOpenedPage(EUIStatus id, VarList args)
	{
		string obj = args?.GetString(0) ?? string.Empty;
		if (pageOpenFuncList != null && pageOpenFuncList.Count > 0)
		{
			List<Action<string>> list = new List<Action<string>>(pageOpenFuncList.Values);
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i)?.Invoke(obj);
			}
		}
	}

	private void OnEventClosedPage(EUIStatus id, VarList args)
	{
		string text = args?.GetString(0) ?? string.Empty;
		VarList varList = VarList.Get();
		varList.AddString(text);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnInteractPageClose, varList);
		if (paramFuncList != null && paramFuncList.Count > 0)
		{
			List<Action<string>> list = new List<Action<string>>(paramFuncList.Values);
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i)?.Invoke(text);
			}
		}
		Action<string> action = hidePage ?? onEvent_hidePage;
		hidePage = null;
		onEvent_hidePage = null;
		action?.Invoke(text);
	}

	private void OnEventSetCurrentTracedTask(ETaskEvent type, VarList deleteList)
	{
		if (deleteList != null && deleteList.count > 0)
		{
			SetCurrentSelectedTaskId(deleteList.GetInt(0));
		}
		OnEventTaskAllExecuteOver(ETaskEvent.None, null);
	}

	public void OnEventTaskAllExecuteOver(ETaskEvent type, VarList deleteList)
	{
		if (type == ETaskEvent.TaskServerDataSync)
		{
			uint[] array = StoreManager.GetStore<TaskStore>()?.GetLatestServerNewTaskIds();
			if (!m_hasCapturedInitialServerTaskIds)
			{
				List<int> taskExecuteTaskId = AzurWorld.TaskMgr.GetTaskExecuteTaskId(filter: false);
				for (int i = 0; i < taskExecuteTaskId.Count; i++)
				{
					m_initialServerTaskIds.Add(taskExecuteTaskId.get_Item(i));
				}
				if (array != null)
				{
					for (int j = 0; j < array.Length; j++)
					{
						m_initialServerTaskIds.Add((int)array[j]);
					}
				}
				m_hasCapturedInitialServerTaskIds = true;
			}
			if (array != null)
			{
				for (int k = 0; k < array.Length; k++)
				{
					int item = (int)array[k];
					m_serverConfirmedNewTaskIds.Add(item);
				}
			}
		}
		TryHandleTradingStationGuideServerSync(type);
		AzurWorld.TaskMgr.RefreshTaskTraceInfo();
		if (!AzurWorld.TaskMgr.RequestDungeonTaskHudRefreshIfNeeded())
		{
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshUITask);
			CheckRedTipTreeRegisterStatus();
		}
	}

	public void OnEventTaskLoadOver(ETaskEvent type, VarList deleteList)
	{
		m_isInitialTaskLoadCompleted = true;
		if (AzurWorld.TaskMgr.HasExecuteTaskById(402001))
		{
			m_hasHandledTradingStationGuideTrace = true;
		}
		RefreshNewTask();
		CheckRedTipTreeRegisterStatus();
	}

	private void TryHandleTradingStationGuideServerSync(ETaskEvent type)
	{
		if (type == ETaskEvent.TaskServerDataSync)
		{
			TaskStore store = StoreManager.GetStore<TaskStore>();
			if (store != null && store.IsNewTaskInLatestServerSync(402001) && m_isInitialTaskLoadCompleted)
			{
				TryTraceTradingStationGuideTask();
			}
		}
	}

	private void OnEventTaskRealFinished(ETaskEvent type, VarList deleteList)
	{
		LuaShitManager.TaskStore.DoAction("call", "taskRealFinished");
		CheckRedTipTreeRegisterStatus();
		PlayTaskStateAudio(TaskAudioType.Finished);
	}

	private void OnEventTaskAccepted(ETaskEvent type, VarList deleteList)
	{
		PlayTaskStateAudio(TaskAudioType.Accept);
		if (deleteList != null && deleteList.count > 0)
		{
			m_realAcceptedTaskIds.Add(deleteList.GetInt(0));
		}
		if (deleteList != null && deleteList.count > 0 && deleteList.GetInt(0) == 402001)
		{
			TryTraceTradingStationGuideTask();
		}
	}

	private bool HasRealTaskTraceStartSource(int taskId)
	{
		if (taskId <= 0)
		{
			return false;
		}
		TaskStore store = StoreManager.GetStore<TaskStore>();
		bool flag = m_consumedRealTaskTraceStarts.Contains(taskId);
		bool flag2 = m_realAcceptedTaskIds.Contains(taskId);
		bool flag3 = m_initialServerTaskIds.Contains(taskId);
		bool flag4 = m_serverConfirmedNewTaskIds.Contains(taskId);
		bool flag5 = store?.IsNewTaskInLatestServerSync(taskId) ?? false;
		if (m_initialPlayerTaskTraceStarts.Contains(taskId))
		{
			return true;
		}
		if (flag)
		{
			return false;
		}
		bool flag6 = m_hasCapturedInitialServerTaskIds && !flag3 && (flag4 | flag5);
		return flag2 | flag6;
	}

	public bool TryConsumeRealTaskTraceStart(int taskId)
	{
		if (!HasRealTaskTraceStartSource(taskId))
		{
			return false;
		}
		bool flag = m_initialPlayerTaskTraceStarts.Contains(taskId);
		m_consumedRealTaskTraceStarts.Add(taskId);
		m_initialPlayerTaskTraceStarts.Remove(taskId);
		if (flag)
		{
			AzurWorld.TaskMgr.CompleteInitialTaskExecution();
		}
		return true;
	}

	private void TryTraceTradingStationGuideTask()
	{
		if (!m_hasHandledTradingStationGuideTrace)
		{
			m_hasHandledTradingStationGuideTrace = true;
			TraceTradingStationGuideTask();
		}
	}

	private void TraceTradingStationGuideTask()
	{
		int num = 0;
		List<int> nowTransTaskIdList = AzurWorld.TaskMgr.GetNowTransTaskIdList();
		for (int i = 0; i < nowTransTaskIdList.Count; i++)
		{
			int num2 = nowTransTaskIdList.get_Item(i);
			if (num2 != 402001 && TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num2))
			{
				TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num2);
				if (data != null && data.type == 2)
				{
					num = num2;
					break;
				}
			}
		}
		TaskStore taskStore = StoreManager.GetStore<TaskStore>();
		if (num > 0)
		{
			taskStore.DisposeTraceTask(num, () =>
			{
				OnTradingStationGuideOldTraceDisposed(taskStore);
			});
		}
		else
		{
			SetTradingStationGuideTaskTrace(taskStore);
		}
	}

	private void OnTradingStationGuideOldTraceDisposed(TaskStore taskStore)
	{
		SetTradingStationGuideTaskTrace(taskStore);
	}

	private void SetTradingStationGuideTaskTrace(TaskStore taskStore)
	{
		if (AzurWorld.TaskMgr.GetIsTraceTask(402001))
		{
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.SetCurrentTracedTask, VarList.Get() < 402001);
		}
		else
		{
			taskStore.SetTraceTask(402001);
		}
	}

	private void OnEventTaskFinished(ETaskEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num))
		{
			return;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
		bool flag = AzurWorld.TaskMgr.GetIsTraceTask(num) || StoreManager.GetStore<TaskStore>().WasTracedTaskDeletedInLatestServerSync(num);
		if (!(data == null) && data.type != 1)
		{
			if ((data.newShow != 0) | flag)
			{
				StoreManager.GetStore<MainCityTaskUIControlStore>().SetPendingCompletedTask(num);
				VarList varList = VarList.Get();
				varList.AddInt(1);
				varList.AddInt(num);
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.EndCurrTrace, varList);
			}
			CheckRedTipTreeRegisterStatus();
		}
	}

	private void OnEventStopTaskAudio(EWorldEvent type, VarList deleteList)
	{
		if (m_PlayingWrap.IsValid())
		{
			m_PlayingWrap.Stop();
		}
	}

	public int GetSelectedTaskIdRaw()
	{
		return currentSelectedTaskId;
	}

	public void SetCurrentSelectedTaskId(int taskId)
	{
		if ((AzurWorld.DungeonMgr == null || !AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene()) && taskId > 0 && AzurWorld.TaskMgr.GetShowTraceTaskList().Contains(taskId))
		{
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).type == 1)
			{
				currentSelectedTraceType = ETaskSelectedType.MainTask;
			}
			else
			{
				currentSelectedTraceType = ETaskSelectedType.NonMainTask;
			}
			currentSelectedTaskId = taskId;
		}
	}

	internal void PrepareExplicitTraceTaskSelection(int taskId, bool suppressRealTaskTraceStart = false)
	{
		m_consumedRealTaskTraceStarts.Contains(taskId);
		if (suppressRealTaskTraceStart)
		{
			TryConsumeRealTaskTraceStart(taskId);
		}
		else
			_ = 0;
		m_consumedRealTaskTraceStarts.Contains(taskId);
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			_ = data.newShow;
		}
		m_realAcceptedTaskIds.Contains(taskId);
		m_serverConfirmedNewTaskIds.Contains(taskId);
		m_consumedRealTaskTraceStarts.Contains(taskId);
		m_initialServerTaskIds.Contains(taskId);
		StoreManager.GetStore<TaskStore>()?.IsNewTaskInLatestServerSync(taskId);
		m_pendingTraceStartNonMainTaskId = ((data != null && data.type != 1) ? taskId : (-1));
	}

	private static bool IsSilentManualTraceStartTask(int taskId)
	{
		if (taskId <= 0 || !TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return false;
		}
		return TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).newShow == 0;
	}

	internal void CancelExplicitTraceTaskSelection(int taskId)
	{
		if (m_pendingTraceStartNonMainTaskId == taskId)
		{
			m_pendingTraceStartNonMainTaskId = -1;
		}
	}

	public int GetCurrentSelectedTraceTaskId()
	{
		if (AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene())
		{
			return currentSelectedTaskId;
		}
		List<int> showTraceTaskHudList = AzurWorld.TaskMgr.GetShowTraceTaskHudList();
		if (showTraceTaskHudList.Count <= 0)
		{
			currentSelectedTaskId = -1;
			currentSelectedTraceType = ETaskSelectedType.None;
			return currentSelectedTaskId;
		}
		if (showTraceTaskHudList.Count > 0 && !showTraceTaskHudList.Contains(currentSelectedTaskId) && currentSelectedTaskId != -1)
		{
			if (currentSelectedTraceType == ETaskSelectedType.MainTask)
			{
				if (showTraceTaskHudList.get_Item(0) > 0)
				{
					currentSelectedTaskId = showTraceTaskHudList.get_Item(0);
				}
				else if (showTraceTaskHudList.Count > 1)
				{
					currentSelectedTaskId = showTraceTaskHudList.get_Item(1);
					currentSelectedTraceType = ETaskSelectedType.NonMainTask;
				}
				else
				{
					currentSelectedTaskId = -1;
					currentSelectedTraceType = ETaskSelectedType.None;
				}
			}
			else if (currentSelectedTraceType == ETaskSelectedType.NonMainTask)
			{
				if (showTraceTaskHudList.Count > 1)
				{
					currentSelectedTaskId = showTraceTaskHudList.get_Item(1);
				}
				else if (showTraceTaskHudList.get_Item(0) > 0)
				{
					currentSelectedTaskId = showTraceTaskHudList.get_Item(0);
					currentSelectedTraceType = ETaskSelectedType.MainTask;
				}
				else
				{
					currentSelectedTaskId = -1;
					currentSelectedTraceType = ETaskSelectedType.None;
				}
			}
			else if (showTraceTaskHudList.get_Item(0) > 0)
			{
				currentSelectedTaskId = showTraceTaskHudList.get_Item(0);
				currentSelectedTraceType = ETaskSelectedType.MainTask;
			}
			else if (showTraceTaskHudList.Count > 1)
			{
				currentSelectedTaskId = showTraceTaskHudList.get_Item(1);
				currentSelectedTraceType = ETaskSelectedType.NonMainTask;
			}
		}
		return currentSelectedTaskId;
	}

	public void StopAllAnimationProcess()
	{
		taskStateMachine.StopProcess();
	}

	public void RequestPlayMainTraceTaskAnim(int taskAnimType, int taskAnimState, int taskChangeAnimState, int taskId, int nodeIds, Dictionary<int, TaskTargetChangeType> index2TaskDetailState, ITaskAnimationHandler cellTask, bool isJustCompletetSingleTarget = false)
	{
		if (Enum.IsDefined(typeof(TaskAnimType), taskAnimType) && Enum.IsDefined(typeof(TaskAnimState), taskAnimState))
		{
			if (taskStateMachine == null)
			{
				taskStateMachine = new TaskStateMachine();
			}
			taskStateMachine.PushMainTaskHandleOrder((TaskAnimType)taskAnimType, (TaskAnimState)taskAnimState, (TaskChangeStateType)taskChangeAnimState, taskId, nodeIds, (index2TaskDetailState != null) ? new Dictionary<int, TaskTargetChangeType>(index2TaskDetailState) : new Dictionary<int, TaskTargetChangeType>(), cellTask, isJustCompletetSingleTarget);
		}
		else
		{
			MJLog.LogError("[TaskExec][UILogicModule] 主线任务栏播放类型转换失败 taskAnimType：{0}，taskAnimState：{1}", taskAnimType, taskAnimState, ELogModule.ModuleTask);
		}
	}

	public void RequestPlayNonMainTraceTaskAnim(int taskAnimType, int taskAnimState, int taskChangeAnimState, int taskId, int nodeIds, Dictionary<int, TaskTargetChangeType> index2TaskDetailState, ITaskAnimationHandler cellTask, bool isJustCompletetSingleTarget = false)
	{
		if (Enum.IsDefined(typeof(TaskAnimType), taskAnimType) && Enum.IsDefined(typeof(TaskAnimState), taskAnimState))
		{
			if (taskStateMachine == null)
			{
				taskStateMachine = new TaskStateMachine();
			}
			taskStateMachine.PushNonMainTaskHandleOrder((TaskAnimType)taskAnimType, (TaskAnimState)taskAnimState, (TaskChangeStateType)taskChangeAnimState, taskId, nodeIds, (index2TaskDetailState != null) ? new Dictionary<int, TaskTargetChangeType>(index2TaskDetailState) : new Dictionary<int, TaskTargetChangeType>(), cellTask, isJustCompletetSingleTarget);
		}
		else
		{
			MJLog.LogError("[TaskExec][UILogicModule] 非主线任务栏播放类型转换失败 taskAnimType：{0}，taskAnimState：{1}", taskAnimType, taskAnimState, ELogModule.ModuleTask);
		}
	}

	public bool IsMainTraceTaskIsRunningEnd()
	{
		return taskStateMachine.MainTaskIsRunningEnd();
	}

	public bool IsNonMainTraceTaskIsRunningEnd()
	{
		return taskStateMachine.NonMainTaskIsRunningEnd();
	}

	public void RefreshNewTask()
	{
		bool flag = IsFristNewTask(out var newTaskId);
		bool flag2 = StoreManager.GetStore<TaskStore>().TryGetTracedNewTaskInLatestServerSync(out var _);
		if (flag && !isTraceingTask.Contains(newTaskId))
		{
			bool num = StoreManager.GetStore<MainCityTaskUIControlStore>().HasCurrentTraceTarget() | flag2;
			int num2 = ((taskIds.Count > 1) ? taskIds.get_Item(1) : (-1));
			if (num)
			{
				AddNewTaskCache(newTaskId);
				VarList varList = VarList.Get();
				varList.AddInt(newTaskId);
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.NewTaskComeInRefresh, varList);
			}
			else if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(newTaskId) && num2 == -1)
			{
				AutoTrace(newTaskId);
			}
		}
	}

	public int GetNextTaskId()
	{
		return StoreManager.GetStore<TaskStore>().GetNextMainId();
	}

	private bool IsEndTaskNode(int taskId, int nodeId)
	{
		return AzurWorld.TaskMgr.GetNodeType(taskId, nodeId) == 50;
	}

	private bool IsTaskHasCondition(int taskId)
	{
		List<int> param = AzurWorld.TaskMgr.GetTaskIsOpenCondition(taskId).param;
		int num = 0;
		for (int i = 0; i < param.Count; i += 2)
		{
			if (param.get_Item(i) <= 0)
			{
				continue;
			}
			TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(param.get_Item(i));
			if (data != null)
			{
				bool flag = false;
				string name = data.name;
				if (name == "CompleteTask")
				{
					flag = AzurWorld.TaskMgr.IsTaskFinish(param.get_Item(i + 1));
				}
				else if (name == "Level")
				{
					flag = AzurWorld.playerMgr.myPlayerData.baseInfoData.level >= param.get_Item(i + 1);
				}
				if (!flag)
				{
					num++;
				}
			}
		}
		return num > 0;
	}

	public bool IsFristNewTask(out int newTaskId)
	{
		newTaskId = -1;
		List<int> taskExecuteTaskId = AzurWorld.TaskMgr.GetTaskExecuteTaskId();
		for (int i = 0; i < taskExecuteTaskId.Count; i++)
		{
			int num = taskExecuteTaskId.get_Item(i);
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
			if (data.newShow == 1 && data.type != 3)
			{
				bool flag = AzurWorld.TaskMgr.CheckTaskIsNew(num);
				if (flag)
				{
					newTaskId = num;
					return flag;
				}
			}
		}
		return false;
	}

	public void RefreshModuleTaskState()
	{
		nodeIds.Clear();
		List<int> showTraceTaskHudList = AzurWorld.TaskMgr.GetShowTraceTaskHudList();
		for (int i = 0; i < showTraceTaskHudList.Count; i++)
		{
			nodeIds.Add(AzurWorld.TaskMgr.GetExcuteNode(showTraceTaskHudList.get_Item(i)));
		}
		RefreshModuleTaskData(showTraceTaskHudList, nodeIds);
	}

	private void RefreshModuleTaskData(List<int> moduleTaskIds, List<int> nodeIds)
	{
		moduleTaskData.Clear();
		if (updateTaskInfoDatas.Count < moduleTaskIds.Count)
		{
			for (int i = updateTaskInfoDatas.Count; i < moduleTaskIds.Count; i++)
			{
				updateTaskInfoDatas.Add(new List<TaskInfoData>());
			}
		}
		for (int j = 0; j < moduleTaskIds.Count; j++)
		{
			updateTaskInfoDatas.get_Item(j).Clear();
			taskInfoDatas.Clear();
			if (nodeIds.get_Item(j) > 0)
			{
				taskInfoDatas = AzurWorld.TaskMgr.GetNodeInfoParam(moduleTaskIds.get_Item(j), nodeIds.get_Item(j));
			}
			for (int k = 0; k < taskInfoDatas.Count; k++)
			{
				TaskInfoData item = taskInfoDatas.get_Item(k);
				updateTaskInfoDatas.get_Item(j).Add(item);
			}
			(int, int, List<TaskInfoData>) item2 = (moduleTaskIds.get_Item(j), nodeIds.get_Item(j), updateTaskInfoDatas.get_Item(j));
			moduleTaskData.Add(item2);
		}
	}

	private bool CompareTaskInfoDatas(List<TaskInfoData> currentTaskTarget, List<TaskInfoData> newTaskTarget, ref TraceTaskModuleChangeData traceTaskModuleChangeData, int nodeId)
	{
		if (currentTaskTarget == null && newTaskTarget == null)
		{
			return true;
		}
		if (currentTaskTarget == null && newTaskTarget != null)
		{
			return true;
		}
		if (currentTaskTarget != null && newTaskTarget == null)
		{
			return true;
		}
		if (currentTaskTarget.Count != newTaskTarget.Count)
		{
			return true;
		}
		traceTaskModuleChangeData.targetChangeType = new List<TaskTargetChangeType>(currentTaskTarget.Count);
		traceTaskModuleChangeData.targetIndex = new List<int>(currentTaskTarget.Count);
		bool result = true;
		bool hasTargetCompleted = false;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < currentTaskTarget.Count; i++)
		{
			if (!currentTaskTarget.get_Item(i).isUnneed)
			{
				num2++;
			}
		}
		bool allTargetsCompleted = AreAllRequiredTargetsCompleted(newTaskTarget);
		for (int j = 0; j < currentTaskTarget.Count; j++)
		{
			traceTaskModuleChangeData.targetIndex.Add(newTaskTarget.get_Item(j).index);
			if (currentTaskTarget.get_Item(j).isComplate && newTaskTarget.get_Item(j).isComplate)
			{
				traceTaskModuleChangeData.targetChangeType.Add(TaskTargetChangeType.TargetAlreadyCompleted);
				if (!currentTaskTarget.get_Item(j).isUnneed)
				{
					num++;
				}
			}
			else if (currentTaskTarget.get_Item(j).isComplate != newTaskTarget.get_Item(j).isComplate)
			{
				if (!currentTaskTarget.get_Item(j).isComplate && newTaskTarget.get_Item(j).isComplate)
				{
					hasTargetCompleted = true;
				}
				TaskTargetChangeType targetCompletionChangeType = GetTargetCompletionChangeType(newTaskTarget.get_Item(j), nodeId, allTargetsCompleted);
				traceTaskModuleChangeData.targetChangeType.Add(targetCompletionChangeType);
				if (targetCompletionChangeType == TaskTargetChangeType.TargetProgress && !currentTaskTarget.get_Item(j).isComplate && newTaskTarget.get_Item(j).isComplate)
				{
					traceTaskModuleChangeData.playTaskUpdateAnim = true;
				}
				if (!currentTaskTarget.get_Item(j).isUnneed)
				{
					num++;
				}
				result = false;
			}
			else if (currentTaskTarget.get_Item(j).nowValue != newTaskTarget.get_Item(j).nowValue)
			{
				traceTaskModuleChangeData.targetChangeType.Add(TaskTargetChangeType.TargetProgress);
				result = false;
			}
			else if (currentTaskTarget.get_Item(j).mergeTarget == newTaskTarget.get_Item(j).mergeTarget)
			{
				if (currentTaskTarget.get_Item(j).mergeTargetFinish != newTaskTarget.get_Item(j).mergeTargetFinish)
				{
					traceTaskModuleChangeData.targetChangeType.Add(TaskTargetChangeType.TargetProgress);
					result = false;
				}
				else
				{
					traceTaskModuleChangeData.targetChangeType.Add(TaskTargetChangeType.None);
				}
			}
			else
			{
				traceTaskModuleChangeData.targetChangeType.Add(TaskTargetChangeType.None);
			}
		}
		traceTaskModuleChangeData.hasTargetCompleted = hasTargetCompleted;
		return result;
	}

	private static bool AreAllRequiredTargetsCompleted(List<TaskInfoData> targets)
	{
		if (targets == null || targets.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < targets.Count; i++)
		{
			if (!targets.get_Item(i).isUnneed && !targets.get_Item(i).isComplate)
			{
				return false;
			}
		}
		return true;
	}

	private static TaskTargetChangeType GetTargetCompletionChangeType(TaskInfoData target, int nodeId, bool allTargetsCompleted)
	{
		if (!allTargetsCompleted || target.isUnneed || !target.isComplate || (!target.mergeTarget && !AzurWorld.TaskMgr.HasTaskNodeCompletionActions(target.taskId, nodeId)) || AzurWorld.TaskMgr.CheckTaskNodeIsFinished(target.taskId, nodeId))
		{
			return TaskTargetChangeType.TargetCompleted;
		}
		return TaskTargetChangeType.TargetProgress;
	}

	public List<TraceTaskModuleChangeData> TaskShowChangeResult()
	{
		return moduleShowData;
	}

	private void AutoTrace(int newTaskId)
	{
		CSTaskTrace cSTaskTrace = ProtoFactory.Get<CSTaskTrace>();
		cSTaskTrace.taskId = (uint)newTaskId;
		cSTaskTrace.isTrace = true;
		isTraceingTask.Add(newTaskId);
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskClientTrace, cSTaskTrace, (int errorCode, object _obj) =>
		{
		});
	}

	public void AddNewTaskCache(int newTaskId)
	{
		if (!waitNewTaskIds.Contains(newTaskId))
		{
			waitNewTaskIds.Add(newTaskId);
		}
	}

	public void RemoveNewTaskCache(int newTaskId)
	{
		waitNewTaskIds.Remove(newTaskId);
	}

	public bool GetCahceNewTaskCache(out int newTaskId)
	{
		newTaskId = -1;
		if (waitNewTaskIds.Count > 0)
		{
			newTaskId = waitNewTaskIds.get_Item(0);
			waitNewTaskIds.RemoveAt(0);
			return true;
		}
		return false;
	}

	public bool PeekNewTaskCache(out int newTaskId)
	{
		newTaskId = -1;
		if (waitNewTaskIds.Count > 0)
		{
			newTaskId = waitNewTaskIds.get_Item(0);
			return true;
		}
		return false;
	}

	public bool CheckTimeCondition(int taskId)
	{
		List<TaskInfoData> executeNodeInfoParam = AzurWorld.TaskMgr.GetExecuteNodeInfoParam(taskId);
		int nowHour = GameTime.GetNowHour();
		bool result = true;
		if (executeNodeInfoParam != null)
		{
			foreach (TaskInfoData item in executeNodeInfoParam)
			{
				if (item.hasTime && (item.startTime > nowHour || nowHour >= item.endTime || item.isJumpDay))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public void PlayTaskStateAudio(TaskAudioType type)
	{
		if (m_PlayingWrap.IsValid())
		{
			m_PlayingWrap.Stop();
		}
		if ((AzurWorld.StoryMgr == null || !AzurWorld.StoryMgr.IsPlaying) && (AzurWorld.TaskMgr == null || !AzurWorld.TaskMgr.IsWaitPlayStory()) && !BlackMaskManager.Instance.IsShowing(EBlackMaskSource.TaskBlack) && !BlackMaskManager.Instance.IsShowing(EBlackMaskSource.StoryStart) && !BlackMaskManager.Instance.IsShowing(EBlackMaskSource.StoryEnd) && !BlackMaskManager.Instance.IsShowing(EBlackMaskSource.Transfer) && !BlackMaskManager.Instance.IsShowing(EBlackMaskSource.SceneChange) && !BlackMaskManager.Instance.IsShowing(EBlackMaskSource.Reconnect))
		{
			m_PlayingWrap = AudioManager.Play(type switch
			{
				TaskAudioType.Accept => TaskNewAudioSFX, 
				TaskAudioType.Finished => TaskFinishedAudioSFX, 
				TaskAudioType.NodeChange => TaskNodeCompleteAudioSFX, 
				_ => TaskNewAudioSFX, 
			}, CameraManager.mainCamera.gameObject);
		}
	}

	private void PlayTaskTargetCompletedAudio(int taskId, int nodeId)
	{
		AudioManager.Play("Play_SFX_System_HUD_Mission_PartFinish");
	}

	public void CheckRedTipTreeRegisterStatus()
	{
		if (m_reddotTree.Count == 0)
		{
			RegisterRedTipStatus();
		}
		else
		{
			MarkTabReddotStatus(0, all: true);
		}
	}

	public void RegisterRedTipStatus()
	{
		m_gameEventStore = LuaShitManager.L_GameEventStore;
		foreach (KeyValuePair<int, TDTaskType> item in TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance())
		{
			if (item.Value.show != 0 && item.Value.id != 1 && item.Value.id != 3)
			{
				string text = ZString.Format("TaskTab_{0}", item.Value.id);
				AzurWorld.RedDotMgr.RegistRedDot(text, GetTaskReddotStatusCallback, isRefresh: true);
				m_reddotTree.Add(text);
			}
		}
	}

	public bool GetTaskReddotStatusCallback(RedDotNode node)
	{
		int num = int.Parse(node.name.Split('_')[1]);
		bool flag = true;
		List<int> curTaskIdsByTabType = GetCurTaskIdsByTabType(num);
		if (curTaskIdsByTabType == null || curTaskIdsByTabType.Count < 1)
		{
			return false;
		}
		for (int i = 0; i < curTaskIdsByTabType.Count; i++)
		{
			int num2 = curTaskIdsByTabType.get_Item(i);
			if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num2))
			{
				continue;
			}
			bool flag2 = false;
			double num3 = 0.0;
			switch (num)
			{
			case 2:
			{
				if (AzurWorld.TaskMgr.TryGetTaskEndTime(num2, out var endTime))
				{
					flag2 = true;
					num3 = TimeUtility.DateTimeToTimestamp(endTime);
				}
				break;
			}
			case 4:
			{
				int externParams = AzurWorld.TaskMgr.GetExternParams(num2, 1);
				LuaTable luaTable = m_gameEventStore.DoFunc<int, LuaTable>("getGameEventData", externParams);
				if (luaTable != null)
				{
					flag2 = true;
					num3 = ConvertEndTimeToTimestamp(luaTable.Get<object>("end_time"));
				}
				break;
			}
			}
			_ = AzurWorld.TaskMgr.GetTaskNodeCommonData(num2).Count;
			_ = 0;
			bool flag3 = flag2 && num3 - TimeUtility.NowServer <= 0.0;
			if ((!flag2 || !flag3) && GameUtil.GetLocalIntVal($"NewTask_{num2}") != 1)
			{
				flag = false;
				break;
			}
		}
		return !flag;
	}

	public void MarkTabReddotStatus(int taskType, bool all = false)
	{
		string text = ZString.Format("TaskTab_{0}", taskType);
		foreach (string item in m_reddotTree)
		{
			if ((text == item) | all)
			{
				AzurWorld.RedDotMgr.MarkDirty(item);
				if (!all)
				{
					break;
				}
			}
		}
	}

	private static double ConvertEndTimeToTimestamp(object endObj)
	{
		if (endObj == null)
		{
			return 0.0;
		}
		if (endObj is int num)
		{
			return num;
		}
		if (endObj is long num2)
		{
			return num2;
		}
		if (endObj is float num3)
		{
			return num3;
		}
		if (endObj is double)
		{
			return (double)endObj;
		}
		if (endObj is DateTime dateTime)
		{
			return TimeUtility.DateTimeToTimestamp(dateTime);
		}
		if (double.TryParse(endObj.ToString(), out var result))
		{
			return result;
		}
		return 0.0;
	}

	public bool RefreshModuleTask()
	{
		moduleShowData.Clear();
		nodeIds.Clear();
		taskIds.Clear();
		List<int> currentTaskHudList = GetCurrentTaskHudList();
		bool isDungeonTaskHud = m_isDungeonTaskHud;
		bool isDungeonTaskEnding = m_isDungeonTaskEnding;
		bool flag = IsDungeonTaskHud(currentTaskHudList);
		if (currentTaskHudList.Count != 0)
		{
			currentTaskHudList.get_Item(0);
			_ = 0;
		}
		for (int i = 0; i < currentTaskHudList.Count; i++)
		{
			nodeIds.Add(AzurWorld.TaskMgr.GetExcuteNode(currentTaskHudList.get_Item(i)));
		}
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = IsFristNewTask(out var newTaskId);
		int num = ((moduleTaskData.Count < currentTaskHudList.Count) ? moduleTaskData.Count : currentTaskHudList.Count);
		int num2 = 0;
		for (num2 = 0; num2 < num; num2++)
		{
			List<TaskInfoData> list = new List<TaskInfoData>();
			if (nodeIds.get_Item(num2) != -1)
			{
				list = AzurWorld.TaskMgr.GetNodeInfoParam(currentTaskHudList.get_Item(num2), nodeIds.get_Item(num2));
			}
			TraceTaskModuleChangeData traceTaskModuleChangeData = new TraceTaskModuleChangeData
			{
				taskId = currentTaskHudList.get_Item(num2)
			};
			bool flag5 = num2 > 0 && m_pendingTraceStartNonMainTaskId == currentTaskHudList.get_Item(num2);
			if (flag5 || moduleTaskData.get_Item(num2).Item1 != currentTaskHudList.get_Item(num2))
			{
				traceTaskModuleChangeData.nodeId = nodeIds.get_Item(num2);
				traceTaskModuleChangeData.targetIndex = null;
				traceTaskModuleChangeData.targetChangeType = null;
				if (flag5)
				{
					bool flag6 = HasRealTaskTraceStartSource(currentTaskHudList.get_Item(num2));
					bool flag7 = IsSilentManualTraceStartTask(currentTaskHudList.get_Item(num2));
					if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(currentTaskHudList.get_Item(num2)))
					{
						_ = TDBaseTable<TDTaskTable, TDTask, int>.GetData(currentTaskHudList.get_Item(num2)).newShow;
					}
					taskIds.Add(currentTaskHudList.get_Item(num2));
					flag2 = true;
					traceTaskModuleChangeData.type = ((flag6 && !flag7) ? TaskChangeStateType.TaskTraceStart : TaskChangeStateType.TaskOnlyRfresh);
				}
				else if (currentTaskHudList.get_Item(num2) == 0)
				{
					taskIds.Add(currentTaskHudList.get_Item(num2));
					flag2 = true;
					traceTaskModuleChangeData.type = TaskChangeStateType.TaskTraceChange;
				}
				else if (IsTaskHasCondition(currentTaskHudList.get_Item(num2)) || (moduleTaskData.get_Item(num2).Item2 == -1 && nodeIds.get_Item(num2) != -1))
				{
					taskIds.Add(currentTaskHudList.get_Item(num2));
					flag2 = true;
					traceTaskModuleChangeData.type = GetNonMainTraceStartType(currentTaskHudList.get_Item(num2), num2 > 0);
					if (AzurWorld.TaskMgr.IsInitialTaskExecution && currentTaskHudList.get_Item(num2) == 106001 && nodeIds.get_Item(num2) > 0)
					{
						m_initialPlayerTaskTraceStarts.Add(currentTaskHudList.get_Item(num2));
					}
				}
				else if (nodeIds.get_Item(num2) == -1)
				{
					taskIds.Add(moduleTaskData.get_Item(num2).Item1);
					traceTaskModuleChangeData.type = TaskChangeStateType.None;
				}
				else
				{
					taskIds.Add(currentTaskHudList.get_Item(num2));
					flag2 = true;
					traceTaskModuleChangeData.type = TaskChangeStateType.TaskTraceChange;
				}
			}
			else if (moduleTaskData.get_Item(num2).Item2 != nodeIds.get_Item(num2))
			{
				taskIds.Add(currentTaskHudList.get_Item(num2));
				traceTaskModuleChangeData.nodeId = nodeIds.get_Item(num2);
				traceTaskModuleChangeData.targetIndex = null;
				traceTaskModuleChangeData.targetChangeType = null;
				if (moduleTaskData.get_Item(num2).Item2 == -1 && !IsEndTaskNode(currentTaskHudList.get_Item(num2), nodeIds.get_Item(num2)))
				{
					if (currentTaskHudList.get_Item(num2) == 106001 && nodeIds.get_Item(num2) == 5)
					{
						m_initialPlayerTaskTraceStarts.Add(currentTaskHudList.get_Item(num2));
					}
					traceTaskModuleChangeData.type = (HasRealTaskTraceStartSource(currentTaskHudList.get_Item(num2)) ? TaskChangeStateType.TaskTraceStart : TaskChangeStateType.TaskNodeStart);
					flag2 = true;
				}
				else if (nodeIds.get_Item(num2) == -1)
				{
					traceTaskModuleChangeData.type = TaskChangeStateType.None;
				}
				else if (IsEndTaskNode(currentTaskHudList.get_Item(num2), nodeIds.get_Item(num2)))
				{
					traceTaskModuleChangeData.type = TaskChangeStateType.TaskTraceEnd;
					nodeIds.set_Item(num2, -1);
					flag2 = true;
				}
				else
				{
					traceTaskModuleChangeData.type = TaskChangeStateType.TaskNodeChange;
					flag2 = true;
				}
			}
			else if (!CompareTaskInfoDatas(moduleTaskData.get_Item(num2).Item3, list, ref traceTaskModuleChangeData, nodeIds.get_Item(num2)))
			{
				taskIds.Add(currentTaskHudList.get_Item(num2));
				traceTaskModuleChangeData.nodeId = nodeIds.get_Item(num2);
				traceTaskModuleChangeData.type = TaskChangeStateType.TaskTargetChange;
				bool flag8 = !m_isReconnectTaskHudRebuild && ShouldDelayRequiredTargetChangeForNodeChange(moduleTaskData.get_Item(num2).Item3, list);
				if (flag8)
				{
					traceTaskModuleChangeData.playTaskUpdateAnim = true;
					traceTaskModuleChangeData.delayRequiredTargetChange = true;
				}
				LogTaskTargetChangeDecision(traceTaskModuleChangeData.taskId, traceTaskModuleChangeData.nodeId, moduleTaskData.get_Item(num2).Item3, list, flag8);
				flag2 = true;
			}
			else
			{
				taskIds.Add(currentTaskHudList.get_Item(num2));
				traceTaskModuleChangeData.nodeId = nodeIds.get_Item(num2);
				if (num2 == 0 && currentTaskHudList.get_Item(num2) == 0)
				{
					traceTaskModuleChangeData.type = TaskChangeStateType.TaskOnlyRfresh;
				}
				else
				{
					traceTaskModuleChangeData.type = TaskChangeStateType.None;
				}
			}
			if (m_isReconnectTaskHudRebuild && traceTaskModuleChangeData.taskId > 0)
			{
				traceTaskModuleChangeData.type = TaskChangeStateType.TaskOnlyRfresh;
			}
			moduleShowData.Add(traceTaskModuleChangeData);
			if (traceTaskModuleChangeData.hasTargetCompleted)
			{
				PlayTaskTargetCompletedAudio(traceTaskModuleChangeData.taskId, traceTaskModuleChangeData.nodeId);
			}
		}
		int num3 = ((moduleTaskData.Count > currentTaskHudList.Count) ? moduleTaskData.Count : currentTaskHudList.Count);
		int num4 = num2;
		if (moduleTaskData.Count != currentTaskHudList.Count)
		{
			for (num4 = num2; num4 < num3; num4++)
			{
				TraceTaskModuleChangeData item = default;
				if (moduleTaskData.Count < currentTaskHudList.Count)
				{
					bool flag9 = num4 == 0;
					if ((nodeIds.get_Item(num4) > 0) | flag9)
					{
						item.taskId = currentTaskHudList.get_Item(num4);
						item.nodeId = nodeIds.get_Item(num4);
						item.targetIndex = null;
						item.type = GetNonMainTraceStartType(currentTaskHudList.get_Item(num4), !flag9);
						if (AzurWorld.TaskMgr.IsInitialTaskExecution && currentTaskHudList.get_Item(num4) == 106001 && nodeIds.get_Item(num4) > 0)
						{
							m_initialPlayerTaskTraceStarts.Add(currentTaskHudList.get_Item(num4));
						}
						taskIds.Add(currentTaskHudList.get_Item(num4));
						flag2 = true;
						flag3 = true;
						isTraceingTask.Remove(currentTaskHudList.get_Item(num4));
						if (m_isReconnectTaskHudRebuild)
						{
							item.type = TaskChangeStateType.TaskOnlyRfresh;
						}
						moduleShowData.Add(item);
					}
				}
				else
				{
					item.taskId = -1;
					item.nodeId = -1;
					item.targetIndex = null;
					item.type = TaskChangeStateType.TaskTraceEnd;
					moduleShowData.Add(item);
					flag2 = true;
				}
			}
		}
		RefreshModuleTaskData(taskIds, nodeIds);
		bool flag10 = (!flag & isDungeonTaskHud) && moduleShowData.Count > 0 && moduleShowData.get_Item(0).taskId <= 0;
		if (currentTaskHudList.Count > 0)
		{
			m_isDungeonTaskEnding = false;
		}
		else if (flag10)
		{
			m_isDungeonTaskEnding = true;
		}
		if ((isDungeonTaskHud != flag && !m_isDungeonTaskEnding) || (isDungeonTaskEnding && currentTaskHudList.Count > 0))
		{
			ClearTaskItemPresentationCache();
		}
		m_isDungeonTaskHud = flag || m_isDungeonTaskEnding;
		if (m_isDungeonTaskEnding && moduleShowData.Count == 0)
		{
			moduleShowData.Add(new TraceTaskModuleChangeData
			{
				type = TaskChangeStateType.TaskTraceEnd,
				taskId = -1,
				nodeId = -1
			});
		}
		bool flag11 = false;
		if (moduleShowData.Count > 0)
		{
			TraceTaskModuleChangeData changeData = moduleShowData.get_Item(0);
			List<TaskItemUIRefreshData> taskListData = ((IsDungeonTask(changeData.taskId) || ((changeData.taskId <= 0) & isDungeonTaskHud)) ? dungeonTaskNodeChange : mainTaskNodeChange);
			bool flag12 = PushTaskData(taskListData, changeData, isMain: true);
			bool flag13 = false;
			if (!flag && moduleShowData.Count > 1)
			{
				flag13 = PushTaskData(subTaskNodeChange, moduleShowData.get_Item(1), isMain: false);
			}
			flag11 = (flag12 | flag13) || GetActiveMainTaskQueue().Count > 1 || GetActiveSubTaskQueue().Count > 1;
		}
		m_isReconnectTaskHudRebuild = false;
		if (flag2 | flag11)
		{
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.UpdateModuleTaskServerData);
			AzurWorld.TaskMgr.DispatchTaskScreenUIRefresh();
		}
		if (flag4)
		{
			bool flag14 = StoreManager.GetStore<TaskStore>().TryGetTracedNewTaskInLatestServerSync(out var _);
			bool flag15 = StoreManager.GetStore<MainCityTaskUIControlStore>().HasCurrentTraceTarget() | flag14;
			int num5 = ((taskIds.Count > 1) ? taskIds.get_Item(1) : (-1));
			if (!isTraceingTask.Contains(newTaskId) & flag15)
			{
				AddNewTaskCache(newTaskId);
				VarList varList = VarList.Get();
				varList.AddInt(newTaskId);
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.NewTaskComeInRefresh, varList);
			}
			else if (!isTraceingTask.Contains(newTaskId) && TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(newTaskId) && num5 == -1)
			{
				AutoTrace(newTaskId);
			}
		}
		EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.SubTaskHUDRefresh);
		if (flag3)
		{
			VarList varList2 = VarList.Get();
			varList2.AddInt(1);
			varList2.AddBool(value: true);
			EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList2);
		}
		return flag2 | flag11;
	}

	private TaskChangeStateType GetNonMainTraceStartType(int taskId, bool isNonMain)
	{
		if (isNonMain && m_pendingTraceStartNonMainTaskId == taskId && IsSilentManualTraceStartTask(taskId))
		{
			return TaskChangeStateType.TaskOnlyRfresh;
		}
		if (isNonMain && m_initialServerTaskIds.Contains(taskId))
		{
			return TaskChangeStateType.TaskOnlyRfresh;
		}
		return TaskChangeStateType.TaskTraceStart;
	}

	public TaskItemUIRefreshData GetFirstMainTaskData()
	{
		List<TaskItemUIRefreshData> activeMainTaskQueue = GetActiveMainTaskQueue();
		return GetFirstValidTaskData(activeMainTaskQueue);
	}

	public TaskChangeStateType GetMainTaskChangeStateType(out TaskItemUIRefreshData newData, out TaskItemUIRefreshData oldData)
	{
		List<TaskItemUIRefreshData> activeMainTaskQueue = GetActiveMainTaskQueue();
		return GetTaskChangeStateType(activeMainTaskQueue, isMain: true, out newData, out oldData);
	}

	public int ClearMainQueueCache(TaskItemUIRefreshData newData)
	{
		List<TaskItemUIRefreshData> activeMainTaskQueue = GetActiveMainTaskQueue();
		int result = ClearQueueCache(activeMainTaskQueue, newData);
		if (m_isDungeonTaskEnding && newData != null && newData.taskId <= 0)
		{
			CompleteDungeonTaskHudPresentation(force: false);
			result = 0;
		}
		return result;
	}

	public bool IsDungeonTaskHudPresentationActive()
	{
		return m_isDungeonTaskHud;
	}

	public void CompleteDungeonTaskHudPresentation(bool force)
	{
		if ((force || m_isDungeonTaskEnding) && (m_isDungeonTaskHud || m_isDungeonTaskEnding))
		{
			dungeonTaskNodeChange.Clear();
			curDungeonTaskItemUIRefreshData = new TaskItemUIRefreshData();
			moduleShowData.Clear();
			m_isDungeonTaskEnding = false;
			m_isDungeonTaskHud = false;
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.UpdateModuleTaskServerData);
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshUITask);
		}
	}

	public TaskItemUIRefreshData GetFirstSubTaskData()
	{
		return GetFirstValidTaskData(subTaskNodeChange);
	}

	public TaskChangeStateType GetSubTaskChangeStateType(out TaskItemUIRefreshData newData, out TaskItemUIRefreshData oldData)
	{
		return GetTaskChangeStateType(subTaskNodeChange, isMain: false, out newData, out oldData);
	}

	public int ClearSubQueueCache(TaskItemUIRefreshData newData)
	{
		return ClearQueueCache(subTaskNodeChange, newData);
	}

	private TaskItemUIRefreshData GetFirstValidTaskData(List<TaskItemUIRefreshData> taskQueues)
	{
		if (taskQueues == null || taskQueues.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < taskQueues.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = taskQueues.get_Item(i);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId >= 0 && (taskItemUIRefreshData.detailDatas?.Count ?? 0) > 0)
			{
				if (i > 0)
				{
					taskQueues.RemoveRange(0, i);
				}
				if (taskItemUIRefreshData.UpdateCurrentState() || !IsDungeonTask(taskItemUIRefreshData.taskId))
				{
					return taskItemUIRefreshData;
				}
				taskQueues.RemoveAt(0);
				i = -1;
			}
		}
		return null;
	}

	private TaskChangeStateType GetTaskChangeStateType(List<TaskItemUIRefreshData> taskQueues, bool isMain, out TaskItemUIRefreshData newData, out TaskItemUIRefreshData oldData)
	{
		newData = null;
		oldData = null;
		if (taskQueues == null || taskQueues.Count == 0)
		{
			return TaskChangeStateType.None;
		}
		if (taskQueues.Count == 1)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = taskQueues.get_Item(0);
			if (isMain && taskItemUIRefreshData != null && taskItemUIRefreshData.taskId == 0 && taskItemUIRefreshData.isEndTask && taskItemUIRefreshData.isValid)
			{
				newData = taskItemUIRefreshData;
				return TaskChangeStateType.TaskOnlyRfresh;
			}
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.nodeId > 0 && (taskItemUIRefreshData.detailDatas?.Count ?? 0) > 0)
			{
				newData = taskItemUIRefreshData;
				if (!isMain && taskItemUIRefreshData.taskChangeReason == TaskChangeStateType.TaskTraceStart && taskItemUIRefreshData.isRealTaskTraceStart)
				{
					return TaskChangeStateType.TaskTraceStart;
				}
				return TaskChangeStateType.TaskOnlyRfresh;
			}
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.taskId > 0 && taskItemUIRefreshData.nodeId < 0)
			{
				newData = taskItemUIRefreshData;
				newData.UpdateCurrentState();
				return TaskChangeStateType.TaskOnlyRfresh;
			}
			return TaskChangeStateType.None;
		}
		TaskItemUIRefreshData taskItemUIRefreshData2 = taskQueues.get_Item(0);
		TaskItemUIRefreshData taskItemUIRefreshData3 = taskQueues.get_Item(taskQueues.Count - 1);
		if (taskItemUIRefreshData2 == null || taskItemUIRefreshData3 == null)
		{
			return TaskChangeStateType.None;
		}
		if (!isMain && taskItemUIRefreshData2.taskId == taskItemUIRefreshData3.taskId && taskItemUIRefreshData3.taskId > 0 && taskItemUIRefreshData3.nodeId > 0 && (taskItemUIRefreshData3.detailDatas?.Count ?? 0) > 0 && taskItemUIRefreshData3.taskChangeReason == TaskChangeStateType.TaskTraceStart && taskItemUIRefreshData3.isRealTaskTraceStart)
		{
			newData = taskItemUIRefreshData3;
			return TaskChangeStateType.TaskTraceStart;
		}
		if (taskItemUIRefreshData2.taskId > 0 && taskItemUIRefreshData2.nodeId > 0 && (taskItemUIRefreshData2.detailDatas?.Count ?? 0) > 0 && taskItemUIRefreshData3.taskChangeReason == TaskChangeStateType.TaskNodeChange && taskItemUIRefreshData3.taskId > 0 && taskItemUIRefreshData3.nodeId > 0 && (taskItemUIRefreshData3.detailDatas?.Count ?? 0) == 0)
		{
			return TaskChangeStateType.None;
		}
		if (!isMain && taskItemUIRefreshData2.taskId > 0 && taskItemUIRefreshData3.taskId == taskItemUIRefreshData2.taskId && LastTaskSegmentContainsRealTaskTraceStart(taskQueues, taskItemUIRefreshData3.taskId))
		{
			newData = GetLatestCompleteDataInLastTaskSegment(taskQueues, taskItemUIRefreshData3.taskId);
			if (newData != null)
			{
				oldData = taskItemUIRefreshData2;
				return TaskChangeStateType.TaskTraceStart;
			}
		}
		if (taskItemUIRefreshData2.taskId > 0 && taskItemUIRefreshData3.taskId <= 0)
		{
			newData = taskItemUIRefreshData3;
			oldData = taskItemUIRefreshData2;
			return TaskChangeStateType.TaskTraceEnd;
		}
		if (taskItemUIRefreshData2.taskId <= 0 && taskItemUIRefreshData3.taskId > 0)
		{
			newData = taskItemUIRefreshData3;
			oldData = taskItemUIRefreshData2;
			if (!isMain && taskItemUIRefreshData3.isExplicitTraceTaskSelection && !taskItemUIRefreshData3.isRealTaskTraceStart)
			{
				return TaskChangeStateType.TaskOnlyRfresh;
			}
			return TaskChangeStateType.TaskTraceStart;
		}
		if (isMain && taskItemUIRefreshData2.taskId < 0 && taskItemUIRefreshData3.taskId == 0 && taskItemUIRefreshData3.isEndTask && taskItemUIRefreshData3.isValid)
		{
			newData = taskItemUIRefreshData3;
			oldData = taskItemUIRefreshData2;
			return TaskChangeStateType.TaskOnlyRfresh;
		}
		if (taskItemUIRefreshData2.taskId > 0 && taskItemUIRefreshData3.taskId > 0 && taskItemUIRefreshData2.taskId != taskItemUIRefreshData3.taskId)
		{
			bool flag = LastTaskSegmentContainsExplicitTraceTaskSelection(taskQueues, taskItemUIRefreshData3.taskId);
			bool flag2 = LastTaskSegmentContainsRealTaskTraceStart(taskQueues, taskItemUIRefreshData3.taskId);
			bool flag3 = IsSilentManualTraceStartTask(taskItemUIRefreshData3.taskId);
			TaskChangeStateType result = (isMain ? TaskChangeStateType.TaskTraceChange : ((!flag3) ? TaskChangeStateType.TaskTraceStart : TaskChangeStateType.TaskOnlyRfresh));
			newData = GetFirstCompleteDataInLastTaskSegment(taskQueues, taskItemUIRefreshData3.taskId);
			if (newData == null)
			{
				return TaskChangeStateType.None;
			}
			oldData = taskItemUIRefreshData2;
			_ = newData.taskId;
			_ = 106009;
			if (!isMain)
			{
				_ = flag | flag2 | flag3;
			}
			return result;
		}
		if (taskItemUIRefreshData2.taskId == taskItemUIRefreshData3.taskId && taskItemUIRefreshData2.taskId <= 0)
		{
			KeepOnlyLast(taskQueues);
			return TaskChangeStateType.None;
		}
		if (taskItemUIRefreshData2.taskId != taskItemUIRefreshData3.taskId || taskItemUIRefreshData2.taskId <= 0)
		{
			return TaskChangeStateType.None;
		}
		if (taskItemUIRefreshData2.nodeId > 0 && taskItemUIRefreshData3.nodeId < 0)
		{
			return TaskChangeStateType.None;
		}
		if (taskItemUIRefreshData2.nodeId < 0 && taskItemUIRefreshData3.nodeId > 0)
		{
			newData = taskItemUIRefreshData3;
			oldData = taskItemUIRefreshData2;
			return TaskChangeStateType.TaskNodeStart;
		}
		if (taskItemUIRefreshData2.nodeId > 0 && taskItemUIRefreshData3.nodeId > 0 && taskItemUIRefreshData2.nodeId != taskItemUIRefreshData3.nodeId)
		{
			newData = taskItemUIRefreshData3;
			oldData = taskItemUIRefreshData2;
			return TaskChangeStateType.TaskNodeChange;
		}
		if (taskItemUIRefreshData2.nodeId == taskItemUIRefreshData3.nodeId && taskItemUIRefreshData2.nodeId < 0)
		{
			KeepOnlyLast(taskQueues);
			return TaskChangeStateType.None;
		}
		if (taskItemUIRefreshData2.nodeId != taskItemUIRefreshData3.nodeId || taskItemUIRefreshData2.nodeId <= 0)
		{
			return TaskChangeStateType.None;
		}
		if (taskItemUIRefreshData3.taskChangeReason == TaskChangeStateType.TaskTargetChange && taskItemUIRefreshData3.playTaskUpdateAnim)
		{
			if ((taskItemUIRefreshData3.detailDatas?.Count ?? 0) > 0)
			{
				newData = taskItemUIRefreshData3;
				oldData = taskItemUIRefreshData2;
				return TaskChangeStateType.TaskOnlyRfresh;
			}
			return TaskChangeStateType.None;
		}
		if (taskItemUIRefreshData3.taskChangeReason == TaskChangeStateType.TaskTargetChange && taskItemUIRefreshData3.needPlayTaskAnim)
		{
			newData = taskItemUIRefreshData3;
			oldData = taskItemUIRefreshData2;
			return TaskChangeStateType.TaskTargetChange;
		}
		int num = taskItemUIRefreshData2.detailDatas?.Count ?? 0;
		int num2 = taskItemUIRefreshData3.detailDatas?.Count ?? 0;
		if (num == num2)
		{
			KeepOnlyLast(taskQueues);
			if (num >= 1)
			{
				newData = taskItemUIRefreshData3;
				return TaskChangeStateType.TaskOnlyRfresh;
			}
			return TaskChangeStateType.None;
		}
		if (num != num2)
		{
			if (num > 1 && num2 > 1 && num > num2)
			{
				newData = taskItemUIRefreshData3;
				oldData = taskItemUIRefreshData2;
				return TaskChangeStateType.TaskTargetChange;
			}
			if (num > 1)
			{
				_ = 1;
				return TaskChangeStateType.None;
			}
		}
		return TaskChangeStateType.None;
	}

	private static bool LastTaskSegmentContainsExplicitTraceTaskSelection(List<TaskItemUIRefreshData> taskQueues, int taskId)
	{
		if (taskQueues == null || taskQueues.Count == 0 || taskId <= 0)
		{
			return false;
		}
		for (int num = taskQueues.Count - 1; num >= 0; num--)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = taskQueues.get_Item(num);
			if (taskItemUIRefreshData == null || taskItemUIRefreshData.taskId != taskId)
			{
				break;
			}
			if (taskItemUIRefreshData.isExplicitTraceTaskSelection)
			{
				return true;
			}
		}
		return false;
	}

	private static bool LastTaskSegmentContainsRealTaskTraceStart(List<TaskItemUIRefreshData> taskQueues, int taskId)
	{
		if (taskQueues == null || taskQueues.Count == 0 || taskId <= 0)
		{
			return false;
		}
		for (int num = taskQueues.Count - 1; num >= 0; num--)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = taskQueues.get_Item(num);
			if (taskItemUIRefreshData == null || taskItemUIRefreshData.taskId != taskId)
			{
				break;
			}
			if (taskItemUIRefreshData.isRealTaskTraceStart)
			{
				return true;
			}
		}
		return false;
	}

	private static TaskItemUIRefreshData GetFirstCompleteDataInLastTaskSegment(List<TaskItemUIRefreshData> taskQueues, int taskId)
	{
		if (taskQueues == null || taskQueues.Count == 0 || taskId <= 0)
		{
			return null;
		}
		int num;
		for (num = taskQueues.Count - 1; num > 0; num--)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = taskQueues.get_Item(num - 1);
			if (taskItemUIRefreshData == null || taskItemUIRefreshData.taskId != taskId)
			{
				break;
			}
		}
		TaskItemUIRefreshData taskItemUIRefreshData2 = null;
		for (int i = num; i < taskQueues.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData3 = taskQueues.get_Item(i);
			_ = 106009;
			if (taskItemUIRefreshData3 != null && taskItemUIRefreshData3.taskId == taskId && taskItemUIRefreshData3.nodeId > 0 && (taskItemUIRefreshData3.detailDatas?.Count ?? 0) > 0)
			{
				return taskItemUIRefreshData3;
			}
			if (taskItemUIRefreshData2 == null && taskItemUIRefreshData3 != null && taskItemUIRefreshData3.taskId == taskId && taskItemUIRefreshData3.nodeId < 0 && taskItemUIRefreshData3.isEndTask && taskItemUIRefreshData3.taskChangeReason == TaskChangeStateType.TaskTraceStart && (taskItemUIRefreshData3.detailDatas?.Count ?? 0) > 0)
			{
				taskItemUIRefreshData2 = taskItemUIRefreshData3;
			}
		}
		return taskItemUIRefreshData2;
	}

	private static TaskItemUIRefreshData GetLatestCompleteDataInLastTaskSegment(List<TaskItemUIRefreshData> taskQueues, int taskId)
	{
		if (taskQueues == null || taskQueues.Count == 0 || taskId <= 0)
		{
			return null;
		}
		int num;
		for (num = taskQueues.Count - 1; num > 0; num--)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = taskQueues.get_Item(num - 1);
			if (taskItemUIRefreshData == null || taskItemUIRefreshData.taskId != taskId)
			{
				break;
			}
		}
		for (int num2 = taskQueues.Count - 1; num2 >= num; num2--)
		{
			TaskItemUIRefreshData taskItemUIRefreshData2 = taskQueues.get_Item(num2);
			if (taskItemUIRefreshData2 != null && taskItemUIRefreshData2.taskId == taskId && taskItemUIRefreshData2.nodeId > 0 && (taskItemUIRefreshData2.detailDatas?.Count ?? 0) > 0)
			{
				return taskItemUIRefreshData2;
			}
		}
		return GetFirstCompleteDataInLastTaskSegment(taskQueues, taskId);
	}

	public TaskItemUIRefreshData GetTaskItemUIRefreshData(bool isMain)
	{
		if (!isMain)
		{
			return curSubTaskItemUIRefreshData;
		}
		if (!m_isDungeonTaskHud)
		{
			return curMainTaskItemUIRefreshData;
		}
		return curDungeonTaskItemUIRefreshData;
	}

	private static void KeepOnlyLast<T>(List<T> list)
	{
		if (list != null && list.Count > 1)
		{
			T item = list.get_Item(list.Count - 1);
			list.Clear();
			list.Add(item);
		}
	}

	private int ClearQueueCache(List<TaskItemUIRefreshData> taskQueues, TaskItemUIRefreshData newData)
	{
		if (taskQueues == null || taskQueues.Count <= 0 || newData == null)
		{
			return 0;
		}
		int num = taskQueues.IndexOf(newData);
		if (num < 0)
		{
			return 0;
		}
		if (num > 0)
		{
			taskQueues.RemoveRange(0, num);
		}
		_ = newData.taskId;
		_ = 106009;
		return taskQueues.Count;
	}

	public TaskItemUIRefreshData HandleCellTaskAnim(TraceTaskModuleChangeData taskResult, bool isMain)
	{
		Dictionary<int, TaskTargetChangeType> dictionary = new Dictionary<int, TaskTargetChangeType>();
		switch (taskResult.type)
		{
		case TaskChangeStateType.TaskTraceStart:
			return BuildTaskItemAnimResult(taskResult, TaskAnimType.Title, TaskAnimState.OnlyEnter, dictionary, isMain, needPlayTaskAnim: true);
		case TaskChangeStateType.TaskTraceEnd:
			return BuildTaskItemAnimResult(taskResult, TaskAnimType.Title, TaskAnimState.OnlyExit, dictionary, isMain, needPlayTaskAnim: true);
		case TaskChangeStateType.TaskTraceChange:
			return BuildTaskItemAnimResult(taskResult, TaskAnimType.Title, TaskAnimState.ExitThenEnter, dictionary, isMain, needPlayTaskAnim: true);
		case TaskChangeStateType.TaskNodeStart:
			return BuildTaskItemAnimResult(taskResult, TaskAnimType.Target, TaskAnimState.OnlyEnter, dictionary, isMain, needPlayTaskAnim: true);
		case TaskChangeStateType.TaskNodeChange:
			return BuildTaskItemAnimResult(taskResult, TaskAnimType.Target, TaskAnimState.ExitThenEnter, dictionary, isMain, needPlayTaskAnim: true);
		case TaskChangeStateType.TaskNodeEnd:
			return BuildTaskItemAnimResult(taskResult, TaskAnimType.Target, TaskAnimState.OnlyExit, dictionary, isMain, needPlayTaskAnim: true);
		case TaskChangeStateType.TaskTargetChange:
		{
			TaskAnimState taskAnimState = TaskAnimState.None;
			bool isJustCompletetSingleTarget = false;
			if (taskResult.targetChangeType != null && taskResult.targetIndex != null)
			{
				int num = Mathf.Min(taskResult.targetChangeType.Count, taskResult.targetIndex.Count);
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					dictionary.set_Item(taskResult.targetIndex.get_Item(i), taskResult.targetChangeType.get_Item(i));
					if (taskResult.targetChangeType.get_Item(i) == TaskTargetChangeType.TargetCompleted)
					{
						taskAnimState = TaskAnimState.OnlyExit;
						num2++;
					}
				}
				isJustCompletetSingleTarget = num2 != taskResult.targetIndex.Count;
			}
			if (taskAnimState == TaskAnimState.OnlyExit)
			{
				return BuildTaskItemAnimResult(taskResult, TaskAnimType.Target, TaskAnimState.OnlyExit, dictionary, isMain, needPlayTaskAnim: true, isJustCompletetSingleTarget);
			}
			return BuildTaskItemAnimResult(taskResult, TaskAnimType.None, TaskAnimState.None, dictionary, isMain, needPlayTaskAnim: false);
		}
		default:
			return BuildTaskItemAnimResult(taskResult, TaskAnimType.None, TaskAnimState.None, dictionary, isMain, needPlayTaskAnim: false);
		}
	}

	private TaskItemUIRefreshData BuildTaskItemAnimResult(TraceTaskModuleChangeData taskResult, TaskAnimType taskTraceChangeType, TaskAnimState taskTraceChangeState, Dictionary<int, TaskTargetChangeType> index2Details, bool isMain, bool needPlayTaskAnim, bool isJustCompletetSingleTarget = false)
	{
		TaskItemUIRefreshData taskItemUIRefreshData = BuildTaskItemUIRefreshData(taskResult, taskTraceChangeType, taskTraceChangeState, isMain);
		taskItemUIRefreshData.index2Details = ((index2Details != null) ? new Dictionary<int, TaskTargetChangeType>(index2Details) : new Dictionary<int, TaskTargetChangeType>());
		taskItemUIRefreshData.needPlayTaskAnim = needPlayTaskAnim;
		taskItemUIRefreshData.playTaskUpdateAnim = taskResult.playTaskUpdateAnim;
		taskItemUIRefreshData.delayRequiredTargetChange = taskResult.delayRequiredTargetChange;
		taskItemUIRefreshData.isJustCompletetSingleTarget = isJustCompletetSingleTarget;
		TryFillDelayedCompletedTargetDetails(taskItemUIRefreshData, taskResult, index2Details, isMain);
		return taskItemUIRefreshData;
	}

	private void TryFillDelayedCompletedTargetDetails(TaskItemUIRefreshData data, TraceTaskModuleChangeData taskResult, Dictionary<int, TaskTargetChangeType> index2Details, bool isMain)
	{
		if (data == null)
		{
			return;
		}
		if (!taskResult.delayRequiredTargetChange)
		{
			if (!taskResult.playTaskUpdateAnim)
			{
				return;
			}
			List<CellTaskDetailData> detailDatas = data.detailDatas;
			if (detailDatas != null && detailDatas.Count != 0)
			{
				return;
			}
		}
		TaskItemUIRefreshData taskItemUIRefreshData = GetTaskItemUIRefreshData(isMain);
		if (taskItemUIRefreshData == null || !taskItemUIRefreshData.isValid || taskItemUIRefreshData.taskId != data.taskId || taskItemUIRefreshData.nodeId != data.nodeId)
		{
			return;
		}
		List<CellTaskDetailData> detailDatas2 = taskItemUIRefreshData.detailDatas;
		if (detailDatas2 == null || detailDatas2.Count == 0)
		{
			return;
		}
		List<TaskInfoData> list = AzurWorld.TaskMgr.GetNodeInfoParam(data.taskId, data.nodeId) ?? new List<TaskInfoData>();
		data.detailDatas = new List<CellTaskDetailData>(taskItemUIRefreshData.detailDatas.Count);
		for (int i = 0; i < taskItemUIRefreshData.detailDatas.Count; i++)
		{
			CellTaskDetailData cellTaskDetailData = CloneTaskDetailData(taskItemUIRefreshData.detailDatas.get_Item(i));
			if (index2Details != null && index2Details.TryGetValue(cellTaskDetailData.index, out var value) && value == TaskTargetChangeType.TargetProgress)
			{
				for (int j = 0; j < list.Count; j++)
				{
					if (list.get_Item(j).index == cellTaskDetailData.index)
					{
						cellTaskDetailData.taskDetails = GetTaskNodeTargetText(list.get_Item(j), showProgress: true);
						break;
					}
				}
			}
			data.detailDatas.Add(cellTaskDetailData);
		}
		data.traceList = new List<int>(taskItemUIRefreshData.traceList);
		data.clickData = CloneTaskItemClickData(taskItemUIRefreshData.clickData);
		data.hasUseForDetailTraceInfo = taskItemUIRefreshData.hasUseForDetailTraceInfo;
	}

	private static bool ShouldDelayRequiredTargetChangeForNodeChange(List<TaskInfoData> oldTargets, List<TaskInfoData> newTargets)
	{
		if (oldTargets == null || newTargets == null)
		{
			return false;
		}
		int num = CountIncompleteRequiredTargets(oldTargets);
		int num2 = CountIncompleteRequiredTargets(newTargets);
		if (num > num2 && num2 == 0)
		{
			return true;
		}
		return false;
	}

	private static int CountIncompleteRequiredTargets(List<TaskInfoData> targets)
	{
		if (targets == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < targets.Count; i++)
		{
			if (!targets.get_Item(i).isUnneed && !targets.get_Item(i).isComplate)
			{
				num++;
			}
		}
		return num;
	}

	private void LogTaskTargetChangeDecision(int taskId, int nodeId, List<TaskInfoData> oldTargets, List<TaskInfoData> newTargets, bool delayNodeChange)
	{
		if (taskId == 106015)
		{
			LogTaskTargetChangeList(taskId, nodeId, "old", oldTargets);
			LogTaskTargetChangeList(taskId, nodeId, "new", newTargets);
		}
	}

	private static void LogTaskTargetChangeList(int taskId, int nodeId, string listName, List<TaskInfoData> targets)
	{
		if (targets != null)
		{
			for (int i = 0; i < targets.Count; i++)
			{
				targets.get_Item(i);
			}
		}
	}

	private static CellTaskDetailData CloneTaskDetailData(CellTaskDetailData data)
	{
		if (data == null)
		{
			return new CellTaskDetailData();
		}
		return new CellTaskDetailData
		{
			index = data.index,
			active_go = data.active_go,
			activeDetails = data.activeDetails,
			hideDetailsParent = data.hideDetailsParent,
			taskDetails = data.taskDetails,
			taskTrace = data.taskTrace,
			jumpId = data.jumpId,
			traceLimit = data.traceLimit,
			taskBtnObj = data.taskBtnObj,
			isNoTaskPlaceholder = data.isNoTaskPlaceholder,
			activeTraceLimit = data.activeTraceLimit,
			isSecondary = data.isSecondary,
			activeWaitBar = data.activeWaitBar,
			refreshParentSizeCb = data.refreshParentSizeCb
		};
	}

	private static TaskItemClickData CloneTaskItemClickData(TaskItemClickData data)
	{
		if (data == null)
		{
			return new TaskItemClickData();
		}
		return new TaskItemClickData
		{
			clickType = data.clickType,
			taskId = data.taskId,
			nodeId = data.nodeId,
			index = data.index,
			jumpId = data.jumpId,
			tipText = data.tipText
		};
	}

	public TaskItemUIRefreshData BuildTaskItemUIRefreshData(TraceTaskModuleChangeData changeData, TaskAnimType taskTraceChangeType, TaskAnimState taskTraceChangeState, bool isMain)
	{
		return BuildTaskItemUIRefreshData(changeData.taskId, changeData.type, taskTraceChangeType, taskTraceChangeState, isMain);
	}

	public TaskItemUIRefreshData BuildTaskItemUIRefreshData(int taskId, TaskChangeStateType taskChangeReason, TaskAnimType taskTraceChangeType, TaskAnimState taskTraceChangeState, bool isMain)
	{
		int num = ((taskId > 0) ? AzurWorld.TaskMgr.GetExcuteNode(taskId) : (-1));
		bool flag = taskId <= 0 || num == -1;
		TaskItemUIRefreshData taskItemUIRefreshData = BuildTaskItemUIRefreshData(taskId, flag);
		ref int taskId2 = ref taskItemUIRefreshData.taskId;
		int num2;
		if (isMain)
		{
			num2 = ((taskId >= 0) ? taskId : (-1));
		}
		else
		{
			num2 = ((taskId > 0) ? taskId : (-1));
		}
		taskId2 = num2;
		taskItemUIRefreshData.nodeId = ((taskId > 0) ? num : (-1));
		taskItemUIRefreshData.isEndTask = flag;
		taskItemUIRefreshData.isInitialTaskLoad = !m_isInitialTaskLoadCompleted || m_initialServerTaskIds.Contains(taskId);
		taskItemUIRefreshData.taskChangeReason = taskChangeReason;
		bool isRealTaskTraceStart = taskChangeReason == TaskChangeStateType.TaskTraceStart && HasRealTaskTraceStartSource(taskId);
		taskItemUIRefreshData.isRealTaskTraceStart = isRealTaskTraceStart;
		taskItemUIRefreshData.taskTraceChangeType = taskTraceChangeType;
		taskItemUIRefreshData.taskTraceChangeState = taskTraceChangeState;
		return taskItemUIRefreshData;
	}

	public void SaveTaskItemUIRefreshData(TaskItemUIRefreshData data, bool isMain)
	{
		if (isMain)
		{
			if (m_isDungeonTaskHud)
			{
				curDungeonTaskItemUIRefreshData = data ?? new TaskItemUIRefreshData();
			}
			else
			{
				curMainTaskItemUIRefreshData = data ?? new TaskItemUIRefreshData();
			}
		}
		else
		{
			curSubTaskItemUIRefreshData = data ?? new TaskItemUIRefreshData();
		}
	}

	public TaskItemUIRefreshData BuildTaskItemUIRefreshData(int taskId, bool isLimitDetail)
	{
		if (!isLimitDetail)
		{
			return new TaskItemUIRefreshData().BuildNormalTaskItemUIRefreshData(taskId);
		}
		return new TaskItemUIRefreshData().BuildLimitTaskItemUIRefreshData(taskId);
	}

	private bool PushTaskData(List<TaskItemUIRefreshData> taskListData, TraceTaskModuleChangeData changeData, bool isMain)
	{
		if (taskListData.Count > 0)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = taskListData.get_Item(taskListData.Count - 1);
			if (changeData.type == TaskChangeStateType.None)
			{
				return TryRepairEmptyTaskQueue(taskListData, changeData, isMain);
			}
			if (taskItemUIRefreshData.taskId <= 0 && changeData.taskId <= 0)
			{
				return false;
			}
			if (taskItemUIRefreshData.taskId == changeData.taskId && taskItemUIRefreshData.nodeId == -1 && changeData.nodeId == -1)
			{
				return false;
			}
		}
		TaskItemUIRefreshData taskItemUIRefreshData2 = HandleCellTaskAnim(changeData, isMain);
		taskItemUIRefreshData2.isExplicitTraceTaskSelection = !isMain && m_pendingTraceStartNonMainTaskId == changeData.taskId;
		if (!isMain)
		{
			_ = taskItemUIRefreshData2.isExplicitTraceTaskSelection;
		}
		if (!isMain && taskItemUIRefreshData2.isExplicitTraceTaskSelection)
		{
			m_pendingTraceStartNonMainTaskId = -1;
		}
		taskListData.Add(taskItemUIRefreshData2);
		if (taskItemUIRefreshData2.taskId == 106009)
		{
			_ = taskItemUIRefreshData2.taskChangeReason;
			_ = 1;
		}
		if (taskItemUIRefreshData2.taskId == 106009)
		{
			_ = taskItemUIRefreshData2.taskChangeReason;
			_ = 1;
		}
		if ((taskItemUIRefreshData2.taskChangeReason != TaskChangeStateType.TaskNodeChange || taskItemUIRefreshData2.taskId <= 0 || taskItemUIRefreshData2.nodeId <= 0 || (taskItemUIRefreshData2.detailDatas?.Count ?? 0) != 0) && (taskItemUIRefreshData2.detailDatas?.Count ?? 0) > 0)
		{
			for (int i = 1; i < taskListData.Count - 1; i++)
			{
				TaskItemUIRefreshData taskItemUIRefreshData3 = taskListData.get_Item(i);
				if (taskItemUIRefreshData3 != null && taskItemUIRefreshData3.taskChangeReason == TaskChangeStateType.TaskNodeChange && taskItemUIRefreshData3.taskId == taskItemUIRefreshData2.taskId && taskItemUIRefreshData3.nodeId > 0 && (taskItemUIRefreshData3.detailDatas?.Count ?? 0) <= 0)
				{
					taskListData.get_Item(0);
					break;
				}
			}
		}
		return true;
	}

	private bool TryRepairEmptyTaskQueue(List<TaskItemUIRefreshData> taskQueue, TraceTaskModuleChangeData changeData, bool isMain)
	{
		if (!isMain || !IsNormalMainTask(changeData.taskId) || AzurWorld.TaskMgr.IsFullReconnectPending || changeData.nodeId <= 0 || HasPresentableTaskData(taskQueue, changeData.taskId, changeData.nodeId))
		{
			return false;
		}
		if (IsPresentableTaskData(GetTaskItemUIRefreshData(isMain), changeData.taskId, changeData.nodeId))
		{
			return false;
		}
		TraceTaskModuleChangeData taskResult = changeData;
		taskResult.type = TaskChangeStateType.TaskOnlyRfresh;
		TaskItemUIRefreshData taskItemUIRefreshData = HandleCellTaskAnim(taskResult, isMain);
		if (!IsPresentableTaskData(taskItemUIRefreshData, changeData.taskId, changeData.nodeId))
		{
			return false;
		}
		taskQueue.Add(taskItemUIRefreshData);
		return true;
	}

	private static bool IsNormalMainTask(int taskId)
	{
		if (taskId <= 0 || !TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return false;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data != null)
		{
			return data.type == 1;
		}
		return false;
	}

	private static bool HasPresentableTaskData(List<TaskItemUIRefreshData> taskQueue, int taskId, int nodeId)
	{
		if (taskQueue == null)
		{
			return false;
		}
		for (int i = 0; i < taskQueue.Count; i++)
		{
			if (IsPresentableTaskData(taskQueue.get_Item(i), taskId, nodeId))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsPresentableTaskData(TaskItemUIRefreshData data, int taskId, int nodeId)
	{
		if (data != null && data.isValid && data.taskId == taskId && data.nodeId == nodeId)
		{
			return (data.detailDatas?.Count ?? 0) > 0;
		}
		return false;
	}

	public bool HasPresentableTaskData(bool isMain)
	{
		return GetPresentableTaskData(isMain) != null;
	}

	public TaskItemUIRefreshData GetPresentableTaskData(bool isMain)
	{
		List<int> currentTaskHudList = GetCurrentTaskHudList();
		int num;
		if (isMain)
		{
			num = ((currentTaskHudList.Count > 0) ? currentTaskHudList.get_Item(0) : (-1));
		}
		else
		{
			num = ((currentTaskHudList.Count > 1) ? currentTaskHudList.get_Item(1) : (-1));
		}
		if (num < 0)
		{
			return null;
		}
		List<TaskItemUIRefreshData> list = (isMain ? GetActiveMainTaskQueue() : GetActiveSubTaskQueue());
		if (list == null)
		{
			return null;
		}
		int num2 = ((num > 0) ? AzurWorld.TaskMgr.GetExcuteNode(num) : (-1));
		for (int i = 0; i < list.Count; i++)
		{
			TaskItemUIRefreshData taskItemUIRefreshData = list.get_Item(i);
			if (taskItemUIRefreshData != null && taskItemUIRefreshData.isValid && taskItemUIRefreshData.taskId == num)
			{
				bool flag = (taskItemUIRefreshData.detailDatas?.Count ?? 0) > 0;
				bool flag2;
				if (num != 0)
				{
					flag2 = ((num2 <= 0) ? IsStableLimitTaskData(taskItemUIRefreshData) : ((taskItemUIRefreshData.nodeId == num2) & flag));
				}
				else
				{
					flag2 = flag;
				}
				if (flag2)
				{
					return taskItemUIRefreshData;
				}
			}
		}
		return null;
	}

	private static bool IsStableLimitTaskData(TaskItemUIRefreshData data)
	{
		if (data.taskId > 0 && data.nodeId < 0 && data.isEndTask)
		{
			return AzurWorld.TaskMgr.GetExcuteNode(data.taskId) < 0;
		}
		return false;
	}

	public static bool IsDungeonTaskHud(List<int> taskIds)
	{
		if (IsDungeonTaskHudFilterScene() && taskIds != null && taskIds.Count > 0)
		{
			return IsDungeonTask(taskIds.get_Item(0));
		}
		return false;
	}

	public List<int> GetModuleTaskHudList(bool isDungeonModule)
	{
		List<int> currentTaskHudList = GetCurrentTaskHudList();
		if ((currentTaskHudList.Count > 0 && IsDungeonTask(currentTaskHudList.get_Item(0))) != isDungeonModule)
		{
			return new List<int>();
		}
		return currentTaskHudList;
	}

	private static List<int> GetCurrentTaskHudList()
	{
		List<int> showTraceTaskHudList = AzurWorld.TaskMgr.GetShowTraceTaskHudList();
		if (showTraceTaskHudList == null)
		{
			return new List<int>();
		}
		if (showTraceTaskHudList.Count > 0 && IsDungeonTask(showTraceTaskHudList.get_Item(0)) && !IsDungeonTaskHudFilterScene())
		{
			return new List<int>();
		}
		return showTraceTaskHudList;
	}

	private static bool IsDungeonTaskHudFilterScene()
	{
		if (AzurWorld.DungeonMgr != null)
		{
			return AzurWorld.DungeonMgr.IsInDungeonTaskHudFilterScene();
		}
		return false;
	}

	private static bool IsDungeonTask(int taskId)
	{
		if (taskId <= 0 || !TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return false;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data != null)
		{
			return data.type == 11;
		}
		return false;
	}

	public List<TaskItemUIRefreshData> GetActiveMainTaskQueue()
	{
		if (!m_isDungeonTaskHud)
		{
			return mainTaskNodeChange;
		}
		return dungeonTaskNodeChange;
	}

	public List<TaskItemUIRefreshData> GetActiveSubTaskQueue()
	{
		return subTaskNodeChange;
	}

	private void ClearTaskItemPresentationCache()
	{
		mainTaskNodeChange.Clear();
		subTaskNodeChange.Clear();
		dungeonTaskNodeChange.Clear();
		curMainTaskItemUIRefreshData = new TaskItemUIRefreshData();
		curSubTaskItemUIRefreshData = new TaskItemUIRefreshData();
		curDungeonTaskItemUIRefreshData = new TaskItemUIRefreshData();
	}

	public void ClearTaskHudCache()
	{
		moduleTaskData.Clear();
		moduleShowData.Clear();
		nodeIds.Clear();
		taskIds.Clear();
		updateTaskInfoDatas.Clear();
		taskInfoDatas.Clear();
		ClearTaskItemPresentationCache();
		m_isDungeonTaskHud = false;
		m_isDungeonTaskEnding = false;
	}

	public void PrepareTaskHudRecoveryRebuild()
	{
		ClearTaskHudCache();
		m_isReconnectTaskHudRebuild = true;
	}
}
