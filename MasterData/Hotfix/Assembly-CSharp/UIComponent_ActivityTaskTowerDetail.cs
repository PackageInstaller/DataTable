using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_ActivityTaskTowerDetail : MonoBehaviour
{
	public UILabel label_stage;

	public UILabel label_content;

	public UIGrid grid_reward;

	[Header("可领取")]
	public Transform trans_canGet;

	[Header("已领取")]
	public Transform trans_getted;

	[Header("未达成")]
	public Transform trans_noReach;

	public Color gray = new Color(182f / 255f, 182f / 255f, 182f / 255f);

	private Action _clickAction;

	public void RefreshData(int index, TaskData taskData, Action action)
	{
		if (taskData == null)
		{
			return;
		}
		List<int> list = taskData.goal.ParseIntFromStr_noCache(';');
		_clickAction = action;
		GLMisc.SetText(label_stage, (list.Count == 3) ? list.get_Item(2).ToString() : "0");
		GLMisc.SetText(label_content, taskData.name, (taskData.Status == 0) ? gray : Color.white);
		GLMisc.SetActive(trans_noReach, taskData.Status == 0);
		GLMisc.SetActive(trans_canGet, taskData.Status == 10);
		GLMisc.SetActive(trans_getted, taskData.Status == 30);
		List<VecInt2> list2 = GLMisc.ParseMultiVec2FromStr_noCache(taskData.rewardShow);
		GLMisc.ReleaseChildItems(grid_reward.transform);
		for (int i = 0; i < list2.Count; i++)
		{
			int x = list2.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data == null)
			{
				continue;
			}
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.transform);
			if (uIComponent != null)
			{
				uIComponent.RefreshData(data, list2.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
			}
		}
		grid_reward.Reposition();
	}

	public void CallBack_ClickGetReward()
	{
		_clickAction?.Invoke();
	}
}
