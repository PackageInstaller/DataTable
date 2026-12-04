#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class LaunchActivityTaskItem : AUILoopCell
{
	private MonoLaunchActivityTaskItem monoData;

	private ModelActivity _modelActivity;

	private ModelTask _modelTask;

	private int _taskId;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityTaskItem>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		monoData.btnClaim.onClick.AddListener(OnClickReceive);
		monoData.btnGoto.onClick.AddListener(OnClickGoto);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_taskId = (int)dataList.get_Item(index);
		RefreshTask();
	}

	public override void OnReleaseCell()
	{
		monoData.btnClaim.onClick.RemoveListener(OnClickReceive);
		monoData.btnGoto.onClick.RemoveListener(OnClickGoto);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	private void RefreshTask()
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
		monoData.txtDesc.SetText(taskUIInfo.content);
		monoData.uiListItem.GetComponent<UIList_New>().IdleAll();
		int num = taskUIInfo.targets.get_Item(0);
		foreach (KeyValuePair<int, int> reward in taskUIInfo.rewards)
		{
			monoData.uiListItem.GetComponent<UIList_New>().AddListItem().transform.GetChild(0).GetComponent<ComItem>().ShowItemView(reward.Key, reward.Value);
		}
		if (taskinfo != null)
		{
			monoData.txtProgressClaim.SetText($"{taskinfo.progress}/{num}");
			monoData.txtProgressGo.SetText($"{taskinfo.progress}/{num}");
			monoData.txtProgressReceived.SetText($"{taskinfo.progress}/{num}");
			RefreshState(taskinfo.state);
		}
		else
		{
			monoData.txtProgressClaim.SetText($"{0}/{num}");
			monoData.txtProgressGo.SetText($"{0}/{num}");
			monoData.txtProgressReceived.SetText($"{0}/{num}");
			RefreshState(ACTIVITY_TASK_STATE.AtsDoing);
		}
	}

	private void RefreshState(ACTIVITY_TASK_STATE state)
	{
		UIUtils.SetActive(monoData.goGo, state == ACTIVITY_TASK_STATE.AtsDoing);
		UIUtils.SetActive(monoData.goClaim, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(monoData.goReceived, state == ACTIVITY_TASK_STATE.AtsReceive);
		foreach (GameObject child in monoData.uiListItem.GetComponent<UIList_New>().GetChildList())
		{
			child.transform.GetChild(0).GetComponent<ComItem>().SetStateByActState(state);
		}
	}

	private void OnClickGoto()
	{
		Signals.Get<UpdateActDaysTaskSkipSignal>().Dispatch();
		NavigateController.Instance.DoActivityNavigate(_taskId);
	}

	private void OnClickReceive()
	{
		_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
	}
}
