#define LOG_PUBLISH
using CSnap.Math;
using GamePlay;

namespace CSnap.Core;

public class DropItemNetDataComponentSerializer : ComponentSerializer<DropItemNetDataComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 56;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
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
			Log.Publish("compare failed !!,type {0} index = 0, local :{1}, remote:{2}", GetType().Name, int5, int6);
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
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, int7, int8);
			return flag;
		}
		int4 zero = int4.zero;
		int4 zero2 = int4.zero;
		zero.x = lhs.ReadInt();
		zero.y = lhs.ReadInt();
		zero.z = lhs.ReadInt();
		zero2.x = rhs.ReadInt();
		zero2.y = rhs.ReadInt();
		zero2.z = rhs.ReadInt();
		flag = flag && (float)math.abs(zero.x - zero2.x) < 100f && (float)math.abs(zero.y - zero2.y) < 100f && (float)math.abs(zero.z - zero2.z) < 100f && (float)math.abs(zero.w - zero2.w) < 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, zero, zero2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		DropItemNetDataComponent dropItemNetDataComponent = ComponentSerializer<DropItemNetDataComponent>.Cast(lhs);
		DropItemNetDataComponent dropItemNetDataComponent2 = ComponentSerializer<DropItemNetDataComponent>.Cast(rhs);
		if (dropItemNetDataComponent == null || dropItemNetDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(dropItemNetDataComponent.StartPosition - dropItemNetDataComponent2.StartPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(dropItemNetDataComponent.Position - dropItemNetDataComponent2.Position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(dropItemNetDataComponent.Rotation.x - dropItemNetDataComponent2.Rotation.x) < 0.1f && math.abs(dropItemNetDataComponent.Rotation.y - dropItemNetDataComponent2.Rotation.y) < 0.1f && math.abs(dropItemNetDataComponent.Rotation.z - dropItemNetDataComponent2.Rotation.z) < 0.1f && math.abs(dropItemNetDataComponent.Rotation.w - dropItemNetDataComponent2.Rotation.w) < 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemNetDataComponent.CheckRadius.Equals(dropItemNetDataComponent2.CheckRadius);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemNetDataComponent.DropItemId.Equals(dropItemNetDataComponent2.DropItemId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && dropItemNetDataComponent.VisibleEntityId.Equals(dropItemNetDataComponent2.VisibleEntityId);
		if (!flag)
		{
			return flag;
		}
		return flag && dropItemNetDataComponent.ActualId.Equals(dropItemNetDataComponent2.ActualId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DropItemNetDataComponent dropItemNetDataComponent = ComponentSerializer<DropItemNetDataComponent>.Cast(from);
		DropItemNetDataComponent dropItemNetDataComponent2 = ComponentSerializer<DropItemNetDataComponent>.Cast(to);
		if (dropItemNetDataComponent != null && dropItemNetDataComponent2 != null)
		{
			dropItemNetDataComponent2.StartPosition = dropItemNetDataComponent.StartPosition;
			dropItemNetDataComponent2.Position = dropItemNetDataComponent.Position;
			dropItemNetDataComponent2.Rotation = dropItemNetDataComponent.Rotation;
			dropItemNetDataComponent2.CheckRadius = dropItemNetDataComponent.CheckRadius;
			dropItemNetDataComponent2.DropItemId = dropItemNetDataComponent.DropItemId;
			dropItemNetDataComponent2.VisibleEntityId = dropItemNetDataComponent.VisibleEntityId;
			dropItemNetDataComponent2.ActualId = dropItemNetDataComponent.ActualId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DropItemNetDataComponent dropItemNetDataComponent = ComponentSerializer<DropItemNetDataComponent>.Cast(component);
		if (dropItemNetDataComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)math.round(dropItemNetDataComponent.StartPosition.x * 1000f)).AddInt((int)math.round(dropItemNetDataComponent.StartPosition.y * 1000f)).AddInt((int)math.round(dropItemNetDataComponent.StartPosition.z * 1000f));
			stream.AddInt((int)math.round(dropItemNetDataComponent.Position.x * 1000f)).AddInt((int)math.round(dropItemNetDataComponent.Position.y * 1000f)).AddInt((int)math.round(dropItemNetDataComponent.Position.z * 1000f));
			float3 float5 = dropItemNetDataComponent.Rotation.ToEular();
			stream.AddInt((int)math.round(float5.x * 1000f)).AddInt((int)math.round(float5.y * 1000f)).AddInt((int)math.round(float5.z * 1000f));
			stream.AddInt(dropItemNetDataComponent.CheckRadius);
			stream.AddInt(dropItemNetDataComponent.DropItemId);
			stream.AddInt(dropItemNetDataComponent.VisibleEntityId);
			stream.AddInt(dropItemNetDataComponent.ActualId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		DropItemNetDataComponent dropItemNetDataComponent = ComponentSerializer<DropItemNetDataComponent>.Cast(component);
		if (dropItemNetDataComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != dropItemNetDataComponent.StartPosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			dropItemNetDataComponent.StartPosition = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != dropItemNetDataComponent.Position;
		if (bool6.x || bool6.y || bool6.z)
		{
			dropItemNetDataComponent.Position = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		quaternion quaternion2 = quaternion.Euler(new float3
		{
			x = (float)stream.ReadInt() / 1000f,
			y = (float)stream.ReadInt() / 1000f,
			z = (float)stream.ReadInt() / 1000f
		});
		if (dropItemNetDataComponent.Rotation != quaternion2)
		{
			dropItemNetDataComponent.Rotation = quaternion2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != dropItemNetDataComponent.CheckRadius)
		{
			dropItemNetDataComponent.CheckRadius = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != dropItemNetDataComponent.DropItemId)
		{
			dropItemNetDataComponent.DropItemId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != dropItemNetDataComponent.VisibleEntityId)
		{
			dropItemNetDataComponent.VisibleEntityId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != dropItemNetDataComponent.ActualId)
		{
			dropItemNetDataComponent.ActualId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
