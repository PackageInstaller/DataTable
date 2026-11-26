using System;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class FlymsgAchievement : FlymsgModule
{
	private const string txt_achieve = "txt_achieve";

	private const string img_icon = "img_icon";

	private const string img_ach_trophy = "img_ach_trophy";

	private const string txt_hint = "txt_hint";

	private const string onClick_hint = "onClick_hint";

	private const string onClick_bg = "onClick_bg";

	private const string bgKey = "bgKey";

	private const string TRANS_BOTTOM_ROOT_OFFSET = "transBottomRootOffset";

	private Tweener tweener;

	private LImage imgBgSlider;

	private LAnimation animPlayAnimation;

	private int timerID;

	private bool isPlayEndAnim;

	private int achievementID;

	private RectTransform rectGamepadkey;

	private RectTransform transBottomRootOffset;

	public override void Created()
	{
		base.Created();
		imgBgSlider = bind.GetComponent<LImage>("imgBgSlider");
		animPlayAnimation = bind.GetComponent<LAnimation>("ani_PlayAnimation");
		bind.SetAction("onClick_hint", Jump);
		bind.SetAction("onClick_bg", Jump);
		rectGamepadkey = bind.GetComponent<RectTransform>("rect_gamepadKey");
		transBottomRootOffset = bind.GetComponent<RectTransform>("transBottomRootOffset");
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	protected override void SetData(object data)
	{
		achievementID = Convert.ToInt32(data);
	}

	public override void OnShow()
	{
		base.OnShow();
		isPlayEndAnim = false;
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
		{
			InputManager.AddLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
		}
		TDAchievement data = TDBaseTable<TDAchievementTable, TDAchievement, int>.GetData(achievementID);
		string val = "UI/Atlas/Achievement/tex_icon_achievement_quality" + data.achiLevel;
		bind.SetString("img_icon", val);
		bind.SetString("img_ach_trophy", val);
		bind.SetLangString("txt_achieve", data.achiName);
		bind.SetString("txt_hint", TDWordsTable.Get("notice_achievement_toread"));
		if (imgBgSlider != null)
		{
			imgBgSlider.fillAmount = 1f;
		}
		animPlayAnimation.playAnimation = "anim_cellicon_commonlefttips_show";
		AudioManager.Play("Play_SFX_System_HUD_General_Achievement_Obtain_Left");
		if (timerID > 0)
		{
			TimerMgr.instance.Stop(timerID);
			timerID = 0;
		}
		timerID = TimerMgr.instance.Once(OnImgSliderTween, 1f);
		OnControlSchemeChange(null);
	}

	public override void OnClose()
	{
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
		{
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
		}
		tweener?.Kill();
		tweener = null;
		animPlayAnimation.onEnd.RemoveAllListeners();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.OnClose();
	}

	private void OnLeftMsgKeyI(bool isPress)
	{
		if ((isPress || !InputManager.IfRequireKeyIsPressed(EInputKeyType.ELeftMsgKeyI)) && LuaShitManager.ShortCutManager.DoFunc<bool>("getIsShortCutAllow"))
		{
			Jump();
		}
	}

	private void Jump()
	{
		if (AzurWorld.PriorityQueueManager.JumpEnabled() && !AzurWorld.abyssMgr.isInAbyss)
		{
			UIManager.Open("pageRecentAchieve");
			if (animPlayAnimation != null)
			{
				PlayAnimation();
			}
			else
			{
				CloseFlymsg();
			}
		}
	}

	private void PlayAnimation()
	{
		if (isPlayEndAnim || animPlayAnimation == null)
		{
			CloseFlymsg();
			return;
		}
		isPlayEndAnim = true;
		animPlayAnimation.playAnimation = "anim_cellicon_commonlefttips_hide";
		animPlayAnimation.onEnd.AddListener(PlayAnimationEnd);
	}

	private void PlayAnimationEnd(string animName)
	{
		if (animName == "anim_cellicon_commonlefttips_hide")
		{
			animPlayAnimation.onEnd.RemoveAllListeners();
			CloseFlymsg();
		}
	}

	private void OnImgSliderTween(float t)
	{
		float duration = TDGameTable.QueryFloat(ConstType.UI_ACHIEVEMENT_COMPLETE_PLAYTIME, 3f);
		tweener?.Kill();
		tweener = DOTween.To(ImgSliderGetter, ImgSliderSetter, 0f, duration).SetEase(Ease.Linear).OnComplete(PlayAnimation);
	}

	private float ImgSliderGetter()
	{
		if (!(imgBgSlider != null))
		{
			return 0f;
		}
		return imgBgSlider.fillAmount;
	}

	private void ImgSliderSetter(float value)
	{
		if (imgBgSlider != null)
		{
			imgBgSlider.fillAmount = value;
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		if (InputManager.IsEnableGamePad)
		{
			bind.SetBool("bgKey", val: false);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainLeftMsgKeyI", 5, rectGamepadkey, LuaCallMode.Self);
			rectGamepadkey?.gameObject.SetActive(value: true);
		}
		else
		{
			bind.SetBool("bgKey", val: true);
			rectGamepadkey?.gameObject.SetActive(value: false);
		}
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			transBottomRootOffset?.gameObject.SetActive(InputManager.IsEnableGamePad);
		}
	}
}
