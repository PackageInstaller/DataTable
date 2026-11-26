using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Lens.Gameplay.Modules.Azur;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.WorldInteract;

public class HomeTreeUpdateAction : WorldInteractActionBase
{
	private readonly List<int> m_CondList = new List<int> { 11013 };

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		bool flag = AzurWorld.ConditionMgr.SafeQuickCheck(m_CondList);
		return base.CanTrigger(inRange, data) & flag;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u)
		{
			NetManager.SendMessage(CSProtoIDType.CSProtoHomeTreeUpgrade, null, null, isMask: false);
		}
	}
}
