using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_activityRecharge : UIComponentBase
{
	private static readonly string RECHARGE_STAGE_TIP = "UI_ActivityShopPayExt_Desc_cn";

	private static readonly int MAX_NODE_NUM = 3;

	private GameData_ActivityShopPayExt _stageData;

	public UIWidget uiWidget;

	public GameObject[] arrObj_node = new GameObject[MAX_NODE_NUM];

	public UI2DSprite uiSprite_item;

	public UILabel uiLabel_taskProg;

	public UIGrid grid_reward;

	private int _index = -1;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
	}

	public void CB_ClickGotReward()
	{
		if (_index != -1)
		{
			Ctrl_ActivityRecharge controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityRecharge>();
			if (controller != null)
			{
				controller.RP_GetReward(_index);
			}
		}
	}

	public void CB_goto()
	{
		HelperGotoUI.Go(34 + ";3;1");
	}

	public void RefreshData(int index, GameData_ActivityShopPayExt stageData, int state, int prog)
	{
		_index = -1;
		_stageData = stageData;
		if (stageData == null)
		{
			return;
		}
		_index = index;
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(stageData.Reward);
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
		SetPropNum(stageData, state);
	}

	public void Play(float delay)
	{
		TweenAlpha.Begin(uiWidget.gameObject, 0.3f, 1f, delay);
	}

	public void Hide()
	{
		uiWidget.alpha = 0f;
	}

	private void SetPropNum(GameData_ActivityShopPayExt stageData, int state)
	{
		SetTaskNode(state);
		uiLabel_taskProg.text = string.Format(Localization.Get(RECHARGE_STAGE_TIP), (float)stageData.Amount_CNY * 0.01f);
	}

	private void SetTaskNode(int index)
	{
		for (int i = 0; i < arrObj_node.Length; i++)
		{
			if (index == i)
			{
				GLMisc.SetActive(arrObj_node[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_node[i], in_enable: false);
			}
		}
	}
}
