#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class MonsterLevelPVPBossSingletonComponentSerializer : ComponentSerializer<MonsterLevelPVPBossSingletonComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 8;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterLevelPVPBossSingletonComponent monsterLevelPVPBossSingletonComponent = ComponentSerializer<MonsterLevelPVPBossSingletonComponent>.Cast(lhs);
		MonsterLevelPVPBossSingletonComponent monsterLevelPVPBossSingletonComponent2 = ComponentSerializer<MonsterLevelPVPBossSingletonComponent>.Cast(rhs);
		if (monsterLevelPVPBossSingletonComponent == null || monsterLevelPVPBossSingletonComponent2 == null)
		{
			return false;
		}
		bool flag = true && monsterLevelPVPBossSingletonComponent.LittleBossEntityId.Equals(monsterLevelPVPBossSingletonComponent2.LittleBossEntityId);
		if (!flag)
		{
			return flag;
		}
		return flag && monsterLevelPVPBossSingletonComponent.BigBossEntityId.Equals(monsterLevelPVPBossSingletonComponent2.BigBossEntityId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterLevelPVPBossSingletonComponent monsterLevelPVPBossSingletonComponent = ComponentSerializer<MonsterLevelPVPBossSingletonComponent>.Cast(from);
		MonsterLevelPVPBossSingletonComponent monsterLevelPVPBossSingletonComponent2 = ComponentSerializer<MonsterLevelPVPBossSingletonComponent>.Cast(to);
		if (monsterLevelPVPBossSingletonComponent != null && monsterLevelPVPBossSingletonComponent2 != null)
		{
			monsterLevelPVPBossSingletonComponent2.LittleBossEntityId = monsterLevelPVPBossSingletonComponent.LittleBossEntityId;
			monsterLevelPVPBossSingletonComponent2.BigBossEntityId = monsterLevelPVPBossSingletonComponent.BigBossEntityId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MonsterLevelPVPBossSingletonComponent monsterLevelPVPBossSingletonComponent = ComponentSerializer<MonsterLevelPVPBossSingletonComponent>.Cast(component);
		if (monsterLevelPVPBossSingletonComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(monsterLevelPVPBossSingletonComponent.LittleBossEntityId);
			stream.AddUInt(monsterLevelPVPBossSingletonComponent.BigBossEntityId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		MonsterLevelPVPBossSingletonComponent monsterLevelPVPBossSingletonComponent = ComponentSerializer<MonsterLevelPVPBossSingletonComponent>.Cast(component);
		if (monsterLevelPVPBossSingletonComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != monsterLevelPVPBossSingletonComponent.LittleBossEntityId)
		{
			monsterLevelPVPBossSingletonComponent.LittleBossEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != monsterLevelPVPBossSingletonComponent.BigBossEntityId)
		{
			monsterLevelPVPBossSingletonComponent.BigBossEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
