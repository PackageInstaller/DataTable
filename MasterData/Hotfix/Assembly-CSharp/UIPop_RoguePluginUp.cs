using System;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.UI;

public class UIPop_RoguePluginUp : UIBase
{
	public UIController uictrl_title;

	public UIComponent_RogueShopItem source_item;

	public UIComponent_RogueShopItem target_item;

	private Action _closeAction;

	private int _type;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEvent_PluginUpgrade>(CallBack_RefreshSuitData);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEvent_PluginUpgrade>(CallBack_RefreshSuitData);
	}

	private void CallBack_RefreshSuitData(int type, int pluginId, Action action)
	{
		_closeAction = action;
		_type = type;
		if (_type == 4)
		{
			uictrl_title.Switch(0);
			PlayAnim("UIPop_RoguePluginDown_Appear", 1);
			GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(pluginId);
			if (data != null)
			{
				GameData_RoguePlugin data2 = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(data.Pre);
				source_item.RefreshShopData(data, null);
				target_item.RefreshShopData(data2, null);
			}
		}
		else
		{
			uictrl_title.Switch(1);
			PlayAnim("UIPop_RoguePluginUp_Appear", 1);
			GameData_RoguePlugin data3 = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(pluginId);
			if (data3 != null)
			{
				GameData_RoguePlugin data4 = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(data3.Post);
				source_item.RefreshShopData(data3, null);
				target_item.RefreshShopData(data4, null);
			}
		}
	}

	public void CB_OnClick()
	{
		closeMe();
		_closeAction?.Invoke();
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
