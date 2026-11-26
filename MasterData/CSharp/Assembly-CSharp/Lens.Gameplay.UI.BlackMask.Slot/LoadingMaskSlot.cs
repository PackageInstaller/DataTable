using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI.BlackMask.Slot;

public class LoadingMaskSlot : BaseBlackMaskSlot
{
	private const string ModeBlackShow = "blackShow";

	private const string ModeWhiteShow = "whiteShow";

	private int m_FadeInTimerId = -1;

	private int m_FadeOutTimerId = -1;

	private readonly Action m_ShowCallback;

	private readonly OnTimer m_FadeInTimerCallback;

	private readonly OnTimer m_FadeOutTimerCallback;

	private SlotPlayToken m_FadeInPlayToken;

	private SlotPlayToken m_FadeOutPlayToken;

	private float m_PendingFadeInSeconds;

	private string m_FadeOutReason;

	private bool m_IsWaitingForShow;

	protected override bool NotifyFadeInImmediatelyWhenSkipped => false;

	public LoadingMaskSlot()
	{
		m_ShowCallback = OnLoadingShown;
		m_FadeInTimerCallback = OnFadeInTimer;
		m_FadeOutTimerCallback = OnFadeOutTimer;
	}

	protected override void OnPlay(BlackMaskSpec request, BlackMaskHandle handle)
	{
		CancelFadeInTimer();
		CancelFadeOutTimer();
		m_FadeInPlayToken = CapturePlayToken();
		m_PendingFadeInSeconds = request.Timing.FadeInSeconds;
		m_IsWaitingForShow = true;
		LuaTable loadingManager = LuaShitManager.LoadingManager;
		if (loadingManager == null)
		{
			m_IsWaitingForShow = false;
			NotifyClosed(m_FadeInPlayToken, success: false, "LoadingManager is null");
			return;
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("fadeInTime", request.Timing.FadeInSeconds);
		luaOptions.Set("fadeOutTime", request.Timing.FadeOutSeconds);
		luaOptions.Set("isContinuous", val: false);
		luaOptions.Set("showCallback", m_ShowCallback);
		switch (request.LoadingMode)
		{
		case ELoadingMaskMode.SaveFormation:
			loadingManager.DoAction("openSaveFormationLoading", luaOptions.table);
			break;
		case ELoadingMaskMode.BlackShow:
		case ELoadingMaskMode.WhiteShow:
			luaOptions.Set("mode", (request.LoadingMode == ELoadingMaskMode.WhiteShow) ? "whiteShow" : "blackShow");
			loadingManager.DoAction("openLoading", luaOptions.table);
			break;
		}
	}

	protected override void OnClose(BlackMaskTiming timing, string reason)
	{
		if (m_FadeOutTimerId == -1)
		{
			CancelFadeInTimer();
			m_FadeOutPlayToken = CapturePlayToken();
			m_FadeOutReason = reason;
			LuaTable loadingManager = LuaShitManager.LoadingManager;
			if (loadingManager != null)
			{
				loadingManager.DoAction("closeLoading");
			}
			float fadeOutSeconds = timing.FadeOutSeconds;
			if (fadeOutSeconds > 0f)
			{
				m_FadeOutTimerId = TimerMgr.instance.Once(m_FadeOutTimerCallback, fadeOutSeconds, "BlackMask.Loading.FadeOut");
				return;
			}
			SlotPlayToken fadeOutPlayToken = m_FadeOutPlayToken;
			string reason2 = m_FadeOutReason ?? "LoadingMask closed";
			m_FadeOutReason = null;
			NotifyClosed(fadeOutPlayToken, success: true, reason2);
		}
	}

	protected override void OnForceClose(string reason)
	{
		CancelFadeInTimer();
		CancelFadeOutTimer();
		LuaTable loadingManager = LuaShitManager.LoadingManager;
		if (loadingManager != null)
		{
			loadingManager.DoAction("shotDownLoading");
		}
	}

	private void OnLoadingShown()
	{
		if (m_IsWaitingForShow && IsCurrent(m_FadeInPlayToken))
		{
			m_IsWaitingForShow = false;
			if (m_PendingFadeInSeconds > 0f)
			{
				m_FadeInTimerId = TimerMgr.instance.Once(m_FadeInTimerCallback, m_PendingFadeInSeconds, "BlackMask.Loading.FadeIn");
			}
			else
			{
				SafeInvokeFadeIn(success: true);
			}
		}
	}

	private void OnFadeInTimer(float deltaTime)
	{
		m_FadeInTimerId = -1;
		if (IsCurrent(m_FadeInPlayToken))
		{
			SafeInvokeFadeIn(success: true);
		}
	}

	private void OnFadeOutTimer(float deltaTime)
	{
		m_FadeOutTimerId = -1;
		SlotPlayToken fadeOutPlayToken = m_FadeOutPlayToken;
		if (IsCurrent(fadeOutPlayToken))
		{
			string reason = m_FadeOutReason ?? "LoadingMask fade out end";
			m_FadeOutReason = null;
			NotifyClosed(fadeOutPlayToken, success: true, reason);
		}
	}

	private void CancelFadeInTimer()
	{
		m_IsWaitingForShow = false;
		if (m_FadeInTimerId != -1)
		{
			TimerMgr.instance.Stop(m_FadeInTimerId);
			m_FadeInTimerId = -1;
		}
	}

	private void CancelFadeOutTimer()
	{
		if (m_FadeOutTimerId != -1)
		{
			TimerMgr.instance.Stop(m_FadeOutTimerId);
			m_FadeOutTimerId = -1;
		}
		m_FadeOutReason = null;
	}

	protected override void OnSuspend(string reason)
	{
	}

	protected override void OnResume()
	{
	}
}
