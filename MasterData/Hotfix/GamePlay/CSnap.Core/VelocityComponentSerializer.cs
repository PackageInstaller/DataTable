#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class VelocityComponentSerializer : ComponentSerializer<VelocityComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AutonomousState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 32;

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
		float3 float7 = default;
		float7.x = lhs.ReadHalf();
		float7.y = lhs.ReadHalf();
		float7.z = lhs.ReadHalf();
		float3 float8 = default;
		float8.x = rhs.ReadHalf();
		float8.y = rhs.ReadHalf();
		float8.z = rhs.ReadHalf();
		flag = flag && math.all(math.abs(float7 - float8) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, float7, float8);
			return flag;
		}
		float num = lhs.ReadHalf();
		float num2 = rhs.ReadHalf();
		flag = flag && math.abs(num - num2) <= 0.1f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		VelocityComponent velocityComponent = ComponentSerializer<VelocityComponent>.Cast(lhs);
		VelocityComponent velocityComponent2 = ComponentSerializer<VelocityComponent>.Cast(rhs);
		if (velocityComponent == null || velocityComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(velocityComponent.DesiredVelocity - velocityComponent2.DesiredVelocity) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(velocityComponent.ActualVelocity - velocityComponent2.ActualVelocity) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(velocityComponent.DesiredMaxSpeed - velocityComponent2.DesiredMaxSpeed) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && velocityComponent.VelocityPropertyMaskValue.Equals(velocityComponent2.VelocityPropertyMaskValue);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		VelocityComponent velocityComponent = ComponentSerializer<VelocityComponent>.Cast(from);
		VelocityComponent velocityComponent2 = ComponentSerializer<VelocityComponent>.Cast(to);
		if (velocityComponent != null && velocityComponent2 != null)
		{
			velocityComponent2.DesiredVelocity = velocityComponent.DesiredVelocity;
			velocityComponent2.ActualVelocity = velocityComponent.ActualVelocity;
			velocityComponent2.DesiredMaxSpeed = velocityComponent.DesiredMaxSpeed;
			velocityComponent2.VelocityPropertyMaskValue = velocityComponent.VelocityPropertyMaskValue;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		VelocityComponent velocityComponent = ComponentSerializer<VelocityComponent>.Cast(component);
		if (velocityComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddHalf(velocityComponent.DesiredVelocity.x);
			stream.AddHalf(velocityComponent.DesiredVelocity.y);
			stream.AddHalf(velocityComponent.DesiredVelocity.z);
			stream.AddHalf(velocityComponent.ActualVelocity.x);
			stream.AddHalf(velocityComponent.ActualVelocity.y);
			stream.AddHalf(velocityComponent.ActualVelocity.z);
			stream.AddHalf(velocityComponent.DesiredMaxSpeed);
			stream.AddInt(velocityComponent.VelocityPropertyMaskValue);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		VelocityComponent velocityComponent = ComponentSerializer<VelocityComponent>.Cast(component);
		if (velocityComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		float3 float5 = default;
		float5.x = stream.ReadHalf();
		float5.y = stream.ReadHalf();
		float5.z = stream.ReadHalf();
		bool3 bool5 = float5 != velocityComponent.DesiredVelocity;
		if (bool5.x || bool5.y || bool5.z)
		{
			velocityComponent.DesiredVelocity = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = stream.ReadHalf();
		float6.y = stream.ReadHalf();
		float6.z = stream.ReadHalf();
		bool3 bool6 = float6 != velocityComponent.ActualVelocity;
		if (bool6.x || bool6.y || bool6.z)
		{
			velocityComponent.ActualVelocity = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num = stream.ReadHalf();
		if (num != velocityComponent.DesiredMaxSpeed)
		{
			velocityComponent.DesiredMaxSpeed = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != velocityComponent.VelocityPropertyMaskValue)
		{
			velocityComponent.VelocityPropertyMaskValue = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
