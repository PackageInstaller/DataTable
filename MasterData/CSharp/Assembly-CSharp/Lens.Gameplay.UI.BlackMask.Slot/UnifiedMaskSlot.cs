using System;
using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI.BlackMask.Slot;

public class UnifiedMaskSlot : BaseBlackMaskSlot
{
	private readonly Action<bool> m_PageOpenCompletedCallback;

	private readonly Action m_PageCleanupCompletedCallback;

	private bool m_IsPageOpening;

	private bool m_IsPageCleanupPending;

	private bool m_CloseWhenOpenCompleted;

	private bool m_ForceCloseWhenOpenCompleted;

	private float m_CloseFadeOutSeconds;

	private PageUnifiedMaskData m_OpeningData;

	private SlotPlayToken m_OpeningPlayToken;

	private PageUnifiedMaskData m_PendingOwnerData;

	private SlotPlayToken m_PendingOwnerPlayToken;

	private bool m_HasFailedOpen;

	private SlotPlayToken m_FailedOpenPlayToken;

	private bool m_HasDeferredClose;

	private SlotPlayToken m_DeferredClosePlayToken;

	private bool m_DeferredCloseSuccess;

	private string m_DeferredCloseReason;

	public override bool SupportsHandoff => true;

	public override bool SupportsVisualPreempt => true;

	protected override bool NotifyFadeInImmediatelyWhenSkipped => false;

	public UnifiedMaskSlot()
	{
		m_PageOpenCompletedCallback = OnPageOpenComplete;
		m_PageCleanupCompletedCallback = OnPageCleanupCompleted;
	}

	public override bool CanHandoffCovered(BlackMaskSpec nextSpec)
	{
		if (m_IsPageOpening || m_IsPageCleanupPending)
		{
			return false;
		}
		if (UIManager.GetPage("PageBlackMask") is PageUnifiedMask pageUnifiedMask)
		{
			return pageUnifiedMask.CanHandoffCovered();
		}
		return false;
	}

	protected override void OnPlay(BlackMaskSpec spec, BlackMaskHandle handle)
	{
		SlotPlayToken playToken = CapturePlayToken();
		PageUnifiedMaskData pageUnifiedMaskData = CreatePageData(spec, playToken);
		if (m_IsPageOpening || m_IsPageCleanupPending)
		{
			SetPendingOwner(pageUnifiedMaskData, playToken);
		}
		else if (UIManager.GetPage("PageBlackMask") is PageUnifiedMask pageUnifiedMask)
		{
			bool flag = pageUnifiedMask.PreemptFromCurrentVisual(pageUnifiedMaskData);
			ClassManager.Free(pageUnifiedMaskData);
			if (!flag)
			{
				NotifyClosed(playToken, success: false, "PageUnifiedMask could not accept owner");
			}
		}
		else
		{
			OpenPage(pageUnifiedMaskData, playToken);
		}
	}

	protected override bool OnHandoffCovered(BlackMaskSpec spec, BlackMaskHandle oldHandle, BlackMaskHandle newHandle)
	{
		if (m_IsPageOpening || m_IsPageCleanupPending)
		{
			return false;
		}
		if (!(UIManager.GetPage("PageBlackMask") is PageUnifiedMask pageUnifiedMask))
		{
			return false;
		}
		SlotPlayToken playToken = CapturePlayToken();
		PageUnifiedMaskData pageUnifiedMaskData = CreatePageData(spec, playToken);
		bool result = pageUnifiedMask.ApplyCovered(pageUnifiedMaskData);
		ClassManager.Free(pageUnifiedMaskData);
		return result;
	}

