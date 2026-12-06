using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

public class CardItem : MonoBehaviour
{
	private static readonly string ANIM_JUMP_R = "Card_Jump_R";

	private static readonly string ANIM_JUMP_SR = "Card_Jump_SR";

	private static readonly string ANIM_JUMP_SSR = "Card_Jump_SSR";

	public Animation _animation;

	public Transform trans_effect;

	public Transform trans_effect_R;

	public Transform trans_effect_SR;

	public DynamicEffectLayer dynamicEffect_SR;

	public Transform trans_effect_SSR;

	public DynamicEffectLayer dynamicEffect_SSR;

	public GameObject trans_ssr_lizi;

	public UIPanel uIPanel;

	private CardRarity _rarity;

	public void ShowCardCreate(CardRarity rarity)
	{
		_rarity = rarity;
		GLMisc.SetActive(trans_effect, in_enable: false);
		GLMisc.HideAllChild(trans_effect);
	}

	public void ShowCardJump(CardRarity rarity)
	{
		_rarity = rarity;
		GLMisc.SetActive(trans_effect, in_enable: false);
		GLMisc.HideAllChild(trans_effect);
		GetCardColor(_rarity);
		CallBack_CardJumpEnd();
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().PlayVoice("Sound_UI/UI_Card_Point");
		}
	}

	public void CallBack_CardJumpEnd()
	{
		GLMisc.SetActive(trans_effect, in_enable: true);
		ShowCardEffect(_rarity);
	}

	public void ShowCardEffect(CardRarity rarity)
	{
		switch (rarity)
		{
		default:
			GLMisc.SetActive(trans_effect_R, in_enable: true);
			_animation.Play(ANIM_JUMP_R);
			break;
		case CardRarity.SR:
			GLMisc.SetActive(trans_effect_SR, in_enable: true);
			_animation.Play(ANIM_JUMP_SR);
			PlayBoomEffect(isSSR: false);
			break;
		case CardRarity.SSR:
			GLMisc.SetActive(trans_effect_SSR, in_enable: true);
			_animation.Play(ANIM_JUMP_SSR);
			Misc.SetLayer(trans_ssr_lizi, 7);
			PlayBoomEffect(isSSR: true);
			break;
		}
	}

	private void PlayBoomEffect(bool isSSR)
	{
		if (isSSR)
		{
			CommonEffect commonEffect = GLMisc.PlayUIEffect("UI_Gacha_Flash_SSR", dynamicEffect_SSR.transform);
			if (commonEffect != null)
			{
				Misc.SetLayer(commonEffect.gameObject, 8);
				dynamicEffect_SSR.SetPanel(uIPanel);
				dynamicEffect_SSR.UpdateData();
			}
		}
		else
		{
			CommonEffect commonEffect2 = GLMisc.PlayUIEffect("UI_Gacha_Flash_SR", dynamicEffect_SR.transform);
			if (commonEffect2 != null)
			{
				Misc.SetLayer(commonEffect2.gameObject, 8);
				dynamicEffect_SR.SetPanel(uIPanel);
				dynamicEffect_SR.UpdateData();
			}
		}
	}

	private Color GetCardColor(CardRarity rarity)
	{
		return rarity switch
		{
			CardRarity.R => CommonColor.C_Card_R, 
			CardRarity.SR => CommonColor.C_Card_SR, 
			CardRarity.SSR => CommonColor.C_Card_SSR, 
			CardRarity.UR => CommonColor.C_Card_UR, 
			_ => Color.white, 
		};
	}
}
