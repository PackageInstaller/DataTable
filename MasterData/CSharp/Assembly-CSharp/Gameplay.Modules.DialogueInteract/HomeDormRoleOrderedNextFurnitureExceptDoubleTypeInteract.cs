using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleOrderedNextFurnitureExceptDoubleTypeInteract : BaseDialogueInteract
{
	public override bool IsCanTrigger()
	{
		return AzurWorld.HomeDormMgr.IsHasNextInteractionFurnitureExceptDoubleInteractFurniture();
	}

	public override void OnExecute()
	{
		AzurWorld.AnniversaryManager.Req_AnnivReportDormInteract(AzurWorld.HomeDormMgr.OnGetCurRoleId(), AzurWorld.HomeDormMgr.CurInteractionFurnitureId);
		AzurWorld.NpcDialogMgr.StopNpcDialog();
		AzurWorld.HomeDormMgr.OnOrderedNextInteractionExceptDoubleInteractFurniture(needBlack: true);
	}

	public override string GetContentDesc()
	{
		return TDWordsTable.GetValue("dialogueInteract_homeDormRoleOrderedNextFurnitureExceptDoubleType");
	}
}
