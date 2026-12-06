using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIComponent_Achieve : MonoBehaviour
{
	[Header("基础信息")]
	public UILabel label_name;

	public UILabel label_desc;

	public UI2DSprite sprite_rare;

	[Header("状态")]
	public UIController uictrl_rare;

	public UIController uictrl_state;

	[Header("奖励")]
	public UILabel label_itemNum;

	public UI2DSprite sprite_icon;

	[Header("进度")]
	public UILabel label_progress;

	private TaskData _currTaskData;

	public void CB_ClickGetReward()
	{
		if (_currTaskData != null && _currTaskData.Status == 10)
		{
			Singleton<TaskManager>.Get().Proto_task_completeTask(new List<int> { _currTaskData.TaskId }, EnumTaskType.Achieve, (ProtoData_Item[] rewards) =>
			{
				CommonUI.ShowRewardList(new List<ProtoData_Item>(rewards));
				Singleton<RedManager>.Get().UpdateAchieveRewardRed();
			});
		}
		else
		{
			ItemData normalItemData = GetNormalItemData(_currTaskData.rewardShow);
			if (normalItemData.itemId != 0)
			{
				CommonUI.ShowItemTips(normalItemData.itemId);
			}
		}
	}

	public void RefreshItem(TaskData taskData)
	{
		_currTaskData = taskData;
		GameData_TaskAchieve data = Singleton<DataHub>.Get().GetData<GameData_TaskAchieve>(taskData.TaskId);
		uictrl_rare.Switch(data.rare - 1);
		ItemData normalItemData = GetNormalItemData(taskData.rewardShow);
		if (normalItemData.itemId != 0)
		{
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(normalItemData.itemId);
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data2.icon));
			GLMisc.SetText(label_itemNum, "x" + normalItemData.itemNum);
		}
		GLMisc.SetText(label_name, taskData.name);
		GLMisc.SetText(label_desc, taskData.taskDetail);
		switch ((EnumTaskStatus)taskData.Status)
		{
		case EnumTaskStatus.MidCompleted:
			uictrl_state.Switch(1);
			break;
		case EnumTaskStatus.Completed:
			uictrl_state.Switch(2);
			break;
		default:
			uictrl_state.Switch(0);
			SetProgress(taskData);
			break;
		}
	}

	private void SetProgress(TaskData taskData)
	{
		GLMisc.SetText(label_progress, GLMisc.GetTaskProgressText(taskData));
	}

	private ItemData GetNormalItemData(string reward)
	{
		List<ItemData> list = GLMisc.ParseItemListFromStr_noCache(reward);
		for (int i = 0; i < list.Count; i++)
		{
			int itemId = list.get_Item(i).itemId;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemId);
			if (data != null && data.itemType != 32)
			{
				return list.get_Item(i);
			}
		}
		return default;
	}
}
