#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityOpTaskCellItem : AUIItemView
{
	private MonoLaunchActivityOpTaskCellItem monoData;

	private ModelTask _modelTask;

	private int _taskId;

	protected override void OnInit()
	{
		base.OnInit();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityOpTaskCellItem>();
		}
		_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		monoData.btnGo.onClick.AddListener(OnClickBtn);
	}

	protected override void OnClose()
	{
		base.OnClose();
		monoData.btnGo.onClick.RemoveListener(OnClickBtn);
	}

	public void SetData(int taskId)
	{
		_taskId = taskId;
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityOpTaskCellItem>();
		}
		_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
		}
		cfg.common.ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(_taskId);
		monoData.txtTask.SetTBText(activityTask.Content);
		monoData.txtTaskDone.SetTBText(activityTask.Content);
		int num = taskUIInfo.targets.get_Item(0);
		if (taskinfo != null)
		{
			monoData.txtNormalProgress.SetText($"{taskinfo.progress}/{num}");
			monoData.txtDoneProgress.SetText($"{taskinfo.progress}/{num}");
			RefreshState(taskinfo.state);
		}
		else
		{
			monoData.txtNormalProgress.SetText($"{0}/{num}");
			monoData.txtDoneProgress.SetText($"{0}/{num}");
			RefreshState(ACTIVITY_TASK_STATE.AtsDoing);
		}
	}

	private void RefreshState(ACTIVITY_TASK_STATE state)
	{
		UIUtils.SetActive(monoData.goNormal, state == ACTIVITY_TASK_STATE.AtsDoing);
		monoData.txtEnter.SetTBText(351);
		if (state == ACTIVITY_TASK_STATE.AtsComplete)
		{
			_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
		}
		UIUtils.SetActive(monoData.goDone, state == ACTIVITY_TASK_STATE.AtsComplete || state == ACTIVITY_TASK_STATE.AtsReceive);
	}

	private void OnClickBtn()
	{
		if (!_modelTask.TryGetTaskInfo(_taskId, out var _))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
		}
		else
		{
			OnClickGoto();
		}
	}

	private void OnClickGoto()
	{
		Signals.Get<UpdateActDaysTaskSkipSignal>().Dispatch();
		NavigateController.Instance.DoActivityNavigate(_taskId);
	}
}
