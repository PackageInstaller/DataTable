using Azur.Gameplay.UI;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogUIProcess : NpcDialogProcess
{
	protected override void OnApply(NpcDialogController controller)
	{
		UIManager.Open("dialogNpcWindow_NewStory", new PageStoryParams
		{
			id = controller.storyId
		}, OnUIOpened);
	}

	protected override void OnApplyUpdate(NpcDialogController controller, float deltaTime)
	{
	}

	private void OnUIOpened(bool isOpen)
	{
		IsApplyComplete = true;
	}

	protected override void OnRevert(NpcDialogController controller)
	{
		if (UIManager.GetPage("dialogNpcWindow_NewStory") == null)
		{
			IsRevertComplete = true;
		}
		else
		{
			UIManager.Close("dialogNpcWindow_NewStory", null, OnUIClosed);
		}
	}

	protected override void OnRevertUpdate(NpcDialogController controller, float deltaTime)
	{
	}

	private void OnUIClosed()
	{
		IsRevertComplete = true;
	}
}
