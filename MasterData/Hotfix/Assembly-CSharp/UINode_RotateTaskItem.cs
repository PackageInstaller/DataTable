using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UINode_RotateTaskItem : MonoBehaviour
{
	public UILabel label_title;

	public UILabel label_target;

	public GameObject uiObj_canGet;

	public GameObject uiObj_got;

	public GameObject uiObj_noReach;

	public UIGrid grid_rewards;

	public Action _clickGotAction;

	public void RefreshData(GameData_RotationReward rotationReward, Action action)
	{
		if (rotationReward == null)
		{
			return;
		}
		_clickGotAction = action;
		GLMisc.SetText(label_title, GLMisc.StringText("本关卡达成总分数"));
		GLMisc.SetText(label_target, rotationReward.Score.ToString());
		GLMisc.ReleaseChildItems(grid_rewards.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(rotationReward.GetItems);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_rewards.transform).RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
			}
		}
		grid_rewards.Reposition();
	}

	public void RefreshState(RewardState state)
	{
		switch (state)
		{
		case RewardState.CanGet:
			GLMisc.SetActive(uiObj_noReach, in_enable: false);
			GLMisc.SetActive(uiObj_canGet, in_enable: true);
			GLMisc.SetActive(uiObj_got, in_enable: false);
			break;
		case RewardState.NotReach:
			GLMisc.SetActive(uiObj_noReach, in_enable: true);
			GLMisc.SetActive(uiObj_canGet, in_enable: false);
			GLMisc.SetActive(uiObj_got, in_enable: false);
			break;
		default:
			GLMisc.SetActive(uiObj_noReach, in_enable: false);
			GLMisc.SetActive(uiObj_canGet, in_enable: false);
			GLMisc.SetActive(uiObj_got, in_enable: true);
			break;
		}
	}

	public void CB_ClickGotBtn()
	{
		if (_clickGotAction != null)
		{
			_clickGotAction();
		}
	}
}
