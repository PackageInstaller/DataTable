#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class MonsterMovementDataComponentSerializer : ComponentSerializer<MonsterMovementDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 9;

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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		MonsterMovementDataComponent monsterMovementDataComponent = ComponentSerializer<MonsterMovementDataComponent>.Cast(lhs);
		MonsterMovementDataComponent monsterMovementDataComponent2 = ComponentSerializer<MonsterMovementDataComponent>.Cast(rhs);
		if (monsterMovementDataComponent == null || monsterMovementDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && monsterMovementDataComponent.Gait.ValueEquals(monsterMovementDataComponent2.Gait);
		if (!flag)
		{
			return flag;
		}
		flag = flag && monsterMovementDataComponent.Stance.ValueEquals(monsterMovementDataComponent2.Stance);
		if (!flag)
		{
			return flag;
		}
		return flag && monsterMovementDataComponent.IsLanding.Equals(monsterMovementDataComponent2.IsLanding);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		MonsterMovementDataComponent monsterMovementDataComponent = ComponentSerializer<MonsterMovementDataComponent>.Cast(from);
		MonsterMovementDataComponent monsterMovementDataComponent2 = ComponentSerializer<MonsterMovementDataComponent>.Cast(to);
		if (monsterMovementDataComponent != null && monsterMovementDataComponent2 != null)
		{
			monsterMovementDataComponent2.Gait = monsterMovementDataComponent.Gait;
			monsterMovementDataComponent2.Stance = monsterMovementDataComponent.Stance;
			monsterMovementDataComponent2.IsLanding = monsterMovementDataComponent.IsLanding;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		MonsterMovementDataComponent monsterMovementDataComponent = ComponentSerializer<MonsterMovementDataComponent>.Cast(component);
		if (monsterMovementDataComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt((int)monsterMovementDataComponent.Gait);
			stream.AddInt((int)monsterMovementDataComponent.Stance);
			ulong num = 0uL;
			if (monsterMovementDataComponent.IsLanding)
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
		MonsterMovementDataComponent monsterMovementDataComponent = ComponentSerializer<MonsterMovementDataComponent>.Cast(component);
		if (monsterMovementDataComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		AIGait aIGait = (AIGait)stream.ReadInt();
		if (aIGait != monsterMovementDataComponent.Gait)
		{
			monsterMovementDataComponent.Gait = aIGait;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		AIStance aIStance = (AIStance)stream.ReadInt();
		if (aIStance != monsterMovementDataComponent.Stance)
		{
			monsterMovementDataComponent.Stance = aIStance;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num = stream.ReadByte();
		monsterMovementDataComponent.IsLanding = (num & 1) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
