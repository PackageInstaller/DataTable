using Azur.Gameplay.UI;
using Lens.Framework;

namespace Lens.Gameplay.UI.BlackMask.Slot;

public class TaskMaskSlot : BaseBlackMaskSlot
{
	protected override bool NotifyFadeInImmediatelyWhenSkipped => false;

	protected override void OnPlay(BlackMaskSpec request, BlackMaskHandle handle)
	{
		if (UIManager.GetPage("taskPageMask") != null)
		{
			UIManager.Close<PageTaskMask>();
		}
		SlotPlayToken playToken = CapturePlayToken();
		PageTaskMaskData pageTaskMaskData = ClassManager.Get<PageTaskMaskData>();
		pageTaskMaskData.isWhite = request.Color == EBlackMaskColor.White;
		pageTaskMaskData.fadeInTime = request.Timing.FadeInSeconds;
		pageTaskMaskData.stayTime = request.Timing.StaySeconds;
		pageTaskMaskData.fadeOutTime = request.Timing.FadeOutSeconds;
		pageTaskMaskData.disableInput = request.BlockInput;
		pageTaskMaskData.isAuto = request.AutoClose;
		pageTaskMaskData.hideKiboLoading = request.CloseKiboLoading;
		pageTaskMaskData.onClosed = (bool success) =>
		{
			NotifyClosed(playToken, success, "PageTaskMask closed");
		};
		pageTaskMaskData.onFadeInComplete = (bool success) =>
		{
			if (IsCurrent(playToken))
			{
				SafeInvokeFadeIn(success);
			}
		};
		UIManager.Open<PageTaskMask>(pageTaskMaskData);
	}

	protected override void OnClose(BlackMaskTiming timing, string reason)
	{
		SlotPlayToken playToken = CapturePlayToken();
		Page page = UIManager.GetPage("taskPageMask");
		if (page == null)
		{
			NotifyClosed(playToken, success: true, reason);
		}
		else if (timing.FadeOutSeconds > 0f && page is PageTaskMask pageTaskMask)
		{
			pageTaskMask.FadeOutAndClose(timing.FadeOutSeconds);
		}
		else
		{
			UIManager.Close<PageTaskMask>();
		}
	}

	protected override void OnForceClose(string reason)
	{
		if (UIManager.GetPage("taskPageMask") != null)
		{
			UIManager.Close<PageTaskMask>();
		}
	}

	protected override void OnSuspend(string reason)
	{
	}

	protected override void OnResume()
	{
	}
}
