using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Modules.HomeDorm;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;

namespace Gameplay.Modules.DialogueInteract;

public class HomeDormRoleDoubleInteractionInteract : BaseDialogueInteract
{
	public override bool IsCanTrigger()
	{
		HomeDormFurnitureEntity entity = AzurWorld.HomeDormMgr.OnGetCurInteractionFurniture().GetEntity<HomeDormFurnitureEntity>();
		if (entity != null && entity.EntityData.InteractionType == EDormInteractionType.Double)
		{
			return true;
		}
		return false;
	}

	public override void OnExecute()
	{
		WorldAdapter.ShowBlackMaskPro(0.1f, 1.5f, 0.3f);
		WorldAdapter.OpenBlackCutLoading(() =>
		{
			UIManager.Open("PageHomeDormRoleInteraction");
			if (!StoreManager.GetStore<HomeDormStore>().IsHomeDormTwoInteractionAchievementCompleteCache)
			{
				if (AchievementStore.GetStore().GetIsAchievementCompleted(2030005))
				{
					StoreManager.GetStore<HomeDormStore>().IsHomeDormTwoInteractionAchievementCompleteCache = true;
				}
				else
				{
					AchievementStore.GetStore().Req_clientBehaviourRecord(13103, new int[2]
					{
						AzurWorld.HomeDormMgr.OnGetCurRoleId(),
						1
					}, null);
					AzurWorld.AnniversaryManager.Req_AnnivReportDormInteract(AzurWorld.HomeDormMgr.OnGetCurRoleId(), AzurWorld.HomeDormMgr.CurInteractionFurnitureId);
				}
			}
		});
		AzurWorld.NpcDialogMgr.PlayNextDialog();
	}

	public override string GetContentDesc()
	{
		return TDWordsTable.GetValue("dialogueInteract_homeDormRoleDoubleInteraction");
	}
}
