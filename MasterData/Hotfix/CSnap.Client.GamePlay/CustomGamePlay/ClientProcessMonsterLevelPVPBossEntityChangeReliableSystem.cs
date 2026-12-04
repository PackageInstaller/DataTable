using CSnap.Core;

namespace CustomGamePlay;

public class ClientProcessMonsterLevelPVPBossEntityChangeReliableSystem : ClientProcessReliableMsgBaseSystem<MonsterLevelPVPBossEntityChangeNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(MonsterLevelPVPBossEntityChangeNotifyReliable notify)
	{
		if (notify.LittleBossEntityId != 0)
		{
			GetWorld().GetSingletonComponent<MonsterLevelPVPBossSingletonComponent>().LittleBossEntityId = notify.LittleBossEntityId;
		}
		if (notify.BigBossEntityId != 0)
		{
			GetWorld().GetSingletonComponent<MonsterLevelPVPBossSingletonComponent>().BigBossEntityId = notify.BigBossEntityId;
		}
		return true;
	}
}
