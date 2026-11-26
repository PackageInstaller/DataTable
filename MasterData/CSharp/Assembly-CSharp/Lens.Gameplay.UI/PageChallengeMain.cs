using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Manager.UIManager;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageChallengeMain")]
public class PageChallengeMain : Page
{
	private HashSet<string> m_HideMyPageReason = new HashSet<string>();

	private const string RealTimePetCatchHideReason = "RealTimePetCatch";

	private const float BowlingPageOffscreenPositionX = -10000f;

	private IReadOnlyList<string> whitePages;

	private TimerComponent m_TimerComponent;

	private Vector2 m_ChallengeContentOriginalAnchorMin;

	private Vector2 m_ChallengeContentOriginalAnchorMax;

	private Vector2 m_ChallengeContentOriginalPivot;

	private Vector2 m_ChallengeContentOriginalAnchoredPosition;

	private Vector2 m_ChallengeContentOriginalSizeDelta;

	private bool m_HasChallengeContentOriginalLayout;

	private Vector2 m_BowlingPageOriginalAnchoredPosition;

	private bool m_IsBowlingPageOffscreen;

	private bool m_IABindingShouldReset;

	private ModuleChallengeAutoBattle m_AutoBattle;

	public ChallengeTargetModule TargetModule { get; private set; }

	public ChallengeTimeLimitModule TimeLimitModule { get; private set; }

