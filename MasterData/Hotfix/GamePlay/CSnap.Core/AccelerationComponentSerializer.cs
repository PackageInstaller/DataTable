#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class AccelerationComponentSerializer : ComponentSerializer<AccelerationComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 12;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		float3 float5 = default;
		float5.x = lhs.ReadHalf();
		float5.y = lhs.ReadHalf();
		float5.z = lhs.ReadHalf();
		float3 float6 = default;
		float6.x = rhs.ReadHalf();
		float6.y = rhs.ReadHalf();
		float6.z = rhs.ReadHalf();
		flag = flag && math.all(math.abs(float5 - float6) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, float5, float6);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		AccelerationComponent accelerationComponent = ComponentSerializer<AccelerationComponent>.Cast(lhs);
		AccelerationComponent accelerationComponent2 = ComponentSerializer<AccelerationComponent>.Cast(rhs);
		if (accelerationComponent == null || accelerationComponent2 == null)
		{
			return false;
		}
		return true && math.all(math.abs(accelerationComponent.DesiredAcceleration - accelerationComponent2.DesiredAcceleration) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		AccelerationComponent accelerationComponent = ComponentSerializer<AccelerationComponent>.Cast(from);
		AccelerationComponent accelerationComponent2 = ComponentSerializer<AccelerationComponent>.Cast(to);
		if (accelerationComponent != null && accelerationComponent2 != null)
		{
			accelerationComponent2.DesiredAcceleration = accelerationComponent.DesiredAcceleration;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		AccelerationComponent accelerationComponent = ComponentSerializer<AccelerationComponent>.Cast(component);
		if (accelerationComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddHalf(accelerationComponent.DesiredAcceleration.x);
			stream.AddHalf(accelerationComponent.DesiredAcceleration.y);
			stream.AddHalf(accelerationComponent.DesiredAcceleration.z);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		AccelerationComponent accelerationComponent = ComponentSerializer<AccelerationComponent>.Cast(component);
		if (accelerationComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		float3 float5 = default;
		float5.x = stream.ReadHalf();
		float5.y = stream.ReadHalf();
		float5.z = stream.ReadHalf();
		bool3 bool5 = float5 != accelerationComponent.DesiredAcceleration;
		if (bool5.x || bool5.y || bool5.z)
		{
			accelerationComponent.DesiredAcceleration = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
