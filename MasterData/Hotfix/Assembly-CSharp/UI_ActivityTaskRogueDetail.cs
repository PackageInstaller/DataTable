using System.Collections.Generic;
using Framework.Helper;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_ActivityTaskRogueDetail : UIBase
{
	[Header("奖励列表")]
	public NewCommonLoopScrollList loopScrollList;

	private List<TaskData> _listData = new List<TaskData>();

	public override void Init()
	{
		base.Init();
		loopScrollList.gameObject.SetActive(value: false);
		loopScrollList.refreshFunc = RefreshRewardItem;
		PushUI();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Term()
	{
		base.Term();
	}

	public void PushUI()
	{
		_listData = Singleton<TaskManager>.Get().GetTaskListOfActivitySubType(EnumActivitySubType.Rogue);
		loopScrollList.RefreshList(_listData.Count);
	}

	public void RefreshRewardItem(int dataIndex, Transform trans)
	{
		if (_listData.Count > 0 && !loopScrollList.gameObject.activeSelf)
		{
			loopScrollList.gameObject.SetActive(value: true);
		}
		if (dataIndex >= _listData.Count)
		{
			return;
		}
		UIComponent_ActivityTaskRogueDetail component = trans.GetComponent<UIComponent_ActivityTaskRogueDetail>();
		if (component == null)
		{
			return;
		}
		TaskData taskData = _listData.get_Item(dataIndex);
		if (taskData == null)
		{
			return;
		}
		component.RefreshData(dataIndex, taskData, () =>
		{
			if (dataIndex < _listData.Count)
			{
				TaskData taskData2 = _listData.get_Item(dataIndex);
				if (taskData2 != null)
				{
					Singleton<TaskManager>.Get().Proto_task_completeActivityTask(taskData2.TaskId, (ProtoData_Item[] items) =>
					{
						PushUI();
					});
				}
			}
		});
	}

	public void CB_btnClose()
	{
		closeMe();
	}
}