	protected override bool OnPreemptFromCurrentVisual(BlackMaskSpec spec, BlackMaskHandle oldHandle, BlackMaskHandle newHandle)
	{
		SlotPlayToken playToken = CapturePlayToken();
		PageUnifiedMaskData pageUnifiedMaskData = CreatePageData(spec, playToken);
		if (m_IsPageOpening || m_IsPageCleanupPending)
		{
			SetPendingOwner(pageUnifiedMaskData, playToken);
			return true;
		}
		if (UIManager.GetPage("PageBlackMask") is PageUnifiedMask pageUnifiedMask)
		{
			bool result = pageUnifiedMask.PreemptFromCurrentVisual(pageUnifiedMaskData);
			ClassManager.Free(pageUnifiedMaskData);
			return result;
		}
		OpenPage(pageUnifiedMaskData, playToken);
		return true;
	}

	protected override void OnClose(BlackMaskTiming timing, string reason)
	{
		SlotPlayToken playToken = CapturePlayToken();
		if (m_IsPageOpening)
		{
			ReleasePendingOwner();
			m_CloseWhenOpenCompleted = true;
			m_CloseFadeOutSeconds = timing.FadeOutSeconds;
			SetDeferredClose(playToken, success: true, reason);
		}
		else if (m_IsPageCleanupPending)
		{
			ReleasePendingOwner();
			SetDeferredClose(playToken, success: true, reason);
		}
		else if (!(UIManager.GetPage("PageBlackMask") is PageUnifiedMask pageUnifiedMask))
		{
			NotifyClosed(playToken, success: true, reason);
		}
		else
		{
			pageUnifiedMask.FadeOutAndClose(timing.FadeOutSeconds);
		}
	}

	protected override void OnForceClose(string reason)
	{
		ReleasePendingOwner();
		ClearDeferredClose();
		ClearFailedOpen();
		if (m_IsPageOpening)
		{
			m_CloseWhenOpenCompleted = true;
			m_ForceCloseWhenOpenCompleted = true;
			m_CloseFadeOutSeconds = 0f;
		}
		else if (m_IsPageCleanupPending)
		{
			m_ForceCloseWhenOpenCompleted = true;
		}
		else if (UIManager.GetPage("PageBlackMask") is PageUnifiedMask page)
		{
			BeginPageCleanup(page, 0f);
		}
	}

	private void OpenPage(PageUnifiedMaskData data, SlotPlayToken playToken)
	{
		ResetOpenCompletionRequests();
		ClearDeferredClose();
		ClearFailedOpen();
		m_IsPageOpening = true;
		m_OpeningData = data;
		m_OpeningPlayToken = playToken;
		UIManager.Open<PageUnifiedMask>(data, m_PageOpenCompletedCallback);
	}

	private void OnPageOpenComplete(bool success)
	{
		PageUnifiedMaskData openingData = m_OpeningData;
		SlotPlayToken openingPlayToken = m_OpeningPlayToken;
		m_OpeningData = null;
		m_OpeningPlayToken = default;
		m_IsPageOpening = false;
		if (!success)
		{
			m_CloseWhenOpenCompleted = false;
			m_CloseFadeOutSeconds = 0f;
			SetFailedOpen(openingPlayToken);
			if (UIManager.GetPage("PageBlackMask") is PageUnifiedMask page)
			{
				WaitForFrameworkClose(page);
				return;
			}
			if (openingData != null)
			{
				ClassManager.Free(openingData);
			}
			OnPageCleanupCompleted();
			return;
		}
		ApplyPendingOwner();
		if (m_ForceCloseWhenOpenCompleted)
		{
			ResetOpenCompletionRequests();
			ClearDeferredClose();
			ClearFailedOpen();
			if (UIManager.GetPage("PageBlackMask") is PageUnifiedMask page2)
			{
				BeginPageCleanup(page2, 0f);
			}
			else
			{
				OnPageCleanupCompleted();
			}
		}
		else if (m_CloseWhenOpenCompleted)
		{
			float closeFadeOutSeconds = m_CloseFadeOutSeconds;
			m_CloseWhenOpenCompleted = false;
			m_CloseFadeOutSeconds = 0f;
			if (UIManager.GetPage("PageBlackMask") is PageUnifiedMask page3)
			{
				BeginPageCleanup(page3, closeFadeOutSeconds);
			}
			else
			{
				OnPageCleanupCompleted();
			}
		}
	}

