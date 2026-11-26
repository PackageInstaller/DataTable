using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.World.WorldInteract;

public class PickUpBookAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (int.TryParse(Data.overrideParam, out var result))
		{
			if (inRange)
			{
				return !LibraryBookStore.GetStore().IsLibraryBookCollect(result);
			}
			return false;
		}
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				AzurWorld.service.map.TryInteractObject(Data.InteractType, Data.ConfigId, worldEntity.worldData.worldMapId);
			}
		}
	}
}
