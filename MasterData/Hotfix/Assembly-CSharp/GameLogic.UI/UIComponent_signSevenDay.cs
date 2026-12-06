using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_signSevenDay : UIComponentBase
{
	[Header("道具")]
	public UIComponent_RewardItem uiCom_reward;

	[Header("领取按钮")]
	public GameObject uiObj_btnGet;

	[Header("已获得")]
	public GameObject uiObj_gain;

	[Header("天数")]
	public GameObject uiObj_day;

	public UILabel uiLabel_day;

	[Header("特效")]
	public DynamicEffectLayer deLayer_get;

	private Action<GameData_Item, int, int> _click;

	private GameData_Item _itemData;

	private int _day;

	private int _state;

	public override void Reset()
	{
		_click = null;
		_itemData = null;
		_state = 0;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(_itemData, _day, _state);
	}

	public void RefreshData(UIPanel panel, GameData_SignNewPlayer data, Action<GameData_Item, int, int> click)
	{
		deLayer_get.SetPanel(panel);
		if (data != null)
		{
			string[] array = data.items.Split(';');
			int id = Convert.ToInt32(array[0]);
			int count = Convert.ToInt32(array[1]);
			_day = data.ID;
			_itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(id);
			if (_itemData != null)
			{
				uiCom_reward.RefreshData(_itemData, count);
				RefreshDay(data.ID);
			}
			_click = click;
		}
	}

	public void RefreshData(UIPanel panel, int day, GameData_Item data, int cItemNum, Action<GameData_Item, int, int> click)
	{
		deLayer_get.SetPanel(panel);
		_day = day;
		_itemData = data;
		if (_itemData != null)
		{
			uiCom_reward.RefreshData(_itemData, cItemNum);
			RefreshDay(_day);
		}
		_click = click;
	}

	public void RefreshGain(int state)
	{
		_state = state;
		switch (state)
		{
		case 0:
			GLMisc.SetActive(uiObj_day, in_enable: true);
			GLMisc.SetActive(uiObj_gain, in_enable: false);
			GLMisc.SetActive(uiObj_btnGet, in_enable: false);
			break;
		case 1:
			GLMisc.SetActive(uiObj_day, in_enable: false);
			GLMisc.SetActive(uiObj_gain, in_enable: false);
			GLMisc.SetActive(uiObj_btnGet, in_enable: true);
			break;
		default:
			GLMisc.SetActive(uiObj_day, in_enable: true);
			GLMisc.SetActive(uiObj_gain, in_enable: true);
			GLMisc.SetActive(uiObj_btnGet, in_enable: false);
			break;
		}
	}

	public void RefreshDay(int day)
	{
		uiLabel_day.text = string.Format(Localization.Get("UI_Activity_XDay"), day);
	}
}
