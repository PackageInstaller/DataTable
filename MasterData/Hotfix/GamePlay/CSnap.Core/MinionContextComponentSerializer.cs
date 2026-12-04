#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class MinionContextComponentSerializer : ComponentSerializer<MinionContextComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 12;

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
		BDSource bDSource = lhs.ReadValueType<BDSource>();
		BDSource bDSource2 = rhs.ReadValueType<BDSource>();
		flag = flag && bDSource.ValueEquals(bDSource2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, bDSource, bDSource2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MinionContextComponent minionContextComponent = ComponentSerializer<MinionContextComponent>.Cast(lhs);
		MinionContextComponent minionContextComponent2 = ComponentSerializer<MinionContextComponent>.Cast(rhs);
		if (minionContextComponent == null || minionContextComponent2 == null)
		{
			return false;
		}
		bool flag = true && minionContextComponent.MasterId.Equals(minionContextComponent2.MasterId);
		if (!flag)
		{
			return flag;
		}
		return flag && minionContextComponent.BDSource.ValueEquals(minionContextComponent2.BDSource);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MinionContextComponent minionContextComponent = ComponentSerializer<MinionContextComponent>.Cast(from);
		MinionContextComponent minionContextComponent2 = ComponentSerializer<MinionContextComponent>.Cast(to);
		if (minionContextComponent != null && minionContextComponent2 != null)
		{
			minionContextComponent2.MasterId = minionContextComponent.MasterId;
			minionContextComponent2.BDSource = minionContextComponent.BDSource;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MinionContextComponent minionContextComponent = ComponentSerializer<MinionContextComponent>.Cast(component);
		if (minionContextComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(minionContextComponent.MasterId);
			stream.AddValueType(minionContextComponent.BDSource);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		MinionContextComponent minionContextComponent = ComponentSerializer<MinionContextComponent>.Cast(component);
		if (minionContextComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != minionContextComponent.MasterId)
		{
			minionContextComponent.MasterId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		BDSource bDSource = stream.ReadValueType<BDSource>();
		if (!bDSource.ValueEquals(minionContextComponent.BDSource))
		{
			minionContextComponent.BDSource = bDSource;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
