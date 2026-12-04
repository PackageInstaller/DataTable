using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;

namespace CSnap.Client;

public class TeamBattleAwardItem : AUIItemView
{
	public MonoTeamBattleAwardItem monoData;

	private ComItem _comItem;

	private int _taskId;

	protected override void OnClear()
	{
		_taskId = 0;
	}

	public void RefreshUI(TaskInfo taskInfo, TaskTBInfo taskTbInfo)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTeamBattleAwardItem>();
			_comItem = monoData.ComItem.GetComponent<ComItem>();
		}
		_taskId = taskInfo.id;
		string text = IntToStringCache.ToStringCached(taskTbInfo.targets.get_Item(0));
		bool flag = taskInfo.state != ACTIVITY_TASK_STATE.AtsDoing;
		bool flag2 = taskInfo.state == ACTIVITY_TASK_STATE.AtsComplete;
		monoData.txtValueReach.SetText(text);
		monoData.txtValueUnReach.SetText(text);
		UIUtils.SetActive(monoData.goCompleted, flag);
		UIUtils.SetActive(monoData.goIncomplete, !flag);
		UIUtils.SetActive(monoData.goReceive, flag2);
		ComItem.ItemState state = ComItem.ItemState.Normal;
		switch (taskInfo.state)
		{
		case ACTIVITY_TASK_STATE.AtsComplete:
			state = ComItem.ItemState.CanReceive;
			break;
		case ACTIVITY_TASK_STATE.AtsReceive:
			state = ComItem.ItemState.Received;
			break;
		}
		foreach (KeyValuePair<int, int> reward in taskTbInfo.rewards)
		{
			_comItem.ShowItemView(reward.Key, reward.Value);
			_comItem.SetState(state);
			_comItem.SetClickItemAction(Click);
		}
	}

	private void Click()
	{
		if (_taskId == 0)
		{
			return;
		}
		ModelTask modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		if (!modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			return;
		}
		if (taskinfo.state == ACTIVITY_TASK_STATE.AtsComplete)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(12548uL, 104uL, 0, () =>
			{
				modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
			}, null, null, null, 0uL);
		}
		else
		{
			_comItem.DefaultCallback();
		}
	}
}
