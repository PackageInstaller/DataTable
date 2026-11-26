using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageCommonDungeonTimer")]
public class PageCommonDungeonTimer : Page
{
	private const string ACTIVE_NORMAL_MODULE = "active_normal_module";

	private const string ACTIVE_COUNTDOWN_MODULE = "active_countdown_module";

	private const string ACTIVE_CHALLAGETIP_MODULE = "active_challengetip_module";

	private GameObjectBinderWrapBool m_activeNormalModule;

	private GameObjectBinderWrapBool m_activeCountdownModule;

	private GameObjectBinderWrapBool m_activeChallengetipModule;

	private const string RECT_NORMAL_TIMER = "rect_normal_timer";

	private const string RECT_COUNTDOWN_TIMER = "rect_countdown_timer";

	private RectTransform m_rectNormalTimer;

	private RectTransform m_rectCountdownTimer;

	public const string PAGE_NAME = "pageCommonDungeonTimer";

	private const string STORY_HIDE_REASON = "PlayStory";

	private ModuleDungeonTimerCountdown m_ModuleCountdownTimer;

	private ModuleDungeonTimerNormal m_ModuleNormalTimer;

	private bool m_CountdownTimerStarted;

	private bool m_NormalTimerStarted;

	private bool m_CountdownTimerStopped;

	private bool m_NormalTimerStopped;

	private int m_TempHideStoryId;

	private HashSet<string> m_HideMyPageReason = new HashSet<string>();

	public PageCommonDungeonTimerOption timerOptions => options as PageCommonDungeonTimerOption;

	public ChallengeTimeLimitModule m_ModuleChallengeTip { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectNormalTimer = bind.GetComponent<RectTransform>("rect_normal_timer");
		m_rectCountdownTimer = bind.GetComponent<RectTransform>("rect_countdown_timer");
		m_activeNormalModule = new GameObjectBinderWrapBool("active_normal_module", bind);
		m_activeCountdownModule = new GameObjectBinderWrapBool("active_countdown_module", bind);
		m_activeChallengetipModule = new GameObjectBinderWrapBool("active_challengetip_module", bind);
	}

	public override void Created()
	{
		m_ModuleCountdownTimer = AddModule<ModuleDungeonTimerCountdown, GameObject, DungeonTimerUIOptions>(this, m_rectCountdownTimer.gameObject, timerOptions?.moduleOption);
		m_ModuleNormalTimer = AddModule<ModuleDungeonTimerNormal, GameObject, DungeonTimerUIOptions>(this, m_rectNormalTimer.gameObject, timerOptions?.moduleOption);
		m_ModuleChallengeTip = AddModule<ChallengeTimeLimitModule, GameObject>(this, bind.GetComponent<Transform>("TimeLimitModule").gameObject);
	}

