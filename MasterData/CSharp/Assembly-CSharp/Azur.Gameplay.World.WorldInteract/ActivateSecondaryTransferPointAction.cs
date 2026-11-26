using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class ActivateSecondaryTransferPointAction : WorldInteractActionBase
{
	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		if (Data != null && Data.btnName != null)
		{
			FormatLangString.Free(Data.btnName);
			Data.btnName = null;
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!base.CanTrigger(inRange, data))
		{
			return false;
		}
		WorldEntity worldEntity = Host.GetWorldEntity();
		if (worldEntity == null)
		{
			return false;
		}
		return !AzurWorld.service.map.IsObjectComplete(worldEntity.GetWorldGuid());
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.Enter)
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
