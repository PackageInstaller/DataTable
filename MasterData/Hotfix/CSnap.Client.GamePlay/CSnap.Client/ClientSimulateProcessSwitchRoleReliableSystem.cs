using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

internal class ClientSimulateProcessSwitchRoleReliableSystem : ClientProcessReliableMsgBaseSystem<SwitchRoleReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(SwitchRoleReliableMsg requestMsg)
	{
		uint localPlayerEntityId = GetWorld().GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId;
		Entity entity = GetWorld().GetEntity(localPlayerEntityId);
		return PawnUtil.TrySwitchRole(GetWorld(), entity, requestMsg);
	}
}
