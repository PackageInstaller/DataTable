using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI.Util;

namespace Lens.Gameplay.UI.BlackMask.Slot;

public class LuaPageMaskSlot : BaseBlackMaskSlot
{
	private const int LuaCallbackInterrupted = 3;

	private int m_StayTimerId = -1;

	private int m_PlayVersion;

	private BlackMaskHandle m_PlayHandle;

	protected override void OnPlay(BlackMaskSpec request, BlackMaskHandle handle)
	{
		CancelStayTimer();
		m_PlayHandle = handle;
		int playVersion = ++m_PlayVersion;
		SlotPlayToken playToken = CapturePlayToken();
		EBlackMaskSource source = request.Source;
		if ((uint)(source - 5) <= 1u)
		{
			PlayViaStoryOpenPageMask(request, playVersion, playToken);
		}
		else
		{
			PlayViaGameUtil(request, playVersion, playToken);
		}
	}

	private bool IsStale(int expectedVersion)
	{
		return expectedVersion != m_PlayVersion;
	}

	private void PlayViaGameUtil(BlackMaskSpec request, int playVersion, SlotPlayToken playToken)
	{
		ELuaBlackMaskType luaMaskType = request.LuaMaskType;
		bool hasFadeIn = luaMaskType == ELuaBlackMaskType.FadeIn;
		bool hasFadeOut = luaMaskType == ELuaBlackMaskType.FadeOut;
		bool notInputLock = !request.BlockInput;
		bool notPauseTime = !request.BlockWorldTime;
		bool isCompleteClose = request.IsCompleteClose;
		if (luaMaskType == ELuaBlackMaskType.FadeInOut)
		{
			LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
			luaOptions.Set("coverdTime", request.Timing.FadeInSeconds);
			luaOptions.Set("fadeIn", val: true);
			luaOptions.Set("fadeOut", val: false);
			luaOptions.Set("isCompleteClose", val: false);
			luaOptions.Set<string, Action<int>>("callback", (int reason) =>
			{
				if (!IsStale(playVersion))
				{
					bool flag = reason != 3;
					SafeInvokeFadeIn(flag);
					if (!flag)
					{
						NotifyClosed(playToken, success: false, "pageMask fadeIn interrupted");
					}
					else
					{
						ScheduleFadeOut(request, playVersion, playToken, notInputLock, notPauseTime);
					}
				}
			});
			GameUtil.OpenMask(luaOptions, notInputLock, notPauseTime);
		}
		else
		{
			LuaUIOptions luaOptions2 = UIManager.luaMiddleware.GetLuaOptions();
			float val = (hasFadeIn ? request.Timing.FadeInSeconds : request.Timing.FadeOutSeconds);
			luaOptions2.Set("coverdTime", val);
			luaOptions2.Set("fadeIn", luaMaskType == ELuaBlackMaskType.FadeIn);
			luaOptions2.Set("fadeOut", luaMaskType == ELuaBlackMaskType.FadeOut);
			luaOptions2.Set("isCompleteClose", isCompleteClose);
			luaOptions2.Set<string, Action<int>>("callback", (int reason) =>
			{
				if (!IsStale(playVersion))
				{
					bool flag = reason != 3;
					if (hasFadeIn)
					{
						SafeInvokeFadeIn(flag);
					}
					if (((!flag | hasFadeOut) || request.AutoClose) | isCompleteClose)
					{
						NotifyClosed(playToken, flag, flag ? "pageMask callback" : "pageMask interrupted");
					}
				}
			});
			GameUtil.OpenMask(luaOptions2, notInputLock, notPauseTime);
		}
		if (!hasFadeIn && luaMaskType != ELuaBlackMaskType.FadeInOut)
		{
			SafeInvokeFadeIn(success: true);
		}
	}

