#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class ActiveTaskItem : AUILoopCell
{
	private MonoActiveTaskItem _monoData;

	private ModelTask _modelTask;

	private int _taskId;

	private TaskTBInfo _taskUIInfo;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActiveTaskItem>();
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
		_taskId = (int)dataList.get_Item(index);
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
		RefreshState();
	}

	private void RefreshState()
	{
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		ACTIVITY_TASK_STATE state = taskinfo.state;
		UIUtils.SetActive(_monoData.goBg, state != ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceive, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.btnGoto.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing);
		UIUtils.SetActive(_monoData.txtProgress.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing);
		UIUtils.SetActive(_monoData.btnReceive.gameObject, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceived, state == ACTIVITY_TASK_STATE.AtsReceive);
		Color color2;
		if (state == ACTIVITY_TASK_STATE.AtsReceive)
		{
			if (ColorUtility.TryParseHtmlString("#575253", out var color))
			{
				_monoData.txtTitle.color = color;
			}
		}
		else if (ColorUtility.TryParseHtmlString("#E7E7E7", out color2))
		{
			_monoData.txtTitle.color = color2;
		}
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
			_monoData.txtProgress.SetText($"<color=#ffffff>{taskinfo.progress}</color>/{num}");
		}
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		if (taskId == _taskId)
		{
			RefreshTask();
		}
	}

	private void OnBtnGoto()
	{
		Signals.Get<UpdateActDaysTaskSkipSignal>().Dispatch();
		NavigateController.Instance.DoActivityNavigate(_taskId);
	}

	private void OnBtnReceive()
	{
		_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
	}
}
