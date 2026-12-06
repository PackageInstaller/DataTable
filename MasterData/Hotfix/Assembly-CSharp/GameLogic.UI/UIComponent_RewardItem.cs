using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_RewardItem : UIComponentBase
{
	public UIWidget uiWidget_content;

	[Header("道具背景")]
	public UI2DSprite uiSprite_bg;

	[Header("道具图标")]
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_core;

	[Header("印记图标")]
	public UI2DSprite uiSprite_stampIcon;

	public UI2DSprite uiSprite_stampTitle;

	public UI2DSprite uiSprite_stampRank;

	[Header("记忆特殊展示")]
	public UI2DSprite uiSprite_coreSpecial;

	public UI2DSprite uiSprite_coreSpecialBg;

	[Header("首通奖励")]
	public GameObject uiObj_first;

	[Header("已领取")]
	public GameObject uiObj_gained;

	[Header("道具数量")]
	public UILabel uiLabel_count;

	[Header("高额奖励")]
	public GameObject uiObj_extraReward;

	[Header("名称")]
	public UILabel label_name;

	[Header("动画")]
	public Animation anim;

	[Header("节点")]
	public GameObject uiObj_common;

	public GameObject uiObj_special;

	[Header("锁定")]
	public GameObject uiObj_lock;

	private bool _isResultPanel;

	private Action _click;

	public int Type { get; private set; }

	public bool Gained { get; private set; }

	public int Rare { get; private set; }

	public override void Reset()
	{
		_click = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke();
	}

	public void RefreshData(CompItemData data, int rewardType = 0, bool gained = false, bool isResult = false, Action action = null)
	{
		if (data.Valid())
		{
			InitData(data.Item, data.Proto.itemNum, rewardType, gained, isResult, action, special: false);
		}
	}

	public void RefreshData(CompItemData data, Action action)
	{
		InitData(data.Item, data.Proto.itemNum, 0, gained: false, isResult: false, action, special: false);
	}

	public void RefreshData(GameData_Item dataItem, int count, Action action = null, bool special = false)
	{
		InitData(dataItem, count, 0, gained: false, isResult: false, action, special);
	}

	public void RefreshCount(int count)
	{
		if (count > 0)
		{
			GLMisc.SetText(uiLabel_count, count.ToString());
		}
		else
		{
			GLMisc.SetText(uiLabel_count, string.Empty);
		}
	}

	public void PrepareShowAnim()
	{
		uiWidget_content.alpha = 0f;
		uiWidget_content.gameObject.transform.localScale = Vector3.zero;
	}

	public void PlayShowAnim()
	{
		anim.Play("UIPop_RewardShow_RewardItem_Open");
		GLMisc.PlayUIEffect("eff_UI_RewardList_Appear", gameObject.transform);
	}

	public void PlayHideAnim()
	{
		anim.Play("UIPop_RewardShow_RewardItem_Close");
	}

	public void SetGainAndType(bool isGained, bool isFirstType)
	{
		GLMisc.SetActive(uiObj_first, isFirstType);
		GLMisc.SetActive(uiObj_gained, isGained);
	}

	private void InitData(GameData_Item dataItem, int count, int rewardType, bool gained, bool isResult, Action action, bool special)
	{
		if (dataItem == null)
		{
			return;
		}
		_click = action;
		Gained = gained;
		Type = rewardType;
		_isResultPanel = isResult;
		uiSprite_bg.color = CommonColor.GetRarity(dataItem.rare);
		if (dataItem.itemType == 103)
		{
			GLMisc.SetActive(uiObj_common, in_enable: true);
			GLMisc.SetActive(uiObj_special, in_enable: false);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(dataItem.icon);
			uiSprite_core.sprite2D = null;
			GLMisc.SetUI2DSprite(uiSprite_stampIcon, null);
			GLMisc.SetUI2DSprite(uiSprite_stampRank, null);
			GLMisc.SetUI2DSprite(uiSprite_stampTitle, null);
			RefreshCount(-1);
		}
		else if (dataItem.itemType == 102)
		{
			if (special)
			{
				GLMisc.SetActive(uiObj_common, in_enable: false);
				GLMisc.SetActive(uiObj_special, in_enable: true);
				uiSprite_coreSpecialBg.color = CommonColor.GetRarity(dataItem.rare);
				uiSprite_coreSpecial.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(dataItem.icon);
			}
			else
			{
				GLMisc.SetActive(uiObj_common, in_enable: true);
				GLMisc.SetActive(uiObj_special, in_enable: false);
				uiSprite_icon.sprite2D = null;
				uiSprite_core.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(dataItem.icon);
			}
			GLMisc.SetUI2DSprite(uiSprite_stampIcon, null);
			GLMisc.SetUI2DSprite(uiSprite_stampRank, null);
			GLMisc.SetUI2DSprite(uiSprite_stampTitle, null);
			RefreshCount(-1);
		}
		else if (dataItem.itemType == 701)
		{
			GLMisc.SetActive(uiObj_common, in_enable: true);
			GLMisc.SetActive(uiObj_special, in_enable: false);
			GLMisc.SetUI2DSprite(uiSprite_icon, null);
			GLMisc.SetUI2DSprite(uiSprite_stampIcon, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(dataItem.icon));
			GameData_AbyssStamp abyssStampByCItemId = DataMisc.GetAbyssStampByCItemId(dataItem.ID);
			if (abyssStampByCItemId != null)
			{
				GLMisc.SetUI2DSprite(uiSprite_stampRank, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(abyssStampByCItemId.stage));
				GLMisc.SetUI2DSprite(uiSprite_stampTitle, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(abyssStampByCItemId.title));
			}
			else
			{
				GLMisc.SetUI2DSprite(uiSprite_stampRank, null);
				GLMisc.SetUI2DSprite(uiSprite_stampTitle, null);
			}
			RefreshCount(-1);
		}
		else if (dataItem.itemType == 14)
		{
			GLMisc.SetActive(uiObj_common, in_enable: true);
			GLMisc.SetActive(uiObj_special, in_enable: false);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(dataItem.icon);
			uiSprite_core.sprite2D = null;
			GLMisc.SetUI2DSprite(uiSprite_stampIcon, null);
			GLMisc.SetUI2DSprite(uiSprite_stampRank, null);
			GLMisc.SetUI2DSprite(uiSprite_stampTitle, null);
			RefreshCount(-1);
		}
		else if (dataItem.itemType == 105)
		{
			GLMisc.SetActive(uiObj_common, in_enable: true);
			GLMisc.SetActive(uiObj_special, in_enable: false);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(dataItem.icon);
			uiSprite_core.sprite2D = null;
			GLMisc.SetUI2DSprite(uiSprite_stampIcon, null);
			GLMisc.SetUI2DSprite(uiSprite_stampRank, null);
			GLMisc.SetUI2DSprite(uiSprite_stampTitle, null);
			RefreshCount(-1);
		}
		else
		{
			GLMisc.SetActive(uiObj_common, in_enable: true);
			GLMisc.SetActive(uiObj_special, in_enable: false);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(dataItem.icon);
			uiSprite_core.sprite2D = null;
			GLMisc.SetUI2DSprite(uiSprite_stampIcon, null);
			GLMisc.SetUI2DSprite(uiSprite_stampRank, null);
			GLMisc.SetUI2DSprite(uiSprite_stampTitle, null);
			RefreshCount(count);
		}
		RefreshName(isShow: false);
		RefreshLock(islock: false);
		SetRedPoint(isRed: false);
		GLMisc.SetText(label_name, dataItem.name);
		GLMisc.SetActive(uiObj_extraReward, rewardType == 2);
		GLMisc.SetActive(uiObj_first, rewardType == 1);
		GLMisc.SetActive(uiObj_gained, gained && rewardType == 1);
	}

	public void RefreshFirst(bool isFirstType)
	{
		GLMisc.SetActive(uiObj_first, isFirstType);
	}

	public void RefreshExtra(bool isExtra)
	{
		GLMisc.SetActive(uiObj_extraReward, isExtra);
	}

	public void RefreshGained(bool gained)
	{
		GLMisc.SetActive(uiObj_gained, gained);
	}

	public void RefreshName(bool isShow)
	{
		GLMisc.SetActive(label_name, isShow);
	}

	public void RefreshLock(bool islock)
	{
		GLMisc.SetActive(uiObj_lock, islock);
	}

	public void ResetTransfrom()
	{
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
	}

	public void SetRedPoint(bool isRed, int x = 90, int y = 90)
	{
		GLMisc.SetRedPoint(transform, isRed, x, y);
	}
}
