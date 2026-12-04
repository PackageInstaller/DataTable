#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class LimitedBPTaskCellItem : AUILoopCell
{
	private MonoLimitedBPTaskCellItem monoData;

	private ModelTask _modelTask;

	private int _taskId;

	private ACTIVITY_TASK_STATE taskState;

	public override void OnInitCell()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoLimitedBPTaskCellItem>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		monoData.btnClaim.onClick.AddListener(ClickClaim);
		monoData.btnGo.onClick.AddListener(ClickClaim);
	}

	public override void OnReleaseCell()
	{
		monoData.btnClaim.onClick.RemoveListener(ClickClaim);
		monoData.btnGo.onClick.RemoveListener(ClickClaim);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_taskId = (int)dataList.get_Item(index);
		RefreshUI();
	}

	public void RefreshUI()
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
		monoData.txtTitle.SetText(taskUIInfo.content);
		int num = taskUIInfo.targets.get_Item(0);
		if (taskinfo != null)
		{
			monoData.txtProgress.SetText($"{taskinfo.progress}/{num}");
			RefreshState(taskinfo.state);
			taskState = taskinfo.state;
		}
		else
		{
			monoData.txtProgress.SetText($"{0}/{num}");
			RefreshState(ACTIVITY_TASK_STATE.AtsDoing);
			taskState = ACTIVITY_TASK_STATE.AtsDoing;
		}
	}

	private void RefreshState(ACTIVITY_TASK_STATE state)
	{
		monoData.goMain.SetActive(state == ACTIVITY_TASK_STATE.AtsDoing || state == ACTIVITY_TASK_STATE.AtsComplete);
		monoData.goReceive.SetActive(state == ACTIVITY_TASK_STATE.AtsReceive);
		monoData.btnClaim.gameObject.SetActive(state == ACTIVITY_TASK_STATE.AtsComplete);
		monoData.btnGo.gameObject.SetActive(state == ACTIVITY_TASK_STATE.AtsDoing || state == ACTIVITY_TASK_STATE.AtsReceive);
		switch (state)
		{
		case ACTIVITY_TASK_STATE.AtsDoing:
			monoData.txtClaim.SetTBText(351);
			monoData.txtGo.SetTBText(351);
			break;
		case ACTIVITY_TASK_STATE.AtsComplete:
			monoData.txtClaim.SetTBText(18);
			monoData.txtGo.SetTBText(18);
			break;
		case ACTIVITY_TASK_STATE.AtsReceive:
			break;
		}
	}

	private void ClickClaim()
	{
		if (taskState == ACTIVITY_TASK_STATE.AtsDoing)
		{
			Signals.Get<UpdateActDaysTaskSkipSignal>().Dispatch();
			NavigateController.Instance.DoActivityNavigate(_taskId);
		}
		else
		{
			_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
		}
	}
}
