using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_recharge : UIComponentBase
{
	public static readonly Vector3 EXTRA_ITEM_POS_SINGLE = new Vector3(-1f, -160f, 0f);

	public static readonly Vector3 EXTRA_ITEM_POS_DOUBLE_1 = new Vector3(-84f, -160f, 0f);

	public static readonly Vector3 EXTRA_ITEM_POS_DOUBLE_2 = new Vector3(82f, -160f, 0f);

	public UIWidget uiWidget;

	public GameObject uiObj_active;

	public GameObject uiObj_got;

	public UILabel uiLabel_day;

	public UI2DSprite uiSprite_item;

	public UILabel uiLabel_count;

	public UIComponent_RewardItem[] arrComp_rewardItem = new UIComponent_RewardItem[2];

	private int _extraCount;

	private GameData_Item _mainItem;

	private Action<int> _onGetReward;

	public RewardGet RewardState { get; private set; }

	public int Day { get; private set; }

	public override void Reset()
	{
		_mainItem = null;
		_onGetReward = null;
	}

	public void CB_OnClick()
	{
		if (RewardState == RewardGet.CanGet)
		{
			if (Day > 0)
			{
				_onGetReward?.Invoke(Day);
			}
		}
		else if (_mainItem != null)
		{
			CommonUI.ShowCommonItemTips(_mainItem);
		}
	}

	public void RefreshData(List<(GameData_Item, int)> listReward, int day, Action<int> onGetReward)
	{
		_onGetReward = onGetReward;
		if (day > 0)
		{
			Day = day;
			uiLabel_day.text = string.Format(Localization.Get("UI_FirstRecharge_day"), day);
		}
		else
		{
			Day = 0;
			uiLabel_day.text = string.Empty;
		}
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
			_extraCount = 0;
			for (int i = 0; i < arrComp_rewardItem.Length; i++)
			{
				int num = i + 1;
				if (num < listReward.Count)
				{
					_extraCount++;
					GLMisc.SetActive(arrComp_rewardItem[i].gameObject, in_enable: true);
					GameData_Item item = listReward.get_Item(num).Item1;
					arrComp_rewardItem[i].RefreshData(listReward.get_Item(num).Item1, listReward.get_Item(num).Item2, () =>
					{
						CommonUI.ShowCommonItemTips(item);
					});
				}
				else
				{
					GLMisc.SetActive(arrComp_rewardItem[i].gameObject, in_enable: false);
				}
			}
			ResetPosition();
		}
		else
		{
			_mainItem = null;
			uiSprite_item.sprite2D = null;
			uiLabel_count.text = "";
			for (int num2 = 0; num2 < arrComp_rewardItem.Length; num2++)
			{
				GLMisc.SetActive(arrComp_rewardItem[num2].gameObject, in_enable: false);
			}
		}
	}

	public void RefreshState(RewardGet state)
	{
		RewardState = state;
		if (RewardState == RewardGet.Got)
		{
			GLMisc.SetActive(uiObj_active, in_enable: false);
			GLMisc.SetActive(uiObj_got, in_enable: true);
		}
		else if (RewardState == RewardGet.CanGet)
		{
			GLMisc.SetActive(uiObj_active, in_enable: true);
			GLMisc.SetActive(uiObj_got, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_active, in_enable: false);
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

	private void ResetPosition()
	{
		if (_extraCount == 1)
		{
			arrComp_rewardItem[0].transform.localPosition = EXTRA_ITEM_POS_SINGLE;
		}
		else if (_extraCount == 2)
		{
			arrComp_rewardItem[0].transform.localPosition = EXTRA_ITEM_POS_DOUBLE_1;
			arrComp_rewardItem[1].transform.localPosition = EXTRA_ITEM_POS_DOUBLE_2;
		}
	}
}
