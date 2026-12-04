#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SendCreateObstacleItemInfoReliableSerializer : ComponentSerializer<SendCreateObstacleItemInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 57;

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
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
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
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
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
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendCreateObstacleItemInfoReliable sendCreateObstacleItemInfoReliable = ComponentSerializer<SendCreateObstacleItemInfoReliable>.Cast(lhs);
		SendCreateObstacleItemInfoReliable sendCreateObstacleItemInfoReliable2 = ComponentSerializer<SendCreateObstacleItemInfoReliable>.Cast(rhs);
		if (sendCreateObstacleItemInfoReliable == null || sendCreateObstacleItemInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(sendCreateObstacleItemInfoReliable.spawnPosition - sendCreateObstacleItemInfoReliable2.spawnPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(sendCreateObstacleItemInfoReliable.spawnRotation.x - sendCreateObstacleItemInfoReliable2.spawnRotation.x) < 0.1f && math.abs(sendCreateObstacleItemInfoReliable.spawnRotation.y - sendCreateObstacleItemInfoReliable2.spawnRotation.y) < 0.1f && math.abs(sendCreateObstacleItemInfoReliable.spawnRotation.z - sendCreateObstacleItemInfoReliable2.spawnRotation.z) < 0.1f && math.abs(sendCreateObstacleItemInfoReliable.spawnRotation.w - sendCreateObstacleItemInfoReliable2.spawnRotation.w) < 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.casterId.Equals(sendCreateObstacleItemInfoReliable2.casterId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.ownerId.Equals(sendCreateObstacleItemInfoReliable2.ownerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.ObstacleItemId.Equals(sendCreateObstacleItemInfoReliable2.ObstacleItemId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.RankFactorThousand.Equals(sendCreateObstacleItemInfoReliable2.RankFactorThousand);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.Consumed.Equals(sendCreateObstacleItemInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.RequestFrame.Equals(sendCreateObstacleItemInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.CheckEntityID.Equals(sendCreateObstacleItemInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.CheckKeepFrame.Equals(sendCreateObstacleItemInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateObstacleItemInfoReliable.UnDiscard.Equals(sendCreateObstacleItemInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendCreateObstacleItemInfoReliable.WaitCheckEntity.Equals(sendCreateObstacleItemInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendCreateObstacleItemInfoReliable sendCreateObstacleItemInfoReliable = ComponentSerializer<SendCreateObstacleItemInfoReliable>.Cast(from);
		SendCreateObstacleItemInfoReliable sendCreateObstacleItemInfoReliable2 = ComponentSerializer<SendCreateObstacleItemInfoReliable>.Cast(to);
		if (sendCreateObstacleItemInfoReliable != null && sendCreateObstacleItemInfoReliable2 != null)
		{
			sendCreateObstacleItemInfoReliable2.spawnPosition = sendCreateObstacleItemInfoReliable.spawnPosition;
			sendCreateObstacleItemInfoReliable2.spawnRotation = sendCreateObstacleItemInfoReliable.spawnRotation;
			sendCreateObstacleItemInfoReliable2.casterId = sendCreateObstacleItemInfoReliable.casterId;
			sendCreateObstacleItemInfoReliable2.ownerId = sendCreateObstacleItemInfoReliable.ownerId;
			sendCreateObstacleItemInfoReliable2.ObstacleItemId = sendCreateObstacleItemInfoReliable.ObstacleItemId;
			sendCreateObstacleItemInfoReliable2.RankFactorThousand = sendCreateObstacleItemInfoReliable.RankFactorThousand;
			sendCreateObstacleItemInfoReliable2.Consumed = sendCreateObstacleItemInfoReliable.Consumed;
			sendCreateObstacleItemInfoReliable2.RequestFrame = sendCreateObstacleItemInfoReliable.RequestFrame;
			sendCreateObstacleItemInfoReliable2.CheckEntityID = sendCreateObstacleItemInfoReliable.CheckEntityID;
			sendCreateObstacleItemInfoReliable2.CheckKeepFrame = sendCreateObstacleItemInfoReliable.CheckKeepFrame;
			sendCreateObstacleItemInfoReliable2.UnDiscard = sendCreateObstacleItemInfoReliable.UnDiscard;
			sendCreateObstacleItemInfoReliable2.WaitCheckEntity = sendCreateObstacleItemInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendCreateObstacleItemInfoReliable sendCreateObstacleItemInfoReliable = ComponentSerializer<SendCreateObstacleItemInfoReliable>.Cast(component);
		if (sendCreateObstacleItemInfoReliable != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt((int)math.round(sendCreateObstacleItemInfoReliable.spawnPosition.x * 1000f)).AddInt((int)math.round(sendCreateObstacleItemInfoReliable.spawnPosition.y * 1000f)).AddInt((int)math.round(sendCreateObstacleItemInfoReliable.spawnPosition.z * 1000f));
			float3 float5 = sendCreateObstacleItemInfoReliable.spawnRotation.ToEular();
			stream.AddInt((int)math.round(float5.x * 1000f)).AddInt((int)math.round(float5.y * 1000f)).AddInt((int)math.round(float5.z * 1000f));
			stream.AddUInt(sendCreateObstacleItemInfoReliable.casterId);
			stream.AddUInt(sendCreateObstacleItemInfoReliable.ownerId);
			stream.AddInt(sendCreateObstacleItemInfoReliable.ObstacleItemId);
			stream.AddInt(sendCreateObstacleItemInfoReliable.RankFactorThousand);
			stream.AddUInt(sendCreateObstacleItemInfoReliable.RequestFrame);
			stream.AddUInt(sendCreateObstacleItemInfoReliable.CheckEntityID);
			stream.AddUInt(sendCreateObstacleItemInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendCreateObstacleItemInfoReliable.Consumed)
			{
				num |= 1;
			}
			if (sendCreateObstacleItemInfoReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendCreateObstacleItemInfoReliable.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		SendCreateObstacleItemInfoReliable sendCreateObstacleItemInfoReliable = ComponentSerializer<SendCreateObstacleItemInfoReliable>.Cast(component);
		if (sendCreateObstacleItemInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(3);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != sendCreateObstacleItemInfoReliable.spawnPosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			sendCreateObstacleItemInfoReliable.spawnPosition = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		quaternion quaternion2 = quaternion.Euler(new float3
		{
			x = (float)stream.ReadInt() / 1000f,
			y = (float)stream.ReadInt() / 1000f,
			z = (float)stream.ReadInt() / 1000f
		});
		if (sendCreateObstacleItemInfoReliable.spawnRotation != quaternion2)
		{
			sendCreateObstacleItemInfoReliable.spawnRotation = quaternion2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != sendCreateObstacleItemInfoReliable.casterId)
		{
			sendCreateObstacleItemInfoReliable.casterId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendCreateObstacleItemInfoReliable.ownerId)
		{
			sendCreateObstacleItemInfoReliable.ownerId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != sendCreateObstacleItemInfoReliable.ObstacleItemId)
		{
			sendCreateObstacleItemInfoReliable.ObstacleItemId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != sendCreateObstacleItemInfoReliable.RankFactorThousand)
		{
			sendCreateObstacleItemInfoReliable.RankFactorThousand = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendCreateObstacleItemInfoReliable.RequestFrame)
		{
			sendCreateObstacleItemInfoReliable.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendCreateObstacleItemInfoReliable.CheckEntityID)
		{
			sendCreateObstacleItemInfoReliable.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != sendCreateObstacleItemInfoReliable.CheckKeepFrame)
		{
			sendCreateObstacleItemInfoReliable.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		sendCreateObstacleItemInfoReliable.Consumed = (num8 & 1) != 0;
		sendCreateObstacleItemInfoReliable.UnDiscard = (num8 & 2) != 0;
		sendCreateObstacleItemInfoReliable.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
