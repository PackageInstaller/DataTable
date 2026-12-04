#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityBattleTaskCellItem : AUILoopCell
{
	private int _taskId;

	private int _taskGroupId;

	private int _actId;

	private ModelTask _modelTask;

	private MonoActivityBattleTaskCellItem _monoData;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityBattleTaskCellItem>();
		}
		_monoData.btnRecive.onClick.AddListener(OnBtnReceive);
		_monoData.btnGoto.onClick.AddListener(OnBtnGoto);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		ActivityMouldTaskParam activityMouldTaskParam = (ActivityMouldTaskParam)dataList.get_Item(index);
		_taskId = activityMouldTaskParam.taskId;
		_taskGroupId = activityMouldTaskParam.taskGroupId;
		if (_actId != activityMouldTaskParam.actId)
		{
			ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(activityMouldTaskParam.actId);
			if (activityMouldTaskParam.FuncIndex == 0)
			{
				if (activityMould.Func1StringParam != null)
				{
					UIUtils.SetImageAsync(activityMould.Func1StringParam, _monoData.imgDecoC, setNativeSize: true);
					UIUtils.SetImageAsync(activityMould.Func1StringParam, _monoData.imgDecoD, setNativeSize: true);
					UIUtils.SetImageAsync(activityMould.Func1StringParam, _monoData.imgDecoR, setNativeSize: true);
				}
				if (activityMould.FunctionColor != null)
				{
					ColorUtility.TryParseHtmlString(activityMould.FunctionColor, out var color);
					_monoData.imgBg.color = color;
				}
				if (activityMould.FunctionColor2 != null)
				{
					ColorUtility.TryParseHtmlString(activityMould.FunctionColor2, out var color2);
					_monoData.imgGradient.color = color2;
				}
			}
			_actId = activityMouldTaskParam.actId;
		}
		RefreshTask();
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_monoData.btnRecive.onClick.RemoveListener(OnBtnReceive);
		_monoData.btnGoto.onClick.RemoveListener(OnBtnGoto);
	}

	public void RefreshTask()
	{
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		_monoData.txtTitle.SetText(taskUIInfo.content);
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		ACTIVITY_TASK_STATE state = taskinfo.state;
		LocalizationManager.Instance.TryGetLanguage(taskUIInfo.content, out var value);
		if (taskinfo.state == ACTIVITY_TASK_STATE.AtsReceive)
		{
			_monoData.txtTitle.SetText("<color=#696969>" + value + "</color>");
		}
		else
		{
			_monoData.txtTitle.SetText("<color=#FFFFFF>" + value + "</color>");
		}
		UIUtils.SetActive(_monoData.goDoing, state == ACTIVITY_TASK_STATE.AtsDoing);
		UIUtils.SetActive(_monoData.goComplete, state == ACTIVITY_TASK_STATE.AtsComplete);
		UIUtils.SetActive(_monoData.goReceive, state == ACTIVITY_TASK_STATE.AtsReceive);
		UIUtils.SetActive(_monoData.btnRecive.gameObject, state == ACTIVITY_TASK_STATE.AtsComplete);
		PbConfigManager.GetTables().TbActivityTask.Get(_taskId);
		UIUtils.SetActive(_monoData.goGoto.gameObject, state == ACTIVITY_TASK_STATE.AtsDoing);
		_monoData.scrollItem.Clear();
		List<RewardData> list = new List<RewardData>();
		foreach (KeyValuePair<int, int> reward in taskUIInfo.rewards)
		{
			RewardData item = new RewardData((uint)reward.Key, reward.Value);
			item.isGet = state == ACTIVITY_TASK_STATE.AtsReceive;
			list.Add(item);
		}
		_monoData.scrollItem.UpdateScrollView(list);
		if (state == ACTIVITY_TASK_STATE.AtsDoing)
		{
			int num = taskUIInfo.targets.get_Item(0);
			_monoData.txtGotoProgress.SetText($"<color=#343434>{taskinfo.progress}</color>/{num}");
		}
	}

	private void OnBtnGoto()
	{
		NavigateController.Instance.DoActivityNavigate(_taskId);
	}

	private void OnBtnReceive()
	{
		if (_taskGroupId > 0)
		{
			_modelTask.Req_GetActivityTaskRewardByGroupIdList(_taskGroupId);
		}
		else
		{
			_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
		}
	}
}
