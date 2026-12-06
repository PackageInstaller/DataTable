using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_rechargeGift : UIComponentBase
{
	public UIWidget uiWidget;

	public GameObject uiObj_got;

	public UI2DSprite uiSprite_item;

	public UILabel uiLabel_count;

	private GameData_Item _mainItem;

	private Action<int> _onGetReward;

	public RewardGet RewardState { get; private set; }

	public override void Reset()
	{
		_mainItem = null;
		_onGetReward = null;
	}

	public void CB_OnClick()
	{
		if (_mainItem != null)
		{
			CommonUI.ShowCommonItemTips(_mainItem);
		}
	}

	public void RefreshData(List<(GameData_Item, int)> listReward, int day, Action<int> onGetReward)
	{
		_onGetReward = onGetReward;
		if (listReward.Count >= 1)
		{
			_mainItem = listReward.get_Item(0).Item1;
			if (_mainItem.itemType == 103)
			{
				uiSprite_item.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(_mainItem.icon);
			}
			else if (_mainItem.itemType == 102)
			{
				uiSprite_item.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(_mainItem.icon);
			}
			else
			{
				uiSprite_item.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(_mainItem.icon);
			}
			uiLabel_count.text = listReward.get_Item(0).Item2.ToString();
		}
		else
		{
			_mainItem = null;
			uiSprite_item.sprite2D = null;
			uiLabel_count.text = "";
		}
	}

	public void RefreshState(RewardGet state)
	{
		RewardState = state;
		if (RewardState == RewardGet.Got)
		{
			GLMisc.SetActive(uiObj_got, in_enable: true);
		}
		else if (RewardState == RewardGet.CanGet)
		{
			GLMisc.SetActive(uiObj_got, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_got, in_enable: false);
		}
	}

	public void Play(float delay)
	{
		TweenAlpha.Begin(uiWidget.gameObject, 0.3f, 1f, delay);
	}

	public void Hide()
	{
		uiWidget.alpha = 0f;
	}
}
