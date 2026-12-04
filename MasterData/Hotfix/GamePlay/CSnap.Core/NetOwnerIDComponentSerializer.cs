#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class NetOwnerIDComponentSerializer : ComponentSerializer<NetOwnerIDComponent>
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
		NetOwnerIDComponent netOwnerIDComponent = ComponentSerializer<NetOwnerIDComponent>.Cast(lhs);
		NetOwnerIDComponent netOwnerIDComponent2 = ComponentSerializer<NetOwnerIDComponent>.Cast(rhs);
		if (netOwnerIDComponent == null || netOwnerIDComponent2 == null)
		{
			return false;
		}
		return true && netOwnerIDComponent.NetOwnerId.Equals(netOwnerIDComponent2.NetOwnerId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		NetOwnerIDComponent netOwnerIDComponent = ComponentSerializer<NetOwnerIDComponent>.Cast(from);
		NetOwnerIDComponent netOwnerIDComponent2 = ComponentSerializer<NetOwnerIDComponent>.Cast(to);
		if (netOwnerIDComponent != null && netOwnerIDComponent2 != null)
		{
			netOwnerIDComponent2.NetOwnerId = netOwnerIDComponent.NetOwnerId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		NetOwnerIDComponent netOwnerIDComponent = ComponentSerializer<NetOwnerIDComponent>.Cast(component);
		if (netOwnerIDComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(netOwnerIDComponent.NetOwnerId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		NetOwnerIDComponent netOwnerIDComponent = ComponentSerializer<NetOwnerIDComponent>.Cast(component);
		if (netOwnerIDComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != netOwnerIDComponent.NetOwnerId)
		{
			netOwnerIDComponent.NetOwnerId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
