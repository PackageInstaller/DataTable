using System;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("PageBlackMask")]
public class PageUnifiedMask : Page, IUpdateSystem
{
	public const string Name = "PageBlackMask";

	private PageUnifiedMaskData m_Data;

	private CanvasGroup m_CanvasGroup;

	private RectTransform m_KiboLoading;

	private LImage m_BlackBlock;

	private Tween m_FadeTween;

	private bool m_IsFadingOut;

	private bool m_FadeInCompleteTriggered;

	private float m_OwnerElapsedTime;

	private float m_StayTimer;

	private bool m_StayStarted;

	private float m_LoadCompleteTimer;

	private bool m_LoadCompleteTriggered;

	private double m_TimeoutDeadline;

	private bool m_TimeoutTriggered;

	private Action m_OnCloseCompleted;

	public override void Created()
	{
		m_BlackBlock = bind.GetComponent<LImage>("blakBlock");
		m_CanvasGroup = bind.GetComponent<CanvasGroup>("mask");
		m_BlackBlock.raycastTarget = true;
		m_CanvasGroup.blocksRaycasts = true;
		m_KiboLoading = bind.GetComponent<RectTransform>("pre_CutIn_Kibo");
	}

	public override void OnOpen()
	{
		if (options is PageUnifiedMaskData data)
		{
			m_Data = data;
			ApplyOwnerData();
		}
	}

	public void TryShowDebugSource(EBlackMaskSource source)
	{
	}

	public bool CanHandoffCovered()
	{
		if (m_Data != null && m_CanvasGroup != null && !m_IsFadingOut)
		{
			return m_CanvasGroup.alpha >= 0.999f;
		}
		return false;
	}

	public bool ApplyCovered(PageUnifiedMaskData data)
	{
		if (data == null || !CanHandoffCovered())
		{
			return false;
		}
		m_Data.CopyFrom(data);
		ResetOwnerState();
		ApplyOwnerVisual();
		EnterCoveredState();
		return true;
	}

	public bool PreemptFromCurrentVisual(PageUnifiedMaskData data)
	{
		if (m_Data == null || data == null || m_CanvasGroup == null)
		{
			return false;
		}
		float num = Mathf.Clamp01(m_CanvasGroup.alpha);
		m_Data.CopyFrom(data);
		ResetOwnerState();
		ApplyOwnerVisual();
		if (m_Data.isSkipFadeIn || num >= 0.999f || m_Data.fadeInTime <= 0f)
		{
			EnterCoveredState();
			return true;
		}
		float duration = m_Data.fadeInTime * (1f - num);
		StartFadeInFrom(num, duration);
		return true;
	}

	public void DetachOwnerCallbacks()
	{
		if (m_Data != null)
		{
			m_Data.onFadeInComplete = null;
			m_Data.onLoadComplete = null;
			m_Data.onClosed = null;
			m_Data.onStayComplete = null;
			m_Data.onTimeout = null;
		}
	}

	internal void SetCloseCompletedCallback(Action callback)
	{
		m_OnCloseCompleted = callback;
	}

	private void ApplyOwnerData()
	{
		ResetOwnerState();
		ApplyOwnerVisual();
		if (m_Data.isSkipFadeIn || m_Data.fadeInTime <= 0f)
		{
			EnterCoveredState();
		}
		else
		{
			StartFadeInFrom(0f, m_Data.fadeInTime);
		}
	}

	private void EnterCoveredState()
	{
		m_CanvasGroup.alpha = 1f;
		if (!m_Data.isSkipFadeIn || m_Data.skipFadeInCallbackDelaySeconds <= 0f)
		{
			OnFadeInDone();
		}
	}

	private void ResetOwnerState()
	{
		KillFadeTween();
		m_IsFadingOut = false;
		m_FadeInCompleteTriggered = false;
		m_StayStarted = false;
		m_LoadCompleteTriggered = false;
		m_OwnerElapsedTime = 0f;
		m_StayTimer = 0f;
		m_LoadCompleteTimer = 0f;
		m_TimeoutTriggered = false;
		m_TimeoutDeadline = ((m_Data.timeoutSeconds > 0f) ? (Time.realtimeSinceStartupAsDouble + (double)m_Data.timeoutSeconds) : double.PositiveInfinity);
	}

	private void ApplyOwnerVisual()
	{
		m_BlackBlock.color = (m_Data.isWhite ? Color.white : Color.black);
		m_KiboLoading.gameObject.SetActive(!m_Data.hideKiboLoading);
		TryShowDebugSource(m_Data.blackMaskSource);
	}

