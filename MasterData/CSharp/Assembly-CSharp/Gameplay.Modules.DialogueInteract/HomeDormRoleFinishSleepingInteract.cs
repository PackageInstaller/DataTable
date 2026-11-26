using Azur.Gameplay.Table;
using Gameplay.Modules.HomeDorm;
using Lens.Gameplay.Modules.Azur;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleFinishSleepingInteract : BaseDialogueInteract
{
	public override bool IsCanTrigger()
	{
		HomeDormFurnitureEntity homeDormFurnitureEntity = AzurWorld.HomeDormMgr.OnGetCurInteractionFurniture()?.GetEntity<HomeDormFurnitureEntity>();
		if (homeDormFurnitureEntity?.EntityData == null)
		{
			return false;
		}
		return homeDormFurnitureEntity.EntityData.ConfigFurniture.type == 4;
	}

	public override void OnExecute()
	{
		AzurWorld.AnniversaryManager.Req_AnnivReportDormInteract(AzurWorld.HomeDormMgr.OnGetCurRoleId(), AzurWorld.HomeDormMgr.CurInteractionFurnitureId);
		AzurWorld.HomeDormMgr.OnOrderedNextInteractionExceptDoubleInteractFurniture(needBlack: true);
		AzurWorld.NpcDialogMgr.StopNpcDialog();
	}

	public override string GetContentDesc()
	{
		return TDWordsTable.GetValue("dialogueInteract_homeDormRoleFinishSleeping");
	}
}
