using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class MonsterLevelPVPBossSingletonComponent : BaseComponent
{
	public uint LittleBossEntityId;

	public uint BigBossEntityId;

	public override void OnReset()
	{
		LittleBossEntityId = 0u;
		BigBossEntityId = 0u;
	}

	public void SendMsg(World world)
	{
		MonsterLevelPVPBossEntityChangeNotifyReliable oneObject = CommonObjectPool.Instance().GetOneObject<MonsterLevelPVPBossEntityChangeNotifyReliable>();
		oneObject.LittleBossEntityId = LittleBossEntityId;
		oneObject.BigBossEntityId = BigBossEntityId;
		ReliableEventUtil.ServerSendReliableEvent(world, oneObject);
	}
}
