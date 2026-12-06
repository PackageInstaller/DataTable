using System;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_suitUpgrade : UIComponentBase
{
	private static readonly float _STAR_OFSSET_X = 15f;

	public GameObject uiObj_suit;

	public GameObject uiObj_empty;

	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_rarity;

	public UI2DSprite uiSprite_raritySelect;

	public GameObject uiObj_select;

	public GameObject uiObj_unselect;

	public GameObject uiObj_currentSelect;

	public UI2DSprite uiSprite_lock;

	public UI2DSprite uiSprite_wear;

	public UILabel uiLabel_level;

	public Transform uiTrans_star;

	public UI2DSprite[] arrSprite_stars = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	[Header("新道具标志")]
	public GameObject uiObj_new;

	private Action<UIComponent_suitUpgrade> _click;

	private Action<UIComponent_suitUpgrade> _reduce;

	public override void Reset()
	{
		_click = null;
		_reduce = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(this);
	}

	public override void DoLongPress()
	{
		base.DoClick();
	}

	public void CB_Reduce()
	{
		_reduce?.Invoke(this);
	}

	public void RefreshData(int index, CompSuitData suitData, Action<UIComponent_suitUpgrade> click, Action<UIComponent_suitUpgrade> reduce)
	{
		gameObject.name = Name_UIComponent.UIComponent_suitUpgrade + index;
		if (suitData.Valid())
		{
			GLMisc.SetActive(uiObj_suit, in_enable: true);
			GLMisc.SetActive(uiObj_empty, in_enable: false);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(suitData.Item.icon);
			uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((suitData.Rarity == 0) ? 1 : suitData.Rarity));
			uiSprite_raritySelect.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG_SELECT + ((suitData.Rarity == 0) ? 1 : suitData.Rarity));
			uiLabel_level.text = "+" + suitData.Proto.level;
			for (int i = 0; i < arrSprite_stars.Length; i++)
			{
				if (i < suitData.Rarity)
				{
					GLMisc.SetActive(arrSprite_stars[i], in_enable: true);
				}
				else
				{
					GLMisc.SetActive(arrSprite_stars[i], in_enable: false);
				}
			}
			Vector3 localPosition = uiTrans_star.localPosition;
			localPosition.x = _STAR_OFSSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - suitData.Rarity);
			uiTrans_star.localPosition = localPosition;
			if (suitData.Valid())
			{
				RefreshLock(suitData.Proto.locked == 1);
			}
			else
			{
				RefreshLock(enable: false);
			}
			RefreshWear(suitData.Owner?.Avatar.Data.icon);
			RefreshSelected(0);
			_click = click;
			_reduce = reduce;
		}
		else
		{
			GLMisc.SetActive(uiObj_suit, in_enable: false);
			GLMisc.SetActive(uiObj_empty, in_enable: true);
		}
	}

	public void RefreshLock(bool enable)
	{
		if (!(uiSprite_lock == null))
		{
			GLMisc.SetActive(uiSprite_lock, enable);
		}
	}

	public void RefreshSelected(int count)
	{
		bool flag = count > 0;
		if (uiObj_select != null)
		{
			GLMisc.SetActive(uiObj_select, flag);
		}
		if (uiObj_unselect != null)
		{
			GLMisc.SetActive(uiObj_unselect, !flag);
		}
		for (int i = 0; i < arrSprite_stars.Length; i++)
		{
			arrSprite_stars[i].color = (flag ? CommonColor.C_BLACK : CommonColor.C_FFFFFF);
		}
	}

	public void RefreshCurrentSelect(bool select)
	{
		if (!(uiObj_currentSelect == null))
		{
			GLMisc.SetActive(uiObj_currentSelect, select);
		}
	}

	public void RefreshWear(string icon)
	{
		if (!(uiSprite_wear == null))
		{
			uiSprite_wear.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(icon);
		}
	}

	public void SetNewTip(bool isShow)
	{
		GLMisc.SetActive(uiObj_new, isShow);
	}
}
