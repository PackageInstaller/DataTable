using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class LodgeCheckPointAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason != WorldInteractActionInvoker.InteractReason.Enter)
		{
			return;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return;
		}
		int worldMapId = worldEntity.worldData.worldMapId;
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(worldMapId);
		if (serverData != null)
		{
			if (!serverData.complete)
			{
				AzurWorld.service.map.TryInteractObject(worldMapId);
			}
		}
		else
		{
			AzurWorld.service.map.TryInteractObject(worldMapId);
		}
	}
}
