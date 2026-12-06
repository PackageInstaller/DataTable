using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_RogueBonusReward : MonoBehaviour
{
	public static readonly string REWARD_STATE_PATH = "pic_bonusState";

	public UITexture texture_bg;

	public UILabel label_stage;

	public UILabel label_content;

	public UIGrid grid_reward;

	[Header("可领取")]
	public Transform trans_canGet;

	[Header("已领取")]
	public Transform trans_getted;

	[Header("未达成")]
	public Transform trans_noReach;

	private Action _clickAction;

	public void RefreshData(int index, GameData_RogueBonus bonusData, int state, Action action)
	{
		_clickAction = action;
		GLMisc.SetText(label_stage, (index + 1).ToString());
		GLMisc.SetText(label_content, GLMisc.StringText("UI_RogueBonusRewardText3", bonusData.Rank.ToString()));
		GLMisc.SetActive(trans_noReach, state == 0);
		GLMisc.SetActive(trans_canGet, state == 1);
		GLMisc.SetActive(trans_getted, state == 2);
		GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture(REWARD_STATE_PATH + state, "Rogue"));
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(bonusData.Items);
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
