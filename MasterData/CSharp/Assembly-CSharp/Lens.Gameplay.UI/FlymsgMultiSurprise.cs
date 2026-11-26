using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgMultiSurprise : FlymsgModule
{
	protected const string ON_CLICK_CLOSE = "onClick_close";

	protected const string IMG_BOSS = "Img_Boss";

	protected const string TXT_TITLE = "Txt_Title";

	protected const string TXT_TIME = "Txt_Time";

	protected const string ANI_PLAY_ANIMATION = "ani_playAnimation";

	protected const string ANI_PLAY_ANIMATION_END = "ani_playAnimationEnd";

	protected const string ACTIVE_BOTTOM = "activeBottom";

	private const string ICON_GAMEPAD = "icon_gamepad";

	private const string SHORTCUT_KEY = "MainLeftMsgKeyI";

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LImageBinderWrap<string> m_imgBoss;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LAnimationBinderWrap<string> m_aniPlayAnimation;

	protected LAnimationBinderWrap<UnityAction<string>> m_aniPlayAnimationEnd;

	protected GameObjectBinderWrapBool m_activeBottom;

	private RectTransform m_iconGamepad;

	private object m_shortcutConfig = new object();

	protected const string IMG_LOADING = "Img_Loading";

	protected LImage m_imgLoading;

	private uint m_endTime;

	private bool m_isPlayEndAnim;

	private bool m_hasTriggeredAction;

	private Action m_onClose;

	private TimerComponent m_TimerComponent;

	private TweenerCore<float, float, FloatOptions> m_Tweener;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgLoading = bind.GetComponent<LImage>("Img_Loading");
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClick_close", bind);
		m_imgBoss = new LImageBinderWrap<string>("Img_Boss", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("Txt_Title", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("Txt_Time", bind);
		m_aniPlayAnimation = new LAnimationBinderWrap<string>("ani_playAnimation", bind);
		m_aniPlayAnimationEnd = new LAnimationBinderWrap<UnityAction<string>>("ani_playAnimationEnd", bind);
		m_activeBottom = new GameObjectBinderWrapBool("activeBottom", bind);
		m_iconGamepad = bind.Get<RectTransform>("icon_gamepad");
	}

	protected override void SetData(object data)
	{
		if (data is SurpriseTipData surpriseTipData)
		{
			m_onClose = surpriseTipData.OnClose;
			m_endTime = surpriseTipData.LeftTime;
			SetBossImg(surpriseTipData.BossImg);
			SetContent(surpriseTipData.Content);
		}
		else if (data is LuaTable luaTable)
		{
			m_onClose = luaTable.Get<Action>("OnClose");
			m_endTime = luaTable.Get<uint>("LeftTime");
			SetBossImg(luaTable.Get<string>("BossImg"));
			SetContent(luaTable.Get<string>("Content"));
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (m_TimerComponent == null)
		{
			m_TimerComponent = AddComponent<TimerComponent>();
		}
		SetCloseBtn(ActionCallBack);
		SetOnceTime();
		InitTimer();
		m_Tweener?.Kill();
		m_Tweener = null;
		m_imgLoading.fillAmount = 1f;
		m_TimerComponent.AddTimerOnce("openSlider", (float deltaTime) =>
		{
			m_Tweener = DOTween.To(() => m_imgLoading.fillAmount, (float x) =>
			{
				m_imgLoading.fillAmount = x;
			}, 0f, 20f).SetEase(Ease.Linear);
		}, 1f);
		InitCloseTime();
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
		{
			m_activeBottom.Value = true;
			InputManager.AddLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, AcceptShort);
		}
		else
		{
			m_activeBottom.Value = false;
		}
		m_aniPlayAnimationEnd.Add = OnAnimEnd;
		m_hasTriggeredAction = false;
		if (m_iconGamepad != null)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", m_shortcutConfig, "MainLeftMsgKeyI", 5, m_iconGamepad, Vector3.zero, 1f);
		}
		RefreshIconActive();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		m_Tweener?.Kill();
		RemoverTimer();
		RemoverTimerClose();
		if (m_TimerComponent.FindTimer("openSlider"))
		{
			m_TimerComponent.RemoveTimer("openSlider");
		}
		if (AppConfigManager.IsPcPlatformForUI || AppConfigManager.IsMobilePlatformForUI)
		{
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, AcceptShort);
		}
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", m_shortcutConfig);
		m_aniPlayAnimationEnd.Remove = OnAnimEnd;
		base.OnClose();
	}

	private void AcceptShort(bool isDown)
	{
		if (isDown)
		{
			ActionCallBack();
		}
	}

	private void ActionCallBack()
	{
		if (!AzurWorld.PriorityQueueManager.JumpEnabled())
		{
			return;
		}
		if (AzurWorld.MultiTeamMgr.m_MultiFlyMsgLimit.CanShowMultiFlyMsg())
		{
			if (!m_hasTriggeredAction)
			{
				m_hasTriggeredAction = true;
				m_onClose?.Invoke();
				PlayAnimHide();
			}
		}
		else
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_cannot_goscene"));
		}
	}

	private void InitTimer()
	{
		m_TimerComponent.AddTimer("multiSurprise", TimeCallBack, 1f);
	}

	private void RemoverTimer()
	{
		m_TimerComponent.RemoveTimer("multiSurprise");
	}

	private void InitCloseTime()
	{
		m_TimerComponent.AddTimer("multiSurpriseClose", (float t) =>
		{
			PlayAnimHide();
		}, 20f);
	}

	private void RemoverTimerClose()
	{
		m_TimerComponent.RemoveTimer("multiSurpriseClose");
	}

	private void TimeCallBack(float time)
	{
		SetOnceTime();
	}

	private void SetOnceTime()
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)m_endTime - TimeUtility.NowServer);
		string text = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
		SetTime(text);
	}

	private void PlayAnimHide()
	{
		if (!m_isPlayEndAnim)
		{
			m_isPlayEndAnim = true;
			m_aniPlayAnimation.Value = "anim_cellicon_commonlefttips_hide";
		}
	}

	private void OnAnimEnd(string animName)
	{
		m_isPlayEndAnim = false;
		CloseFlymsg();
	}

	private void SetBossImg(string img)
	{
		LImage lImage = bind.Get<LImage>("Img_Boss");
		if (lImage != null)
		{
			lImage.LoadSprite(img);
		}
		else
		{
			Debug.LogError("Can't find BossImg");
		}
	}

	private void SetContent(string content)
	{
		bind.SetString("Txt_Title", content);
	}

	private void SetTime(string time)
	{
		bind.SetString("Txt_Time", time);
	}

	private void SetCloseBtn(UnityAction action)
	{
		bind.SetAction("onClick_close", action);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		RefreshIconActive();
	}

	private void RefreshIconActive()
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		(m_activeBottom.bindData.obj as GameObject)?.SetActive(!isEnableGamePad);
		m_iconGamepad?.gameObject.SetActive(isEnableGamePad);
	}
}