	private void WaitForFrameworkClose(PageUnifiedMask page)
	{
		m_IsPageCleanupPending = true;
		page.DetachOwnerCallbacks();
		page.SetCloseCompletedCallback(m_PageCleanupCompletedCallback);
	}

	private void BeginPageCleanup(PageUnifiedMask page, float fadeOutSeconds)
	{
		WaitForFrameworkClose(page);
		if (fadeOutSeconds > 0f)
		{
			page.FadeOutAndClose(fadeOutSeconds);
		}
		else
		{
			UIManager.Close<PageUnifiedMask>();
		}
	}

	private void OnPageCleanupCompleted()
	{
		m_IsPageCleanupPending = false;
		PageUnifiedMaskData data;
		SlotPlayToken playToken;
		SlotPlayToken playToken2;
		if (m_ForceCloseWhenOpenCompleted)
		{
			ResetOpenCompletionRequests();
			ClearDeferredClose();
			ClearFailedOpen();
		}
		else if (m_HasDeferredClose)
		{
			ClearFailedOpen();
			CompleteDeferredClose();
		}
		else if (TryTakePendingOwner(out data, out playToken))
		{
			ClearFailedOpen();
			OpenPage(data, playToken);
		}
		else if (TryTakeFailedOpen(out playToken2))
		{
			NotifyClosed(playToken2, success: false, "PageUnifiedMask open failed");
		}
	}

	private void ApplyPendingOwner()
	{
		if (m_PendingOwnerData != null)
		{
			PageUnifiedMaskData pendingOwnerData = m_PendingOwnerData;
			SlotPlayToken pendingOwnerPlayToken = m_PendingOwnerPlayToken;
			m_PendingOwnerData = null;
			m_PendingOwnerPlayToken = default;
			bool num = UIManager.GetPage("PageBlackMask") is PageUnifiedMask pageUnifiedMask && pageUnifiedMask.PreemptFromCurrentVisual(pendingOwnerData);
			ClassManager.Free(pendingOwnerData);
			if (!num)
			{
				NotifyClosed(pendingOwnerPlayToken, success: false, "PageUnifiedMask pending owner apply failed");
			}
		}
	}

	private void SetPendingOwner(PageUnifiedMaskData data, SlotPlayToken playToken)
	{
		ResetOpenCompletionRequests();
		ClearDeferredClose();
		ClearFailedOpen();
		ReleasePendingOwner();
		m_PendingOwnerData = data;
		m_PendingOwnerPlayToken = playToken;
	}

	private bool TryTakePendingOwner(out PageUnifiedMaskData data, out SlotPlayToken playToken)
	{
		data = m_PendingOwnerData;
		playToken = m_PendingOwnerPlayToken;
		m_PendingOwnerData = null;
		m_PendingOwnerPlayToken = default;
		return data != null;
	}

	private void ReleasePendingOwner()
	{
		if (m_PendingOwnerData != null)
		{
			ClassManager.Free(m_PendingOwnerData);
			m_PendingOwnerData = null;
		}
		m_PendingOwnerPlayToken = default;
	}

	private void ResetOpenCompletionRequests()
	{
		m_CloseWhenOpenCompleted = false;
		m_ForceCloseWhenOpenCompleted = false;
		m_CloseFadeOutSeconds = 0f;
	}

	private void SetFailedOpen(SlotPlayToken playToken)
	{
		m_HasFailedOpen = true;
		m_FailedOpenPlayToken = playToken;
	}

	private bool TryTakeFailedOpen(out SlotPlayToken playToken)
	{
		playToken = m_FailedOpenPlayToken;
		bool hasFailedOpen = m_HasFailedOpen;
		ClearFailedOpen();
		return hasFailedOpen;
	}

