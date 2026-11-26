using Azur.Gameplay.Core;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.Story;

public class StoryOpenUIProcess : StoryProcess
{
	public override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnStart(VarList args = null)
	{
		if (UIManager.GetPage(controller.pageName) != null)
		{
			state = EStoryProcessState.Ready;
			return;
		}
		UIManager.Open(controller.pageName, new PageStoryParams
		{
			id = controller.storyId,
			hideStoryUIButtons = (controller.hideStoryUI == EStoryUIState.AllShowExceptUI)
		}, OnLoadComplete);
	}

	private void OnLoadComplete(bool isOpen)
	{
		state = EStoryProcessState.Ready;
	}

	public void CloseUI()
	{
		if (UIManager.GetPage(controller.pageName) != null)
		{
			UIManager.Close(controller.pageName, null, OnDialogWindowClosed);
		}
		else
		{
			state = EStoryProcessState.Complete;
		}
	}

	private void OnDialogWindowClosed()
	{
		state = EStoryProcessState.Complete;
	}
}
