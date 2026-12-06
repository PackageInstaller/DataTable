using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_core : UIComponentBase
{
	private static readonly float _PER_STAR_DIS = 8.5f;

	[Header("道具图标")]
	public UI2DSprite uiSprite_icon;

	[Header("道具穿戴者")]
	public UI2DSprite uiSprite_own;

	[Header("道具觉醒")]
	public Transform trans_awake;

	[Header("道具锁定")]
	public Transform trans_lock;

	[Header("道具稀有度")]
	public UILabel uilabel_rare;

	[Header("道具元素类型")]
	public Transform trans_element;

	public UI2DSprite uiSprite_element;

	[Header("空白节点")]
	public GameObject uiObj_blank;

	public GameObject uiObj_item;

	[Header("选中")]
	public GameObject uiObj_select;

	[Header("觉醒等级")]
	public UILabel uiLabel_awakenLevel;

	[Header("强化等级")]
	public UILabel uiLabel_uplevel;

	[Header("稀有度")]
	public UI2DSprite uiSprite_iconBg;

	public GameObject[] arrObj_star = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	public GameObject uiObj_starRoot;

	[Header("新道具标志")]
	public GameObject uiObj_new;

	private Action<GameObject> _click;

	private Action<GameObject> _longPress;

	private int _id = -1;

	public int ID => _id;

	public override void Reset()
	{
		RefreshOwn();
		RefreshLock();
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(gameObject);
	}

	public override void DoLongPress()
	{
		base.DoClick();
		_longPress?.Invoke(gameObject);
	}

	public void RefreshData(CompWeaponData comData, Action<GameObject> click = null, Action<GameObject> longPress = null)
	{
		if (comData.Valid())
		{
			_id = comData.Item.ID;
			_click = click;
			_longPress = longPress;
			RefreshOwn(comData.Wear);
			RefreshAwake(comData.Proto.awake);
			RefreshLevel(comData.Proto.level);
			RefreshRarity(comData.Item.rare);
			SetItemIcon(comData.Item);
			RefreshElement(comData.Weapon.charType);
			RefreshLock(comData.Proto.locked);
			SetSelect(isSelect: false);
		}
	}

	public void SetItemIcon(GameData_Item in_itemData)
	{
		if (in_itemData != null)
		{
			GLMisc.SetUI2DSprite(uiSprite_icon, MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(in_itemData.icon));
		}
	}

	public void RefreshOwn(Character owner = null)
	{
		if (owner == null)
		{
			GLMisc.SetUI2DSprite(uiSprite_own, null);
		}
		else
		{
			GLMisc.SetUI2DSprite(uiSprite_own, MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(owner.Avatar.Data.icon));
		}
	}

	public void RefreshAwake(int awake)
	{
		for (int i = 1; i < 5; i++)
		{
			GLMisc.SetActive(trans_awake, "spriteAwake" + i, awake >= i);
		}
		uiLabel_awakenLevel.text = (awake + 1).ToString();
	}

	public void RefreshLevel(int upLevel)
	{
		if (!(uiLabel_uplevel == null))
		{
			uiLabel_uplevel.text = upLevel.ToString();
		}
	}

	public void RefreshRarity(int rarity)
	{
		uiSprite_iconBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite("RewardBg" + ((rarity == 0) ? 1 : rarity));
		for (int i = 0; i < arrObj_star.Length; i++)
		{
			if (arrObj_star[i] != null)
			{
				GLMisc.SetActive(arrObj_star[i], i < rarity);
			}
		}
		if (uiObj_starRoot != null)
		{
			uiObj_starRoot.transform.localPosition = new Vector3(-34f + (float)(5 - rarity) * _PER_STAR_DIS, -54f);
		}
	}

	public void RefreshElement(int type)
	{
		if (GLMisc.GetTraitSprite(type) == null)
		{
			GLMisc.SetActive(trans_element, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_element, in_enable: true);
		GLMisc.SetUI2DSprite(uiSprite_element, GLMisc.GetTraitSprite(type));
	}

	public void RefreshGreenAttackType(int type)
	{
		if (GLMisc.GetTraitGreenSprite(type) == null)
		{
			GLMisc.SetActive(trans_element, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_element, in_enable: true);
		GLMisc.SetUI2DSprite(uiSprite_element, GLMisc.GetTraitGreenSprite(type));
	}

	public void RefreshLock(int locked = 0)
	{
		GLMisc.SetActive(trans_lock, locked == 1);
	}

	public void SetBlank(bool isBlank)
	{
		GLMisc.SetActive(uiObj_blank, isBlank);
		GLMisc.SetActive(uiObj_item, !isBlank);
	}

	public void SetSelect(bool isSelect)
	{
		GLMisc.SetActive(uiObj_select, isSelect);
	}

	public void SetNewTip(bool isShow)
	{
		GLMisc.SetActive(uiObj_new, isShow);
	}
}
