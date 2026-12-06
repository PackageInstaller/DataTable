using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_buddy : UIComponentBase
{
	[Header("头像")]
	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_portraitBg;

	[Header("攻击类型")]
	public UI2DSprite uiSprite_trait;

	[Header("星级")]
	public Transform[] trans_starList = new Transform[5];

	[Header("等级")]
	public UILabel uiLabel_level;

	[Header("选择状态")]
	public GameObject uiObj_select;

	[Header("解锁状态")]
	public GameObject uiObj_lock;

	public GameObject uiObj_unlock;

	[Header("元素")]
	public UI2DSprite uiSprite_element;

	[Header("试用")]
	public GameObject uiObj_option;

	public Transform trans_scale;

	private Action<UIComponent_buddy> _callback;

	private Action<UIComponent_buddy> _longPress;

	public int ID { get; private set; }

	public override void Reset()
	{
		uiSprite_portraitBg.sprite2D = null;
		uiSprite_portrait.sprite2D = null;
		_callback = null;
		_longPress = null;
		ID = 0;
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke(this);
	}

	public override void DoLongPress()
	{
		base.DoLongPress();
		_longPress?.Invoke(this);
	}

	public void RefreshData(Buddy buddy, Action<UIComponent_buddy> callback = null, Action<UIComponent_buddy> longPress = null, bool once = true, bool showOption = true)
	{
		if (buddy == null)
		{
			ID = 0;
			return;
		}
		ID = buddy.ID;
		transform.name = ID.ToString();
		RefreshLockState(unlock: true);
		RefreshPortrait(buddy);
		RefreshRarity(buddy.Stars);
		RefreshBg(buddy.Stars);
		RefreshTrait(buddy.BindChar.Data.attackType);
		RefreshLevel(buddy.Level);
		RefreshElement(buddy.BindChar.Data.element_type);
		_callback = callback;
		_longPress = longPress;
		base.once = once;
		GLMisc.SetActive(uiObj_option, buddy.IsVirtual & showOption);
	}

	public void RefreshData(GameData_CharacterPlayer buddyData, Action<UIComponent_buddy> callback)
	{
		if (buddyData == null)
		{
			ID = 0;
			return;
		}
		ID = buddyData.ID;
		transform.name = ID.ToString();
		RefreshLockState(unlock: false);
		RefreshPortrait(buddyData);
		RefreshRarity(buddyData.buddyStar);
		RefreshBg(buddyData.buddyStar);
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(buddyData.ID);
		if (data != null)
		{
			RefreshTrait(data.attackType);
			RefreshElement(data.element_type);
		}
		else
		{
			RefreshTrait(0);
			RefreshElement("0");
		}
		GLMisc.SetActive(uiObj_option, in_enable: false);
		_callback = callback;
	}

	public void RefreshLockState(bool unlock)
	{
		GLMisc.SetActive(uiObj_lock, !unlock);
		GLMisc.SetActive(uiObj_unlock, unlock);
		GLMisc.SetSpriteGray(uiSprite_portrait, !unlock);
		GLMisc.SetSpriteGray(uiSprite_element, !unlock);
	}

	public void RefreshPortrait(Buddy buddy)
	{
		if (buddy != null)
		{
			string icon = buddy.BindChar.Data.icon;
			GLMisc.SetUI2DSprite_CompPortrait(uiSprite_portrait, icon);
		}
		else
		{
			uiSprite_portrait.sprite2D = null;
		}
	}

	public void RefreshPortrait(GameData_CharacterPlayer buddyData)
	{
		if (buddyData != null)
		{
			string defaultLiPortrait = DataMisc.GetDefaultLiPortrait(buddyData.ID);
			GLMisc.SetUI2DSprite_CompPortrait(uiSprite_portrait, defaultLiPortrait);
		}
		else
		{
			uiSprite_portrait.sprite2D = null;
		}
	}

	public void RefreshRarity(int rarity)
	{
		for (int i = 0; i < trans_starList.Length; i++)
		{
			GLMisc.SetActive(trans_starList[i], rarity > i);
		}
	}

	public void RefreshBg(int rarity)
	{
		GLMisc.SetUI2DSprite(uiSprite_portraitBg, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("compBuddyBg" + rarity));
	}

	public void RefreshTrait(int trait)
	{
		uiSprite_trait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_TRAIT + trait);
	}

	public void RefreshLevel(int level)
	{
		uiLabel_level.text = level.ToString();
	}

	public void RefreshElement(string elementStr)
	{
		int type = GLMisc.ParseStringToInt(elementStr);
		Color elementColor = CommonColor.GetElementColor(type);
		uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + type);
		uiSprite_element.color = elementColor;
	}

	public void RefreshSelect(bool select, bool hightLight = true)
	{
		GLMisc.SetActive(uiObj_select, select);
		if (hightLight)
		{
			if (select)
			{
				trans_scale.localScale = new Vector3(1.12f, 1.12f, 1.12f);
				trans_scale.localPosition = new Vector3(4f, 18f, 0f);
			}
			else
			{
				trans_scale.localScale = Vector3.one;
				trans_scale.localPosition = Vector3.zero;
			}
		}
	}
}
