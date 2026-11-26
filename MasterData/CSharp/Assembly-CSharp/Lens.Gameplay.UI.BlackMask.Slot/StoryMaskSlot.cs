using Lens.Framework;
using Lens.Gameplay.Story;

namespace Lens.Gameplay.UI.BlackMask.Slot;

public class StoryMaskSlot : BaseBlackMaskSlot
{
	protected override void OnPlay(BlackMaskSpec request, BlackMaskHandle handle)
	{
		float totalSeconds = request.Timing.TotalSeconds;
		SlotPlayToken playToken = CapturePlayToken();
		PageStoryMaskOptions pageStoryMaskOptions = ClassManager.Get<PageStoryMaskOptions>();
		pageStoryMaskOptions.coverdTime = totalSeconds;
		pageStoryMaskOptions.isWhite = request.Color == EBlackMaskColor.White;
		pageStoryMaskOptions.isCompleteClose = request.IsCompleteClose;
		pageStoryMaskOptions.isBlockTime = request.BlockWorldTime;
		pageStoryMaskOptions.isSkipFadeIn = request.IsSkipFadeIn;
		pageStoryMaskOptions.onFadeIn = (bool success) =>
		{
			if (IsCurrent(playToken))
			{
				SafeInvokeFadeIn(success);
			}
		};
		pageStoryMaskOptions.onLoadComplete = (bool success) =>
		{
			if (IsCurrent(playToken))
			{
				SafeInvokeLoadComplete(success);
			}
		};
		pageStoryMaskOptions.onClosed = (bool success) =>
		{
			NotifyClosed(playToken, success, "PageStoryMask closed");
		};
		StoryRuntimeHelper.OpenMask(pageStoryMaskOptions);
	}

	protected override void OnClose(BlackMaskTiming timing, string reason)
	{
		StoryRuntimeHelper.FadeOutMask();
	}

	protected override void OnForceClose(string reason)
	{
		StoryRuntimeHelper.CloseMask();
	}

	protected override void OnSuspend(string reason)
	{
	}

	protected override void OnResume()
	{
	}
}
