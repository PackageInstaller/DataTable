#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SummonedMovementDataComponentSerializer : ComponentSerializer<SummonedMovementDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 8;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		AIGait aIGait = (AIGait)lhs.ReadInt();
		AIGait aIGait2 = (AIGait)rhs.ReadInt();
		flag = flag && aIGait.ValueEquals(aIGait2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, aIGait, aIGait2);
			return flag;
		}
		AIStance aIStance = (AIStance)lhs.ReadInt();
		AIStance aIStance2 = (AIStance)rhs.ReadInt();
		flag = flag && aIStance.ValueEquals(aIStance2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, aIStance, aIStance2);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SummonedMovementDataComponent summonedMovementDataComponent = ComponentSerializer<SummonedMovementDataComponent>.Cast(lhs);
		SummonedMovementDataComponent summonedMovementDataComponent2 = ComponentSerializer<SummonedMovementDataComponent>.Cast(rhs);
		if (summonedMovementDataComponent == null || summonedMovementDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && summonedMovementDataComponent.Gait.ValueEquals(summonedMovementDataComponent2.Gait);
		if (!flag)
		{
			return flag;
		}
		return flag && summonedMovementDataComponent.Stance.ValueEquals(summonedMovementDataComponent2.Stance);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SummonedMovementDataComponent summonedMovementDataComponent = ComponentSerializer<SummonedMovementDataComponent>.Cast(from);
		SummonedMovementDataComponent summonedMovementDataComponent2 = ComponentSerializer<SummonedMovementDataComponent>.Cast(to);
		if (summonedMovementDataComponent != null && summonedMovementDataComponent2 != null)
		{
			summonedMovementDataComponent2.Gait = summonedMovementDataComponent.Gait;
			summonedMovementDataComponent2.Stance = summonedMovementDataComponent.Stance;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SummonedMovementDataComponent summonedMovementDataComponent = ComponentSerializer<SummonedMovementDataComponent>.Cast(component);
		if (summonedMovementDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)summonedMovementDataComponent.Gait);
			stream.AddInt((int)summonedMovementDataComponent.Stance);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		SummonedMovementDataComponent summonedMovementDataComponent = ComponentSerializer<SummonedMovementDataComponent>.Cast(component);
		if (summonedMovementDataComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		AIGait aIGait = (AIGait)stream.ReadInt();
		if (aIGait != summonedMovementDataComponent.Gait)
		{
			summonedMovementDataComponent.Gait = aIGait;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		AIStance aIStance = (AIStance)stream.ReadInt();
		if (aIStance != summonedMovementDataComponent.Stance)
		{
			summonedMovementDataComponent.Stance = aIStance;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
