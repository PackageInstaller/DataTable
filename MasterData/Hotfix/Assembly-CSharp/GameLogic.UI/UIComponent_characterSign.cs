using System;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_characterSign : UIComponentBase
{
	[Header("道具")]
	public UIComponent_RewardItem uiCom_reward;

	[Header("日期")]
	public UILabel uiLabel_day;

	[Header("不可领取")]
	public GameObject uiObj_inactive;

	public GameObject uiObj_inactiveCommon;

	public GameObject uiObj_inactiveSpecial;

	[Header("可领取")]
	public GameObject uiObj_active;

	public GameObject uiObj_activeCommon;

	public GameObject uiObj_activeSpecial;

	[Header("已领取")]
	public GameObject uiObj_got;

	private Action<int> _onClick;

	private int _day;

	public RewardGet RewardState { get; private set; }

	public override void Reset()
	{
		_onClick = null;
	}

	public void CB_Get()
	{
		if (_day > 0)
		{
			_onClick?.Invoke(_day);
		}
	}

	public void RefreshData(GameData_Item itemData, int count, int day, bool isSpecial, RewardGet state, Action<int> onClick)
	{
		_day = day;
		_onClick = onClick;
		uiLabel_day.text = string.Format(Localization.Get("UI_GachaSign_day"), _day.ToString());
		uiCom_reward.RefreshData(itemData, count, () =>
		{
			CommonUI.ShowCommonItemTips(itemData);
		});
		if (isSpecial)
		{
			GLMisc.SetActive(uiObj_inactiveCommon, in_enable: false);
			GLMisc.SetActive(uiObj_inactiveSpecial, in_enable: true);
			GLMisc.SetActive(uiObj_activeCommon, in_enable: false);
			GLMisc.SetActive(uiObj_activeSpecial, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_inactiveCommon, in_enable: true);
			GLMisc.SetActive(uiObj_inactiveSpecial, in_enable: false);
			GLMisc.SetActive(uiObj_activeCommon, in_enable: true);
			GLMisc.SetActive(uiObj_activeSpecial, in_enable: false);
		}
		SetState(state);
	}

	public void RefreshState(int day, RewardGet state)
	{
		if (_day == day)
		{
			SetState(state);
		}
	}

	private void SetState(RewardGet state)
	{
		RewardState = state;
		switch (state)
		{
		case RewardGet.None:
			GLMisc.SetActive(uiObj_inactive, in_enable: true);
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_got, in_enable: false);
			break;
		case RewardGet.CanGet:
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_got, in_enable: false);
			break;
		case RewardGet.Got:
			GLMisc.SetActive(uiObj_got, in_enable: true);
			GLMisc.SetActive(uiObj_inactive, in_enable: true);
			GLMisc.SetActive(uiObj_active, in_enable: false);
			break;
		}
	}
}
