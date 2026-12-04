using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class PVPActiveTargetItemView : AUIItemView
{
	private enum LanguageID
	{
		ReceiveReward = 8088,
		NextTarget = 8089,
		Received = 70068,
		Completed = 352,
		NotCompleted = 70067,
		PreviewReward = ReceiveReward
	}

	private ModelTask _taskModel;

	private ModelActivity _activityModel;

	private MonoPVPActiveTargetItemView _monoData;

	private TaskInfo _currentTaskInfo;

	public ModelTask TaskModel
	{
		get
		{
			if (_taskModel == null)
			{
				_taskModel = ModelFacade4Lobby.GetModel<ModelTask>();
			}
			return _taskModel;
		}
	}

	public ModelActivity ActivityModel
	{
		get
		{
			if (_activityModel == null)
			{
				_activityModel = ModelFacade4Lobby.GetModel<ModelActivity>();
			}
			return _activityModel;
		}
	}

	protected override void OnInit()
	{
		_monoData = GetComponent<MonoPVPActiveTargetItemView>();
	}

	protected override void OnOpen()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoPVPActiveTargetItemView>();
		}
		_monoData.btnRoot.onClick.AddListener(OnClick);
		Signals.Get<UpdateTipTasksSignal>().AddListener(OnTaskChange);
	}

	protected override void OnClose()
	{
		_currentTaskInfo = null;
		_monoData.btnRoot.onClick.RemoveListener(OnClick);
		Signals.Get<UpdateTipTasksSignal>().RemoveListener(OnTaskChange);
	}

	protected override void OnShow()
	{
		OnTaskChange(null);
	}

	private void OnTaskChange(List<int> i)
	{
		if (TaskModel != null)
		{
			List<int> taskListByActId = TaskModel.GetTaskListByActId(ModelTask.PvpTargetActId);
			taskListByActId.Sort();
			if (taskListByActId.Count > 0)
			{
				Refresh(taskListByActId);
			}
			else
			{
				UIUtils.SetActive(gameObject, flag: false);
			}
		}
	}

	private void Refresh(List<int> taskList)
	{
		if (TaskModel == null || taskList == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < taskList.Count; i++)
		{
			int taskId = taskList.get_Item(i);
			if (!TaskModel.TryGetTaskInfo(taskId, out var taskinfo) || taskinfo.state == ACTIVITY_TASK_STATE.AtsReceive)
			{
				continue;
			}
			flag = true;
			int num = 1200;
			_currentTaskInfo = taskinfo;
			if (TaskModel.TryGetTaskTBInfo(taskId, out var taskUIInfo) && taskUIInfo.rewards.Count > 0)
			{
				Dictionary<int, int>.Enumerator enumerator = taskUIInfo.rewards.GetEnumerator();
				if (enumerator.MoveNext() && taskUIInfo.targets.Count > 0)
				{
					cfg.common.ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(taskUIInfo.taskId);
					if (activityTask != null && activityTask.Prefix > 0)
					{
						num = PbConfigManager.GetTables().TbActivityTask.Get(activityTask.Prefix).CompleteCondition[0][2];
					}
					_ = enumerator.Current;
					_monoData.txtNextTargetCount.SetText(IntToStringCache.ToStringCached(taskUIInfo.targets.get_Item(0)));
					float value = (float)(taskinfo.progress - num) / (float)(taskUIInfo.targets.get_Item(0) - num);
					value = Mathf.Clamp01(value);
					_monoData.sliderProgressBg.Value = value;
				}
			}
			UIUtils.SetActive(_monoData.transRootComplete.gameObject, flag: false);
			UIUtils.SetActive(_monoData.transRootWorking.gameObject, flag: true);
			_monoData.txtNextReward.color = new Color(1f, 0.996f, 0.996f);
			_monoData.txtNextTargetCount.color = new Color(1f, 0.996f, 0.996f);
			_monoData.txtScoreAchieved.color = new Color(0.8078f, 0.8078f, 0.8078f);
			break;
		}
		UIUtils.SetActive(gameObject, flag && CheckActRunningAndMode(ActivityModel.GetActState(ModelTask.PvpTargetActId), ModelFacade4All.GetModel<ModelConfig>().selectGameMode));
	}

	private void OnClick()
	{
		TaskInfo currentTaskInfo = _currentTaskInfo;
		if (currentTaskInfo != null && currentTaskInfo.state == ACTIVITY_TASK_STATE.AtsComplete)
		{
			TaskModel.Req_GetActivityTaskRewardByTaskIdList(_currentTaskInfo.id);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("TargetRewardPreviewPanelController", new TargetRewardPreviewEnterData(pvpMode: true));
		}
	}

	private bool CheckActRunningAndMode(ACTIVITY_STATE actState, int gameMode)
	{
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(gameMode);
		if (actState == ACTIVITY_STATE.Running && gameModeLobby != null)
		{
			return gameModeLobby.CombatType == 2;
		}
		return false;
	}

	public void Reset()
	{
		if (TaskModel == null)
		{
			return;
		}
		List<int> taskListByActId = TaskModel.GetTaskListByActId(ModelTask.PvpTargetActId);
		taskListByActId.Sort();
		if (taskListByActId.Count <= 0)
		{
			UIUtils.SetActive(gameObject, flag: false);
			return;
		}
		bool flag = false;
		for (int i = 0; i < taskListByActId.Count; i++)
		{
			int taskId = taskListByActId.get_Item(i);
			if (TaskModel.TryGetTaskInfo(taskId, out var taskinfo) && taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
			{
				flag = true;
				break;
			}
		}
		bool flag2 = flag && CheckActRunningAndMode(ActivityModel.GetActState(ModelTask.PvpTargetActId), ModelFacade4All.GetModel<ModelConfig>().selectGameMode);
		bool num = !gameObject.activeInHierarchy & flag2;
		UIUtils.SetActive(gameObject, flag2);
		if (num)
		{
			PlayFadeInAnim();
		}
	}
}
