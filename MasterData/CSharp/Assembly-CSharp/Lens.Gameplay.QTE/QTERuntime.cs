using System;
using UnityEngine;

namespace Lens.Gameplay.QTE;

public sealed class QTERuntime
{
	private readonly QTEInteractiveTimer m_Timer = new QTEInteractiveTimer();

	private QTERunContext m_Context;

	private IQTEModeHandler m_ModeHandler;

	private bool m_Started;

	private bool m_HasSucceeded;

	private bool m_HasFailed;

	private bool m_WaitingForPresentation;

	private bool m_ResultDispatched;

	private float m_LastTimeRemainingNormalized = 1f;

	public bool isStarted => m_Started;

	public bool hasSucceeded => m_HasSucceeded;

	public bool hasFailed => m_HasFailed;

	public bool isWaitingForPresentation => m_WaitingForPresentation;

	public void Start(QTERunContext context)
	{
		Stop(QTEStopReason.Cancelled);
		m_Context = context;
		if (m_Context != null && m_Context.config != null && m_Context.presentation != null)
		{
			IQTEModeHandler modeHandler;
			if (m_Context.config.operationMode != QTERuntimeOperationMode.RapidTap)
			{
				IQTEModeHandler iQTEModeHandler = new SingleTapHandler();
				modeHandler = iQTEModeHandler;
			}
			else
			{
				IQTEModeHandler iQTEModeHandler = new RapidTapHandler();
				modeHandler = iQTEModeHandler;
			}
			m_ModeHandler = modeHandler;
			m_ModeHandler.OnStart(m_Context.config);
			m_Timer.Reset();
			m_HasSucceeded = false;
			m_HasFailed = false;
			m_WaitingForPresentation = false;
			m_ResultDispatched = false;
			m_LastTimeRemainingNormalized = 1f;
			if (m_Context.qteRoot != null)
			{
				m_Context.qteRoot.gameObject.SetActive(value: true);
			}
			string text = m_Context.inputService?.GetDisplayName();
			string pcKeyDisplayStr = (string.IsNullOrEmpty(text) ? "F" : text.Split('|')[0].Trim());
			m_Context.presentation.Init(m_ModeHandler.InitialBarFill, pcKeyDisplayStr, m_Context.inputService.GetKeyType());
			m_Context.presentation.SetProgressFillVisible(m_Context.config.showProgressFill);
			m_Context.presentation.RegisterClick(OnPresentationClicked);
			m_Context.inputService?.Start(OnInputPressed);
			m_Started = true;
		}
	}

	public void Tick(float realDelta)
	{
		if (!m_Started || m_Context == null || m_ModeHandler == null)
		{
			return;
		}
		float realDelta2 = m_Timer.Tick(Mathf.Max(0f, realDelta), m_Context.qteRoot);
		SamplePositionClip();
		if (!m_HasSucceeded && !m_HasFailed && !m_WaitingForPresentation)
		{
			float num = Mathf.Max(0f, m_Context.duration);
			float num2 = (m_LastTimeRemainingNormalized = ((num > 0f) ? Mathf.Clamp01(1f - m_Timer.ElapsedTime / num) : 1f));
			if (num2 <= 0f)
			{
				CompleteAsFailure(m_Context.config.dispatchResultBeforePresentation);
				return;
			}
			float inputProgressNormalized = m_ModeHandler.OnTick(realDelta2, num2);
			m_Context.presentation.Tick(num2, inputProgressNormalized);
		}
	}

	public void CompleteAsFailure(bool dispatchBeforePresentation)
	{
		if (m_Started && !m_HasSucceeded && !m_HasFailed)
		{
			m_HasFailed = true;
			m_WaitingForPresentation = true;
			m_Context.audioService?.PlayFailed();
			StopInputBindings();
			if (dispatchBeforePresentation)
			{
				DispatchResult(QTEResult.Failure);
			}
			if (m_Context.presentation != null)
			{
				m_Context.presentation.PlayTimeoutEffectThen(FinishFailure);
			}
			else
			{
				FinishFailure();
			}
		}
	}

