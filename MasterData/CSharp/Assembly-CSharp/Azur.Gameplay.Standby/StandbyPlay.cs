using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.WebView;
using UnityEngine;

namespace Azur.Gameplay.Standby;

public class StandbyPlay : BasePlay<EStandbyEvent>
{
	[Flags]
	private enum StandbyExemptMask
	{
		None = 0,
		Story = 1,
		Loading = 4,
		UIWhitelist = 8
	}

	private const float LIGHT_STANDBY_THRESHOLD = 30f;

	private const float DEEP_STANDBY_THRESHOLD = 60f;

	private const float POSITION_CHANGE_SQR_THRESHOLD = 1f;

	private const string UI_WHITELIST_CONFIG_KEY = "STANDBY_UIWhitelist";

	private const float SCREEN_DIM_AMOUNT = 0.9f;

	private EStandbyState m_State;

	private float m_IdleTimer;

	private EntityHandle m_PositionEntity;

	private Vector3 m_LastActivePosition;

	private bool m_StandbyEnabled_Not_Mobile;

	private bool m_GMEnableStandby = true;

	private StandbyInputDetector m_InputDetector;

	private StandbyScreenDimmer m_ScreenDimmer;

	private StandbyQualityThrottle m_QualityThrottle;

	private StandbyExemptMask m_ExemptMask;

	private readonly HashSet<string> m_ActiveWhitelistPages = new HashSet<string>();

	private static readonly HashSet<string> s_UIWhitelist = new HashSet<string>();

	public bool GMEnableStandby
	{
		get
		{
			return m_GMEnableStandby;
		}
		set
		{
			m_GMEnableStandby = value;
			if (!value && m_State != EStandbyState.Active && m_QualityThrottle != null && m_ScreenDimmer != null)
			{
				ForceWakeUp();
			}
		}
	}

	public EStandbyState CurrentState => m_State;

	protected override void OnCreate()
	{
		if (AppConfigManager.IsInner)
		{
			m_GMEnableStandby = false;
		}
		m_InputDetector = new StandbyInputDetector();
		m_InputDetector.Initialize();
		m_ScreenDimmer = new StandbyScreenDimmer();
		m_ScreenDimmer.Initialize();
		m_QualityThrottle = new StandbyQualityThrottle();
		m_ExemptMask = StandbyExemptMask.None;
		s_UIWhitelist.Clear();
		foreach (string item in TDGameTable.GetData("STANDBY_UIWhitelist").stringListVal())
		{
			s_UIWhitelist.Add(item);
		}
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Listen(EStoryEvent.StoryEnd, OnStoryEnd);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
	}

	protected override void OnDispose()
	{
		if (m_State != EStandbyState.Active)
		{
			ForceWakeUp();
		}
		ResetPositionCache();
		m_InputDetector?.Dispose();
		m_InputDetector = null;
		m_ScreenDimmer?.Dispose();
		m_ScreenDimmer = null;
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryStart, OnStoryStart);
		EventAdapter<EStoryEvent>.instance.Cancel(EStoryEvent.StoryEnd, OnStoryEnd);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!GMEnableStandby || !m_StandbyEnabled_Not_Mobile)
		{
			return;
		}
		if (!AzurWorld.Instance.inGame)
		{
			ResetPositionCache();
			return;
		}
		if (m_ExemptMask != StandbyExemptMask.None || WebViewManager.IsWebViewOpen)
		{
			if (m_State != EStandbyState.Active)
			{
				WakeUp();
			}
			m_IdleTimer = 0f;
			ResetPositionCache();
			return;
		}
		bool flag = HasControllingEntityMoved();
		if (m_InputDetector.HasRecentInput() | flag)
		{
			if (m_State != EStandbyState.Active)
			{
				WakeUp();
			}
			m_IdleTimer = 0f;
			return;
		}
		m_IdleTimer += deltaTime;
		switch (m_State)
		{
		case EStandbyState.Active:
			if (m_IdleTimer >= 30f)
			{
				EnterLightStandby();
			}
			break;
		case EStandbyState.LightStandby:
			if (m_IdleTimer >= 60f)
			{
				EnterDeepStandby();
			}
			break;
		}
	}

	private bool HasControllingEntityMoved()
	{
		EntityHandle entityHandle = EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data?.controllingEntity;
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			ResetPositionCache();
			return false;
		}
		Vector3 position = aliveEntity.data.GetPosition();
		if (m_PositionEntity != entityHandle)
		{
			m_PositionEntity = entityHandle;
			m_LastActivePosition = position;
			return true;
		}
		if ((position - m_LastActivePosition).sqrMagnitude <= 1f)
		{
			return false;
		}
		m_LastActivePosition = position;
		return true;
	}

	private void ResetPositionCache()
	{
		m_PositionEntity = null;
		m_LastActivePosition = Vector3.zero;
	}

	private void EnterLightStandby()
	{
		m_State = EStandbyState.LightStandby;
		m_QualityThrottle.ApplyLightStandby();
		ShowStandByModule(active: true);
		DispatchEvent(EStandbyEvent.EnterLightStandby);
	}

	private void EnterDeepStandby()
	{
		m_State = EStandbyState.DeepStandby;
		m_QualityThrottle.ApplyDeepStandby();
		m_ScreenDimmer.DimScreen(0.9f);
		ShowStandByModule(active: true);
		DispatchEvent(EStandbyEvent.EnterDeepStandby);
	}

	private void WakeUp()
	{
		m_QualityThrottle.Restore();
		m_ScreenDimmer.RestoreBrightness();
		ShowStandByModule(active: false);
		m_State = EStandbyState.Active;
		m_IdleTimer = 0f;
		DispatchEvent(EStandbyEvent.WakeUp);
	}

	private void ForceWakeUp()
	{
		m_QualityThrottle.Restore();
		m_ScreenDimmer.ForceRestore();
		ShowStandByModule(active: false);
		m_State = EStandbyState.Active;
		m_IdleTimer = 0f;
		DispatchEvent(EStandbyEvent.WakeUp);
	}

	private void OnStoryStart(EStoryEvent id, VarList args)
	{
		m_ExemptMask |= StandbyExemptMask.Story;
	}

	private void OnStoryEnd(EStoryEvent id, VarList args)
	{
		m_ExemptMask &= ~StandbyExemptMask.Story;
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		ResetPositionCache();
		m_ExemptMask |= StandbyExemptMask.Loading;
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		ResetPositionCache();
		m_ExemptMask &= ~StandbyExemptMask.Loading;
	}

	private void ShowStandByModule(bool active)
	{
		(UIManager.GetPage("pageMainCity") as PageMainCity)?.SetStandByActive(active);
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		string item = args.GetString(0);
		if (s_UIWhitelist.Contains(item))
		{
			m_ActiveWhitelistPages.Add(item);
			m_ExemptMask |= StandbyExemptMask.UIWhitelist;
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		string item = args.GetString(0);
		m_ActiveWhitelistPages.Remove(item);
		if (m_ActiveWhitelistPages.Count == 0)
		{
			m_ExemptMask &= ~StandbyExemptMask.UIWhitelist;
		}
	}
}
