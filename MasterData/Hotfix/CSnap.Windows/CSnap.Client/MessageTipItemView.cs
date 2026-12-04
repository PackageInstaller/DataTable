using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class MessageTipItemView : AUIItemView
{
	[SerializeField]
	private Image icon1;

	[SerializeField]
	private UITextMeshPro tipsText1;

	[SerializeField]
	private Image icon2;

	[SerializeField]
	private UITextMeshPro tipsText2;

	[SerializeField]
	private string animFadeInName = "UI_Anim_Tips_FadeIn";

	[SerializeField]
	private string animFadeOutName = "UI_Anim_Tips_FadeOut";

	[SerializeField]
	private string animIdleName = "UI_Anim_Tips_Idle";

	private const string AUDIO_KEY_TIPSIN = "play_ui_screen_tips";

	private Animation anim;

	private float CONST_STAY_TIME = 3f;

	private float stayTime = 3f;

	private uint timerToken_tipIn;

	private uint timerToken_tipOut;

	protected override void OnInit()
	{
		anim = GetComponent<Animation>();
		Reset();
	}

	public void TipsIn(string message, Action callBack, float duration = 0f)
	{
		stayTime = ((duration <= 0f) ? CONST_STAY_TIME : duration);
		Reset();
		tipsText1.SetText(message);
		playTipsIn(callBack);
	}

	public void TipsIn(string iconPath, string message, Action callBack, float duration = 0f)
	{
		stayTime = ((duration <= 0f) ? CONST_STAY_TIME : duration);
		Reset();
		if (!string.IsNullOrEmpty(iconPath) && AssetFacadeAdapter.LoadSprite(iconPath) != null)
		{
			UIUtils.SetActive(icon1.gameObject, flag: true);
			icon1.sprite = AssetFacadeAdapter.LoadSprite(iconPath);
		}
		tipsText1.SetText(message);
		playTipsIn(callBack);
	}

	public void TipsIn(RewardData reward, Action callBack, float duration = 0f)
	{
		stayTime = ((duration <= 0f) ? CONST_STAY_TIME : duration);
		Reset();
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)reward.id);
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
		string qualityHexColor = UIUtils.GetQualityHexColor((EItemQuality)itemsBase.Quality);
		tipsText1.SetText(238uL);
		if (UIUtils.SetImage(itemsBase.Icon, icon2, small: true))
		{
			UIUtils.SetActive(icon2.gameObject, flag: true);
		}
		tipsText2.SetText($"<color=#{qualityHexColor}>{value}</color> X {reward.count}");
		playTipsIn(callBack);
	}

	public void TipsOut(Action callBack)
	{
		Stop();
		playTipsOut(callBack);
	}

	public void Stop()
	{
		if (timerToken_tipIn != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken_tipIn);
			timerToken_tipIn = 0u;
		}
		if (timerToken_tipOut != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerToken_tipOut);
			timerToken_tipOut = 0u;
		}
		anim.Stop();
	}

	private void playTipsIn(Action callBack)
	{
		Stop();
		AudioManager.Instance.PostVFXEvent("play_ui_screen_tips");
		anim.Play(animFadeInName);
		timerToken_tipIn = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			callBack?.Invoke();
		}, anim.GetClip(animFadeInName).length + stayTime);
	}

	private void playTipsOut(Action callBack)
	{
		Stop();
		anim.Play(animFadeOutName);
		timerToken_tipOut = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			callBack?.Invoke();
		}, anim.GetClip(animFadeOutName).length);
	}

	private void Reset()
	{
		UIUtils.SetActive(icon1.gameObject, flag: false);
		UIUtils.SetActive(icon2.gameObject, flag: false);
		tipsText2.SetText(string.Empty);
	}
}
