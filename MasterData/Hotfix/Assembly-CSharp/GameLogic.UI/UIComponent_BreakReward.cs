using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_BreakReward : MonoBehaviour
{
	public UILabel label_des;

	public UILabel label_prog;

	public UI2DSprite sprite_prog;

	public UIComponent_RewardItem item;

	public UIController uictrl_state;

	public Transform btn_get;

	private TaskData _taskdata;

	private void Awake()
	{
		GLMisc.AddButtonListener(btn_get, CB_GetReward);
	}

	private void CB_GetReward()
	{
		if (_taskdata != null && _taskdata.TaskId != 0)
		{
			Singleton<TaskManager>.Get().Proto_task_completeTask(new List<int> { _taskdata.TaskId }, EnumTaskType.CharacterBreak, (ProtoData_Item[] items) =>
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(items);
				Singleton<SignalManager>.Get().Find<Signal_Task__StepComplete>()?.Invoke(_taskdata.TaskId);
			});
		}
	}

	public void SetData(TaskData taskData)
	{
		DataMisc.PreDealData(taskData);
		_taskdata = taskData;
		label_prog.text = GLMisc.GetTaskProgressText(taskData);
		label_des.text = taskData.name;
		sprite_prog.fillAmount = taskData.Prog;
		if (taskData.Status == 10)
		{
			uictrl_state.Switch(1);
		}
		else if (taskData.Status == 30)
		{
			uictrl_state.Switch(2);
		}
		else
		{
			uictrl_state.Switch(0);
		}
		List<Vector4> showItemsByString = DataMisc.GetShowItemsByString(taskData.rewardShow);
		if (showItemsByString.Count != 0)
		{
			SetReward((int)showItemsByString.get_Item(0).x, (int)showItemsByString.get_Item(0).y);
		}
	}

	private void SetReward(int inId, int inNum)
	{
		GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(inId);
		if (itemData != null)
		{
			item.RefreshData(itemData, inNum, () =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			});
		}
	}
}
