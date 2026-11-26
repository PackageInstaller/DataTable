using System;
using System.Collections;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.QTE;

public abstract class QTEPresentationViewBase : MonoBehaviour, IQTEPresentationView
{
	private Coroutine m_CompleteFinishRoutine;

	protected virtual float GetCompleteFinishDelaySeconds()
	{
		return 0.2f;
	}

	public virtual void Init(float initialProgressNormalized, string pcKeyDisplayStr, EInputKeyType keyType)
	{
	}

	public virtual void SetKeyDisplayText(string text)
	{
	}

	public virtual void Tick(float timeRemainingNormalized, float inputProgressNormalized)
	{
	}

	public virtual void SetProgressFillVisible(bool visible)
	{
	}

	public virtual void PlayInputFeedback()
	{
	}

	public abstract void RegisterClick(UnityAction handler);

	public abstract void UnregisterClick(UnityAction handler);

	protected abstract void OnBeginSuccessPresentation();

	protected abstract void OnPresentationCleanup();

	protected virtual void OnBeginTimeoutPresentation()
	{
	}

	protected virtual float GetTimeoutFinishDelaySeconds()
	{
		return 0f;
	}

	public virtual void Cleanup()
	{
		StopSuccessFinishRoutine();
		OnPresentationCleanup();
	}

	public virtual void PlayCompleteEffectThen(Action onFinished)
	{
		if (!Application.isPlaying)
		{
			onFinished?.Invoke();
			return;
		}
		StopSuccessFinishRoutine();
		OnBeginSuccessPresentation();
		m_CompleteFinishRoutine = StartCoroutine(CoDelayedFinish(onFinished));
	}

	public virtual void PlayTimeoutEffectThen(Action onFinished)
	{
		if (!Application.isPlaying)
		{
			onFinished?.Invoke();
			return;
		}
		StopSuccessFinishRoutine();
		OnBeginTimeoutPresentation();
		m_CompleteFinishRoutine = StartCoroutine(CoDelayedFinish(onFinished, GetTimeoutFinishDelaySeconds()));
	}

	protected void StopSuccessFinishRoutine()
	{
		if (m_CompleteFinishRoutine != null)
		{
			StopCoroutine(m_CompleteFinishRoutine);
			m_CompleteFinishRoutine = null;
		}
	}

	private IEnumerator CoDelayedFinish(Action onFinished)
	{
		yield return CoDelayedFinish(onFinished, GetCompleteFinishDelaySeconds());
	}

	private IEnumerator CoDelayedFinish(Action onFinished, float delaySeconds)
	{
		yield return new WaitForSecondsRealtime(Mathf.Max(0f, delaySeconds));
		m_CompleteFinishRoutine = null;
		onFinished?.Invoke();
	}
}
