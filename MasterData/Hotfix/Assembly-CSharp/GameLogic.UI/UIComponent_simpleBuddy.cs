using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;

namespace GameLogic.UI;

public class UIComponent_simpleBuddy : UIComponentBase
{
	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_type;

	private Action<UIComponent_simpleBuddy> _callback;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke(this);
	}

	public void RefreshDataByCharacter(GameData_Character charData, Action<UIComponent_simpleBuddy> callback = null)
	{
		RefreshIcon(charData);
		if (charData != null)
		{
			RefreshType(charData);
		}
		else
		{
			RefreshType(null);
		}
		_callback = callback;
	}

	public void RefreshIcon(GameData_Character charData)
	{
		if (!(uiSprite_portrait == null))
		{
			if (charData != null)
			{
				string defaultLiPortrait = DataMisc.GetDefaultLiPortrait(charData.ID);
				uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(defaultLiPortrait);
			}
			else
			{
				uiSprite_portrait.sprite2D = null;
			}
		}
	}

	public void RefreshType(GameData_Character charData)
	{
		if (!(uiSprite_type == null))
		{
			if (charData != null)
			{
				uiSprite_type.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_SOUL_BG_SIMPLE + charData.attackType);
			}
			else
			{
				uiSprite_type.sprite2D = null;
			}
		}
	}
}