	public override void OnClose()
	{
		KillFadeTween();
		Action<bool> action = m_Data?.onClosed;
		Action onCloseCompleted = m_OnCloseCompleted;
		m_OnCloseCompleted = null;
		if (m_Data != null)
		{
			m_Data.onClosed = null;
			m_Data.onFadeInComplete = null;
			m_Data.onLoadComplete = null;
			m_Data.onStayComplete = null;
			m_Data.onTimeout = null;
		}
		try
		{
			action?.Invoke(obj: true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		try
		{
			onCloseCompleted?.Invoke();
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
		}
		OnCloseCallback();
	}

	public void OnUpdate(float time)
	{
		if (m_Data == null)
		{
			return;
		}
		if (!m_TimeoutTriggered && Time.realtimeSinceStartupAsDouble >= m_TimeoutDeadline)
		{
			m_TimeoutTriggered = true;
			Action onTimeout = m_Data.onTimeout;
			m_Data.onTimeout = null;
			try
			{
				onTimeout?.Invoke();
				return;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return;
			}
		}
		m_OwnerElapsedTime += time;
		if (!m_FadeInCompleteTriggered && m_Data.isSkipFadeIn && m_Data.skipFadeInCallbackDelaySeconds > 0f && m_OwnerElapsedTime >= m_Data.skipFadeInCallbackDelaySeconds)
		{
			OnFadeInDone();
		}
		if (!m_LoadCompleteTriggered && m_Data.loadCompleteDelaySeconds > 0f)
		{
			if (m_OwnerElapsedTime >= m_Data.loadCompleteDelaySeconds)
			{
				m_LoadCompleteTriggered = true;
				InvokeLoadComplete();
			}
		}
		else if (!m_LoadCompleteTriggered && m_StayStarted && m_Data.stayTime > 0f)
		{
			m_LoadCompleteTimer += time;
			if (m_LoadCompleteTimer >= m_Data.stayTime * 0.5f)
			{
				m_LoadCompleteTriggered = true;
				InvokeLoadComplete();
			}
		}
		if (!m_StayStarted || !m_Data.isAuto)
		{
			return;
		}
		m_StayTimer += time;
		if (!(m_StayTimer >= m_Data.stayTime))
		{
			return;
		}
		m_StayStarted = false;
		Action onStayComplete = m_Data.onStayComplete;
		m_Data.onStayComplete = null;
		try
		{
			onStayComplete?.Invoke();
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
		}
	}

	public void FadeOutAndClose(float duration)
	{
		if (!m_IsFadingOut)
		{
			if (!m_LoadCompleteTriggered)
			{
				m_LoadCompleteTriggered = true;
				InvokeLoadComplete();
			}
			if (duration <= 0f)
			{
				UIManager.Close<PageUnifiedMask>();
			}
			else
			{
				StartFadeOut(duration);
			}
		}
	}

	private void StartFadeInFrom(float currentAlpha, float duration)
	{
		if (!(m_CanvasGroup == null))
		{
			KillFadeTween();
			m_CanvasGroup.alpha = currentAlpha;
			m_FadeTween = m_CanvasGroup.DOFade(1f, duration).SetEase(Ease.Linear);
			Tween fadeTween = m_FadeTween;
			fadeTween.onComplete = (TweenCallback)Delegate.Combine(fadeTween.onComplete, new TweenCallback(OnFadeInDone));
		}
	}

	private void OnFadeInDone()
	{
		if (m_FadeInCompleteTriggered)
		{
			return;
		}
		m_FadeInCompleteTriggered = true;
		m_StayStarted = true;
		m_StayTimer = 0f;
		m_LoadCompleteTimer = 0f;
		Action<bool> action = m_Data?.onFadeInComplete;
		if (m_Data != null)
		{
			m_Data.onFadeInComplete = null;
		}
		try
		{
			action?.Invoke(obj: true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private void StartFadeOut(float duration)
	{
		if (!(m_CanvasGroup == null))
		{
			KillFadeTween();
			m_IsFadingOut = true;
			m_FadeTween = m_CanvasGroup.DOFade(0f, duration).SetEase(Ease.Linear);
			Tween fadeTween = m_FadeTween;
			fadeTween.onComplete = (TweenCallback)Delegate.Combine(fadeTween.onComplete, new TweenCallback(ClosePage));
		}
	}

	private void ClosePage()
	{
		UIManager.Close<PageUnifiedMask>();
	}

	private void KillFadeTween()
	{
		if (m_FadeTween != null && m_FadeTween.IsActive())
		{
			m_FadeTween.Kill();
		}
		m_FadeTween = null;
	}

	private void InvokeLoadComplete()
	{
		Action<bool> action = m_Data?.onLoadComplete;
		if (m_Data != null)
		{
			m_Data.onLoadComplete = null;
		}
		try
		{
			action?.Invoke(obj: true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}
}
