using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Story;

public class FreedomDialogRuntimeHelper
{
	public static void OpenFreedomDialogWindow(int storyId, int storyType, Action<bool> loadCallback)
	{
		UIManager.Open("dialogFreedomWindow_NewStory", new PageStoryParams
		{
			id = storyId
		}, loadCallback);
	}

	public static void StoryOpenBranchWindow(string speakerName, string content, bool canSkip, DialogUIStyle textShowType, int heroId, Action callback, string heroEmotionId = "")
	{
		if (UIManager.GetPage("dialogFreedomWindow_NewStory") is PageStory pageStory)
		{
			pageStory.UpdateText(speakerName, content, canSkip, textShowType, heroId, callback, heroEmotionId);
		}
	}

	public static void StorySetDragEnabled(bool enable)
	{
		AzurWorld.StoryMgr.SetBoradClickEnabled(enable);
	}

	public static void StopFreedomDialogWindow(Action callback, bool skipAnim)
	{
		if (UIManager.GetPage("dialogFreedomWindow_NewStory") is PageStoryFreedom { status: not EUIStatus.None } pageStoryFreedom)
		{
			if (skipAnim)
			{
				UIManager.Close(pageStoryFreedom.name, null, callback);
			}
			else
			{
				pageStoryFreedom.PlayHideAnimAndClose(callback);
			}
		}
	}
}
