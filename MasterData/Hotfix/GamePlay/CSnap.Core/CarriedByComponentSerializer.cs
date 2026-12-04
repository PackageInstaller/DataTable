#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class CarriedByComponentSerializer : ComponentSerializer<CarriedByComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.AlwaysRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 28;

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
		int3 int5 = default;
		int5.x = lhs.ReadInt();
		int5.y = lhs.ReadInt();
		int5.z = lhs.ReadInt();
		int3 int6 = default;
		int6.x = rhs.ReadInt();
		int6.y = rhs.ReadInt();
		int6.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int5 - int6) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, int5, int6);
			return flag;
		}
		int3 int7 = default;
		int7.x = lhs.ReadInt();
		int7.y = lhs.ReadInt();
		int7.z = lhs.ReadInt();
		int3 int8 = default;
		int8.x = rhs.ReadInt();
		int8.y = rhs.ReadInt();
		int8.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int7 - int8) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		CarriedByComponent carriedByComponent = ComponentSerializer<CarriedByComponent>.Cast(lhs);
		CarriedByComponent carriedByComponent2 = ComponentSerializer<CarriedByComponent>.Cast(rhs);
		if (carriedByComponent == null || carriedByComponent2 == null)
		{
			return false;
		}
		bool flag = true && carriedByComponent.CarrierEntityID.Equals(carriedByComponent2.CarrierEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(carriedByComponent.CarriedRelativePosition - carriedByComponent2.CarriedRelativePosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		return flag && math.all(math.abs(carriedByComponent.CarriedRelativeRot - carriedByComponent2.CarriedRelativeRot) <= new float3(0.1f, 0.1f, 0.1f));
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		CarriedByComponent carriedByComponent = ComponentSerializer<CarriedByComponent>.Cast(from);
		CarriedByComponent carriedByComponent2 = ComponentSerializer<CarriedByComponent>.Cast(to);
		if (carriedByComponent != null && carriedByComponent2 != null)
		{
			carriedByComponent2.CarrierEntityID = carriedByComponent.CarrierEntityID;
			carriedByComponent2.CarriedRelativePosition = carriedByComponent.CarriedRelativePosition;
			carriedByComponent2.CarriedRelativeRot = carriedByComponent.CarriedRelativeRot;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		CarriedByComponent carriedByComponent = ComponentSerializer<CarriedByComponent>.Cast(component);
		if (carriedByComponent != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddUInt(carriedByComponent.CarrierEntityID);
			stream.AddInt((int)math.round(carriedByComponent.CarriedRelativePosition.x * 1000f)).AddInt((int)math.round(carriedByComponent.CarriedRelativePosition.y * 1000f)).AddInt((int)math.round(carriedByComponent.CarriedRelativePosition.z * 1000f));
			stream.AddInt((int)math.round(carriedByComponent.CarriedRelativeRot.x * 1000f)).AddInt((int)math.round(carriedByComponent.CarriedRelativeRot.y * 1000f)).AddInt((int)math.round(carriedByComponent.CarriedRelativeRot.z * 1000f));
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		CarriedByComponent carriedByComponent = ComponentSerializer<CarriedByComponent>.Cast(component);
		if (carriedByComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		uint num = stream.ReadUInt();
		if (num != carriedByComponent.CarrierEntityID)
		{
			carriedByComponent.CarrierEntityID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != carriedByComponent.CarriedRelativePosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			carriedByComponent.CarriedRelativePosition = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != carriedByComponent.CarriedRelativeRot;
		if (bool6.x || bool6.y || bool6.z)
		{
			carriedByComponent.CarriedRelativeRot = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
