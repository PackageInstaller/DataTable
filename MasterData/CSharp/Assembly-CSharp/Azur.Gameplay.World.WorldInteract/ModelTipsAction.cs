using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.WorldInteract;

public class ModelTipsAction : WorldInteractActionBase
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
		if (reason == WorldInteractActionInvoker.InteractReason.Enter)
		{
			WorldEntity worldEntity = Host.GetWorldEntity();
			if (worldEntity != null)
			{
				OnTriggerInEnd(worldEntity.worldData.worldMapId);
			}
		}
	}

	private void OnTriggerInEnd(int objectId)
	{
		if (!WorldAdapter.CheckObjDiscovered(AzurWorld.Instance.CurWorldId, objectId))
		{
			CSRepeatedUint32 cSRepeatedUint = ProtoFactory.Get<CSRepeatedUint32>();
			cSRepeatedUint.u32s = new uint[1] { (uint)objectId };
			NetManager.SendMessage(CSProtoIDType.CSProtoWorldObjDiscovery, cSRepeatedUint, null, isMask: false);
		}
	}
}
