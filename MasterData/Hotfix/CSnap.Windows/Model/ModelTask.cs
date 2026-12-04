#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.common;

namespace Model;

public class ModelTask : ModelBase
{
	private const int PVP_TARGET_CONST_CONFIG = 20408;

	private static int? _pvpTargetActId;

	private ModelMission _modelMission;

	private Dictionary<int, List<int>> _taskGroupByActId = new Dictionary<int, List<int>>();

	private Dictionary<int, ActivityTaskInfo> _activityTasks = new Dictionary<int, ActivityTaskInfo>();

	private Dictionary<int, TaskTBInfo> _TaskUIInfos = new Dictionary<int, TaskTBInfo>();

	private HashSet<int> _TaskGroupNewStateInfos = new HashSet<int>();

	private List<int> _needTipTaskIds = new List<int>();

	private char _separator = ',';

	private uint _userId;

	public static int PvpTargetActId
	{
		get
		{
			if (!_pvpTargetActId.HasValue)
			{
				_pvpTargetActId = (PbConfigManager.GetTables().TbGameConst.Get(20408)?.IntArray?.get_Item(0)).GetValueOrDefault();
			}
			return _pvpTargetActId.Value;
		}
	}

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyActivityTask), On_SC_NotifyActivityTask);
		BindServerMessage(typeof(SC_NotifyActivityTaskStatus), On_SC_NotifyActivityTaskStatus);
		BindServerMessage(typeof(SC_GetActivityTaskRewardByTaskIdList), On_SC_GetActivityTaskRewardByTaskIdList);
		BindServerMessage(typeof(SC_GetActivityTaskRewardByGroupIdList), On_SC_GetActivityTaskRewardByGroupIdList);
		BindServerMessage(typeof(SC_ShareGame), On_SC_ShareGame);
	}

	protected override void Dtor()
	{
	}

	protected override void OnReset()
	{
		_taskGroupByActId.Clear();
		_activityTasks.Clear();
		_TaskUIInfos.Clear();
		_TaskGroupNewStateInfos.Clear();
	}

	public List<int> GetNeedTipTaskId()
	{
		return _needTipTaskIds;
	}

	public bool CheckNeedTipTaskAllComplete()
	{
		foreach (int needTipTaskId in _needTipTaskIds)
		{
			if (TryGetTaskInfo(needTipTaskId, out var taskinfo) && taskinfo.state != ACTIVITY_TASK_STATE.AtsComplete)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckNeedTipTaskAllReceived()
	{
		foreach (int needTipTaskId in _needTipTaskIds)
		{
			if (TryGetTaskInfo(needTipTaskId, out var taskinfo) && taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
			{
				return false;
			}
		}
		return true;
	}

	public bool TryGetTaskTBInfo(int taskId, out TaskTBInfo taskUIInfo)
	{
		taskUIInfo = null;
		if (taskId <= 0)
		{
			CSnapLogInstance.Error("查询任务ID非法：" + taskId);
			return false;
		}
		if (!CheckUIInfoExistenceByTaskId(taskId))
		{
			CSnapLogInstance.Error("相关配表没有查询到该任务ID：" + taskId);
			return false;
		}
		taskUIInfo = _TaskUIInfos.get_Item(taskId);
		return true;
	}

	public bool CheckUIInfoExistenceByTaskId(int taskId)
	{
		if (taskId <= 0)
		{
			return false;
		}
		if (_TaskUIInfos.ContainsKey(taskId))
		{
			return true;
		}
		cfg.common.ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(taskId);
		if (activityTask != null)
		{
			if (activityTask.Takedown)
			{
				return false;
			}
			TaskTBInfo taskTBInfo = new TaskTBInfo();
			taskTBInfo.table = activityTask;
			taskTBInfo.taskId = activityTask.Id;
			taskTBInfo.content = (ulong)activityTask.Content;
			taskTBInfo.rewards = activityTask.Rewards;
			taskTBInfo.order = activityTask.Order;
			taskTBInfo.MRewardShow = activityTask.MRewardShow;
			taskTBInfo.targets = new List<int>();
			taskTBInfo.IfHint = activityTask.IfHint;
			for (int i = 0; i < activityTask.CompleteCondition.Length; i++)
			{
				int[] array = activityTask.CompleteCondition[i];
				taskTBInfo.targets.Add(array[array.Length - 1]);
			}
			_TaskUIInfos.Add(taskId, taskTBInfo);
			return true;
		}
		return false;
	}

	public bool TryGetTaskInfo(int taskId, out TaskInfo taskinfo)
	{
		taskinfo = null;
		if (taskId <= 0)
		{
			CSnapLogInstance.Error("查询任务ID非法：" + taskId);
			return false;
		}
		if (_activityTasks.ContainsKey(taskId))
		{
			taskinfo = new TaskInfo();
			ActivityTaskInfo activityTaskInfo = _activityTasks.get_Item(taskId);
			taskinfo.id = activityTaskInfo.taskInfo.TaskId;
			taskinfo.state = (ACTIVITY_TASK_STATE)activityTaskInfo.taskInfo.State;
			taskinfo.type = TaskType.Activity;
			switch (taskinfo.state)
			{
			case ACTIVITY_TASK_STATE.AtsDoing:
				if (_modelMission == null)
				{
					_modelMission = ModelFacade4All.GetModel<ModelMission>();
				}
				taskinfo.progress = _modelMission.GetActivityTaskValue(taskId);
				taskinfo.taskProgress = _modelMission.GetActivityTaskValueList(taskId);
				break;
			case ACTIVITY_TASK_STATE.AtsComplete:
			case ACTIVITY_TASK_STATE.AtsReceive:
			{
				if (TryGetTaskTBInfo(taskId, out var taskUIInfo))
				{
					taskinfo.progress = taskUIInfo.targets.get_Item(0);
					taskinfo.taskProgress = taskUIInfo.targets.ToList();
				}
				break;
			}
			}
			return true;
		}
		return false;
	}

	public List<int> GetTaskGroupListByActId(int actId)
	{
		List<int> list;
		if (_taskGroupByActId.ContainsKey(actId))
		{
			list = _taskGroupByActId.get_Item(actId);
		}
		else
		{
			list = new List<int>();
			List<ActivityTaskGroup> dataList = PbConfigManager.GetTables().TbActivityTaskGroup.DataList;
			for (int i = 0; i < dataList.Count; i++)
			{
				ActivityTaskGroup activityTaskGroup = dataList.get_Item(i);
				if (activityTaskGroup.ActivityId == actId)
				{
					list.Add(activityTaskGroup.Id);
				}
			}
			if (list.Count > 0)
			{
				_taskGroupByActId.Add(actId, list);
			}
			else
			{
				CSnapLogInstance.Error("当前活动id下没有任何一个任务组 actId:" + actId);
			}
		}
		return list;
	}

	public List<int> GetTaskListByActId(int actId)
	{
		List<int> taskGroupListByActId = GetTaskGroupListByActId(actId);
		List<int> list = new List<int>();
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			list.AddRange(GetTaskListByTaskGroupId(taskGroupListByActId.get_Item(i)));
		}
		return list.ToList();
	}

	public List<int> GetRealTaskListByActId(int actId)
	{
		List<int> taskGroupListByActId = GetTaskGroupListByActId(actId);
		List<int> list = new List<int>();
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			list.AddRange(GetRealTaskListByTaskGroupId(taskGroupListByActId.get_Item(i)));
		}
		return list.ToList();
	}

	public List<int> GetTaskListByTaskGroupId(int groupId)
	{
		ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(groupId);
		if (activityTaskGroup == null)
		{
			CSnapLogInstance.Error("查询不到任务组信息：" + groupId);
			return new List<int>();
		}
		HashSet<int> hashSet = new HashSet<int>(activityTaskGroup.TaskIdList.Count);
		for (int i = 0; i < activityTaskGroup.TaskIdList.Count; i++)
		{
			int num = activityTaskGroup.TaskIdList.get_Item(i);
			cfg.common.ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(num);
			if (activityTask != null && !activityTask.Takedown && (activityTask.Prefix == 0 || (TryGetTaskInfo(activityTask.Prefix, out var taskinfo) && taskinfo.state == ACTIVITY_TASK_STATE.AtsReceive)) && (activityTask.Postfix == 0 || (TryGetTaskInfo(num, out var taskinfo2) && taskinfo2.state != ACTIVITY_TASK_STATE.AtsReceive)))
			{
				hashSet.Add(num);
			}
		}
		return hashSet.ToList();
	}

	public List<int> GetRealTaskListByTaskGroupId(int groupId)
	{
		ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(groupId);
		if (activityTaskGroup == null)
		{
			CSnapLogInstance.Error("查询不到任务组信息：" + groupId);
			return new List<int>();
		}
		HashSet<int> hashSet = new HashSet<int>(activityTaskGroup.TaskIdList.Count);
		for (int i = 0; i < activityTaskGroup.TaskIdList.Count; i++)
		{
			int num = activityTaskGroup.TaskIdList.get_Item(i);
			cfg.common.ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(num);
			if (activityTask != null && !activityTask.Takedown)
			{
				hashSet.Add(num);
			}
		}
		return hashSet.ToList();
	}

	public int NormalTaskSort(int a, int b)
	{
		TryGetTaskInfo(a, out var taskinfo);
		TryGetTaskInfo(b, out var taskinfo2);
		int num = -1;
		int num2 = -1;
		if (taskinfo != null)
		{
			switch (taskinfo.state)
			{
			case ACTIVITY_TASK_STATE.AtsComplete:
				num = 1000;
				break;
			case ACTIVITY_TASK_STATE.AtsDoing:
				num = 100;
				break;
			case ACTIVITY_TASK_STATE.AtsReceive:
				num = 10;
				break;
			}
		}
		if (taskinfo2 != null)
		{
			switch (taskinfo2.state)
			{
			case ACTIVITY_TASK_STATE.AtsComplete:
				num2 = 1000;
				break;
			case ACTIVITY_TASK_STATE.AtsDoing:
				num2 = 100;
				break;
			case ACTIVITY_TASK_STATE.AtsReceive:
				num2 = 10;
				break;
			}
		}
		if (num != num2)
		{
			return num2 - num;
		}
		int num3 = -1;
		int num4 = -1;
		if (TryGetTaskTBInfo(a, out var taskUIInfo))
		{
			num3 = taskUIInfo.order;
		}
		if (TryGetTaskTBInfo(b, out var taskUIInfo2))
		{
			num4 = taskUIInfo2.order;
		}
		if (num3 != num4)
		{
			return num4 - num3;
		}
		return 0;
	}

	private void RefreshRedDot()
	{
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}

	public int GetTaskTargetActScore()
	{
		List<int> taskListByActId = GetTaskListByActId(PvpTargetActId);
		taskListByActId.Sort();
		if (taskListByActId.Count > 0)
		{
			foreach (int item in taskListByActId)
			{
				if (TryGetTaskInfo(item, out var taskinfo) && taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive && TryGetTaskTBInfo(item, out var taskUIInfo) && taskUIInfo.rewards.Count > 0 && taskUIInfo.rewards.GetEnumerator().MoveNext() && taskUIInfo.targets.Count > 0)
				{
					return taskUIInfo.targets.get_Item(0);
				}
			}
		}
		return 0;
	}

	public void Req_GetActivityTaskRewardByTaskIdList(int taskId)
	{
		if (!_activityTasks.ContainsKey(taskId))
		{
			CSnapLogInstance.Error("查询不到任务信息：" + taskId);
			return;
		}
		CS_GetActivityTaskRewardByTaskIdList cS_GetActivityTaskRewardByTaskIdList = GenericPool<CS_GetActivityTaskRewardByTaskIdList>.Get();
		cS_GetActivityTaskRewardByTaskIdList.ActivityId = _activityTasks.get_Item(taskId).activityId;
		cS_GetActivityTaskRewardByTaskIdList.TaskIdList.Clear();
		cS_GetActivityTaskRewardByTaskIdList.TaskIdList.Add(taskId);
		NetManager.Instance.Send(cS_GetActivityTaskRewardByTaskIdList);
		GenericPool<CS_GetActivityTaskRewardByTaskIdList>.Release(cS_GetActivityTaskRewardByTaskIdList, collectionCheck: false);
	}

	public void Req_GetActivityTaskRewardByGroupIdList(int groupId)
	{
		ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(groupId);
		if (activityTaskGroup == null)
		{
			CSnapLogInstance.Error("查询不到任务信息：" + activityTaskGroup);
			return;
		}
		CS_GetActivityTaskRewardByGroupIdList cS_GetActivityTaskRewardByGroupIdList = GenericPool<CS_GetActivityTaskRewardByGroupIdList>.Get();
		cS_GetActivityTaskRewardByGroupIdList.ActivityId = activityTaskGroup.ActivityId;
		cS_GetActivityTaskRewardByGroupIdList.GroupIdList.Clear();
		cS_GetActivityTaskRewardByGroupIdList.GroupIdList.Add(groupId);
		NetManager.Instance.Send(cS_GetActivityTaskRewardByGroupIdList);
		GenericPool<CS_GetActivityTaskRewardByGroupIdList>.Release(cS_GetActivityTaskRewardByGroupIdList, collectionCheck: false);
	}

	public void Req_ShareGame()
	{
		CS_ShareGame cS_ShareGame = GenericPool<CS_ShareGame>.Get();
		NetManager.Instance.Send(cS_ShareGame);
		GenericPool<CS_ShareGame>.Release(cS_ShareGame, collectionCheck: false);
	}

	private void On_SC_GetActivityTaskRewardByTaskIdList(IMessage message)
	{
		SC_GetActivityTaskRewardByTaskIdList sC_GetActivityTaskRewardByTaskIdList = (SC_GetActivityTaskRewardByTaskIdList)message;
		if (sC_GetActivityTaskRewardByTaskIdList == null || sC_GetActivityTaskRewardByTaskIdList.ErrorCode != 0)
		{
			CSnapLogInstance.Error("On_SC_GetActivityTaskRewardByTaskIdList Error");
			return;
		}
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		foreach (KeyValuePair<int, long> item in sC_GetActivityTaskRewardByTaskIdList.ItemMap)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(item.Key);
			if (itemsBase != null && !ModelFacade4All.GetModel<ModelDecoration>().IsDecoration((EItemType)itemsBase.Type))
			{
				int type = itemsBase.Type;
				if (type != 105 && type != 100 && type != 106 && type != 110)
				{
					model.AddItemPopShow(item.Key, (int)item.Value);
				}
			}
		}
		model.CheckQueuePopShow();
	}

	private void On_SC_GetActivityTaskRewardByGroupIdList(IMessage message)
	{
		SC_GetActivityTaskRewardByGroupIdList sC_GetActivityTaskRewardByGroupIdList = (SC_GetActivityTaskRewardByGroupIdList)message;
		if (sC_GetActivityTaskRewardByGroupIdList == null || sC_GetActivityTaskRewardByGroupIdList.ErrorCode != 0)
		{
			CSnapLogInstance.Error("On_SC_GetActivityTaskRewardByGroupIdList Error");
			return;
		}
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		foreach (KeyValuePair<int, long> item in sC_GetActivityTaskRewardByGroupIdList.ItemMap)
		{
			model.AddItemPopShow(item.Key, (int)item.Value);
		}
		model.CheckQueuePopShow();
	}

	private void On_SC_NotifyActivityTask(IMessage message)
	{
		SC_NotifyActivityTask sC_NotifyActivityTask = (SC_NotifyActivityTask)message;
		List<int> list = new List<int>();
		_needTipTaskIds.Clear();
		_activityTasks.Clear();
		for (int i = 0; i < sC_NotifyActivityTask.ActivityTaskList.Count; i++)
		{
			ActivityTasks activityTasks = sC_NotifyActivityTask.ActivityTaskList.get_Item(i);
			if (!list.Contains(activityTasks.ActivityId))
			{
				list.Add(activityTasks.ActivityId);
			}
			for (int j = 0; j < activityTasks.ActivityTaskList.Count; j++)
			{
				ProtoObject.ActivityTask activityTask = activityTasks.ActivityTaskList.get_Item(j);
				ActivityTaskInfo activityTaskInfo = new ActivityTaskInfo();
				activityTaskInfo.activityId = activityTasks.ActivityId;
				activityTaskInfo.taskInfo = activityTask;
				if (_activityTasks.ContainsKey(activityTask.TaskId))
				{
					_activityTasks.set_Item(activityTask.TaskId, activityTaskInfo);
				}
				else
				{
					_activityTasks.Add(activityTask.TaskId, activityTaskInfo);
				}
				if (TryGetTaskTBInfo(activityTask.TaskId, out var taskUIInfo) && taskUIInfo.IfHint && !_needTipTaskIds.Contains(activityTask.TaskId) && activityTask.State != 2)
				{
					_needTipTaskIds.Add(activityTask.TaskId);
				}
				else
				{
					_needTipTaskIds.Remove(activityTask.TaskId);
				}
				Signals.Get<UpdatTaskSignal>().Dispatch(activityTask.TaskId);
			}
		}
		_needTipTaskIds.Sort(NormalTaskSort);
		Signals.Get<UpdateTipTasksSignal>().Dispatch(_needTipTaskIds);
		for (int k = 0; k < list.Count; k++)
		{
			Signals.Get<UpdateTaskBelongActSignal>().Dispatch(list.get_Item(k));
		}
		Signals.Get<UpdateTaskEndSignal>().Dispatch();
		RefreshRedDot();
	}

	private void On_SC_NotifyActivityTaskStatus(IMessage message)
	{
		SC_NotifyActivityTaskStatus sC_NotifyActivityTaskStatus = (SC_NotifyActivityTaskStatus)message;
		List<int> list = new List<int>();
		ActivityTasks activityTask = sC_NotifyActivityTaskStatus.ActivityTask;
		if (!list.Contains(activityTask.ActivityId))
		{
			list.Add(activityTask.ActivityId);
		}
		for (int i = 0; i < activityTask.ActivityTaskList.Count; i++)
		{
			ProtoObject.ActivityTask activityTask2 = activityTask.ActivityTaskList.get_Item(i);
			ActivityTaskInfo activityTaskInfo = new ActivityTaskInfo();
			activityTaskInfo.activityId = activityTask.ActivityId;
			activityTaskInfo.taskInfo = activityTask2;
			if (_activityTasks.ContainsKey(activityTask2.TaskId))
			{
				_activityTasks.set_Item(activityTask2.TaskId, activityTaskInfo);
			}
			else
			{
				_activityTasks.Add(activityTask2.TaskId, activityTaskInfo);
			}
			if (TryGetTaskTBInfo(activityTask2.TaskId, out var taskUIInfo) && taskUIInfo.IfHint && !_needTipTaskIds.Contains(activityTask2.TaskId) && activityTask2.State != 2)
			{
				_needTipTaskIds.Add(activityTask2.TaskId);
			}
			else if (_needTipTaskIds.Contains(activityTask2.TaskId) && activityTask2.State == 2)
			{
				_needTipTaskIds.Remove(activityTask2.TaskId);
			}
			Signals.Get<UpdatTaskSignal>().Dispatch(activityTask2.TaskId);
		}
		_needTipTaskIds.Sort(NormalTaskSort);
		Signals.Get<UpdateTipTasksSignal>().Dispatch(_needTipTaskIds);
		for (int j = 0; j < list.Count; j++)
		{
			Signals.Get<UpdateTaskBelongActSignal>().Dispatch(list.get_Item(j));
		}
		Signals.Get<UpdateTaskEndSignal>().Dispatch();
		Signals.Get<ActivitySignDataRefreshSignal>().Dispatch();
		RefreshRedDot();
	}

	private void On_SC_ShareGame(IMessage message)
	{
		SC_ShareGame sC_ShareGame = (SC_ShareGame)message;
		if (sC_ShareGame.ErrCode != 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ShareGame.ErrCode);
		}
	}

	public void DirtyNewDot(int taskGroupId)
	{
		ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupId);
		if (activityTaskGroup != null && activityTaskGroup.OpenType == 1 && IsActTaskGroupFuncOpen(taskGroupId))
		{
			SetNewDot(taskGroupId);
		}
	}

	public int GetActivityTaskNewDot(int actId)
	{
		List<int> taskGroupListByActId = GetTaskGroupListByActId(actId);
		int num = 0;
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i)).OpenType == 1 && IsActTaskGroupFuncOpen(taskGroupListByActId.get_Item(i)))
			{
				num += GetTaskGroupNewDot(taskGroupListByActId.get_Item(i));
			}
		}
		return num;
	}

	public int GetTaskGroupNewDot(int taskGroupId)
	{
		if (_TaskGroupNewStateInfos.Count == 0)
		{
			RrefashNewDotList();
		}
		if (_TaskGroupNewStateInfos.Contains(taskGroupId))
		{
			return 0;
		}
		return 1;
	}

	public int GetActivityTaskRedDot(int actId)
	{
		List<int> taskGroupListByActId = GetTaskGroupListByActId(actId);
		int num = 0;
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			num += GetTaskGroupRedDot(taskGroupListByActId.get_Item(i));
		}
		return num;
	}

	public int GetTaskGroupRedDot(int taskGroupId)
	{
		int num = 0;
		List<int> taskListByTaskGroupId = GetTaskListByTaskGroupId(taskGroupId);
		for (int i = 0; i < taskListByTaskGroupId.Count; i++)
		{
			num += GetTaskRedDot(taskListByTaskGroupId.get_Item(i));
		}
		return num;
	}

	public int GetTaskRedDot(int taskId)
	{
		if (TryGetTaskInfo(taskId, out var taskinfo) && taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete)
		{
			return 1;
		}
		return 0;
	}

	public bool IsCompletedByActId(int actId)
	{
		List<int> taskGroupListByActId = GetTaskGroupListByActId(actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			if (!IsCompletedByGroupId(taskGroupListByActId.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsCompletedByGroupId(int groupId)
	{
		List<int> taskListByTaskGroupId = GetTaskListByTaskGroupId(groupId);
		for (int i = 0; i < taskListByTaskGroupId.Count; i++)
		{
			if (!IsCompletedByTaskId(taskListByTaskGroupId.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsCompletedByTaskId(int taskId)
	{
		if (TryGetTaskInfo(taskId, out var taskinfo) && taskinfo.state == ACTIVITY_TASK_STATE.AtsReceive)
		{
			return true;
		}
		return false;
	}

	public bool IsActTaskGroupFuncOpen(int taskGroupId)
	{
		ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupId);
		if (activityTaskGroup == null)
		{
			return false;
		}
		if (activityTaskGroup.OpenType == 1)
		{
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			long num = ModelFacade4Lobby.GetModel<ModelActivity>().GetActStartTime(activityTaskGroup.ActivityId) + (activityTaskGroup.Params.get_Item(0) - 1) * 24 * 60 * 60 * 1000;
			num = Util.GetNextServerRefreshUtc(num / 1000) * 1000 - 86400000;
			return serverTimeStampMs >= num;
		}
		return true;
	}

	private string GetPlayerPrefsKey()
	{
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		if (userId != 0)
		{
			_userId = userId;
		}
		return "TaskGroupNewLook" + _userId;
	}

	private void RrefashNewDotList()
	{
		string text = PlayerPrefsManager.GetString(GetPlayerPrefsKey(), string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split(_separator);
		array.ToHashSet();
		_TaskGroupNewStateInfos.Clear();
		ModelActivity model = ModelFacade4Lobby.GetModel<ModelActivity>();
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (int.TryParse(array2[i], out var result))
			{
				ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(result);
				if (model.GetActState(activityTaskGroup.ActivityId) == ACTIVITY_STATE.Running)
				{
					_TaskGroupNewStateInfos.Add(result);
				}
			}
		}
		string value = string.Join(_separator, _TaskGroupNewStateInfos.Select((int num) => num.ToString()));
		PlayerPrefsManager.SetString(GetPlayerPrefsKey(), value);
	}

	public void SetNewDot(int id)
	{
		if (!_TaskGroupNewStateInfos.Contains(id))
		{
			_TaskGroupNewStateInfos.Add(id);
			string value = string.Join(_separator, _TaskGroupNewStateInfos.Select((int i) => i.ToString()));
			PlayerPrefsManager.SetString(GetPlayerPrefsKey(), value);
		}
	}
}
