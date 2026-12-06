using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UINode_CircuitReward : MonoBehaviour
{
	public UILabel label_target;

	public UIGrid grid_reward;

	public GameObject uiObj_got;

	public GameObject uiObj_unreach;

	public GameObject uiObj_reach;

	private Action _clickAction;

	public void RefreshData(GameData_Circuit circuit, Action action)
	{
		_clickAction = action;
		if (circuit != null)
		{
			GLMisc.SetText(label_target, circuit.Name.ToString());
			RefreshReward(circuit.Reward);
		}
	}

	public void RefreshState(RewardState state)
	{
		GLMisc.SetActive(uiObj_reach, state == RewardState.CanGet);
		GLMisc.SetActive(uiObj_unreach, state == RewardState.NotReach);
		GLMisc.SetActive(uiObj_got, state == RewardState.Got);
	}

	private void RefreshReward(string reward)
	{
		Transform transform = grid_reward.transform;
		GLMisc.HideAllChild(transform);
		GLMisc.ReleaseChildItems(transform);
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(reward);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, transform);
				uIComponent.RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
				uIComponent.RefreshFirst(isFirstType: false);
			}
		}
		grid_reward.Reposition();
	}

	public void CB_ClickGetReward()
	{
		if (_clickAction != null)
		{
			_clickAction();
		}
	}
}
