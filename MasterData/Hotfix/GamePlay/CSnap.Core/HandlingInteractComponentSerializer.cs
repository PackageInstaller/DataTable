#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class HandlingInteractComponentSerializer : ComponentSerializer<HandlingInteractComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 4;

	protected override byte TypeQualifiers => 4;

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
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		HandlingInteractComponent handlingInteractComponent = ComponentSerializer<HandlingInteractComponent>.Cast(lhs);
		HandlingInteractComponent handlingInteractComponent2 = ComponentSerializer<HandlingInteractComponent>.Cast(rhs);
		if (handlingInteractComponent == null || handlingInteractComponent2 == null)
		{
			return false;
		}
		return true && handlingInteractComponent.CurInStrongHoldId.Equals(handlingInteractComponent2.CurInStrongHoldId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		HandlingInteractComponent handlingInteractComponent = ComponentSerializer<HandlingInteractComponent>.Cast(from);
		HandlingInteractComponent handlingInteractComponent2 = ComponentSerializer<HandlingInteractComponent>.Cast(to);
		if (handlingInteractComponent != null && handlingInteractComponent2 != null)
		{
			handlingInteractComponent2.CurInStrongHoldId = handlingInteractComponent.CurInStrongHoldId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		HandlingInteractComponent handlingInteractComponent = ComponentSerializer<HandlingInteractComponent>.Cast(component);
		if (handlingInteractComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(handlingInteractComponent.CurInStrongHoldId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		HandlingInteractComponent handlingInteractComponent = ComponentSerializer<HandlingInteractComponent>.Cast(component);
		if (handlingInteractComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != handlingInteractComponent.CurInStrongHoldId)
		{
			handlingInteractComponent.CurInStrongHoldId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