	public void MarkSucceededFromGroup()
	{
		if (m_Started && !m_HasFailed)
		{
			m_HasSucceeded = true;
			StopInputBindings();
		}
	}

	public void Stop(QTEStopReason reason)
	{
		if (m_Started || m_Context != null)
		{
			StopInputBindings();
			CleanupPresentation();
			if (!m_ResultDispatched && reason == QTEStopReason.ClipEnd && !m_HasSucceeded && !m_HasFailed)
			{
				DispatchResult(QTEResult.Cancelled);
			}
			ResetState();
		}
	}

	private void OnInputPressed()
	{
		TriggerInput();
	}

	private void OnPresentationClicked()
	{
		TriggerInput();
	}

	private void TriggerInput()
	{
		if (!m_Started || m_HasSucceeded || m_HasFailed || m_WaitingForPresentation)
		{
			return;
		}
		m_Context.audioService?.PlayClick(m_Context.config.operationMode);
		m_Context.presentation?.PlayInputFeedback();
		if (!m_ModeHandler.OnInput())
		{
			m_Context.presentation?.Tick(m_LastTimeRemainingNormalized, m_ModeHandler.CurrentBarFill);
			return;
		}
		m_HasSucceeded = true;
		m_WaitingForPresentation = true;
		m_Context.OnImmediateSuccess?.Invoke();
		m_Context.audioService?.PlaySuccess();
		StopInputBindings();
		if (m_Context.config.dispatchResultBeforePresentation)
		{
			DispatchResult(QTEResult.Success);
		}
		m_Context.presentation?.PlayCompleteEffectThen(FinishSuccess);
	}

	private void FinishSuccess()
	{
		m_WaitingForPresentation = false;
		CleanupPresentation();
		DispatchResult(QTEResult.Success);
		NotifyPresentationFinished();
		ResetState();
	}

	private void FinishFailure()
	{
		m_WaitingForPresentation = false;
		CleanupPresentation();
		DispatchResult(QTEResult.Failure);
		NotifyPresentationFinished();
		ResetState();
	}

	private void NotifyPresentationFinished()
	{
		Action action = m_Context?.OnPresentationFinished;
		if (m_Context != null)
		{
			m_Context.OnPresentationFinished = null;
		}
		action?.Invoke();
	}

	private void DispatchResult(QTEResult result)
	{
		if (!m_ResultDispatched)
		{
			m_ResultDispatched = true;
			m_Context?.resultSink?.OnQTEResult(result);
		}
	}

	private void StopInputBindings()
	{
		if (m_Context != null)
		{
			m_Context.inputService?.Stop();
			m_Context.presentation?.UnregisterClick(OnPresentationClicked);
		}
	}

	private void CleanupPresentation()
	{
		if (m_Context != null)
		{
			m_Context.presentation?.Cleanup();
			if (m_Context.qteRoot != null)
			{
				m_Context.qteRoot.gameObject.SetActive(value: false);
			}
		}
	}

	private void SamplePositionClip()
	{
		QTERuntimeConfig qTERuntimeConfig = m_Context?.config;
		RectTransform rectTransform = m_Context?.qteRoot;
		if (qTERuntimeConfig != null && !(rectTransform == null) && !(qTERuntimeConfig.positionClip == null) && !(qTERuntimeConfig.positionClip.length <= 0f))
		{
			float time = Mathf.Min(m_Timer.VisualElapsedTime, qTERuntimeConfig.positionClip.length);
			qTERuntimeConfig.positionClip.SampleAnimation(rectTransform.gameObject, time);
		}
	}

	private void ResetState()
	{
		if (m_Context != null)
		{
			m_Context.OnImmediateSuccess = null;
		}
		m_Context = null;
		m_ModeHandler = null;
		m_Started = false;
		m_HasSucceeded = false;
		m_HasFailed = false;
		m_WaitingForPresentation = false;
		m_ResultDispatched = false;
		m_LastTimeRemainingNormalized = 1f;
		m_Timer.Reset();
	}
}
