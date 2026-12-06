using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_gachaSign : UIComponentBase
{
	[Header("道具")]
	public UIComponent_RewardItem uiCom_reward;

	[Header("日期")]
	public UILabel uiLabel_day;

	[Header("不可领取")]
	public GameObject uiObj_inactive;

	[Header("可领取")]
	public GameObject uiObj_active;

	[Header("已领取")]
	public GameObject uiObj_got;

	private Action<int> _onClick;

	private SGachaSignData _data;

	public RewardGet RewardState { get; private set; }

	public override void Reset()
	{
		_onClick = null;
	}

	public void CB_Get()
	{
		_onClick?.Invoke(_data.day);
	}

	public void RefreshData(SGachaSignData data, Action<int> onClick)
	{
		_data = data;
		_onClick = onClick;
		uiLabel_day.text = string.Format(Localization.Get("UI_GachaSign_day"), data.day.ToString());
		GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(data.itemId);
		if (itemData != null)
		{
			uiCom_reward.RefreshData(itemData, data.count, () =>
			{
				CommonUI.ShowCommonItemTips(itemData);
			});
			SetState(data.state);
		}
	}

	public void RefreshState(int day, RewardGet state)
	{
		if (_data.day == day)
		{
			_data.state = state;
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
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_got, in_enable: true);
			break;
		}
	}
}
