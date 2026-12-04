#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class LongTaskCell : AUILoopCell
{
	private MonoLongTaskItem _monoData;

	private ModelTask _modelTask;

	private int _taskId;

	public override void OnInitCell()
	{
		if (_monoData == null)
		{
			_monoData = gameObject.GetComponent<MonoLongTaskItem>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		_monoData.btnReceive.onClick.AddListener(OnBtnReceiveClick);
		_monoData.btnGoto.onClick.AddListener(OnBtnGoClick);
	}

	public override void OnReleaseCell()
	{
		_monoData.btnReceive.onClick.RemoveListener(OnBtnReceiveClick);
		_monoData.btnGoto.onClick.RemoveListener(OnBtnGoClick);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_taskId = (int)dataList.get_Item(index);
		RefreshTask();
	}

	public void RefreshTask()
	{
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
		}
		_monoData.txtDes.SetText(taskUIInfo.content);
		int num = taskUIInfo.targets.get_Item(0);
		using (Dictionary<int, int>.Enumerator enumerator = taskUIInfo.rewards.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<int, int> current = enumerator.Current;
				_monoData.ComItem.GetComponent<ComItem>().ShowItemView(current.Key, current.Value);
			}
		}
		if (taskinfo != null)
		{
			_monoData.txtProgress.SetText($"{taskinfo.progress}/{num}");
			RefreshState(taskinfo.state);
		}
		else
		{
			_monoData.txtProgress.SetText($"{0}/{num}");
			RefreshState(ACTIVITY_TASK_STATE.AtsDoing);
		}
	}

	private void RefreshState(ACTIVITY_TASK_STATE state)
	{
		UIUtils.SetActive(_monoData.goGoto, state == ACTIVITY_TASK_STATE.AtsDoing);
		UIUtils.SetActive(_monoData.goRecive, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceived, state == ACTIVITY_TASK_STATE.AtsReceive);
		switch (state)
		{
		case ACTIVITY_TASK_STATE.AtsDoing:
		case ACTIVITY_TASK_STATE.AtsComplete:
			_monoData.txtDes.color = new Color(35f / 255f, 35f / 255f, 35f / 255f);
			_monoData.txtProgress.color = new Color(121f / 255f, 129f / 255f, 144f / 255f);
			break;
		case ACTIVITY_TASK_STATE.AtsReceive:
			_monoData.txtDes.color = new Color(156f / 255f, 156f / 255f, 156f / 255f);
			_monoData.txtProgress.color = new Color(139f / 255f, 139f / 255f, 139f / 255f);
			break;
		}
	}

	private void OnUpdatTaskSignal(int taskId)
	{
		if (taskId == _taskId)
		{
			RefreshTask();
		}
	}

	private void OnBtnReceiveClick()
	{
		_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
	}

	private void OnBtnGoClick()
	{
		Signals.Get<UpdateActDaysTaskSkipSignal>().Dispatch();
		NavigateController.Instance.DoActivityNavigate(_taskId);
	}
}
