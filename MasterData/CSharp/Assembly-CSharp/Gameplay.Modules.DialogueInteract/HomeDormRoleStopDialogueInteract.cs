using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleStopDialogueInteract : BaseDialogueInteract
{
	public override bool IsCanTrigger()
	{
		return true;
	}

	public override void OnExecute()
	{
		AzurWorld.StoryMgr.Stop();
	}

	public override string GetContentDesc()
	{
		if (string.IsNullOrEmpty(DialogueInteractData.InteractParamString))
		{
			return TDWordsTable.Get("dialogueInteract_homeDormRoleStopDialogueInteract");
		}
		return TDWordsTable.Get(DialogueInteractData.InteractParamString);
	}
}
