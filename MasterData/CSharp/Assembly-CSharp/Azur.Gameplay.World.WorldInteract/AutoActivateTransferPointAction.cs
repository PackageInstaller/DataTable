using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class AutoActivateTransferPointAction : WorldInteractActionBase
{
	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity != null)
		{
			int worldGuid = worldEntity.GetWorldGuid();
			AzurWorld.service.map.TryInteractObject(Data.InteractType, Data.ConfigId, worldGuid);
		}
	}
}
