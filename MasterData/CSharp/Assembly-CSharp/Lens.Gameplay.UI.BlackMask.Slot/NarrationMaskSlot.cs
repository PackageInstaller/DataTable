using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.BlackMask.Slot;

public class NarrationMaskSlot : BaseBlackMaskSlot
{
	protected override void OnPlay(BlackMaskSpec request, BlackMaskHandle handle)
	{
		SlotPlayToken playToken = CapturePlayToken();
		if (request.TextData == null)
		{
			NotifyClosed(playToken, success: false, "TextData is null");
			return;
		}
		PageStoryCommonTextData pageStoryCommonTextData = CloneTextData(request.TextData);
		Action originalOnClosed = pageStoryCommonTextData.onClosed;
		pageStoryCommonTextData.onClosed = () =>
		{
			originalOnClosed?.Invoke();
			NotifyClosed(playToken, success: true, "PageStoryCommon dialog ended");
		};
		AzurWorld.StoryMgr.pageCommon.ShowDialog(pageStoryCommonTextData);
	}

	protected override void OnClose(BlackMaskTiming timing, string reason)
	{
		SlotPlayToken playToken = CapturePlayToken();
		if (UIManager.GetPage("dialogWindow_Common") != null)
		{
			UIManager.Close<PageStoryCommon>();
		}
		NotifyClosed(playToken, success: true, reason);
	}

	protected override void OnForceClose(string reason)
	{
		if (UIManager.GetPage("dialogWindow_Common") != null)
		{
			UIManager.Close<PageStoryCommon>();
		}
	}

	private static PageStoryCommonTextData CloneTextData(PageStoryCommonTextData source)
	{
		PageStoryCommonTextData pageStoryCommonTextData = new PageStoryCommonTextData
		{
			showType = source.showType,
			fadeInTime = source.fadeInTime,
			fadeOutTime = source.fadeOutTime,
			clickNext = source.clickNext,
			writerInterval = source.writerInterval,
			showSkip = source.showSkip,
			enableInput = source.enableInput,
			onClosed = source.onClosed
		};
		int num = source.messages?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			PageStoryCommonTextDataMessage pageStoryCommonTextDataMessage = source.messages.get_Item(i);
			pageStoryCommonTextData.messages.Add(new PageStoryCommonTextDataMessage
			{
				speaker = pageStoryCommonTextDataMessage.speaker,
				content = pageStoryCommonTextDataMessage.content,
				duration = pageStoryCommonTextDataMessage.duration
			});
		}
		return pageStoryCommonTextData;
	}
}
