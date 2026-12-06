using System;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_gift : UIComponentBase
{
	public UI2DSprite uiSprite_rarity;

	public UI2DSprite uiSprite_icon;

	public GameObject uiObj_recommand;

	public GameObject uiObj_select;

	public UILabel uiLabel_overlap;

	private Action<long> _click;

	private long _itemId;

	public override void Reset()
	{
		_click = null;
		_itemId = 0L;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(_itemId);
	}

	public void RefreshData(CompLikeGift compData, bool like, Action<long> click = null)
	{
		if (compData.Valid())
		{
			_itemId = compData.Proto.itemId;
			RefreshRarity(compData.Item.rare);
			RefreshItemIcon(compData.Item.icon);
			RefreshOverlap(compData.Proto.itemNum);
			RefreshRecommand(like);
			_click = click;
		}
	}

	public void RefreshRarity(int rarity)
	{
		uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite("RewardBg" + ((rarity == 0) ? 1 : rarity));
	}

	public void RefreshItemIcon(string icon)
	{
		uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(icon);
	}

	public void RefreshOverlap(int overlap)
	{
		uiLabel_overlap.text = overlap.ToString();
	}

	public void RefreshRecommand(bool recommand)
	{
		GLMisc.SetActive(uiObj_recommand, recommand);
	}

	public void RefreshSelect(long select)
	{
		GLMisc.SetActive(uiObj_select, select > 0 && select == _itemId);
	}
}
