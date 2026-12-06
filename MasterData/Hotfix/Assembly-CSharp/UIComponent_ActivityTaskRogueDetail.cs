using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_ActivityTaskRogueDetail : MonoBehaviour
{
	public UILabel label_stage;

	public UILabel label_content;

	public UIGrid grid_reward;

	[Header("可领取")]
	public Transform trans_canGet;

	public UI2DSprite sprite_bgCanGet;

	[Header("已领取")]
	public Transform trans_getted;

	public UI2DSprite sprite_bgGetted;

	[Header("未达成")]
	public Transform trans_noReach;

	public UI2DSprite sprite_bgNoReach;

	private Action _clickAction;

	public void RefreshData(int index, TaskData taskData, Action action)
	{
		if (taskData == null)
		{
			return;
		}
		_clickAction = action;
		GLMisc.SetText(label_stage, "NO " + (index + 1));
		GLMisc.SetText(label_content, taskData.name);
		GLMisc.SetActive(trans_noReach, taskData.Status == 0);
		GLMisc.SetActive(sprite_bgNoReach, taskData.Status == 0);
		GLMisc.SetActive(trans_canGet, taskData.Status == 10);
		GLMisc.SetActive(sprite_bgCanGet, taskData.Status == 10);
		GLMisc.SetActive(trans_getted, taskData.Status == 30);
		GLMisc.SetActive(sprite_bgGetted, taskData.Status == 30);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(taskData.rewardShow);
		GLMisc.ReleaseChildItems(grid_reward.transform);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data == null)
			{
				continue;
			}
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.transform);
			if (uIComponent != null)
			{
				uIComponent.RefreshData(data, list.get_Item(i).y, () =>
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
