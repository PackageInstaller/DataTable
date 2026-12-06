using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_AbyssOpen : UIBase
{
	public UILabel label_score;

	public UILabel label_title;

	[Header("当前段位")]
	public UITexture texture_current;

	public UILabel label_current;

	[Header("奖励")]
	public GameObject uiObj_reward;

	public UIGrid grid_reward;

	private Action _closeAction;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssOpen_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssOpen_RefreshPanel>(CallBack_RefreshPanel);
	}

	public void CallBack_RefreshPanel(ProtoData_NewAbyss_SeasonReward info, Action closeAction)
	{
		_closeAction = closeAction;
		RefreshRankChange(info);
		RefreshReward(new List<ProtoData_Item>(info.rewards));
	}

	private void RefreshRankChange(ProtoData_NewAbyss_SeasonReward info)
	{
		if (info != null && info.old_rank != 0)
		{
			label_score.text = $"[FF8560]{info.last_total_score}[-] PT";
			GLMisc.SetText(label_title, GLMisc.StringText("UI_AbyssOpenText1"));
			RefreshCurrent(info.old_rank);
		}
	}

	private void RefreshCurrent(int rank)
	{
		GameData_AbyssRank data = Singleton<DataHub>.Get().GetData<GameData_AbyssRank>(rank);
		if (data != null)
		{
			GLMisc.SetUITexture(texture_current, GLMisc.LoadUITexture(data.Icon, "Abyss"));
			GLMisc.SetText(label_current, data.Name);
		}
	}

	private void RefreshReward(List<ProtoData_Item> rewards)
	{
		if (rewards != null && rewards.Count > 0)
		{
			GLMisc.SetActive(uiObj_reward, in_enable: true);
			GLMisc.HideAllChild(grid_reward.transform);
			for (int i = 0; i < rewards.Count; i++)
			{
				int cItemId = rewards.get_Item(i).cItemId;
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
				if (data != null)
				{
					GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_reward.transform).RefreshData(data, rewards.get_Item(i).itemNum, () =>
					{
						CommonUI.ShowCommonItemTips(data);
					});
				}
			}
			grid_reward.Reposition();
		}
		else
		{
			GLMisc.SetActive(uiObj_reward, in_enable: false);
		}
	}

	public override void CB_BottomBack()
	{
		if (_closeAction != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { Name_UI.UIPop_AbyssOpen });
			_closeAction?.Invoke();
		}
		else
		{
			closeMe();
		}
	}

	public void CB_ShowRank()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssTopRank });
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
