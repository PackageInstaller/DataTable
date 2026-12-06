using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_stageReward : MonoBehaviour
{
	public UILabel uiLabel_day;

	public GameObject uiObj_prog;

	public GameObject uiObj_reach;

	public GameObject uiObj_item;

	public GameObject uiObj_got;

	public GameObject uiObj_active;

	public GameObject uiObj_inactive;

	public UI2DSprite uiSprite_icon;

	public UILabel uiLabel_count;

	private RewardGet _rewardState;

	private GameData_Item _itemData;

	private int _day;

	private Action<int> _onGetReward;

	public int Day => _day;

	public void OnClick()
	{
		if (_rewardState == RewardGet.CanGet)
		{
			_onGetReward?.Invoke(_day);
		}
		else if (_rewardState == RewardGet.None && _itemData != null)
		{
			CommonUI.ShowCommonItemTips(_itemData);
		}
	}

	public void RefreshData(GameData_Item data, int count, int day, Action<int> OnGetReward)
	{
		_itemData = data;
		_day = day;
		_onGetReward = OnGetReward;
		uiLabel_count.text = count.ToString();
		uiLabel_day.text = day.ToString();
		if (_itemData.itemType == 103)
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(_itemData.icon);
		}
		else if (_itemData.itemType == 102)
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(_itemData.icon);
		}
		else
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(_itemData.icon);
		}
	}

	public void RefreshState(RewardGet state)
	{
		SetState(state);
	}

	private void SetState(RewardGet state)
	{
		_rewardState = state;
		switch (state)
		{
		case RewardGet.None:
			GLMisc.SetActive(uiObj_item, in_enable: true);
			GLMisc.SetActive(uiObj_prog, in_enable: false);
			GLMisc.SetActive(uiObj_reach, in_enable: false);
			GLMisc.SetActive(uiObj_inactive, in_enable: true);
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_got, in_enable: false);
			break;
		case RewardGet.CanGet:
			GLMisc.SetActive(uiObj_item, in_enable: true);
			GLMisc.SetActive(uiObj_prog, in_enable: true);
			GLMisc.SetActive(uiObj_reach, in_enable: true);
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_got, in_enable: false);
			break;
		case RewardGet.Got:
			GLMisc.SetActive(uiObj_item, in_enable: false);
			GLMisc.SetActive(uiObj_prog, in_enable: true);
			GLMisc.SetActive(uiObj_reach, in_enable: true);
			GLMisc.SetActive(uiObj_inactive, in_enable: false);
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_got, in_enable: true);
			break;
		}
	}
}
