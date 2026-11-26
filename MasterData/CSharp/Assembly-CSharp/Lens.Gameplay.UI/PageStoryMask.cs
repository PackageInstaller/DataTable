using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework.UI;
using Lens.Gameplay.Story;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageStoryMask")]
public class PageStoryMask : Page
{
	public const string NAME = "pageStoryMask";

	private const string RAYCAST = "raycast";

	private const string BLOCK_COLOR = "blockColor";

	private LImageBinderWrapBool m_raycast;

	private LImageBinderWrapColor m_blockColor;

	private const string BLAK_BLOCK = "blakBlock";

	private const string MASK = "mask";

	private LImage m_blakBlock;

	private CanvasGroup m_mask;

	private const string LoadCompleteTimerName = "PageStoryMask_LoadComplete";

	private const string LockTimeKey = "PageStoryMask_LockTime";

	private PageStoryMaskOptions m_PlayOptions;

	private Tween m_FadeTween;

	private TimerComponent m_TimerComponent;

	private bool m_TimeLocked;

	private Action<bool> m_OnFadeIn;

	private Action<bool> m_OnLoadComplete;

	private Action<bool> m_OnClosed;

	public override void BindComponent()
	{
		base.BindComponent();
		m_blakBlock = bind.GetComponent<LImage>("blakBlock");
		m_mask = bind.GetComponent<CanvasGroup>("mask");
		m_raycast = new LImageBinderWrapBool("raycast", bind);
		m_blockColor = new LImageBinderWrapColor("blockColor", bind);
	}

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (options is PageStoryMaskOptions opt)
		{
			Play(opt);
		}
	}

	public override void OnClose()
	{
		KillAll();
		ReleaseTimeLock();
		if (m_mask != null)
		{
			m_mask.alpha = 0f;
		}
		base.OnClose();
	}

	public void Play(PageStoryMaskOptions opt)
	{
		KillAll();
		m_PlayOptions = opt;
		ApplyTimeLock(opt.isBlockTime);
		if (opt.isWhite)
		{
			m_blockColor.Value = Color.white;
		}
		m_OnFadeIn = opt.onFadeIn;
		m_OnLoadComplete = opt.onLoadComplete;
		m_OnClosed = opt.onClosed;
		float num = opt.coverdTime / 3f;
		m_mask.alpha = (opt.isSkipFadeIn ? 1f : 0f);
		m_FadeTween = m_mask.DOFade(1f, num).SetEase(Ease.Linear);
		m_FadeTween.onComplete = OnFadeInComplete;
		m_TimerComponent.AddTimerOnce("PageStoryMask_LoadComplete", OnLoadCompleteTimer, num * 2f);
	}

	public void FadeOut()
	{
		if (m_PlayOptions == null)
		{
			return;
		}
		float duration = m_PlayOptions.coverdTime / 3f;
		bool completeClose = m_PlayOptions.isCompleteClose;
		KillFadeTween();
		m_FadeTween = m_mask.DOFade(0f, duration).SetEase(Ease.Linear);
		m_FadeTween.onComplete = () =>
		{
			if (completeClose)
			{
				m_blockColor.Value = Color.black;
				UIManager.Close("pageStoryMask");
			}
		};
	}

	private void KillAll()
	{
		KillFadeTween();
		m_TimerComponent?.RemoveTimer("PageStoryMask_LoadComplete");
		Action<bool> onFadeIn = m_OnFadeIn;
		m_OnFadeIn = null;
		SafeInvoke(onFadeIn, isSuccess: false);
		Action<bool> onLoadComplete = m_OnLoadComplete;
		m_OnLoadComplete = null;
		SafeInvoke(onLoadComplete, isSuccess: false);
		Action<bool> onClosed = m_OnClosed;
		m_OnClosed = null;
		SafeInvoke(onClosed, isSuccess: false);
	}

	private void OnFadeInComplete()
	{
		Action<bool> onFadeIn = m_OnFadeIn;
		m_OnFadeIn = null;
		SafeInvoke(onFadeIn, isSuccess: true);
	}

	private void OnLoadCompleteTimer(float deltaTime)
	{
		Action<bool> onLoadComplete = m_OnLoadComplete;
		m_OnLoadComplete = null;
		SafeInvoke(onLoadComplete, isSuccess: true);
	}

	private void ApplyTimeLock(bool block)
	{
		if (block != m_TimeLocked)
		{
			UIManager.uiListenerMiddleware?.ControlTimeLock("PageStoryMask_LockTime", block);
			m_TimeLocked = block;
		}
	}

	private void ReleaseTimeLock()
	{
		if (m_TimeLocked)
		{
			UIManager.uiListenerMiddleware?.ControlTimeLock("PageStoryMask_LockTime", isLock: false);
			m_TimeLocked = false;
		}
	}

	private void KillFadeTween()
	{
		if (m_FadeTween != null)
		{
			if (m_FadeTween.IsActive())
			{
				m_FadeTween.Kill();
			}
			m_FadeTween = null;
		}
	}

	private static void SafeInvoke(Action<bool> cb, bool isSuccess)
	{
		if (cb == null)
		{
			return;
		}
		try
		{
			cb(isSuccess);
		}
		catch (Exception ex)
		{
			StoryLog.LogError(ex.ToString());
		}
	}
}
