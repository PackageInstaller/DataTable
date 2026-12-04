using CustomGamePlay;

namespace CSnap.Core;

public class ForceSetTRSNotifyTagComponentSerializer : ComponentSerializer<ForceSetTRSNotifyTagComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 0;

	protected override byte TypeQualifiers => 16;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		return true;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ForceSetTRSNotifyTagComponent forceSetTRSNotifyTagComponent = ComponentSerializer<ForceSetTRSNotifyTagComponent>.Cast(lhs);
		ForceSetTRSNotifyTagComponent forceSetTRSNotifyTagComponent2 = ComponentSerializer<ForceSetTRSNotifyTagComponent>.Cast(rhs);
		if (forceSetTRSNotifyTagComponent == null || forceSetTRSNotifyTagComponent2 == null)
		{
			return false;
		}
		return true;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ForceSetTRSNotifyTagComponent forceSetTRSNotifyTagComponent = ComponentSerializer<ForceSetTRSNotifyTagComponent>.Cast(from);
		ForceSetTRSNotifyTagComponent forceSetTRSNotifyTagComponent2 = ComponentSerializer<ForceSetTRSNotifyTagComponent>.Cast(to);
		if (forceSetTRSNotifyTagComponent == null)
		{
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		if (ComponentSerializer<ForceSetTRSNotifyTagComponent>.Cast(component) != null)
		{
			stream.BeginWriteComponent(0);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool result = false;
		if (ComponentSerializer<ForceSetTRSNotifyTagComponent>.Cast(component) == null)
		{
			return result;
		}
		stream.BeginReadComponent(0);
		stream.EndReadComponent();
		return result;
	}
}
