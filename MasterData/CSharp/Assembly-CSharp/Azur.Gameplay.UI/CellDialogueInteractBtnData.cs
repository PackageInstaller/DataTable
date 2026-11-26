using Gameplay.Modules.DialogueInteract;

namespace Azur.Gameplay.UI;

public class CellDialogueInteractBtnData
{
	public BaseDialogueInteract BaseDialogueInteract;

	public PageStoryBranchItemData PageStoryBranchItemData;

	public void Dispose()
	{
		BaseDialogueInteract = null;
		PageStoryBranchItemData = null;
	}
}
