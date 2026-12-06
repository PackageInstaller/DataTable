using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_buddyLike : UIComponentBase
{
	public UI2DSprite uiSprite_portrait;

	public UILabel uiLabel_exp;

	public UILabel uiLabel_add;

	public GameObject uiObj_limit;

	private Action<Buddy> _callback;

	private Buddy _buddy;

	public override void Reset()
	{
		_buddy = null;
	}

	public override void DoClick()
	{
		base.DoClick();
		if (_buddy != null)
		{
			_callback?.Invoke(_buddy);
		}
	}

	public void RefreshData(Buddy buddy, int likeAdd, Action<Buddy> callback = null)
	{
		if (buddy != null && !(buddy.BindChar == null) && buddy.BindChar.Data != null)
		{
			_buddy = buddy;
			RefreshPortrait(buddy.BindChar.Data.icon);
			RefreshLike(buddy, likeAdd);
			_callback = callback;
		}
	}

	public void RefreshPortrait(string portrait)
	{
		if (!(uiSprite_portrait == null))
		{
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(portrait);
		}
	}

	public void RefreshLike(Buddy buddy, int likeAdd)
	{
		GameData_CharacterLike likeData = buddy.Archive.GetLikeData(buddy.Archive.Like);
		if (likeData != null)
		{
			uiLabel_add.text = "+" + likeAdd;
			int num = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_LIKE_EXP_DAILY_MAX);
			bool flag = buddy.Archive.GetLikeData(buddy.Archive.Like + 1) == null && buddy.Archive.LikeExp >= likeData.need_exp;
			GLMisc.SetActive(uiObj_limit, (buddy.Archive.DailyLikeExp >= num) | flag);
			if (likeData.need_exp == 0)
			{
				uiLabel_exp.text = Localization.Get("UI__Max");
			}
			else
			{
				uiLabel_exp.text = buddy.Archive.LikeExp + "/" + likeData.need_exp;
			}
		}
		else
		{
			uiLabel_add.text = "-";
			uiLabel_exp.text = "--/--";
			GLMisc.SetActive(uiObj_limit, in_enable: false);
		}
	}
}
