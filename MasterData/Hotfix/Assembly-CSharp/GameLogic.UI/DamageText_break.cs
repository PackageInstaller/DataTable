using UnityEngine;

namespace GameLogic.UI;

public class DamageText_break : MonoBehaviour
{
	public TweenAlpha[] arrTween_break = new TweenAlpha[4];

	public UI2DSprite[] arrSprite_break = new UI2DSprite[4];

	public UIWidget uiSprite_widget;

	public void TweenAnim_AttackStart()
	{
		uiSprite_widget.alpha = 1f;
	}

	public void TweenAnim_AttackEnd()
	{
		uiSprite_widget.alpha = 1f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.15f, 0f);
	}

	public void TweenAnim_CritStart()
	{
		uiSprite_widget.alpha = 0f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.1f, 1f);
	}

	public void TweenAnim_CritEnd()
	{
		uiSprite_widget.alpha = 1f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.25f, 0f);
	}

	public void TweenAnim_HealStart()
	{
		uiSprite_widget.alpha = 1f;
	}

	public void TweenAnim_HealEnd()
	{
		uiSprite_widget.alpha = 0f;
	}

	public void TweenAnim_HitStart()
	{
		uiSprite_widget.alpha = 0f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.05f, 1f);
	}

	public void TweenAnim_HitEnd()
	{
		uiSprite_widget.alpha = 1f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.25f, 0f);
	}

	public void TweenAnim_BuffStart()
	{
		uiSprite_widget.alpha = 0f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.1f, 1f);
	}

	public void TweenAnim_BuffEnd()
	{
		uiSprite_widget.alpha = 1f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.25f, 0f);
	}

	public void TweenAnim_DebuffStart()
	{
		uiSprite_widget.alpha = 0f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.25f, 1f);
	}

	public void TweenAnim_DebuffEnd()
	{
		uiSprite_widget.alpha = 1f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.25f, 0f);
	}

	public void TweenAnim_BreakStart()
	{
		uiSprite_widget.alpha = 1f;
		for (int i = 0; i < arrTween_break.Length; i++)
		{
			arrTween_break[i].PlayForward();
		}
	}

	public void TweenAnim_BreakEnd()
	{
		uiSprite_widget.alpha = 1f;
		for (int i = 0; i < arrTween_break.Length; i++)
		{
			arrTween_break[i].Finish();
			arrSprite_break[i].alpha = ((i > 1) ? 1 : 0);
		}
	}

	public void TweenAnim_BreakWidgetEnd()
	{
		uiSprite_widget.alpha = 1f;
		TweenAlpha.Begin(uiSprite_widget.gameObject, 0.17f, 0f);
	}
}
