using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_RogueBuddy : MonoBehaviour
{
	public UI2DSprite sprite_hp;

	public UI2DSprite sprite_portrait;

	public void RefreshData(GameData_Character character, int hpValue, int hpMax)
	{
		if (character != null)
		{
			GLMisc.SetUI2DSprite(sprite_portrait, MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(character.icon));
		}
		if ((hpValue > 0 && hpMax >= hpValue) || hpValue == -1)
		{
			sprite_hp.fillAmount = ((hpValue == -1) ? 1f : ((float)hpValue / (float)hpMax));
			GLMisc.SetSpriteGray(sprite_portrait, in_gray: false);
		}
		else
		{
			sprite_hp.fillAmount = 0f;
			GLMisc.SetSpriteGray(sprite_portrait, in_gray: true);
		}
	}

	public void DoClick()
	{
		OnClick();
	}

	private void OnClick()
	{
		if (sprite_hp.fillAmount == 0f)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueReborn });
		}
	}
}
