using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Gameplay.Modules.DialogueInteract;

public class BranchInteract : BaseDialogueInteract
{
	public override bool IsCanTrigger()
	{
		return true;
	}

	public override void OnExecute()
	{
		AzurWorld.DialogueInteractMgr.StepToNextDialogueInteractBranch(DialogueInteractData);
	}

	public override string GetContentDesc()
	{
		return TDWordsTable.GetValue(DialogueInteractData.InteractParamString) ?? DialogueInteractData.InteractParamString;
	}
}
