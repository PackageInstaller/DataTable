using Azur.Gameplay.UI;
using Gameplay.Modules.HomeDorm;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeDormRoleTwoInteractAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		HomeDormFurnitureEntity entity = AzurWorld.HomeDormMgr.OnGetCurInteractionFurniture().GetEntity<HomeDormFurnitureEntity>();
		if (entity == null)
		{
			return false;
		}
		if (entity.EntityData.InteractionType != EDormInteractionType.Double)
		{
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			WorldAdapter.OpenBlackCutLoading(() =>
			{
				UIManager.Open("PageHomeDormRoleInteraction");
			});
		}
	}
}
