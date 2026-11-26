using Azur.Gameplay.Core.Event;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class ActivateTransferPointAction : WorldInteractActionBase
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
		if ((uint)(reason - 1) <= 1u)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				int worldGuid = worldEntity.GetWorldGuid();
				AzurWorld.service.map.TryInteractObject(Data.InteractType, Data.ConfigId, worldGuid);
				EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceUnLockTeleport);
			}
		}
	}
}
