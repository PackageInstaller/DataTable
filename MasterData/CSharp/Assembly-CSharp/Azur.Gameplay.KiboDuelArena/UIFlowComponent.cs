using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.KiboDuelArena;

public class UIFlowComponent : BaseComponent
{
	private enum EEntryState
	{
		None,
		Waiting,
		Opening,
		Ready
	}

	private bool m_IsInKiboDuelArena;

	private EEntryState m_EntryState;

	private bool m_IsUIRequestPending;

	private float m_RetryDelayRemaining;

	private Action<bool> m_OnArenaUIOpenCompleted;

	private Action<bool> m_OnArenaLoadingOpenCompleted;

	private bool m_NeedsArenaLoading;

	private bool m_HasNotifiedLoadingEnd;

	protected override void OnCreate()
	{
		m_IsInKiboDuelArena = true;
		m_EntryState = EEntryState.Waiting;
		m_NeedsArenaLoading = true;
		m_HasNotifiedLoadingEnd = false;
		m_OnArenaUIOpenCompleted = OnArenaUIOpenCompleted;
		m_OnArenaLoadingOpenCompleted = OnArenaLoadingOpenCompleted;
		RegisterUiEvents();
		IsPreLoadEnd = true;
	}

	protected override void OnDispose()
	{
		UnRegisterUiEvents();
		CleanUp();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_EntryState != EEntryState.Waiting || m_IsUIRequestPending)
		{
			return;
		}
		m_RetryDelayRemaining = Math.Max(0f, m_RetryDelayRemaining - deltaTime);
		if (m_RetryDelayRemaining > 0f)
		{
			return;
		}
		KiboDuelArenaManager kiboDuelArenaMgr = AzurWorld.KiboDuelArenaMgr;
		if (kiboDuelArenaMgr.serverStatus == KiboDuelArenaStatus.KiboDuelArenaStatusExit)
		{
			m_EntryState = EEntryState.None;
		}
		else
		{
			if (UIManager.IsPageOpeningOrOpened("pagePetDuel"))
			{
				return;
			}
			if (m_NeedsArenaLoading)
			{
				TryOpenArenaLoading();
				return;
			}
			TryNotifyArenaLoadingEnd();
			if (kiboDuelArenaMgr.HasReportedPlayerLoadFinish && !UIManager.IsPageOpeningOrOpened("loading") && (!UIManager.IsPageOpeningOrOpened("pageKiboDuelPVPLoading") || UIManager.GetPage("pageKiboDuelPVPLoading") is PageKiboDuelPVPLoading { HasEnteredArena: not false }))
			{
				TryEnterArenaPresentation();
			}
		}
	}

	private void TryOpenArenaLoading()
	{
		KiboDuelArenaManager kiboDuelArenaMgr = AzurWorld.KiboDuelArenaMgr;
		if (m_IsUIRequestPending || m_RetryDelayRemaining > 0f || !kiboDuelArenaMgr.IsArenaConfigApplied)
		{
			return;
		}
		if (UIManager.IsPageOpeningOrOpened("pageKiboDuelPVPLoading"))
		{
			m_NeedsArenaLoading = false;
			return;
		}
		m_IsUIRequestPending = true;
		try
		{
			UIManager.Open<PageKiboDuelPVPLoading>(null, m_OnArenaLoadingOpenCompleted);
		}
		catch
		{
			OnArenaLoadingOpenCompleted(success: false);
			throw;
		}
	}

	private void OnArenaLoadingOpenCompleted(bool success)
	{
		if (m_IsInKiboDuelArena)
		{
			m_IsUIRequestPending = false;
			if (!success)
			{
				m_RetryDelayRemaining = 0.5f;
				return;
			}
			m_NeedsArenaLoading = false;
			TryNotifyArenaLoadingEnd();
		}
	}

	private void TryNotifyArenaLoadingEnd()
	{
		if (!m_HasNotifiedLoadingEnd && AzurWorld.KiboDuelArenaMgr.IsSceneRuntimeReady && !UIManager.IsPageOpeningOrOpened("loading") && UIManager.GetPage("pageKiboDuelPVPLoading") is PageKiboDuelPVPLoading pageKiboDuelPVPLoading && UIManager.IsPageShowed("pageKiboDuelPVPLoading"))
		{
			m_HasNotifiedLoadingEnd = true;
			pageKiboDuelPVPLoading.OnLoadingEnd();
		}
	}

	public bool TryEnterArenaPresentation(Action onBeforeUIOpen = null)
	{
		KiboDuelArenaManager kiboDuelArenaMgr = AzurWorld.KiboDuelArenaMgr;
		if (!m_IsInKiboDuelArena || m_IsUIRequestPending || m_RetryDelayRemaining > 0f || m_EntryState == EEntryState.Opening || m_EntryState == EEntryState.Ready || !kiboDuelArenaMgr.CanEnterArenaPresentation() || UIManager.IsPageOpeningOrOpened("pagePetDuel"))
		{
			return false;
		}
		m_EntryState = EEntryState.Opening;
		m_IsUIRequestPending = true;
		try
		{
			AzurWorld.KiboArenaSystemMgr.EnterKiboArena();
			onBeforeUIOpen?.Invoke();
			kiboDuelArenaMgr.ReportLoadingPageCompleteIfNeeded();
			AzurWorld.KiboDuelSystemSceneMgr.OpenKiboArenaUI(m_OnArenaUIOpenCompleted);
		}
		catch
		{
			OnArenaUIOpenCompleted(success: false);
			throw;
		}
		return true;
	}

	private void OnArenaUIOpenCompleted(bool success)
	{
		if (m_IsInKiboDuelArena)
		{
			m_IsUIRequestPending = false;
			if (!success)
			{
				m_EntryState = EEntryState.Waiting;
				m_RetryDelayRemaining = 0.5f;
			}
		}
	}

	public void NotifyArenaLoadingInterrupted()
	{
		if (m_IsInKiboDuelArena && m_EntryState != EEntryState.Opening && m_EntryState != EEntryState.Ready)
		{
			m_EntryState = EEntryState.Waiting;
			m_NeedsArenaLoading = true;
			m_HasNotifiedLoadingEnd = false;
		}
	}

	private void RegisterUiEvents()
	{
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageOpened);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
	}

	private void UnRegisterUiEvents()
	{
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageOpened);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
	}

	private void CleanUp()
	{
		m_IsInKiboDuelArena = false;
		m_EntryState = EEntryState.None;
		m_IsUIRequestPending = false;
		m_RetryDelayRemaining = 0f;
		m_OnArenaUIOpenCompleted = null;
		m_OnArenaLoadingOpenCompleted = null;
		m_NeedsArenaLoading = false;
		m_HasNotifiedLoadingEnd = false;
	}

	private void OnPageOpened(EUIStatus id, VarList args)
	{
		string a = args.GetString(0);
		if (m_IsInKiboDuelArena && string.Equals(a, "pagePetDuel"))
		{
			m_EntryState = EEntryState.Ready;
			AzurWorld.KiboDuelArenaMgr.NotifyArenaPresentationReady();
		}
	}

	private void OnPageClose(EUIStatus id, VarList args)
	{
		string a = args.GetString(0);
		if (!m_IsInKiboDuelArena)
		{
			return;
		}
		if (string.Equals(a, "loading"))
		{
			if (m_EntryState != EEntryState.Opening && m_EntryState != EEntryState.Ready && !UIManager.IsPageOpeningOrOpened("pagePetDuel") && AzurWorld.KiboDuelArenaMgr.serverStatus != KiboDuelArenaStatus.KiboDuelArenaStatusExit && !UIManager.IsPageOpeningOrOpened("pageKiboDuelPVPLoading"))
			{
				if (m_EntryState == EEntryState.None)
				{
					m_EntryState = EEntryState.Waiting;
				}
				m_NeedsArenaLoading = true;
				TryOpenArenaLoading();
			}
		}
		else if (string.Equals(a, "pagePetDuel"))
		{
			m_EntryState = ((m_EntryState == EEntryState.Opening || m_EntryState == EEntryState.Waiting) ? EEntryState.Waiting : EEntryState.None);
		}
	}
}
