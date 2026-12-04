#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SummonedInstanceIdComponentSerializer : ComponentSerializer<SummonedInstanceIdComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 13;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SummonedInstanceIdComponent summonedInstanceIdComponent = ComponentSerializer<SummonedInstanceIdComponent>.Cast(lhs);
		SummonedInstanceIdComponent summonedInstanceIdComponent2 = ComponentSerializer<SummonedInstanceIdComponent>.Cast(rhs);
		if (summonedInstanceIdComponent == null || summonedInstanceIdComponent2 == null)
		{
			return false;
		}
		bool flag = true && summonedInstanceIdComponent.InstanceId.Equals(summonedInstanceIdComponent2.InstanceId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedInstanceIdComponent.SummonerEntityId.Equals(summonedInstanceIdComponent2.SummonerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && summonedInstanceIdComponent.MoveBindOther.Equals(summonedInstanceIdComponent2.MoveBindOther);
		if (!flag)
		{
			return flag;
		}
		return flag && summonedInstanceIdComponent.MoveBindOtherId.Equals(summonedInstanceIdComponent2.MoveBindOtherId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SummonedInstanceIdComponent summonedInstanceIdComponent = ComponentSerializer<SummonedInstanceIdComponent>.Cast(from);
		SummonedInstanceIdComponent summonedInstanceIdComponent2 = ComponentSerializer<SummonedInstanceIdComponent>.Cast(to);
		if (summonedInstanceIdComponent != null && summonedInstanceIdComponent2 != null)
		{
			summonedInstanceIdComponent2.InstanceId = summonedInstanceIdComponent.InstanceId;
			summonedInstanceIdComponent2.SummonerEntityId = summonedInstanceIdComponent.SummonerEntityId;
			summonedInstanceIdComponent2.MoveBindOther = summonedInstanceIdComponent.MoveBindOther;
			summonedInstanceIdComponent2.MoveBindOtherId = summonedInstanceIdComponent.MoveBindOtherId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SummonedInstanceIdComponent summonedInstanceIdComponent = ComponentSerializer<SummonedInstanceIdComponent>.Cast(component);
		if (summonedInstanceIdComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(summonedInstanceIdComponent.InstanceId);
			stream.AddUInt(summonedInstanceIdComponent.SummonerEntityId);
			stream.AddUInt(summonedInstanceIdComponent.MoveBindOtherId);
			ulong num = 0uL;
			if (summonedInstanceIdComponent.MoveBindOther)
			{
				num |= 1;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		SummonedInstanceIdComponent summonedInstanceIdComponent = ComponentSerializer<SummonedInstanceIdComponent>.Cast(component);
		if (summonedInstanceIdComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != summonedInstanceIdComponent.InstanceId)
		{
			summonedInstanceIdComponent.InstanceId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != summonedInstanceIdComponent.SummonerEntityId)
		{
			summonedInstanceIdComponent.SummonerEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != summonedInstanceIdComponent.MoveBindOtherId)
		{
			summonedInstanceIdComponent.MoveBindOtherId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num4 = stream.ReadByte();
		summonedInstanceIdComponent.MoveBindOther = (num4 & 1) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
