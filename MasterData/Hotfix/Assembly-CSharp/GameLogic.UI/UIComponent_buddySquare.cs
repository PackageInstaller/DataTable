using System;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_buddySquare : UIComponentBase
{
	[Header("状态")]
	public GameObject uiObj_buddy;

	public GameObject uiObj_empty;

	[Header("头像")]
	public UI2DSprite uiSprite_portrait;

	[Header("头像")]
	public UI2DSprite uiSprite_rareBg;

	[Header("攻击类型")]
	public UI2DSprite uiSprite_trait;

	[Header("星级")]
	public Transform[] trans_starList = new Transform[5];

	[Header("等级")]
	public UILabel uiLabel_level;

	[Header("选择状态")]
	public GameObject uiObj_select;

	[Header("元素")]
	public UI2DSprite uiSprite_element;

	private Buddy _buddy;

	private Action<Buddy> _click;

	public Buddy Buddy => _buddy;

	public override void Reset()
	{
		uiSprite_portrait.sprite2D = null;
		uiSprite_rareBg.sprite2D = null;
		_buddy = null;
		_click = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(_buddy);
	}

	public void RefreshData(Buddy buddy, Action<Buddy> click = null)
	{
		_buddy = buddy;
		_click = click;
		if (buddy == null)
		{
			RefreshState(empty: true);
			RefreshPortrait(buddy);
		}
		else
		{
			RefreshState(empty: false);
			RefreshPortrait(buddy);
			RefreshRarity(buddy.Stars);
			RefreshTrait(buddy.BindChar.Data.attackType);
			RefreshLevel(buddy.Level);
			RefreshElement(buddy.BindChar.Data.element_type);
		}
		RefreshSelect(select: false);
	}

	public void RefreshGray(bool isGray, bool enableCollider)
	{
		GLMisc.SetSpriteGray(uiSprite_portrait, isGray);
		GLMisc.SetButtonEnable(gameObject, enableCollider);
	}

	public void RefreshState(bool empty)
	{
		GLMisc.SetActive(uiObj_empty, empty);
		GLMisc.SetActive(uiObj_buddy, !empty);
	}

	public void RefreshPortrait(Buddy buddy)
	{
		if (buddy != null)
		{
			string icon = buddy.BindChar.Data.icon;
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompPortraitSquare.GetSprite(icon);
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
		uiSprite_rareBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_RARE_SQUARE_BG + rarity);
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

	public void RefreshSelect(bool select)
	{
		GLMisc.SetActive(uiObj_select, select);
	}
}
