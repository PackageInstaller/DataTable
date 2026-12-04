using CustomGamePlay;

namespace CSnap.Core;

public class BotTagComponentSerializer : ComponentSerializer<BotTagComponent>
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
		BotTagComponent botTagComponent = ComponentSerializer<BotTagComponent>.Cast(lhs);
		BotTagComponent botTagComponent2 = ComponentSerializer<BotTagComponent>.Cast(rhs);
		if (botTagComponent == null || botTagComponent2 == null)
		{
			return false;
		}
		return true;
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		BotTagComponent botTagComponent = ComponentSerializer<BotTagComponent>.Cast(from);
		BotTagComponent botTagComponent2 = ComponentSerializer<BotTagComponent>.Cast(to);
		if (botTagComponent == null)
		{
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		if (ComponentSerializer<BotTagComponent>.Cast(component) != null)
		{
			stream.BeginWriteComponent(0);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool result = false;
		if (ComponentSerializer<BotTagComponent>.Cast(component) == null)
		{
			return result;
		}
		stream.BeginReadComponent(0);
		stream.EndReadComponent();
		return result;
	}
}
