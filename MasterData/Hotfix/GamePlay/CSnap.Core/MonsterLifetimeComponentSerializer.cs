#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class MonsterLifetimeComponentSerializer : ComponentSerializer<MonsterLifetimeComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 4;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && (float)math.abs(num - num2) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterLifetimeComponent monsterLifetimeComponent = ComponentSerializer<MonsterLifetimeComponent>.Cast(lhs);
		MonsterLifetimeComponent monsterLifetimeComponent2 = ComponentSerializer<MonsterLifetimeComponent>.Cast(rhs);
		if (monsterLifetimeComponent == null || monsterLifetimeComponent2 == null)
		{
			return false;
		}
		return true && math.abs(monsterLifetimeComponent.LifeTime - monsterLifetimeComponent2.LifeTime) <= 0.1f;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterLifetimeComponent monsterLifetimeComponent = ComponentSerializer<MonsterLifetimeComponent>.Cast(from);
		MonsterLifetimeComponent monsterLifetimeComponent2 = ComponentSerializer<MonsterLifetimeComponent>.Cast(to);
		if (monsterLifetimeComponent != null && monsterLifetimeComponent2 != null)
		{
			monsterLifetimeComponent2.LifeTime = monsterLifetimeComponent.LifeTime;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MonsterLifetimeComponent monsterLifetimeComponent = ComponentSerializer<MonsterLifetimeComponent>.Cast(component);
		if (monsterLifetimeComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)math.round(monsterLifetimeComponent.LifeTime * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		MonsterLifetimeComponent monsterLifetimeComponent = ComponentSerializer<MonsterLifetimeComponent>.Cast(component);
		if (monsterLifetimeComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		float num = (float)stream.ReadInt() / 1000f;
		if (num != monsterLifetimeComponent.LifeTime)
		{
			monsterLifetimeComponent.LifeTime = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
