using Azur.Gameplay.Table;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleChangePajamasInteract : BaseDialogueInteract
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
		return TDWordsTable.GetValue("dialogueInteract_homeDormRoleChangePajamas");
	}
}
