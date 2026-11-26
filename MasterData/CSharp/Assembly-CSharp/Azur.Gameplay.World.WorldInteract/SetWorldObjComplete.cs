using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class SetWorldObjComplete : WorldInteractActionBase
{
	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				int worldGuid = worldEntity.GetWorldGuid();
				AzurWorld.service.map.TryInteractObject(Data.InteractType, Data.ConfigId, worldGuid);
			}
		}
	}
}
