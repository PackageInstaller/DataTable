#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class HateTargetComponentSerializer : ComponentSerializer<HateTargetComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 4;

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
		HateTargetComponent hateTargetComponent = ComponentSerializer<HateTargetComponent>.Cast(lhs);
		HateTargetComponent hateTargetComponent2 = ComponentSerializer<HateTargetComponent>.Cast(rhs);
		if (hateTargetComponent == null || hateTargetComponent2 == null)
		{
			return false;
		}
		return true && hateTargetComponent.HateTargetID.Equals(hateTargetComponent2.HateTargetID);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		HateTargetComponent hateTargetComponent = ComponentSerializer<HateTargetComponent>.Cast(from);
		HateTargetComponent hateTargetComponent2 = ComponentSerializer<HateTargetComponent>.Cast(to);
		if (hateTargetComponent != null && hateTargetComponent2 != null)
		{
			hateTargetComponent2.HateTargetID = hateTargetComponent.HateTargetID;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		HateTargetComponent hateTargetComponent = ComponentSerializer<HateTargetComponent>.Cast(component);
		if (hateTargetComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(hateTargetComponent.HateTargetID);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		HateTargetComponent hateTargetComponent = ComponentSerializer<HateTargetComponent>.Cast(component);
		if (hateTargetComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != hateTargetComponent.HateTargetID)
		{
			hateTargetComponent.HateTargetID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
