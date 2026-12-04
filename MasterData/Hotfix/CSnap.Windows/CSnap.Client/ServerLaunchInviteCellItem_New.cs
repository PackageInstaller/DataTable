using System.Collections.Generic;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ServerLaunchInviteCellItem_New : AUILoopCell
{
	private MonoServerLaunchInviteCellItem_New _monoData;

	private ModelTask _modelTask;

	private ModelInvite _modelInvite;

	private int _actID;

	private int _taskGroupID;

	private ComItem singleItem;

	private ComItem teamItem;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<UpdateTaskEndSignal>().AddListener(RefreshUI);
	}

	protected override void OnClose()
	{
		base.OnClose();
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(RefreshUI);
	}

	public void SetData(int actID, int groupID)
	{
		if (_modelInvite == null)
		{
			_modelInvite = ModelFacade4Lobby.GetModel<ModelInvite>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoServerLaunchInviteCellItem_New>();
		}
		if (singleItem == null)
		{
			singleItem = _monoData.transSingleComItem.GetComponent<ComItem>();
			singleItem.SetClickItemAction(() =>
			{
				ClickItem(0);
			});
		}
		_actID = actID;
		_taskGroupID = groupID;
		RefreshUI();
	}

	public void RefreshUI()
	{
		ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(_taskGroupID);
		if (activityTaskGroup.TaskIdList.Count < 1)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < 1; i++)
		{
			int num = activityTaskGroup.TaskIdList.get_Item(i);
			if (!_modelTask.TryGetTaskInfo(num, out var taskinfo))
			{
				Debug.LogError("！！！当前任务查询失败：" + num);
				continue;
			}
			cfg.common.ActivityTask activityTask = PbConfigManager.GetTables().TbActivityTask.Get(num);
			foreach (KeyValuePair<int, int> reward in activityTask.Rewards)
			{
				ShowItemView(i, reward.Key, reward.Value);
			}
			int num2 = activityTask.CompleteCondition[0][1];
			int progress = taskinfo.progress;
			SetState(i, (int)taskinfo.state, progress, num2);
			_monoData.txtNum.SetText($"{progress}/{num2}");
			_monoData.txtTitle.SetTBText(activityTask.Content);
			if (taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
			{
				flag = false;
			}
		}
		_monoData.goDone.SetActive(flag);
		_monoData.goNormal.SetActive(!flag);
		_monoData.imgBg.gameObject.SetActive(!flag);
		_monoData.txtNum.color = (flag ? new Color(92f / 255f, 92f / 255f, 91f / 255f) : Color.black);
		_monoData.txtTitle.color = (flag ? new Color(92f / 255f, 92f / 255f, 91f / 255f) : new Color(61f / 255f, 61f / 255f, 57f / 255f));
	}

	private void SetState(int index, int state, int num1, int num2)
	{
		_monoData.imgProgress.GetComponent<UIImageSlider>().Value = (float)num1 / (float)num2;
		_monoData.imgProgressNormal.gameObject.SetActive(state != 2);
		_monoData.imgProgressDone.gameObject.SetActive(state == 2);
		if (state == 0)
		{
			singleItem.SetState(ComItem.ItemState.Normal);
		}
		else
		{
			singleItem.SetState((ComItem.ItemState)(state + 1));
		}
	}

	private void ShowItemView(int index, int itemid, int rewardCount)
	{
		switch (index)
		{
		case 0:
			singleItem.ShowItemView(itemid, rewardCount);
			break;
		case 1:
			teamItem.ShowItemView(itemid, rewardCount);
			break;
		}
	}

	private void ClickItem(int index)
	{
		int taskId = PbConfigManager.GetTables().TbActivityTaskGroup.Get(_taskGroupID).TaskIdList.get_Item(index);
		if (!_modelTask.TryGetTaskInfo(taskId, out var taskinfo))
		{
			if (index == 0)
			{
				singleItem.DefaultCallback();
			}
			else
			{
				teamItem.DefaultCallback();
			}
		}
		else if (taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete)
		{
			_modelTask.Req_GetActivityTaskRewardByTaskIdList(taskId);
		}
		else if (index == 0)
		{
			singleItem.DefaultCallback();
		}
		else
		{
			teamItem.DefaultCallback();
		}
	}

	public void DisposeCell()
	{
	}
}