	public override void Initialize(PageConfig config)
	{
		base.Initialize(config);
		ResetTimerStateData();
		m_HideMyPageReason.Clear();
		m_TempHideStoryId = 0;
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.ChallengeTimeLimitStart, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.ChallengeTimeLimitRefresh, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.ChallengeTimeLimitStop, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnChallengeTargetClose, OnNeedClose);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCommonDungeonTimerStart, OnDungeonTimerStart);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnCommonDungeonTimerStop, OnDungeonTimerStop);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryPlayStart);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryEnd, OnStoryPlayStop);
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnOtherPageShow);
		UIManager.RegisterEvent(EUIStatus.Closed, OnOtherPageHide);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void Destroy()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.ChallengeTimeLimitStart, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.ChallengeTimeLimitRefresh, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.ChallengeTimeLimitStop, OnTimeLimitRefresh);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnChallengeTargetClose, OnNeedClose);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCommonDungeonTimerStart, OnDungeonTimerStart);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnCommonDungeonTimerStop, OnDungeonTimerStop);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryPlayStart);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryEnd, OnStoryPlayStop);
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnOtherPageShow);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnOtherPageHide);
		m_TempHideStoryId = 0;
		m_ModuleNormalTimer = null;
		m_ModuleCountdownTimer = null;
		m_HideMyPageReason.Clear();
		ResetTimerStateData();
		base.Destroy();
	}

	public override void OnShow()
	{
		base.OnShow();
		RefreshTimeLimitModule();
		RefreshModuleView();
		RefreshModuleActiveState();
	}

	public override void SetOptions(UIOptions newOptions)
	{
		if (options != null)
		{
			ClassManager.Free(options);
			options = null;
		}
		base.SetOptions(newOptions);
		if (isShowed)
		{
			ResetTimerStateData();
			m_activeCountdownModule.Value = false;
			m_activeNormalModule.Value = false;
			m_activeChallengetipModule.Value = false;
			m_ModuleCountdownTimer.SetOptions(timerOptions?.moduleOption);
			m_ModuleNormalTimer.SetOptions(timerOptions?.moduleOption);
		}
	}

	private void OnDungeonTimerStart(EWorldEvent eventId, VarList args)
	{
		if (eventId == EWorldEvent.OnCommonDungeonTimerStart)
		{
			ResetTimerStateData();
			int num = args.GetInt(0);
			if (num == 2)
			{
				m_CountdownTimerStarted = true;
			}
			if (num == 1)
			{
				m_NormalTimerStarted = true;
			}
			RefreshModuleActiveState();
		}
	}

	private void OnDungeonTimerStop(EWorldEvent eventId, VarList args)
	{
		if (eventId == EWorldEvent.OnCommonDungeonTimerStop)
		{
			int num = args.GetInt(0);
			if (num == 2)
			{
				m_CountdownTimerStopped = true;
			}
			if (num == 1)
			{
				m_NormalTimerStopped = true;
			}
		}
	}

	private void OnStoryPlayStart(EStoryEvent id, VarList args)
	{
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(args.GetInt(0));
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy != null && curProxy.proxyType == EWorldType.Rogue)
		{
			m_ModuleChallengeTip.OnTimeLimitStop();
		}
		if (!(data == null) && data.storyType != 2 && data.storyType != 1)
		{
			m_TempHideStoryId = data.id;
			m_HideMyPageReason.Add("PlayStory");
			RefreshModuleActiveState();
		}
	}

	private void OnStoryPlayStop(EStoryEvent id, VarList args)
	{
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy != null && curProxy.proxyType == EWorldType.Rogue)
		{
			m_ModuleChallengeTip.OnTimeLimitStart((long)((float)m_ModuleCountdownTimer.TotalCountdownTime / 1000f));
		}
		if (m_TempHideStoryId != 0)
		{
			TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(args.GetInt(0));
			if (m_HideMyPageReason.Contains("PlayStory") && data.id == m_TempHideStoryId)
			{
				m_TempHideStoryId = 0;
				m_HideMyPageReason.Remove("PlayStory");
				RefreshModuleActiveState();
			}
		}
	}

	private void OnOtherPageShow(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (!(text == name) && UIManager.GetPageConfig(text).group == EUIGroup.Stack)
		{
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			if (topPage != null && topPage.config.mode != EUIMode.Coexist && topPage.name != name && topPage.name != UIPageName.pageMainCity)
			{
				m_HideMyPageReason.Add(topPage.name);
				RefreshModuleActiveState();
			}
		}
	}

	private void OnOtherPageHide(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (!(text == UIPageName.pageMainCity) && !(text == name))
		{
			m_HideMyPageReason.Remove(text);
			RefreshModuleActiveState();
		}
	}

	private void RefreshModuleView()
	{
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy == null || curProxy.proxyType != EWorldType.NestCoop)
		{
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_rectNormalTimer.anchoredPosition = new Vector2(0f, -80f);
				m_rectCountdownTimer.anchoredPosition = new Vector2(0f, -80f);
			}
			else
			{
				m_rectNormalTimer.anchoredPosition = new Vector2(0f, -135f);
				m_rectCountdownTimer.anchoredPosition = new Vector2(0f, -135f);
			}
		}
	}

	private void RefreshTimeLimitModule()
	{
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy == null || curProxy.proxyType != EWorldType.Rogue)
		{
			bind.GetComponent<Transform>("TimeLimitModule").gameObject.SetActive(value: false);
		}
		else if (m_ModuleChallengeTip != null)
		{
			m_ModuleChallengeTip.OnTimeLimitStart((long)((float)m_ModuleCountdownTimer.TotalCountdownTime / 1000f));
		}
	}

	private void OnTimeLimitRefresh(EWorldEvent et, VarList data)
	{
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy != null && curProxy.proxyType == EWorldType.Rogue)
		{
			switch (et)
			{
			case EWorldEvent.ChallengeTimeLimitStart:
				m_ModuleChallengeTip.OnTimeLimitStart((long)((float)m_ModuleCountdownTimer.TotalCountdownTime / 1000f));
				break;
			case EWorldEvent.ChallengeTimeLimitStop:
				m_ModuleChallengeTip.OnTimeLimitStop();
				break;
			}
		}
	}

	private void OnNeedClose(EWorldEvent et, VarList data)
	{
		SceneProxy curProxy = AzurWorld.proxyCenter.curProxy;
		if (curProxy != null && curProxy.proxyType == EWorldType.Rogue)
		{
			m_ModuleChallengeTip.OnTimeLimitStop();
		}
	}

	private void RefreshModuleActiveState()
	{
		if (isShowed)
		{
			if (m_HideMyPageReason.Count > 0)
			{
				m_activeCountdownModule.Value = false;
				m_activeNormalModule.Value = false;
				return;
			}
			m_activeCountdownModule.Value = m_CountdownTimerStarted;
			m_ModuleCountdownTimer.isActive = m_CountdownTimerStarted;
			m_activeNormalModule.Value = m_NormalTimerStarted;
			m_ModuleNormalTimer.isActive = m_NormalTimerStarted;
		}
	}

	private void ResetTimerStateData()
	{
		m_NormalTimerStarted = false;
		m_NormalTimerStopped = false;
		m_CountdownTimerStarted = false;
		m_CountdownTimerStopped = false;
	}
}
