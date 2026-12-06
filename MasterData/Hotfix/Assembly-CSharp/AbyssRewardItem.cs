using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class AbyssRewardItem : MonoBehaviour
{
	[Header("类型1")]
	public Transform trans_type1;

	public UITexture texture_type1;

	public GameObject uiObj_dungeonPass;

	public UILabel label_dungeonPassDesc;

	public UILabel label_dungeonPassTarget;

	public GameObject uiObj_point;

	public UILabel label_pointDesc;

	public UILabel label_pointTarget;

	public UIGrid grid_reward1;

	public UIController uIController_type1;

	[Header("类型2")]
	public Transform trans_type2;

	public UILabel label_rank;

	public UILabel label_target2;

	public UIGrid grid_reward2;

	public UIController uIController_type2;

	private Action _clickAction;

	public void RefreshData_Type1(int page, GameData_AbyssReward rewardData, RewardState state, Action action)
	{
		GLMisc.SetActive(trans_type1, in_enable: true);
		GLMisc.SetActive(trans_type2, in_enable: false);
		uIController_type1.Switch((int)state);
		if (rewardData == null)
		{
			return;
		}
		if (page == 0)
		{
			GLMisc.SetActive(uiObj_dungeonPass, in_enable: true);
			GLMisc.SetActive(uiObj_point, in_enable: false);
			GLMisc.SetText(label_dungeonPassDesc, rewardData.Desc);
			GLMisc.SetText(label_dungeonPassTarget, rewardData.Target);
		}
		else
		{
			GLMisc.SetActive(uiObj_dungeonPass, in_enable: false);
			GLMisc.SetActive(uiObj_point, in_enable: true);
			GLMisc.SetText(label_pointDesc, rewardData.Desc);
			GLMisc.SetText(label_pointTarget, rewardData.Target);
		}
		UITexture uITexture = texture_type1;
		int num = (int)state;
		GLMisc.SetUITexture(uITexture, GLMisc.LoadUITexture("bouns_bg_" + num, "Abyss"));
		GLMisc.ReleaseChildItems(grid_reward1.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(rewardData.Reward);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward1.transform).RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
			}
		}
		grid_reward1.Reposition();
		_clickAction = action;
	}

	public void RefreshData_Type2(GameData_AbyssRankReward rewardData, int myRanking)
	{
		GLMisc.SetActive(trans_type2, in_enable: true);
		GLMisc.SetActive(trans_type1, in_enable: false);
		uIController_type2.Switch(1);
		if (rewardData.Type == 2)
		{
			int rangeMin = rewardData.RangeMin;
			int num = rewardData.RangeMax - 1;
			if (rangeMin == num)
			{
				GLMisc.SetText(label_rank, rangeMin.ToString());
			}
			else
			{
				GLMisc.SetText(label_rank, $"{rangeMin}-{num}");
			}
			if (myRanking >= rangeMin && myRanking <= num)
			{
				uIController_type2.Switch(0);
			}
			GLMisc.SetText(label_target2, GLMisc.StringText("UINode_AbyssRewardItemText1", num.ToString()));
		}
		else
		{
			int rangeMin2 = rewardData.RangeMin;
			int num2 = rewardData.RangeMax - 1;
			if (myRanking > 0 && rangeMin2 < myRanking && myRanking <= num2)
			{
				uIController_type2.Switch(0);
			}
			GLMisc.SetText(label_rank, num2 + "%");
			GLMisc.SetText(label_target2, GLMisc.StringText("UINode_AbyssRewardItemText2", rewardData.RangeMax.ToString()));
		}
		GLMisc.ReleaseChildItems(grid_reward2.transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(rewardData.Reward);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward2.transform).RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
			}
		}
		grid_reward2.Reposition();
	}

	public void CB_ClickGetReward()
	{
		_clickAction?.Invoke();
	}
}
