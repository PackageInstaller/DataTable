#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldTaskCellItem : AUILoopCell
{
	private MonoActivityMouldTaskCellItem _monoData;

	private ModelTask _modelTask;

	private int _taskId;

	private int _taskGrpId;

	private TaskTBInfo _taskUIInfo;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldTaskCellItem>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		_monoData.btnGoto.onClick.AddListener(OnBtnGoto);
		_monoData.btnReceive.onClick.AddListener(OnBtnReceive);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_monoData.btnGoto.onClick.RemoveListener(OnBtnGoto);
		_monoData.btnReceive.onClick.RemoveListener(OnBtnReceive);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		ActivityMouldTaskParam activityMouldTaskParam = (ActivityMouldTaskParam)dataList.get_Item(index);
		_taskId = activityMouldTaskParam.taskId;
		_taskGrpId = activityMouldTaskParam.taskGroupId;
		RefreshTask();
	}

	public void RefreshTask()
	{
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out _taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		_monoData.txtTitle.SetText(_taskUIInfo.content);
		_monoData.txtReceiveTitle.SetText(_taskUIInfo.content);
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		ACTIVITY_TASK_STATE state = taskinfo.state;
		UIUtils.SetActive(_monoData.txtTitle.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing || state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.txtReceiveTitle.gameObject, state == ACTIVITY_TASK_STATE.AtsReceive);
		UIUtils.SetActive(_monoData.goDoing, state == ACTIVITY_TASK_STATE.AtsDoing || state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goComplete, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceive, state == ACTIVITY_TASK_STATE.AtsReceive);
		UIUtils.SetActive(_monoData.btnReceive.gameObject, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceived, state == ACTIVITY_TASK_STATE.AtsReceive);
		cfg.common.ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(_taskId);
		UIUtils.SetActive(_monoData.goDoingState.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing && activityTask.Navigate <= 0);
		UIUtils.SetActive(_monoData.goGoto.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing && activityTask.Navigate > 0);
		_monoData.scrollItem.Clear();
		List<RewardData> list = new List<RewardData>();
		foreach (KeyValuePair<int, int> reward in _taskUIInfo.rewards)
		{
			RewardData item = new RewardData((uint)reward.Key, reward.Value);
			item.isGet = state == ACTIVITY_TASK_STATE.AtsReceive;
			list.Add(item);
		}
		_monoData.scrollItem.UpdateScrollView(list);
		if (state == ACTIVITY_TASK_STATE.AtsDoing)
		{
			int num = _taskUIInfo.targets.get_Item(0);
			_monoData.txtGotoProgress.SetText($"{taskinfo.progress}/{num}");
			_monoData.txtProgress.SetText($"{taskinfo.progress}/{num}");
		}
	}

	private void OnBtnGoto()
	{
		Signals.Get<UpdateActDaysTaskSkipSignal>().Dispatch();
		NavigateController.Instance.DoActivityNavigate(_taskId);
	}

	private void OnBtnReceive()
	{
		if (_taskGrpId > 0)
		{
			_modelTask.Req_GetActivityTaskRewardByGroupIdList(_taskGrpId);
		}
	}
}
