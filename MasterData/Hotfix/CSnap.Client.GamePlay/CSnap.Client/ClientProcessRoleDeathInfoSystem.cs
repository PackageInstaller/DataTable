using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientProcessRoleDeathInfoSystem : ClientProcessReliableMsgBaseSystem<RoleDeathInfoS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(RoleDeathInfoS2CReliableMsg requestMsg)
	{
		Entity entity = PawnUtil.LocalRoleEntity(GetWorld());
		if (entity == null)
		{
			return false;
		}
		GameStatisticDataComponent component = entity.GetComponent<GameStatisticDataComponent, Game>();
		component.ClientShowKillerEntityId = requestMsg.killerEntityId;
		component.DeathInfo.Clear();
		component.DeathInfo.AddRange(requestMsg.DeathInfo);
		foreach (AliveCounter item in requestMsg.DeathInfo)
		{
			if (item.Param == 1)
			{
				GetWorld();
				MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BattleDamageSourcePanelController");
				break;
			}
		}
		return true;
	}
}
