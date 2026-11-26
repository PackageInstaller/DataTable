using System;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("taskPageMask")]
public class PageTaskMask : Page, IUpdateSystem
{
	public const string Name = "taskPageMask";

	private float m_StayTime;

	private PageTaskMaskData m_UIData;

	private CanvasGroup m_CanvasGroup;

	private LImage m_BlackBlock;

	private RectTransform m_KiboLoading;

	private bool m_IsFadingOut;

	private Tween m_FadeTween;

	public override void Created()
	{
		m_BlackBlock = bind.GetComponent<LImage>("blakBlock");
		m_CanvasGroup = bind.GetComponent<CanvasGroup>("mask");
		m_KiboLoading = bind.GetComponent<RectTransform>("pre_CutIn_Kibo");
	}

	public override void OnOpen()
	{
		if (options is PageTaskMaskData uIData)
		{
			m_UIData = uIData;
			m_IsFadingOut = false;
			m_BlackBlock.color = (m_UIData.isWhite ? Color.white : Color.black);
			m_KiboLoading.gameObject.SetActive(!m_UIData.hideKiboLoading);
			if (m_UIData.fadeInTime > 0f)
			{
				StartFadeIn(m_UIData.fadeInTime);
			}
			else
			{
				m_CanvasGroup.alpha = 1f;
				OnFadeInComplete();
			}
			if (m_UIData.isAuto)
			{
				m_StayTime = m_UIData.stayTime + m_UIData.fadeInTime;
			}
			if (m_UIData.disableInput)
			{
				InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Task);
			}
		}
	}

	public override void OnClose()
	{
		KillFadeTween();
		if (m_UIData != null && m_UIData.disableInput)
		{
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Task);
		}
		Action<bool> action = m_UIData?.onClosed;
		if (m_UIData != null)
		{
			m_UIData.onClosed = null;
		}
		try
		{
			action?.Invoke(obj: true);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		OnCloseCallback();
	}

	public void OnUpdate(float time)
	{
		if (m_UIData != null && m_UIData.isAuto && m_StayTime > 0f)
		{
			m_StayTime -= time;
			if (m_StayTime <= 0f)
			{
				m_StayTime = 0f;
				StartFadeOut(m_UIData.fadeOutTime);
			}
		}
	}

	public void FadeOutAndClose(float duration)
	{
		if (!m_IsFadingOut)
		{
			if (duration <= 0f)
			{
				UIManager.Close<PageTaskMask>();
			}
			else
			{
				StartFadeOut(duration);
			}
		}
	}

	private void StartFadeIn(float duration)
	{
		if (!(m_CanvasGroup == null))
		{
			KillFadeTween();
			m_CanvasGroup.alpha = 0f;
			m_FadeTween = m_CanvasGroup.DOFade(1f, duration);
			m_FadeTween.SetEase(Ease.Linear);
			Tween fadeTween = m_FadeTween;
			fadeTween.onComplete = (TweenCallback)Delegate.Combine(fadeTween.onComplete, new TweenCallback(OnFadeInComplete));
		}
	}

	private void OnFadeInComplete()
	{
		Action<bool> action = m_UIData?.onFadeInComplete;
		if (m_UIData != null)
		{
			m_UIData.onFadeInComplete = null;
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
			m_FadeTween = m_CanvasGroup.DOFade(0f, duration);
			m_FadeTween.SetEase(Ease.Linear);
			Tween fadeTween = m_FadeTween;
			fadeTween.onComplete = (TweenCallback)Delegate.Combine(fadeTween.onComplete, new TweenCallback(AutoClose));
		}
	}

	private void KillFadeTween()
	{
		if (m_FadeTween != null && m_FadeTween.IsActive())
		{
			m_FadeTween.Kill();
		}
		m_FadeTween = null;
	}

	private void AutoClose()
	{
		UIManager.Close<PageTaskMask>();
	}
}
