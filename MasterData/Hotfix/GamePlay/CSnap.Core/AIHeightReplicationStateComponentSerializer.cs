using CustomGamePlay;

namespace CSnap.Core;

public class AIHeightReplicationStateComponentSerializer : ComponentSerializer<AIHeightReplicationStateComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 0;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		return true;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AIHeightReplicationStateComponent aIHeightReplicationStateComponent = ComponentSerializer<AIHeightReplicationStateComponent>.Cast(lhs);
		AIHeightReplicationStateComponent aIHeightReplicationStateComponent2 = ComponentSerializer<AIHeightReplicationStateComponent>.Cast(rhs);
		if (aIHeightReplicationStateComponent == null || aIHeightReplicationStateComponent2 == null)
		{
			return false;
		}
		return true;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AIHeightReplicationStateComponent aIHeightReplicationStateComponent = ComponentSerializer<AIHeightReplicationStateComponent>.Cast(from);
		AIHeightReplicationStateComponent aIHeightReplicationStateComponent2 = ComponentSerializer<AIHeightReplicationStateComponent>.Cast(to);
		if (aIHeightReplicationStateComponent == null)
		{
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		if (ComponentSerializer<AIHeightReplicationStateComponent>.Cast(component) != null)
		{
			stream.BeginWriteComponent(0);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool result = false;
		if (ComponentSerializer<AIHeightReplicationStateComponent>.Cast(component) == null)
		{
			return result;
		}
		stream.BeginReadComponent(0);
		stream.EndReadComponent();
		return result;
	}
}
