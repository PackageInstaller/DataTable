using System;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_showGirl : UIComponentBase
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

	[Header("上阵状态")]
	public GameObject uiObj_inTeam;

	public UI2DSprite uiSprite_scene;

	private Action<UIComponent_showGirl> _callback;

	public Buddy Buddy { get; private set; }

	public int Seat { get; private set; }

	public override void Reset()
	{
		uiSprite_portrait.sprite2D = null;
		uiSprite_portraitBg.sprite2D = null;
		_callback = null;
		uiwidget_comp.alpha = 0f;
		Buddy = null;
		Seat = -1;
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke(this);
	}

	public void ShowComp(float delay)
	{
		TweenAlpha.Begin(uiwidget_comp.gameObject, 0.15f, 1f, delay);
	}

	public void HideComp()
	{
		uiwidget_comp.alpha = 0f;
	}

	public void RefreshData(Buddy buddy, Action<UIComponent_showGirl> callback = null)
	{
		if (buddy != null)
		{
			Buddy = buddy;
			RefreshPortrait(buddy);
			RefreshElement(buddy.ElementType);
			RefreshRarity(buddy.Stars);
			RefreshTrait(buddy.BindChar.Data.attackType);
			RefreshLevel(buddy.Level);
			_callback = callback;
		}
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
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i], i < rarity);
		}
		GLMisc.SetUI2DSprite(uiSprite_portraitBg, MonoSingleton<UIAtlasMgr>.Get().CompPortraitSquare.GetSprite("CompPortraitSquareBG" + rarity));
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

	public void RefreshSelect(bool enabled)
	{
		GLMisc.SetActive(uiObj_select, enabled);
	}

	public void RefreshInTeam(int seat)
	{
		Seat = seat;
		if (seat >= 0)
		{
			GLMisc.SetActive(uiObj_inTeam, in_enable: true);
			uiSprite_scene.sprite2D = MonoSingleton<UIAtlasMgr>.Get().ShowGirl.GetSprite("Seat" + seat);
		}
		else
		{
			GLMisc.SetActive(uiObj_inTeam, in_enable: false);
			uiSprite_scene.sprite2D = null;
		}
	}
}
