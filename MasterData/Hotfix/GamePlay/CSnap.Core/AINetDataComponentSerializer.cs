#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class AINetDataComponentSerializer : ComponentSerializer<AINetDataComponent>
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
		ECamp eCamp = (ECamp)lhs.ReadInt();
		ECamp eCamp2 = (ECamp)rhs.ReadInt();
		flag = flag && eCamp.ValueEquals(eCamp2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, eCamp, eCamp2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AINetDataComponent aINetDataComponent = ComponentSerializer<AINetDataComponent>.Cast(lhs);
		AINetDataComponent aINetDataComponent2 = ComponentSerializer<AINetDataComponent>.Cast(rhs);
		if (aINetDataComponent == null || aINetDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && aINetDataComponent.TeamGroupID.Equals(aINetDataComponent2.TeamGroupID);
		if (!flag)
		{
			return flag;
		}
		return flag && aINetDataComponent.Camp.ValueEquals(aINetDataComponent2.Camp);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AINetDataComponent aINetDataComponent = ComponentSerializer<AINetDataComponent>.Cast(from);
		AINetDataComponent aINetDataComponent2 = ComponentSerializer<AINetDataComponent>.Cast(to);
		if (aINetDataComponent != null && aINetDataComponent2 != null)
		{
			aINetDataComponent2.TeamGroupID = aINetDataComponent.TeamGroupID;
			aINetDataComponent2.Camp = aINetDataComponent.Camp;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AINetDataComponent aINetDataComponent = ComponentSerializer<AINetDataComponent>.Cast(component);
		if (aINetDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(aINetDataComponent.TeamGroupID);
			stream.AddInt((int)aINetDataComponent.Camp);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		AINetDataComponent aINetDataComponent = ComponentSerializer<AINetDataComponent>.Cast(component);
		if (aINetDataComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != aINetDataComponent.TeamGroupID)
		{
			aINetDataComponent.TeamGroupID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ECamp eCamp = (ECamp)stream.ReadInt();
		if (eCamp != aINetDataComponent.Camp)
		{
			aINetDataComponent.Camp = eCamp;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