	private void ScheduleFadeOut(BlackMaskSpec request, int playVersion, SlotPlayToken playToken, bool notInputLock, bool notPauseTime)
	{
		float staySeconds = request.Timing.StaySeconds;
		if (staySeconds <= 0f)
		{
			PlayFadeOut(request, playVersion, playToken, notInputLock, notPauseTime);
			return;
		}
		m_StayTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_StayTimerId = -1;
			if (!IsStale(playVersion))
			{
				PlayFadeOut(request, playVersion, playToken, notInputLock, notPauseTime);
			}
		}, staySeconds, "BlackMask.LuaPage.Stay");
	}

	private void PlayFadeOut(BlackMaskSpec request, int playVersion, SlotPlayToken playToken, bool notInputLock, bool notPauseTime)
	{
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("coverdTime", request.Timing.FadeOutSeconds);
		luaOptions.Set("fadeIn", val: false);
		luaOptions.Set("fadeOut", val: true);
		luaOptions.Set("isCompleteClose", val: true);
		luaOptions.Set<string, Action<int>>("callback", (int reason) =>
		{
			if (!IsStale(playVersion))
			{
				bool flag = reason != 3;
				NotifyClosed(playToken, flag, flag ? "pageMask callback" : "pageMask interrupted");
			}
		});
		GameUtil.OpenMask(luaOptions, notInputLock, notPauseTime);
	}

	private void PlayViaStoryOpenPageMask(BlackMaskSpec request, int playVersion, SlotPlayToken playToken)
	{
		if (request.Timing.FadeInSeconds == 0f)
		{
			NotifyClosed(playToken, success: true, "pageMask callback");
			return;
		}
		StoryPageMaskParam storyPageMaskParam = new StoryPageMaskParam
		{
			isNewStory = request.IsNewStory,
			isDDialog = request.IsDDialog,
			coverdTime = request.Timing.FadeInSeconds + request.Timing.StaySeconds + request.Timing.FadeOutSeconds,
			fadeIn = (request.Timing.FadeInSeconds > 0f),
			fadeOut = (request.Timing.FadeOutSeconds > 0f),
			isCompleteClose = request.IsCompleteClose,
			isChangeColor = request.IsChangeColor,
			isPageMaskElapse = request.IsPageMaskElapse,
			fadeInCallBack = (int reason) =>
			{
				if (!IsStale(playVersion))
				{
					SafeInvokeFadeIn(success: true);
				}
			},
			loadCompleteCallBack = (int reason) =>
			{
				if (!IsStale(playVersion))
				{
					SafeInvokeLoadComplete(success: true);
				}
			},
			callback = (int reason) =>
			{
				if (!IsStale(playVersion))
				{
					NotifyClosed(playToken, success: true, "pageMask callback");
				}
			}
		};
		if (UIManager.GetPage("pageMask") is LuaPage luaPage)
		{
			luaPage.scriptObject.DoAction("killAll");
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.Set("raycast", val: true);
		luaOptions.Set("coverdTime", storyPageMaskParam.coverdTime);
		luaOptions.Set("fadeOut", storyPageMaskParam.fadeOut);
		luaOptions.Set("fadeIn", storyPageMaskParam.fadeIn);
		luaOptions.Set("isNewStory", storyPageMaskParam.isNewStory);
		luaOptions.Set("isDDialog", storyPageMaskParam.isDDialog);
		luaOptions.Set("isCompleteClose", storyPageMaskParam.isCompleteClose);
		luaOptions.Set("isChangeColor", storyPageMaskParam.isChangeColor);
		if (storyPageMaskParam.fadeInCallBack != null)
		{
			luaOptions.Set("fadeInCallBack", storyPageMaskParam.fadeInCallBack);
		}
		if (storyPageMaskParam.loadCompleteCallBack != null)
		{
			luaOptions.Set("loadCompleteCallBack", storyPageMaskParam.loadCompleteCallBack);
		}
		if (storyPageMaskParam.callback != null)
		{
			luaOptions.Set("callback", storyPageMaskParam.callback);
		}
		GameUtil.OpenMask(luaOptions);
		if (storyPageMaskParam.isPageMaskElapse)
		{
			UIManager.uiListenerMiddleware.ControlTimeLock("pageMask", isLock: false);
		}
	}

	protected override void OnClose(BlackMaskTiming timing, string reason)
	{
		CancelStayTimer();
		SlotPlayToken playToken = CapturePlayToken();
		EBlackMaskSource? eBlackMaskSource = m_PlayHandle?.Source;
		if (eBlackMaskSource.HasValue)
		{
			EBlackMaskSource valueOrDefault = eBlackMaskSource.GetValueOrDefault();
			if ((uint)(valueOrDefault - 5) <= 1u)
			{
				WorldAdapter.StoryFadeOutPageMask();
				return;
			}
		}
		SafeInvokeFadeIn(success: false);
		m_PlayVersion++;
		if (UIManager.GetPage("pageMask") is LuaPage luaPage)
		{
			luaPage.scriptObject.DoAction("killAll");
		}
		NotifyClosed(playToken, success: true, reason ?? "pageMask closed");
	}

	protected override void OnForceClose(string reason)
	{
		CancelStayTimer();
		m_PlayVersion++;
		if (UIManager.GetPage("pageMask") is LuaPage { scriptObject: { } scriptObject })
		{
			scriptObject.DoAction("killAll");
		}
		if (UIManager.IsPageShowed("pageMask"))
		{
			UIManager.Close("pageMask");
		}
	}

	private void CancelStayTimer()
	{
		if (m_StayTimerId != -1)
		{
			TimerMgr.instance.Stop(m_StayTimerId);
			m_StayTimerId = -1;
		}
	}

	protected override void OnSuspend(string reason)
	{
	}

	protected override void OnResume()
	{
	}
}