	public bool IsClosing { get; private set; }

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		whitePages = TDGameTable.QueryListString(ConstType.CHALLENGE_TARGET_UI_HIEARCHY, new List<string>());
		TargetModule = AddModule<ChallengeTargetModule, GameObject>(this, bind.GetComponent<Transform>(ChallengeConst.ChallengeTargetModule).gameObject);
		TimeLimitModule = AddModule<ChallengeTimeLimitModule, GameObject>(this, bind.GetComponent<Transform>(ChallengeConst.TimeLimitModule).gameObject);
		GameObject gameObject = bind.GetComponent<Transform>(ChallengeConst.AutoBattle).gameObject;
		if (ModuleChallengeAutoBattle.IsUnLock())
		{
			gameObject.SetActive(value: true);
			m_AutoBattle = AddModule<ModuleChallengeAutoBattle, GameObject>(this, gameObject);
		}
		else
		{
			gameObject.SetActive(value: false);
		}
		UIPageAreaStateMachine.instance.OnPostStateChange -= OnPostStateChange;
		UIPageAreaStateMachine.instance.OnPostStateChange += OnPostStateChange;
		RegisterCoexistHostInputListener();
	}

	public override void Destroy()
	{
		UIPageAreaStateMachine.instance.OnPostStateChange -= OnPostStateChange;
		UIManager.UnregisterEvent(EUIStatus.Showed, OnCoexistHostPageShowed);
		m_HideMyPageReason.Clear();
		base.Destroy();
	}

	public override void Initialize(PageConfig pageConfig)
	{
		base.Initialize(pageConfig);
		RegisterEvents();
	}

	public override void OnPreOpen()
	{
		ReleaseCloseTimer();
		SyncRealTimePetCatchHideReason();
		RefreshHide();
		RefreshTargetModule();
		RefreshTimeLimitModule();
		RefreshChallengeContentWithSceneMobile();
		TargetModule.RefreshRestartGuideId(AzurWorld.ChallengeMgr.RepeatGuideId);
		base.OnPreOpen();
		if (UIManager.GetPage("PageSkyBattle") is PageSkyBattle)
		{
			canvas.sortingOrder = 20;
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (!IsChallengeValid())
		{
			AzurWorld.ChallengeMgr?.CloseEmptyTargetPage();
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		SetBowlingPageOffscreen(offscreen: false);
		ReleaseCloseTimer();
		IsClosing = false;
		RefreshHide();
		TargetModule.OnMainPageClose();
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnChallengeTargetCloseDone);
		OnCloseCallback();
		UnregisterEvents();
		UIManager.UnregisterEvent(EUIStatus.Showed, OnCoexistHostPageShowed);
	}

	public override void OnShow()
	{
		base.OnShow();
		SyncRealTimePetCatchHideReason();
		RefreshHide();
		RegisterCoexistHostInputListener();
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage == null || UIManager.GetPageConfig(topPage.name).group != EUIGroup.Stack)
		{
			return;
		}
		bool flag = false;
		if (whitePages != null)
		{
			for (int i = 0; i < whitePages.Count; i++)
			{
				if (whitePages.get_Item(i).Equals(topPage.name))
				{
					flag = true;
					break;
				}
			}
		}
		if ((topPage.config.mode != EUIMode.Coexist && topPage.name != name && topPage.name != "pageMainCity" && topPage.name != "pageLevelSimulator" && topPage.name != "PageBowling") | flag)
		{
			m_HideMyPageReason.Add(topPage.name);
			RefreshHide();
		}
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	private void OnTargetRefresh(EWorldEvent et, VarList data)
	{
		RefreshTargetModule();
	}

	private void OnTargetGroupRefresh(EWorldEvent et, VarList data)
	{
		RefreshTargetModule();
	}

	private void RefreshTargetModule()
	{
		if (TargetModule != null && AzurWorld.ChallengeMgr != null)
		{
			EWorldType valueOrDefault = (AzurWorld.proxyCenter?.curProxy?.proxyType).GetValueOrDefault();
			TargetModule.SetMainTargetAnimationEnabled(IsMainTargetAnimationEnabled(valueOrDefault));
			ChallengeViewData currentViewData = AzurWorld.ChallengeMgr.GetCurrentViewData();
			TargetModule.OnTargetRefresh(currentViewData.Items, currentViewData.OnReset, currentViewData.OnRestart, currentViewData.RetryTitleKey, currentViewData.RetryContentKey);
		}
	}

	private static bool IsMainTargetAnimationEnabled(EWorldType worldType)
	{
		if (worldType == EWorldType.Dungeon || worldType == EWorldType.MultiDungeon || worldType == EWorldType.Abyss)
		{
			return true;
		}
		return false;
	}

	private void RefreshTimeLimitModule()
	{
		if (TimeLimitModule == null || !AzurWorld.ChallengeMgr.GetCurrentTimeData().IsShow)
		{
			InputManager.SetGamepadUIInputMap("PageChallengeMain", isEnable: true);
		}
		else
		{
			TimeLimitModule.OnTimeLimitStart(0L);
		}
	}

	private void OnTimeLimitRefresh(EWorldEvent et, VarList data)
	{
		switch (et)
		{
		case EWorldEvent.ChallengeTimeLimitStart:
			TimeLimitModule?.OnTimeLimitStart(0L);
			break;
		case EWorldEvent.ChallengeTimeLimitStop:
			TimeLimitModule?.OnTimeLimitStop();
			break;
		default:
			TimeLimitModule?.OnTimeLimitRefresh();
			break;
		}
	}

	private void OnNeedClose(EWorldEvent et, VarList data)
	{
		if (m_TimerComponent.FindTimer("closeTimer"))
		{
			return;
		}
		TargetModule.OnHide();
		TimeLimitModule.OnTimeLimitStop();
		m_TimerComponent.AddTimerOnce("closeTimer", (float d) =>
		{
			ReleaseCloseTimer();
			if (UIManager.GetPage(UIPageName.pageChallengeMain) == this && !AzurWorld.ChallengeMgr.HasActiveChallengeContent())
			{
				UIManager.Close(UIPageName.pageChallengeMain);
				VarList varList = VarList.Get();
				varList.AddInt(4);
				varList.AddBool(value: false);
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
			}
		}, 2f);
		IsClosing = true;
	}

	private void OnCloseStop(EWorldEvent et, VarList data)
	{
		ReleaseCloseTimer();
		IsClosing = false;
		TargetModule?.OnShow();
	}

	public void DetachContext()
	{
		ReleaseCloseTimer();
		IsClosing = false;
		TargetModule?.DetachContext();
		TimeLimitModule?.DetachContext();
	}

	private void ReleaseCloseTimer()
	{
		m_TimerComponent?.ClearTimer();
	}

	private void OnOtherPageShow(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (text == UIPageName.pageChallengeMain)
		{
			return;
		}
		Page page = UIManager.GetPage(text);
		if (page == null || page.config.group != EUIGroup.Stack)
		{
			return;
		}
		bool flag = false;
		if (whitePages != null)
		{
			for (int i = 0; i < whitePages.Count; i++)
			{
				if (whitePages.get_Item(i).Equals(text))
				{
					flag = true;
					break;
				}
			}
		}
		if ((page.config.mode != EUIMode.Coexist && text != name && text != "pageMainCity" && text != "PageBowling") | flag)
		{
			m_HideMyPageReason.Add(text);
			RefreshHide();
		}
	}

	private void OnOtherPageHide(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (!(text == UIPageName.pageChallengeMain))
		{
			m_HideMyPageReason.Remove(text);
			RefreshHide();
		}
	}

	private void OnRealTimePetCatchStateChanged(EPetCatchEvent eventId, VarList args)
	{
		switch (eventId)
		{
		case EPetCatchEvent.EnterRealTimeCatch:
			m_HideMyPageReason.Add("RealTimePetCatch");
			break;
		case EPetCatchEvent.ExitRealTimeCatch:
			m_HideMyPageReason.Remove("RealTimePetCatch");
			break;
		}
		RefreshHide();
	}

	private void SyncRealTimePetCatchHideReason()
	{
		if (AzurWorld.PetCatchManagerMgr != null && AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive)
		{
			m_HideMyPageReason.Add("RealTimePetCatch");
		}
		else
		{
			m_HideMyPageReason.Remove("RealTimePetCatch");
		}
	}

	private bool IsChallengeValid()
	{
		if (AzurWorld.ChallengeMgr == null)
		{
			return false;
		}
		return AzurWorld.ChallengeMgr.HasActiveChallengeContent();
	}

	private void RefreshHide()
	{
		if (status != EUIStatus.Opened && status != EUIStatus.Showed && status != EUIStatus.PreOpen)
		{
			return;
		}
		if (m_HideMyPageReason.Count > 0)
		{
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(value: false);
				InputManager.SetGamepadUIInputMap("PageChallengeMain", isEnable: false);
				if (inputActionBinding != null)
				{
					inputActionBinding.enabled = false;
				}
			}
		}
		else if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
			InputManager.SetGamepadUIInputMap("PageChallengeMain", isEnable: true);
			TryResetInputActionBindingData();
		}
	}

	private void RegisterEvents()
	{
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeTargetRefresh, OnTargetRefresh);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeTimeLimitStart, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeTimeLimitRefresh, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeTimeLimitStop, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnChallengeTargetClose, OnNeedClose);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnChallengeTargetCloseStop, OnCloseStop);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeTargetGroupRefresh, OnTargetGroupRefresh);
		EventAdapter<EGuideEvents>.instance.RegisterEvent(EGuideEvents.RepeatGuidStart, OnRepeatGuidStart);
		EventAdapter<EGuideEvents>.instance.RegisterEvent(EGuideEvents.CancelRepeatGuide, OnCancelRepeatGuide);
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnOtherPageShow);
		UIManager.RegisterEvent(EUIStatus.Closed, OnOtherPageHide);
		if (AzurWorld.PetCatchManagerMgr != null)
		{
			AzurWorld.PetCatchManagerMgr.RegisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimePetCatchStateChanged);
			AzurWorld.PetCatchManagerMgr.RegisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimePetCatchStateChanged);
		}
	}

	private void UnregisterEvents()
	{
		if (EventAdapter<EWorldEvent>.instance != null)
		{
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeTargetRefresh, OnTargetRefresh);
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeTimeLimitStart, OnTimeLimitRefresh);
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeTimeLimitRefresh, OnTimeLimitRefresh);
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeTimeLimitStop, OnTimeLimitRefresh);
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnChallengeTargetClose, OnNeedClose);
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnChallengeTargetCloseStop, OnCloseStop);
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeTargetGroupRefresh, OnTargetGroupRefresh);
		}
		if (EventAdapter<EGuideEvents>.instance != null)
		{
			EventAdapter<EGuideEvents>.instance.UnregisterEvent(EGuideEvents.RepeatGuidStart, OnRepeatGuidStart);
			EventAdapter<EGuideEvents>.instance.UnregisterEvent(EGuideEvents.CancelRepeatGuide, OnCancelRepeatGuide);
		}
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnOtherPageShow);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnOtherPageHide);
		if (AzurWorld.PetCatchManagerMgr != null)
		{
			AzurWorld.PetCatchManagerMgr.UnregisterEvent(EPetCatchEvent.EnterRealTimeCatch, OnRealTimePetCatchStateChanged);
			AzurWorld.PetCatchManagerMgr.UnregisterEvent(EPetCatchEvent.ExitRealTimeCatch, OnRealTimePetCatchStateChanged);
		}
	}

	private void OnRepeatGuidStart(EGuideEvents id, VarList args)
	{
		if (TargetModule != null)
		{
			int restartGuideId = args.GetInt(0);
			TargetModule.RefreshRestartGuideId(restartGuideId);
		}
	}

	private void OnCancelRepeatGuide(EGuideEvents id, VarList args)
	{
		if (TargetModule != null)
		{
			TargetModule.RefreshRestartGuideId(0);
		}
	}

	public void SetHideByReason(string reason, bool hide)
	{
		if (!string.IsNullOrEmpty(reason))
		{
			if (hide)
			{
				m_HideMyPageReason.Add(reason);
			}
			else
			{
				m_HideMyPageReason.Remove(reason);
			}
			RefreshHide();
		}
	}

	public void SetBowlingPageOffscreen(bool offscreen)
	{
		RectTransform rectTransform = base.rectTransform;
		if (!(rectTransform == null) && m_IsBowlingPageOffscreen != offscreen)
		{
			if (offscreen)
			{
				m_BowlingPageOriginalAnchoredPosition = rectTransform.anchoredPosition;
				rectTransform.anchoredPosition = m_BowlingPageOriginalAnchoredPosition + new Vector2(-10000f, 0f);
			}
			else
			{
				rectTransform.anchoredPosition = m_BowlingPageOriginalAnchoredPosition;
			}
			m_IsBowlingPageOffscreen = offscreen;
		}
	}

	public void SetBowlingChallengeContentLayout()
	{
		RectTransform component = bind.GetComponent<RectTransform>("transChallengeContent");
		if (!(component == null))
		{
			if (!m_HasChallengeContentOriginalLayout)
			{
				m_ChallengeContentOriginalAnchorMin = component.anchorMin;
				m_ChallengeContentOriginalAnchorMax = component.anchorMax;
				m_ChallengeContentOriginalPivot = component.pivot;
				m_ChallengeContentOriginalAnchoredPosition = component.anchoredPosition;
				m_ChallengeContentOriginalSizeDelta = component.sizeDelta;
				m_HasChallengeContentOriginalLayout = true;
			}
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(0f, 1f);
			component.anchoredPosition = new Vector2(38.80005f, -142.8f);
		}
	}

	public void ResetChallengeContentLayout()
	{
		if (m_HasChallengeContentOriginalLayout)
		{
			RectTransform component = bind.GetComponent<RectTransform>("transChallengeContent");
			if (component != null)
			{
				component.anchorMin = m_ChallengeContentOriginalAnchorMin;
				component.anchorMax = m_ChallengeContentOriginalAnchorMax;
				component.pivot = m_ChallengeContentOriginalPivot;
				component.anchoredPosition = m_ChallengeContentOriginalAnchoredPosition;
				component.sizeDelta = m_ChallengeContentOriginalSizeDelta;
			}
			m_HasChallengeContentOriginalLayout = false;
		}
	}

	public void RefreshChallengeContentWithSceneMobile()
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
			if (curProxy != null && curProxy.proxyType == EWorldType.MultiDungeon)
			{
				bind.GetComponent<RectTransform>("transChallengeContent").anchoredPosition = new Vector2(-44.19995f, 256.6f);
			}
			return;
		}
		SceneProxy curProxy2 = AzurWorld.proxyCenter.curProxy;
		if (curProxy2 != null && curProxy2.proxyType == EWorldType.MultiDungeon)
		{
			bind.GetComponent<RectTransform>("transChallengeContent").anchoredPosition = new Vector2(-0.1f, 207.9f);
			return;
		}
		SceneProxy curProxy3 = AzurWorld.proxyCenter.curProxy;
		if (curProxy3 != null && curProxy3.proxyType == EWorldType.Rogue)
		{
			bind.GetComponent<RectTransform>("transChallengeContent").anchoredPosition = new Vector2(0f, 38.4f);
			return;
		}
		SceneProxy curProxy4 = AzurWorld.proxyCenter.curProxy;
		if (curProxy4 != null && curProxy4.proxyType == EWorldType.Dungeon)
		{
			bind.GetComponent<RectTransform>("transChallengeContent").anchoredPosition = new Vector2(0f, 207.8f);
		}
	}

	private void TryResetInputActionBindingData()
	{
		if (!ResetInputActionBindingData())
		{
			m_IABindingShouldReset = true;
		}
	}

	private void OnPostStateChange(TransitionReason _)
	{
		if (m_IABindingShouldReset)
		{
			m_IABindingShouldReset = !ResetInputActionBindingData();
		}
	}

	public bool ShouldHoldGamepadAreaAboveMainCity()
	{
		if (m_HideMyPageReason.Count > 0)
		{
			return false;
		}
		if (status != EUIStatus.Opened && status != EUIStatus.Showed && status != EUIStatus.PreOpen)
		{
			return false;
		}
		if (gameObject == null || !gameObject.activeInHierarchy)
		{
			return false;
		}
		return true;
	}

	public void RestoreGamepadAreaAboveMainCity()
	{
		if (ShouldHoldGamepadAreaAboveMainCity() && !(inputActionBinding == null))
		{
			bool flag = UIPageAreaStateMachine.instance.IsCurrentArea(name, "Default");
			inputActionBinding.enabled = true;
			inputActionBinding.RestoreInputEnabled();
			if (!flag)
			{
				inputActionBinding.ResetData();
			}
			RegisterCoexistHostInputListener();
		}
	}

	private void RegisterCoexistHostInputListener()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnCoexistHostPageShowed);
		UIManager.RegisterEvent(EUIStatus.Showed, OnCoexistHostPageShowed);
	}

	private void OnCoexistHostPageShowed(EUIStatus id, VarList args)
	{
		string a = args.GetString(0);
		if (string.Equals(a, UIPageName.pageMainCity, StringComparison.OrdinalIgnoreCase) || string.Equals(a, "pagePlayableMain", StringComparison.OrdinalIgnoreCase) || string.Equals(a, "PageSkyBattle", StringComparison.OrdinalIgnoreCase))
		{
			RestoreGamepadAreaAboveMainCity();
		}
	}

	private bool ResetInputActionBindingData()
	{
		bool flag = UIPageAreaStateMachine.instance.IsCurrentArea(UIPageName.pageMainCity, "Default");
		if (flag && inputActionBinding != null)
		{
			inputActionBinding.enabled = true;
			inputActionBinding.RestoreInputEnabled();
			inputActionBinding.ResetData();
		}
		return flag;
	}
}
