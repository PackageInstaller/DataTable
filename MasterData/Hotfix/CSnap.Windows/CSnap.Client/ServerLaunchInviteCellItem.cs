using System.Collections.Generic;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ServerLaunchInviteCellItem : AUILoopCell
{
	private MonoServerLaunchInviteCellItem _monoData;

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
			_monoData = GetComponent<MonoServerLaunchInviteCellItem>();
		}
		if (singleItem == null)
		{
			singleItem = _monoData.transSingleComItem.GetComponent<ComItem>();
			singleItem.SetClickItemAction(() =>
			{
				ClickItem(0);
			});
		}
		if (teamItem == null)
		{
			teamItem = _monoData.transTeamComItem.GetComponent<ComItem>();
			teamItem.SetClickItemAction(() =>
			{
				ClickItem(1);
			});
		}
		_actID = actID;
		_taskGroupID = groupID;
		RefreshUI();
	}

	public void RefreshUI()
	{
		ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(_taskGroupID);
		if (activityTaskGroup.TaskIdList.Count < 2)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < 2; i++)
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
			_monoData.txtInviteNum.SetText(num2.ToString());
			if (taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
			{
				flag = false;
			}
		}
		_monoData.goDone.SetActive(flag);
		_monoData.goNormal.SetActive(!flag);
	}

	private void SetState(int index, int state, int num1, int num2)
	{
		string text = $"<color=#ffffff>{num1}</color>/{num2}";
		switch (index)
		{
		case 0:
			singleItem.SetState((ComItem.ItemState)(state + 1));
			_monoData.txtSingleNum.SetText(text);
			_monoData.txtSingleDoneNum.SetText(text);
			break;
		case 1:
			teamItem.SetState((ComItem.ItemState)(state + 1));
			_monoData.txtTeamNum.SetText(text);
			_monoData.txtTeamDoneNum.SetText(text);
			break;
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
