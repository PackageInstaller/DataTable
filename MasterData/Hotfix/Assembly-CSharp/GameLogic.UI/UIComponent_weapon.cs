using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_weapon : UIComponentBase
{
	[Header("属性")]
	public UI2DSprite uiSprite_trait;

	[Header("当前穿戴者")]
	public UI2DSprite uiSprite_wear;

	public GameObject uiObj_wear;

	[Header("礼装图标")]
	public UI2DSprite uiSprite_icon;

	[Header("星级")]
	public UI2DSprite[] arrSprite_star = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	[Header("觉醒")]
	public UI2DSprite[] arrSprite_awake = new UI2DSprite[GlobalConfig.WEAPON_AWAKE_MAX];

	[Header("锁定状态")]
	public UI2DSprite uiSprite_lock;

	[Header("选择框")]
	public UI2DSprite uiSprite_select;

	[Header("当前装备")]
	public GameObject uiObj_current;

	private Action<UIComponent_weapon> _callback;

	public override void Reset()
	{
		uiSprite_trait.sprite2D = null;
		uiSprite_wear.sprite2D = null;
		uiSprite_icon.sprite2D = null;
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i].gameObject, in_enable: false);
		}
		for (int j = 0; j < GlobalConfig.WEAPON_AWAKE_MAX; j++)
		{
			arrSprite_awake[j].color = CommonColor.C_151416;
		}
		RefreshLock(isLock: false);
		GLMisc.SetActive(uiObj_wear, in_enable: false);
		GLMisc.SetActive(uiSprite_select.gameObject, in_enable: false);
		GLMisc.SetActive(uiObj_current.gameObject, in_enable: false);
		_callback = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke(this);
	}

	public void CB_Replace()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_EquipWear_Replace>()?.Invoke();
	}

	public void RefreshData(CompWeaponData data, Action<UIComponent_weapon> callback = null)
	{
		if (!data.Valid())
		{
			Reset();
			return;
		}
		uiSprite_trait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompWeapon.GetSprite(GlobalConfig.CHARACTER_TRAIT + data.Weapon.charType);
		uiSprite_trait.color = CommonColor.C_TRAITS[data.Weapon.charType - 1];
		uiSprite_wear.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(data.Wear?.Avatar?.Data.icon);
		GLMisc.SetActive(uiObj_wear, data.Wear != null);
		uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(data.Item.icon);
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i].gameObject, i < data.Item.rare);
		}
		for (int j = 0; j < GlobalConfig.WEAPON_AWAKE_MAX; j++)
		{
			if (j < data.Proto.awake)
			{
				arrSprite_awake[j].color = CommonColor.C_AWAKE_BAR;
			}
			else
			{
				arrSprite_awake[j].color = CommonColor.C_151416;
			}
		}
		RefreshLock(data.Proto.locked == 1);
		RefreshSelect(select: false);
		RefreshCurrent(current: false);
		_callback = callback;
	}

	public void RefreshData(CompItemData comp)
	{
		if (!comp.Valid())
		{
			Reset();
			return;
		}
		List<GameData_Equip> dataList = new List<GameData_Equip>();
		Singleton<DataHub>.Get().GetDataList(out dataList);
		GameData_Equip gameData_Equip = null;
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ID == comp.Item.ID)
			{
				gameData_Equip = dataList.get_Item(i);
				break;
			}
		}
		if (gameData_Equip != null)
		{
			uiSprite_trait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompWeapon.GetSprite(GlobalConfig.CHARACTER_UITEAM_SOUL_ICON + gameData_Equip.charType);
			uiSprite_trait.color = CommonColor.C_TRAITS[gameData_Equip.charType - 1];
		}
		Character equipOwner = Singleton<EquipManager>.Get().GetEquipOwner(comp.Proto.itemId);
		if (equipOwner != null)
		{
			uiSprite_wear.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(equipOwner.Avatar.Data.icon);
			GLMisc.SetActive(uiObj_wear, equipOwner != null);
		}
		uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(comp.Item.icon);
		for (int j = 0; j < arrSprite_star.Length; j++)
		{
			GLMisc.SetActive(arrSprite_star[j].gameObject, j < comp.Item.rare);
		}
		for (int k = 0; k < GlobalConfig.WEAPON_AWAKE_MAX; k++)
		{
			if (k < comp.Proto.awake)
			{
				arrSprite_awake[k].color = CommonColor.C_AWAKE_BAR;
			}
			else
			{
				arrSprite_awake[k].color = CommonColor.C_151416;
			}
		}
		RefreshLock(comp.Proto.locked == 1);
	}

	public void RefreshSelect(bool select)
	{
		GLMisc.SetActive(uiSprite_select.gameObject, select);
	}

	public void RefreshCurrent(bool current)
	{
		if (current)
		{
			GLMisc.SetActive(uiObj_wear, in_enable: false);
		}
		GLMisc.SetActive(uiObj_current.gameObject, current);
	}

	public void RefreshLock(bool isLock)
	{
		GLMisc.SetActive(uiSprite_lock.gameObject, isLock);
	}
}
