using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.UI;
using Lens.Framework;
using UnityEngine.Events;

namespace Lens.Gameplay.Modules.Azur;

public sealed class PlayableSettlePageHandler : IPlayableSuccessSettlePageHandler, IPlayableSettlePageHandler, IPlayableFailSettlePageHandler
{
	private enum ESettlePageState
	{
		None,
		OpeningSuccess,
		ShowingSuccess,
		ClosingSuccess,
		OpeningFail,
		ShowingFail,
		ClosingFail
	}

	private ESettlePageState m_State;

	private int m_PlayableId;

	private bool m_ActionTriggered;

	private PlayableSuccessSettlePageOptions m_SuccessOptions;

	private PlayableFailSettlePageOptions m_FailOptions;

	public void ShowSuccessSettlePage(int playableId, PlayableSuccessSettlePageOptions options)
	{
		if (m_State == ESettlePageState.None)
		{
			m_State = ESettlePageState.OpeningSuccess;
			m_PlayableId = playableId;
			m_SuccessOptions = options;
			m_ActionTriggered = false;
			PagePlayableCommonSettleSuccessOptions pagePlayableCommonSettleSuccessOptions = ClassManager.Get<PagePlayableCommonSettleSuccessOptions>();
			pagePlayableCommonSettleSuccessOptions.SuccessData = options.SuccessData;
			pagePlayableCommonSettleSuccessOptions.DetailType = options.DetailType;
			pagePlayableCommonSettleSuccessOptions.DetailData = options.DetailData;
			pagePlayableCommonSettleSuccessOptions.Style = options.Style;
			pagePlayableCommonSettleSuccessOptions.ExitAction = OnExitButtonClicked;
			pagePlayableCommonSettleSuccessOptions.RestartAction = OnRestartButtonClicked;
			pagePlayableCommonSettleSuccessOptions.CloseAction = OnCloseButtonClicked;
			pagePlayableCommonSettleSuccessOptions.PageClosedAction = OnPageClosed;
			UIManager.Open("pagePlayableCommonSettleSuccess", pagePlayableCommonSettleSuccessOptions, OnSuccessPageOpenComplete);
		}
	}

	public void ShowFailSettlePage(int playableId, PlayableFailSettlePageOptions options)
	{
		if (m_State == ESettlePageState.None)
		{
			m_State = ESettlePageState.OpeningFail;
			m_PlayableId = playableId;
			m_FailOptions = options;
			m_ActionTriggered = false;
			PagePlayableCommonSettleFailOptions pagePlayableCommonSettleFailOptions = ClassManager.Get<PagePlayableCommonSettleFailOptions>();
			pagePlayableCommonSettleFailOptions.PlaySettleAudio = options.PlaySettleAudio;
			pagePlayableCommonSettleFailOptions.Style = options.Style;
			pagePlayableCommonSettleFailOptions.ExitAction = OnExitButtonClicked;
			pagePlayableCommonSettleFailOptions.RestartAction = OnRestartButtonClicked;
			pagePlayableCommonSettleFailOptions.PageClosedAction = OnPageClosed;
			UIManager.Open("pagePlayableCommonSettleFail", pagePlayableCommonSettleFailOptions, OnFailPageOpenComplete);
		}
	}

	public void CloseSettlePage(int playableId)
	{
		if (m_State != ESettlePageState.None && m_PlayableId == playableId)
		{
			string currentPageName = GetCurrentPageName();
			m_ActionTriggered = true;
			m_State = (IsSuccessState() ? ESettlePageState.ClosingSuccess : ESettlePageState.ClosingFail);
			UIManager.Close(currentPageName);
		}
	}

	public void Dispose()
	{
		if (m_State != ESettlePageState.None)
		{
			string currentPageName = GetCurrentPageName();
			ClearState();
			UIManager.Close(currentPageName);
		}
	}

	private void OnSuccessPageOpenComplete(bool success)
	{
		if (m_State == ESettlePageState.ClosingSuccess)
		{
			if (success)
			{
				UIManager.Close("pagePlayableCommonSettleSuccess");
			}
			else
			{
				ClearState();
			}
		}
		else if (m_State != ESettlePageState.OpeningSuccess)
		{
			if (success)
			{
				UIManager.Close("pagePlayableCommonSettleSuccess");
			}
		}
		else if (!success)
		{
			CompleteForcedClose();
		}
		else
		{
			m_State = ESettlePageState.ShowingSuccess;
		}
	}

	private void OnFailPageOpenComplete(bool success)
	{
		if (m_State == ESettlePageState.ClosingFail)
		{
			if (success)
			{
				UIManager.Close("pagePlayableCommonSettleFail");
			}
			else
			{
				ClearState();
			}
		}
		else if (m_State != ESettlePageState.OpeningFail)
		{
			if (success)
			{
				UIManager.Close("pagePlayableCommonSettleFail");
			}
		}
		else if (!success)
		{
			CompleteForcedClose();
		}
		else
		{
			m_State = ESettlePageState.ShowingFail;
		}
	}

	private void OnExitButtonClicked()
	{
		CompleteButtonAction(IsSuccessState() ? m_SuccessOptions.ExitAction : m_FailOptions.ExitAction);
	}

	private void OnRestartButtonClicked()
	{
		UnityAction callback = (IsSuccessState() ? (m_SuccessOptions.RestartAction ?? m_SuccessOptions.ExitAction) : (m_FailOptions.RestartAction ?? m_FailOptions.ExitAction));
		CompleteButtonAction(callback);
	}

	private void OnCloseButtonClicked()
	{
		UnityAction unityAction = (IsSuccessState() ? m_SuccessOptions.CloseAction : m_FailOptions.CloseAction);
		if (unityAction == null)
		{
			unityAction = (IsSuccessState() ? m_SuccessOptions.ExitAction : m_FailOptions.ExitAction);
		}
		CompleteButtonAction(unityAction);
	}

	private void CompleteButtonAction(UnityAction callback)
	{
		if (m_State == ESettlePageState.None || m_ActionTriggered)
		{
			return;
		}
		m_ActionTriggered = true;
		string currentPageName = GetCurrentPageName();
		try
		{
			callback?.Invoke();
		}
		finally
		{
			if (m_State != ESettlePageState.None)
			{
				UIManager.Close(currentPageName);
			}
		}
	}

	private void OnPageClosed()
	{
		if (m_State != ESettlePageState.None)
		{
			if (m_ActionTriggered)
			{
				ClearState();
			}
			else
			{
				CompleteForcedClose();
			}
		}
	}

	private void CompleteForcedClose()
	{
		UnityAction forcedCloseCallback = GetForcedCloseCallback();
		ClearState();
		forcedCloseCallback?.Invoke();
	}

	private UnityAction GetForcedCloseCallback()
	{
		if (IsSuccessState())
		{
			return m_SuccessOptions.CloseAction ?? m_SuccessOptions.ExitAction;
		}
		return m_FailOptions.CloseAction ?? m_FailOptions.ExitAction;
	}

	private bool IsSuccessState()
	{
		ESettlePageState state = m_State;
		return state == ESettlePageState.OpeningSuccess || state == ESettlePageState.ShowingSuccess || state == ESettlePageState.ClosingSuccess;
	}

	private string GetCurrentPageName()
	{
		if (!IsSuccessState())
		{
			return "pagePlayableCommonSettleFail";
		}
		return "pagePlayableCommonSettleSuccess";
	}

	private void ClearState()
	{
		m_State = ESettlePageState.None;
		m_PlayableId = 0;
		m_ActionTriggered = false;
		m_SuccessOptions = default;
		m_FailOptions = default;
	}
}