	private void ClearFailedOpen()
	{
		m_HasFailedOpen = false;
		m_FailedOpenPlayToken = default;
	}

	private void SetDeferredClose(SlotPlayToken playToken, bool success, string reason)
	{
		m_HasDeferredClose = true;
		m_DeferredClosePlayToken = playToken;
		m_DeferredCloseSuccess = success;
		m_DeferredCloseReason = reason;
	}

	private void CompleteDeferredClose()
	{
		if (m_HasDeferredClose)
		{
			SlotPlayToken deferredClosePlayToken = m_DeferredClosePlayToken;
			bool deferredCloseSuccess = m_DeferredCloseSuccess;
			string deferredCloseReason = m_DeferredCloseReason;
			ClearDeferredClose();
			NotifyClosed(deferredClosePlayToken, deferredCloseSuccess, deferredCloseReason);
		}
	}

	private void ClearDeferredClose()
	{
		m_HasDeferredClose = false;
		m_DeferredClosePlayToken = default;
		m_DeferredCloseSuccess = false;
		m_DeferredCloseReason = null;
	}

	private PageUnifiedMaskData CreatePageData(BlackMaskSpec spec, SlotPlayToken playToken)
	{
		PageUnifiedMaskData pageUnifiedMaskData = ClassManager.Get<PageUnifiedMaskData>();
		pageUnifiedMaskData.isWhite = spec.Color == EBlackMaskColor.White;
		pageUnifiedMaskData.fadeInTime = spec.Timing.FadeInSeconds;
		pageUnifiedMaskData.stayTime = spec.Timing.StaySeconds;
		pageUnifiedMaskData.fadeOutTime = spec.Timing.FadeOutSeconds;
		pageUnifiedMaskData.isAuto = spec.AutoClose;
		pageUnifiedMaskData.isSkipFadeIn = spec.IsSkipFadeIn;
		pageUnifiedMaskData.hideKiboLoading = spec.CloseKiboLoading;
		pageUnifiedMaskData.skipFadeInCallbackDelaySeconds = spec.SkipFadeInCallbackDelaySeconds;
		pageUnifiedMaskData.loadCompleteDelaySeconds = spec.LoadCompleteDelaySeconds;
		pageUnifiedMaskData.timeoutSeconds = ResolveTimeoutSeconds(spec);
		pageUnifiedMaskData.onFadeInComplete = (bool success) =>
		{
			OnPageFadeInComplete(playToken, success);
		};
		pageUnifiedMaskData.onLoadComplete = (bool success) =>
		{
			OnPageLoadComplete(playToken, success);
		};
		pageUnifiedMaskData.onClosed = (bool success) =>
		{
			OnPageClosed(playToken, success);
		};
		pageUnifiedMaskData.onStayComplete = () =>
		{
			OnPageStayComplete(playToken);
		};
		pageUnifiedMaskData.onTimeout = () =>
		{
			OnPageTimeout(playToken);
		};
		pageUnifiedMaskData.blackMaskSource = spec.Source;
		return pageUnifiedMaskData;
	}

	private static float ResolveTimeoutSeconds(BlackMaskSpec spec)
	{
		return spec.TimeoutSeconds;
	}

	private void OnPageFadeInComplete(SlotPlayToken playToken, bool success)
	{
		if (IsCurrent(playToken))
		{
			SafeInvokeFadeIn(success);
		}
	}

	private void OnPageLoadComplete(SlotPlayToken playToken, bool success)
	{
		if (IsCurrent(playToken))
		{
			SafeInvokeLoadComplete(success);
		}
	}

	private void OnPageStayComplete(SlotPlayToken playToken)
	{
		NotifyStayComplete(playToken);
	}

	private void OnPageClosed(SlotPlayToken playToken, bool success)
	{
		NotifyClosed(playToken, success, "PageUnifiedMask closed");
	}

	private void OnPageTimeout(SlotPlayToken playToken)
	{
		NotifyTimeout(playToken);
	}
}
