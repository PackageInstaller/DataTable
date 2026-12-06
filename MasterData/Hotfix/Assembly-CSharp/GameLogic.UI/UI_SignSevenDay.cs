using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_SignSevenDay : UIBase
{
	[Header("奖励")]
	public UIPanel uiPanel;

	public UIComponent_signSevenDay[] arrCom_signReward = new UIComponent_signSevenDay[7];

	private Ctrl_SignSevenDay _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SignSevenDay_InitData>(CallBack_InitData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_SignSevenDay_RefreshState>(CallBack_refreshState);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_SignSevenDay>();
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().RemoveActivityNewMark(EnumActivitySubType.SignIn);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SignSevenDay_InitData>(CallBack_InitData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_SignSevenDay_RefreshState>(CallBack_refreshState);
		_ctrl = null;
	}

	public void CB_Close()
	{
		CB_BottomBack();
	}

	private void CallBack_InitData(List<GameData_SignNewPlayer> listData)
	{
		if (listData == null)
		{
			return;
		}
		for (int i = 0; i < arrCom_signReward.Length; i++)
		{
			if (i >= listData.Count)
			{
				continue;
			}
			arrCom_signReward[i].RefreshData(uiPanel, listData.get_Item(i), (GameData_Item itemData, int day, int state) =>
			{
				if (state == 1)
				{
					_ctrl.RP_Sign(day);
				}
				else if (itemData != null)
				{
					CommonUI.ShowCommonItemTips(itemData);
				}
			});
		}
	}

	private void CallBack_refreshState(int day, int state)
	{
		int num = day - 1;
		if (num >= 0 && num < arrCom_signReward.Length)
		{
			arrCom_signReward[num].RefreshGain(state);
		}
	}
}
