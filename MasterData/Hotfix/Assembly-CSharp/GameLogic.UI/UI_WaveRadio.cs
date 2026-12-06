using System;

namespace GameLogic.UI;

public class UI_WaveRadio : UIBase
{
	public UILabel uiLabel_current;

	public UILabel uiLabel_total;

	public UI2DSprite uiSprite_bgL;

	public UI2DSprite uiSprite_bgR;

	protected override void setupDelegateCmd()
	{
		registerDelegateFunc(new UICmd_UI_WaveRadio__SetContent(cmd_SetContent));
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		uiLabel_current.alpha = 0f;
		uiLabel_total.alpha = 0f;
		PlayAnim("ShowWave");
	}

	public void AnimTextFadeIn()
	{
		TweenAlpha.Begin(uiLabel_current.gameObject, 0.15f, 1f);
		TweenAlpha.Begin(uiLabel_total.gameObject, 0.15f, 1f);
	}

	public void AnimTextFadeOut()
	{
		TweenAlpha.Begin(uiLabel_current.gameObject, 0.15f, 0f);
		TweenAlpha.Begin(uiLabel_total.gameObject, 0.15f, 0f);
	}

	public void AnimCompleted()
	{
		closeMe();
	}

	public void cmd_SetContent(int current, int total)
	{
		uiLabel_current.text = current.ToString();
		uiLabel_total.text = "/" + total;
		uiLabel_total.color = ((current >= total) ? CommonColor.C_F3CC47 : CommonColor.C_151416);
		uiSprite_bgL.color = ((current >= total) ? CommonColor.C_TRAIT2 : CommonColor.C_151416);
		uiSprite_bgR.color = ((current >= total) ? CommonColor.C_TRAIT3 : CommonColor.C_151416);
	}
}
