using Azur.Gameplay.Table;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleChangePajamasThenGoToTargetFurnitureInteract : BaseDialogueInteract
{
	public override bool IsCanTrigger()
	{
		return false;
	}

	public override void OnExecute()
	{
	}

	public override string GetContentDesc()
	{
		return TDWordsTable.Get("dialogueInteract_homeDormRoleChangePajamasThenGoToTargetFurniture");
	}
}
