using System;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_buddyExp : UIComponentBase
{
	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_trait;

	public UILabel uiLabel_rarity;

	public UILabel uiLabel_level;

	public UI2DSprite uiSprite_exp;

	public UILabel uiLabel_expAdd;

	public UI2DSprite uiSprite_element;

	public Animation anim;

	private Action<GameObject> _callback;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke(gameObject);
	}

	public void RefreshData(Buddy buddy, int expAdd, Action<GameObject> callback = null)
	{
		if (buddy != null && !(buddy.BindChar == null) && buddy.BindChar.Data != null)
		{
			RefreshPortrait(buddy.BindChar.Avatar.Data.icon);
			RefreshLevel(buddy.Level);
			RefreshTrait(buddy.BindChar.Data.attackType);
			RefreshRarity(buddy.Stars);
			RefreshElement(buddy.ElementType);
			_callback = callback;
		}
	}

	public void RefreshPortrait(string portrait)
	{
		if (!(uiSprite_portrait == null))
		{
			GLMisc.SetUI2DSprite_CompPortrait(uiSprite_portrait, portrait);
		}
	}

	public void RefreshRarity(int rarity)
	{
		uiLabel_rarity.text = GLMisc.GetRarityText(rarity);
	}

	public void RefreshTrait(int trait)
	{
		uiSprite_trait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_TRAIT + trait);
	}

	public void RefreshLevel(int level)
	{
		if (!(uiLabel_level == null))
		{
			uiLabel_level.text = level.ToString();
		}
	}

	public void RefreshElement(string elementStr)
	{
		int type = GLMisc.ParseStringToInt(elementStr);
		Color elementColor = CommonColor.GetElementColor(type);
		uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + type);
		uiSprite_element.color = elementColor;
	}

	public void RefreshExp(int expOri, int expAdd, int total)
	{
		if (expAdd > 0)
		{
			uiLabel_expAdd.text = "+" + expAdd;
			uiSprite_exp.fillAmount = (float)expOri / (float)total;
		}
		else
		{
			uiLabel_expAdd.text = string.Empty;
			uiSprite_exp.fillAmount = (float)expOri / (float)total;
		}
	}

	public void PlayShowAnim()
	{
		if (anim != null)
		{
			anim.Play();
		}
	}
}
