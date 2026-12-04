#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;

namespace CSnap.Client;

public class GrowthFundItem : AUILoopCell
{
	private MonoGrowthFundItem monoData;

	private ModelTask _modelTask;

	private UIButton _uiButton;

	private int _taskId;

	public override void OnInitCell()
	{
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_uiButton == null)
		{
			_uiButton = GetComponent<UIButton>();
		}
		monoData = GetComponent<MonoGrowthFundItem>();
		_uiButton.onClick.AddListener(OnRewardGetBtnClick);
		monoData.btnReward.onClick.AddListener(OnBtnRewardClick);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdateTaskSignal);
	}

	public override void OnReleaseCell()
	{
		_uiButton.onClick.RemoveListener(OnRewardGetBtnClick);
		monoData.btnReward.onClick.RemoveListener(OnBtnRewardClick);
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdateTaskSignal);
	}

	private void OnUpdateTaskSignal(int taskId)
	{
		if (taskId == _taskId)
		{
			RefreshUI();
		}
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_taskId = (int)dataList.get_Item(index);
		ResetClick();
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (_taskId >= 1 && _modelTask.TryGetTaskTBInfo(_taskId, out var taskUIInfo) && _modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			if (taskUIInfo.targets.Count > 0)
			{
				monoData.txtCondition.SetText(taskUIInfo.targets.get_Item(taskUIInfo.targets.Count - 1).ToString());
			}
			if (taskUIInfo.rewards.ContainsKey(2))
			{
				monoData.txtReward.text = $"×{taskUIInfo.rewards.get_Item(2)}";
			}
			monoData.txtCondition.color = Color.white;
			monoData.txtLv.color = Color.white;
			_uiButton.interactable = false;
			switch (taskinfo.state)
			{
			case ACTIVITY_TASK_STATE.AtsDoing:
			{
				UIUtils.SetActive(monoData.goGet, flag: false);
				UIUtils.SetActive(monoData.goGetDone, flag: false);
				UIUtils.SetActive(monoData.goLevelDiscontent, flag: true);
				UIUtils.SetActive(monoData.btnReward.gameObject, flag: true);
				bool flag = taskinfo.progress == taskUIInfo.targets.get_Item(0);
				UIUtils.SetActive(monoData.txtNoAct.gameObject, flag);
				UIUtils.SetActive(monoData.txtBuyHint.gameObject, !flag);
				monoData.txtNoAct.text = UIUtils.GetLanguageText(110079);
				break;
			}
			case ACTIVITY_TASK_STATE.AtsComplete:
				UIUtils.SetActive(monoData.goLevelDiscontent, flag: false);
				UIUtils.SetActive(monoData.goGetDone, flag: false);
				UIUtils.SetActive(monoData.goGet, flag: true);
				UIUtils.SetActive(monoData.btnReward.gameObject, flag: true);
				monoData.txtCellBtn.text = UIUtils.GetLanguageText(18);
				_uiButton.interactable = true;
				break;
			case ACTIVITY_TASK_STATE.AtsReceive:
				monoData.txtCondition.color = Color.gray;
				monoData.txtLv.color = Color.gray;
				UIUtils.SetActive(monoData.goLevelDiscontent, flag: false);
				UIUtils.SetActive(monoData.goGet, flag: false);
				UIUtils.SetActive(monoData.goGetDone, flag: true);
				UIUtils.SetActive(monoData.btnReward.gameObject, flag: false);
				monoData.txtGetDone.text = UIUtils.GetLanguageText(20);
				break;
			}
		}
	}

	private void OnRewardGetBtnClick()
	{
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
		}
		else if (taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete)
		{
			_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
		}
	}

	private void OnBtnRewardClick()
	{
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		monoData.btnReward.interactable = false;
		KeyValuePair<int, int> keyValuePair = taskUIInfo.rewards.FirstOrDefault();
		if (keyValuePair.Key >= 1)
		{
			ModelFacade4All.GetModel<ModelItem>().ShowItemDetailsTips(keyValuePair.Key, keyValuePair.Value, monoData.imgRewardIcon.transform, ResetClick);
		}
	}

	public void ResetClick()
	{
		if (monoData.btnReward != null)
		{
			monoData.btnReward.interactable = true;
		}
	}
}
