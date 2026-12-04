#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class ObstacleItemNetDataComponentSerializer : ComponentSerializer<ObstacleItemNetDataComponent>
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
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, zero, zero2);
			return flag;
		}
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && (float)math.abs(num11 - num12) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag;
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		ObstacleItemNetDataComponent obstacleItemNetDataComponent = ComponentSerializer<ObstacleItemNetDataComponent>.Cast(lhs);
		ObstacleItemNetDataComponent obstacleItemNetDataComponent2 = ComponentSerializer<ObstacleItemNetDataComponent>.Cast(rhs);
		if (obstacleItemNetDataComponent == null || obstacleItemNetDataComponent2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(obstacleItemNetDataComponent.Position - obstacleItemNetDataComponent2.Position) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(obstacleItemNetDataComponent.Rotation.x - obstacleItemNetDataComponent2.Rotation.x) < 0.1f && math.abs(obstacleItemNetDataComponent.Rotation.y - obstacleItemNetDataComponent2.Rotation.y) < 0.1f && math.abs(obstacleItemNetDataComponent.Rotation.z - obstacleItemNetDataComponent2.Rotation.z) < 0.1f && math.abs(obstacleItemNetDataComponent.Rotation.w - obstacleItemNetDataComponent2.Rotation.w) < 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && obstacleItemNetDataComponent.ObstacleItemId.Equals(obstacleItemNetDataComponent2.ObstacleItemId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && obstacleItemNetDataComponent.CasterEntityId.Equals(obstacleItemNetDataComponent2.CasterEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && obstacleItemNetDataComponent.OwnerEntityId.Equals(obstacleItemNetDataComponent2.OwnerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && obstacleItemNetDataComponent.TeamId.Equals(obstacleItemNetDataComponent2.TeamId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && obstacleItemNetDataComponent.Camp.Equals(obstacleItemNetDataComponent2.Camp);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(obstacleItemNetDataComponent.LeftTime - obstacleItemNetDataComponent2.LeftTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		return flag && obstacleItemNetDataComponent.FollowEntityId.Equals(obstacleItemNetDataComponent2.FollowEntityId);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		ObstacleItemNetDataComponent obstacleItemNetDataComponent = ComponentSerializer<ObstacleItemNetDataComponent>.Cast(from);
		ObstacleItemNetDataComponent obstacleItemNetDataComponent2 = ComponentSerializer<ObstacleItemNetDataComponent>.Cast(to);
		if (obstacleItemNetDataComponent != null && obstacleItemNetDataComponent2 != null)
		{
			obstacleItemNetDataComponent2.Position = obstacleItemNetDataComponent.Position;
			obstacleItemNetDataComponent2.Rotation = obstacleItemNetDataComponent.Rotation;
			obstacleItemNetDataComponent2.ObstacleItemId = obstacleItemNetDataComponent.ObstacleItemId;
			obstacleItemNetDataComponent2.CasterEntityId = obstacleItemNetDataComponent.CasterEntityId;
			obstacleItemNetDataComponent2.OwnerEntityId = obstacleItemNetDataComponent.OwnerEntityId;
			obstacleItemNetDataComponent2.TeamId = obstacleItemNetDataComponent.TeamId;
			obstacleItemNetDataComponent2.Camp = obstacleItemNetDataComponent.Camp;
			obstacleItemNetDataComponent2.LeftTime = obstacleItemNetDataComponent.LeftTime;
			obstacleItemNetDataComponent2.FollowEntityId = obstacleItemNetDataComponent.FollowEntityId;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		ObstacleItemNetDataComponent obstacleItemNetDataComponent = ComponentSerializer<ObstacleItemNetDataComponent>.Cast(component);
		if (obstacleItemNetDataComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt((int)math.round(obstacleItemNetDataComponent.Position.x * 1000f)).AddInt((int)math.round(obstacleItemNetDataComponent.Position.y * 1000f)).AddInt((int)math.round(obstacleItemNetDataComponent.Position.z * 1000f));
			float3 float5 = obstacleItemNetDataComponent.Rotation.ToEular();
			stream.AddInt((int)math.round(float5.x * 1000f)).AddInt((int)math.round(float5.y * 1000f)).AddInt((int)math.round(float5.z * 1000f));
			stream.AddInt(obstacleItemNetDataComponent.ObstacleItemId);
			stream.AddUInt(obstacleItemNetDataComponent.CasterEntityId);
			stream.AddUInt(obstacleItemNetDataComponent.OwnerEntityId);
			stream.AddUInt(obstacleItemNetDataComponent.TeamId);
			stream.AddUInt(obstacleItemNetDataComponent.Camp);
			stream.AddInt((int)math.round(obstacleItemNetDataComponent.LeftTime * 1000f));
			stream.AddUInt(obstacleItemNetDataComponent.FollowEntityId);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		ObstacleItemNetDataComponent obstacleItemNetDataComponent = ComponentSerializer<ObstacleItemNetDataComponent>.Cast(component);
		if (obstacleItemNetDataComponent == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != obstacleItemNetDataComponent.Position;
		if (bool5.x || bool5.y || bool5.z)
		{
			obstacleItemNetDataComponent.Position = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		quaternion quaternion2 = quaternion.Euler(new float3
		{
			x = (float)stream.ReadInt() / 1000f,
			y = (float)stream.ReadInt() / 1000f,
			z = (float)stream.ReadInt() / 1000f
		});
		if (obstacleItemNetDataComponent.Rotation != quaternion2)
		{
			obstacleItemNetDataComponent.Rotation = quaternion2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != obstacleItemNetDataComponent.ObstacleItemId)
		{
			obstacleItemNetDataComponent.ObstacleItemId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != obstacleItemNetDataComponent.CasterEntityId)
		{
			obstacleItemNetDataComponent.CasterEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != obstacleItemNetDataComponent.OwnerEntityId)
		{
			obstacleItemNetDataComponent.OwnerEntityId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != obstacleItemNetDataComponent.TeamId)
		{
			obstacleItemNetDataComponent.TeamId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != obstacleItemNetDataComponent.Camp)
		{
			obstacleItemNetDataComponent.Camp = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num6 = (float)stream.ReadInt() / 1000f;
		if (num6 != obstacleItemNetDataComponent.LeftTime)
		{
			obstacleItemNetDataComponent.LeftTime = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != obstacleItemNetDataComponent.FollowEntityId)
		{
			obstacleItemNetDataComponent.FollowEntityId = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		stream.EndReadComponent();
		return flag;
	}
}
