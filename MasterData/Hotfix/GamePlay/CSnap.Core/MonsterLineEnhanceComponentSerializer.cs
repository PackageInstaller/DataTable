using CustomGamePlay;

namespace CSnap.Core;

public class MonsterLineEnhanceComponentSerializer : ComponentSerializer<MonsterLineEnhanceComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 0;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		return true;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterLineEnhanceComponent monsterLineEnhanceComponent = ComponentSerializer<MonsterLineEnhanceComponent>.Cast(lhs);
		MonsterLineEnhanceComponent monsterLineEnhanceComponent2 = ComponentSerializer<MonsterLineEnhanceComponent>.Cast(rhs);
		if (monsterLineEnhanceComponent == null || monsterLineEnhanceComponent2 == null)
		{
			return false;
		}
		return true;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterLineEnhanceComponent monsterLineEnhanceComponent = ComponentSerializer<MonsterLineEnhanceComponent>.Cast(from);
		MonsterLineEnhanceComponent monsterLineEnhanceComponent2 = ComponentSerializer<MonsterLineEnhanceComponent>.Cast(to);
		if (monsterLineEnhanceComponent == null)
		{
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		if (ComponentSerializer<MonsterLineEnhanceComponent>.Cast(component) != null)
		{
			stream.BeginWriteComponent(0);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool result = false;
		if (ComponentSerializer<MonsterLineEnhanceComponent>.Cast(component) == null)
		{
			return result;
		}
		stream.BeginReadComponent(0);
		stream.EndReadComponent();
		return result;
	}
}
