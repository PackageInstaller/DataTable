using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_suitSlot : UIComponentBase
{
	[Header("穿戴状态")]
	public GameObject uiObj_wear;

	public GameObject uiObj_add;

	[Header("魂迹")]
	public UIComponent_suit uiComp_suit;

	[Header("选择框")]
	public GameObject uiObj_select;

	[Header("新御魂提示")]
	public GameObject uiObj_tip;

	private Action<UIComponent_suitSlot> _callback;

	public int Seat { get; private set; }

	public override void Reset()
	{
		uiComp_suit.Reset();
		Seat = 0;
		_callback = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke(this);
	}

	public void RefreshData(CompSuitData data, int seat, Action<UIComponent_suitSlot> callback = null)
	{
		Seat = seat;
		if (data.Valid())
		{
			GLMisc.SetActive(uiObj_add, in_enable: false);
			GLMisc.SetActive(uiObj_wear, in_enable: true);
			uiComp_suit.RefreshData(data);
			uiComp_suit.EnableWear(enabled: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_add, in_enable: true);
			GLMisc.SetActive(uiObj_wear, in_enable: false);
		}
		_callback = callback;
		List<ProtoData_Item> seatSuit = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetSeatSuit(seat);
		if (seatSuit != null && seatSuit.Count > 0)
		{
			RefreshTip(enable: true);
		}
		else
		{
			RefreshTip(enable: false);
		}
	}

	public void RefreshSelect(bool enable)
	{
		GLMisc.SetActive(uiObj_select, enable);
	}

	public void RefreshTip(bool enable)
	{
	}
}
