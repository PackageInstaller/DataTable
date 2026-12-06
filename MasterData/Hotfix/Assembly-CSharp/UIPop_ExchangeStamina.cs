using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIPop_ExchangeStamina : UIBase
{
	[Header("体力显示")]
	public UILabel uiLabel_stamina;

	public UILabel uiLabel_timeCount;

	private int _latestSecond;

	[Header("兑换列表")]
	public UIGrid grid_itemList;

	public Transform tran_item;

	private MasterPlayer master;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_UpdateStamina>(CallBack_RefreshStamina);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Main_UpdateStaminaTime>(CallBack_RefreshStaminaTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ExchangeStamina_RefreshPanel>(RefreshPanel);
		master = Singleton<PlayerManager>.Get().Master;
		CallBack_RefreshStamina(master.Stamina, master.MaxStaminia);
		RefreshPanel();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_UpdateStamina>(CallBack_RefreshStamina);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Main_UpdateStaminaTime>(CallBack_RefreshStaminaTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ExchangeStamina_RefreshPanel>(RefreshPanel);
	}

	private void CallBack_RefreshStamina(int stamina, int staminaMax)
	{
		uiLabel_stamina.text = CommonColor.WColor(Mathf.Min(stamina, master.StaminaLimit), "D0ff95") + "/" + staminaMax;
	}

	private void CallBack_RefreshStaminaTime(long nextTimeStamp)
	{
		if (nextTimeStamp == 0L)
		{
			GLMisc.SetText(uiLabel_timeCount, GLMisc.StringText("UIPop_ExchangeStaminaText15"));
			return;
		}
		long timestamp = Misc.GetTimestamp();
		TimeSpan timeSpan = TimeSpan.FromSeconds(nextTimeStamp - timestamp);
		if (_latestSecond - timeSpan.Seconds < 0 || _latestSecond - timeSpan.Seconds >= 1)
		{
			string obj = $"{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
			GLMisc.SetText(uiLabel_timeCount, GLMisc.StringText("UIPop_ExchangeStaminaText1", obj));
			_latestSecond = timeSpan.Seconds;
		}
	}

	public void RefreshPanel()
	{
		GLMisc.HideAllChild(grid_itemList.transform);
		List<int> staminiaItems = DataMisc.GetStaminiaItems();
		for (int i = 0; i < staminiaItems.Count; i++)
		{
			int id = staminiaItems.get_Item(i);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(id);
			if (data != null)
			{
				Transform transform = GLMisc.Clone(tran_item, grid_itemList.transform, "StaminaItem_" + i);
				if (transform != null)
				{
					transform.GetComponent<UIComponent_StaminaItem>()?.RefreshData(data);
				}
			}
		}
		GameData_ItemExchange data2 = Singleton<DataHub>.Get().GetData<GameData_ItemExchange>(3);
		if (data2 != null)
		{
			Transform transform2 = GLMisc.Clone(tran_item, grid_itemList.transform, "ItemExchange");
			if (transform2 != null)
			{
				transform2.GetComponent<UIComponent_StaminaItem>()?.RefreshData(data2);
			}
		}
		grid_itemList.Reposition();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
