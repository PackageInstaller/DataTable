using System;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_suitSelect : UIComponentBase
{
	private static readonly float _STAR_OFSSET_X = 9f;

	[Header("材料")]
	public GameObject uiObj_item;

	public UI2DSprite uiSprite_rarity;

	[Header("徽章")]
	public GameObject uiObj_suit;

	public UI2DSprite uiSprite_icon;

	public UILabel uiLabel_level;

	public Transform uiTrans_star;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	public GameObject uiObj_level;

	[Header("经验药")]
	public GameObject uiObj_food;

	public UI2DSprite uiSprite_food;

	public UILabel uiLabel_count;

	[Header("槽位")]
	public GameObject uiObj_slot;

	private Action _click;

	private long _itemId = -1L;

	public override void Reset()
	{
		uiSprite_icon.sprite2D = null;
		uiSprite_rarity.sprite2D = null;
		uiLabel_level.text = string.Empty;
		_click = null;
		_itemId = -1L;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke();
	}

	public void CB_CancelSelect()
	{
		UI_SuitUpgrade uI = MonoSingleton<UIMgr>.Get().GetUI<UI_SuitUpgrade>(Name_UI.UI_SuitUpgrade);
		if (uI != null)
		{
			uI.CB_CancelSelectOne(_itemId);
		}
	}

	public void RefreshData(CompSuitData data, bool showLevel, Action action)
	{
		_itemId = -1L;
		if (data.Valid())
		{
			GLMisc.SetActive(uiObj_item, in_enable: true);
			GLMisc.SetActive(uiObj_food, in_enable: false);
			GLMisc.SetActive(uiObj_suit, in_enable: true);
			GLMisc.SetActive(uiObj_slot, in_enable: false);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.Item.icon);
			uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((data.Rarity == 0) ? 1 : data.Rarity));
			uiSprite_food.sprite2D = null;
			uiLabel_level.text = "+" + Mathf.Max(data.Proto.level - 1, 0);
			GLMisc.SetActive(uiObj_level, showLevel);
			for (int i = 0; i < arrObj_stars.Length; i++)
			{
				if (i < data.Rarity)
				{
					GLMisc.SetActive(arrObj_stars[i], in_enable: true);
				}
				else
				{
					GLMisc.SetActive(arrObj_stars[i], in_enable: false);
				}
			}
			Vector3 localPosition = uiTrans_star.localPosition;
			localPosition.x = _STAR_OFSSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - data.Rarity);
			uiTrans_star.localPosition = localPosition;
			if (data.Proto != null)
			{
				_itemId = data.Proto.itemId;
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_item, in_enable: false);
			GLMisc.SetActive(uiObj_food, in_enable: false);
			GLMisc.SetActive(uiObj_suit, in_enable: false);
			GLMisc.SetActive(uiObj_slot, in_enable: true);
		}
		_click = action;
	}

	public void RefreshData(CompItemData data, Action action)
	{
		_itemId = -1L;
		if (data.Valid())
		{
			GLMisc.SetActive(uiObj_item, in_enable: true);
			GLMisc.SetActive(uiObj_food, in_enable: true);
			GLMisc.SetActive(uiObj_suit, in_enable: false);
			GLMisc.SetActive(uiObj_slot, in_enable: false);
			uiSprite_icon.sprite2D = null;
			uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((data.Item.rare == 0) ? 1 : data.Item.rare));
			uiSprite_food.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.Item.icon);
			uiLabel_count.text = Mathf.Max(data.Select, 0).ToString();
			GLMisc.SetActive(uiObj_level, in_enable: true);
			if (data.Proto != null)
			{
				_itemId = data.Proto.itemId;
			}
		}
		else
		{
			GLMisc.SetActive(uiObj_item, in_enable: false);
			GLMisc.SetActive(uiObj_food, in_enable: false);
			GLMisc.SetActive(uiObj_suit, in_enable: false);
			GLMisc.SetActive(uiObj_slot, in_enable: true);
		}
		_click = action;
	}
}
