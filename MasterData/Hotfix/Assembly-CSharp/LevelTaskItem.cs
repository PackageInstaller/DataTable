using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class LevelTaskItem : MonoBehaviour
{
	public UILabel[] label_levels;

	public UIGrid grid_item;

	public Transform[] types;

	public Transform rewardItem;

	public Transform Btn_GetReward;

	public UIGrid grid_itemAdvance;

	public Transform[] typesAdvance;

	public Transform rewardItemAdvance;

	public Transform Btn_GetRewardAdvance;

	public GameObject Obj_maskAdvancce;

	private TaskData _taskData;

	private TaskData _taskDataAdvanece;

	private void Awake()
	{
		GLMisc.AddButtonListener(Btn_GetReward, CB_GetReward);
		GLMisc.AddButtonListener(Btn_GetRewardAdvance, CB_GetRewardAdvance);
	}

	private void CB_GetReward()
	{
		if (_taskData != null && _taskData.TaskId != 0)
		{
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_LevelTask>().RP_CompleteTask(_taskData.TaskId);
		}
	}

	private void CB_GetRewardAdvance()
	{
		if (_taskDataAdvanece != null && _taskDataAdvanece.TaskId != 0 && UI_LevelTask.IsAdvanceOpen())
		{
			MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_LevelTask>().RP_CompleteTask(_taskDataAdvanece.TaskId);
		}
	}

	public void Refresh(TaskData taskData, TaskData taskDataAdvance)
	{
		_taskData = null;
		_taskDataAdvanece = null;
		if (taskData == null || taskDataAdvance == null)
		{
			return;
		}
		_taskData = taskData;
		_taskDataAdvanece = taskDataAdvance;
		GLMisc.SetActive(Obj_maskAdvancce, !UI_LevelTask.IsAdvanceOpen());
		UILabel[] array = label_levels;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].text = taskData.goal.Split(';')[2];
		}
		types[0].gameObject.SetActive(taskData.ShowStatus == 2);
		types[1].gameObject.SetActive(taskData.ShowStatus == 1);
		types[2].gameObject.SetActive(taskData.ShowStatus == 3);
		List<Vector4> showItemsByString = DataMisc.GetShowItemsByString(taskData.rewardShow);
		if (showItemsByString.Count != 0)
		{
			GLMisc.HideAllChild(grid_item.transform);
			List<Vector4> list = showItemsByString;
			for (int j = 0; j < list.Count; j++)
			{
				Transform childWithClone = GLMisc.GetChildWithClone(grid_item.transform, j.ToString(), rewardItem);
				UIWidget[] componentsInChildren = childWithClone.GetComponentsInChildren<UIWidget>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].depth += 10;
				}
				GameData_Item gameDataItem = Singleton<DataHub>.Get().GetData<GameData_Item>((int)list.get_Item(j).x);
				childWithClone.GetComponent<UIComponent_RewardItem>().RefreshData(gameDataItem, (int)list.get_Item(j).y, () =>
				{
					CommonUI.ShowCommonItemTips(gameDataItem);
				});
			}
		}
		typesAdvance[0].gameObject.SetActive(taskDataAdvance.ShowStatus == 2);
		typesAdvance[1].gameObject.SetActive(taskDataAdvance.ShowStatus == 1);
		typesAdvance[2].gameObject.SetActive(taskDataAdvance.ShowStatus == 3);
		showItemsByString = DataMisc.GetShowItemsByString(taskDataAdvance.rewardShow);
		if (showItemsByString.Count == 0)
		{
			return;
		}
		GLMisc.HideAllChild(grid_itemAdvance.transform);
		List<Vector4> list2 = showItemsByString;
		for (int num = 0; num < list2.Count; num++)
		{
			Transform childWithClone2 = GLMisc.GetChildWithClone(grid_itemAdvance.transform, num.ToString(), rewardItemAdvance);
			UIWidget[] componentsInChildren = childWithClone2.GetComponentsInChildren<UIWidget>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].depth += 10;
			}
			GameData_Item gameDataItem2 = Singleton<DataHub>.Get().GetData<GameData_Item>((int)list2.get_Item(num).x);
			childWithClone2.GetComponent<UIComponent_RewardItem>().RefreshData(gameDataItem2, (int)list2.get_Item(num).y, () =>
			{
				CommonUI.ShowCommonItemTips(gameDataItem2);
			});
		}
	}
}
