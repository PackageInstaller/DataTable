using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_buddySelect : UIComponentBase
{
	public UIWidget uiwidget_comp;

	public GameObject uiObj_buddy;

	[Header("头像")]
	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_portraitBg;

	[Header("特质")]
	public UI2DSprite uiSprite_trait;

	[Header("星级")]
	public UI2DSprite[] arrSprite_star = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	[Header("元素")]
	public UI2DSprite uiSprite_element;

	[Header("等级")]
	public UILabel uiLabel_level;

	[Header("选择状态")]
	public GameObject uiObj_select;

	[Header("禁用状态")]
	public GameObject uiObj_forbid;

	[Header("锁定状态")]
	public GameObject uiObj_lock;

	[Header("上阵状态")]
	public GameObject uiObj_inTeam;

	[Header("已使用状态")]
	public GameObject uiObj_used;

	[Header("空")]
	public GameObject uiObj_empty;

	[Header("试用角色")]
	public GameObject uiObj_option;

	private bool isEmpty;

	private bool _isUsed;

	private Action<UIComponent_buddySelect> _callback;

	private Action<int> _longPress;

	private bool isLocked;

	public int ID { get; private set; }

	public int Oppo { get; private set; }

	public override void Reset()
	{
		uiSprite_portrait.sprite2D = null;
		uiSprite_portraitBg.sprite2D = null;
		_callback = null;
		_longPress = null;
		uiwidget_comp.alpha = 0f;
		ID = 0;
		Oppo = 0;
		isEmpty = false;
		_isUsed = false;
	}

	public override void DoClick()
	{
		base.DoClick();
		if (!GLMisc.GetActive(uiObj_lock) && !GLMisc.GetActive(uiObj_used))
		{
			_callback?.Invoke(this);
		}
	}

	public override void DoLongPress()
	{
		base.DoLongPress();
		_longPress?.Invoke(ID);
	}

	public void ShowComp(float delay)
	{
		TweenAlpha.Begin(uiwidget_comp.gameObject, 0.15f, 1f, delay);
	}

	public void HideComp()
	{
		uiwidget_comp.alpha = 0f;
	}

	public void RefreshData(Buddy buddy, bool locked, bool used, Action<UIComponent_buddySelect> callback = null, Action<int> longPress = null)
	{
		if (buddy != null)
		{
			ID = buddy.ID;
			Oppo = buddy.Data.opposed;
			isEmpty = false;
			_isUsed = used;
			RefreshPortrait(buddy);
			RefreshElement(buddy.ElementType);
			RefreshRarity(buddy.Stars);
			RefreshBg(buddy.Stars);
			RefreshTrait(buddy.BindChar.Data.attackType);
			RefreshLevel(buddy.Level);
			if (_isUsed)
			{
				RefreshUsed();
			}
			else
			{
				isLocked = locked;
				RefreshLock(locked);
			}
			GLMisc.SetActive(uiObj_empty, in_enable: false);
			_callback = callback;
			_longPress = longPress;
			once = true;
			GLMisc.SetActive(uiObj_option, buddy.IsVirtual);
		}
	}

	public void RefreshEmpty(int id)
	{
		ID = id;
		Oppo = 0;
		isEmpty = true;
		GLMisc.SetActive(uiObj_inTeam, in_enable: false);
		GLMisc.SetActive(uiObj_select, in_enable: false);
		GLMisc.SetActive(uiObj_forbid, in_enable: false);
		GLMisc.SetActive(uiObj_empty, in_enable: true);
		GLMisc.SetActive(uiObj_buddy, in_enable: false);
		GLMisc.SetActive(uiObj_lock, in_enable: false);
		GLMisc.SetActive(uiObj_used, in_enable: false);
		transform.GetComponent<BoxCollider>().enabled = false;
		once = true;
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
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i], i < rarity);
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

	public void RefreshElement(string elementStr)
	{
		int type = GLMisc.ParseStringToInt(elementStr);
		uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + type);
		uiSprite_element.color = CommonColor.GetElementColor(type);
	}

	public void RefreshLevel(int level)
	{
		uiLabel_level.text = level.ToString();
	}

	public void RefreshSelect(bool select)
	{
		if (!isEmpty)
		{
			GLMisc.SetActive(uiObj_select, select);
			GLMisc.SetActive(uiObj_forbid, !select && !GLMisc.GetActive(uiObj_lock));
			GLMisc.SetActive(uiObj_inTeam, in_enable: false);
			GLMisc.SetActive(uiObj_buddy, in_enable: true);
			GLMisc.SetActive(uiObj_used, _isUsed && !GLMisc.GetActive(uiObj_forbid));
		}
	}

	public void RefreshInTeam(bool inTeam)
	{
		if (!isEmpty)
		{
			GLMisc.SetActive(uiObj_inTeam, inTeam && !GLMisc.GetActive(uiObj_lock));
			GLMisc.SetActive(uiObj_select, in_enable: false);
			GLMisc.SetActive(uiObj_forbid, in_enable: false);
			GLMisc.SetActive(uiObj_buddy, in_enable: true);
			GLMisc.SetActive(uiObj_used, _isUsed);
		}
	}

	public void RefreshOpposed(bool opposed)
	{
		if (!isEmpty)
		{
			if (!isLocked)
			{
				GLMisc.SetActive(uiObj_lock, opposed);
			}
			GLMisc.SetActive(uiObj_select, in_enable: false);
			GLMisc.SetActive(uiObj_forbid, in_enable: false);
			GLMisc.SetActive(uiObj_buddy, in_enable: true);
			GLMisc.SetActive(uiObj_used, _isUsed);
		}
	}

	public void RefreshLock(bool locked)
	{
		if (!isEmpty)
		{
			GLMisc.SetActive(uiObj_select, in_enable: false);
			GLMisc.SetActive(uiObj_forbid, in_enable: false);
			GLMisc.SetActive(uiObj_inTeam, in_enable: false);
			GLMisc.SetActive(uiObj_buddy, in_enable: true);
			GLMisc.SetActive(uiObj_lock, locked);
			GLMisc.SetActive(uiObj_used, _isUsed && !locked);
		}
	}

	public void RefreshUsed()
	{
		if (!isEmpty)
		{
			GLMisc.SetActive(uiObj_select, in_enable: false);
			GLMisc.SetActive(uiObj_forbid, in_enable: false);
			GLMisc.SetActive(uiObj_inTeam, in_enable: false);
			GLMisc.SetActive(uiObj_buddy, in_enable: true);
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			GLMisc.SetActive(uiObj_used, _isUsed);
		}
	}
}
