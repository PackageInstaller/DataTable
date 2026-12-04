#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;
using cfg.common;

namespace CSnap.Core;

public class SendCreateDropItemInfoReliableSerializer : ComponentSerializer<SendCreateDropItemInfoReliable>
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
		EDropItemWayEnum eDropItemWayEnum = (EDropItemWayEnum)lhs.ReadInt();
		EDropItemWayEnum eDropItemWayEnum2 = (EDropItemWayEnum)rhs.ReadInt();
		flag = flag && eDropItemWayEnum.ValueEquals(eDropItemWayEnum2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, eDropItemWayEnum, eDropItemWayEnum2);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendCreateDropItemInfoReliable sendCreateDropItemInfoReliable = ComponentSerializer<SendCreateDropItemInfoReliable>.Cast(lhs);
		SendCreateDropItemInfoReliable sendCreateDropItemInfoReliable2 = ComponentSerializer<SendCreateDropItemInfoReliable>.Cast(rhs);
		if (sendCreateDropItemInfoReliable == null || sendCreateDropItemInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(sendCreateDropItemInfoReliable.SpawnPosition - sendCreateDropItemInfoReliable2.SpawnPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(sendCreateDropItemInfoReliable.SpawnRotation.x - sendCreateDropItemInfoReliable2.SpawnRotation.x) < 0.1f && math.abs(sendCreateDropItemInfoReliable.SpawnRotation.y - sendCreateDropItemInfoReliable2.SpawnRotation.y) < 0.1f && math.abs(sendCreateDropItemInfoReliable.SpawnRotation.z - sendCreateDropItemInfoReliable2.SpawnRotation.z) < 0.1f && math.abs(sendCreateDropItemInfoReliable.SpawnRotation.w - sendCreateDropItemInfoReliable2.SpawnRotation.w) < 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.DropItemId.Equals(sendCreateDropItemInfoReliable2.DropItemId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.CasterId.Equals(sendCreateDropItemInfoReliable2.CasterId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.OwnerId.Equals(sendCreateDropItemInfoReliable2.OwnerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.DropItemWay.ValueEquals(sendCreateDropItemInfoReliable2.DropItemWay);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.Consumed.Equals(sendCreateDropItemInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.RequestFrame.Equals(sendCreateDropItemInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.CheckEntityID.Equals(sendCreateDropItemInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.CheckKeepFrame.Equals(sendCreateDropItemInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateDropItemInfoReliable.UnDiscard.Equals(sendCreateDropItemInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendCreateDropItemInfoReliable.WaitCheckEntity.Equals(sendCreateDropItemInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendCreateDropItemInfoReliable sendCreateDropItemInfoReliable = ComponentSerializer<SendCreateDropItemInfoReliable>.Cast(from);
		SendCreateDropItemInfoReliable sendCreateDropItemInfoReliable2 = ComponentSerializer<SendCreateDropItemInfoReliable>.Cast(to);
		if (sendCreateDropItemInfoReliable != null && sendCreateDropItemInfoReliable2 != null)
		{
			sendCreateDropItemInfoReliable2.SpawnPosition = sendCreateDropItemInfoReliable.SpawnPosition;
			sendCreateDropItemInfoReliable2.SpawnRotation = sendCreateDropItemInfoReliable.SpawnRotation;
			sendCreateDropItemInfoReliable2.DropItemId = sendCreateDropItemInfoReliable.DropItemId;
			sendCreateDropItemInfoReliable2.CasterId = sendCreateDropItemInfoReliable.CasterId;
			sendCreateDropItemInfoReliable2.OwnerId = sendCreateDropItemInfoReliable.OwnerId;
			sendCreateDropItemInfoReliable2.DropItemWay = sendCreateDropItemInfoReliable.DropItemWay;
			sendCreateDropItemInfoReliable2.Consumed = sendCreateDropItemInfoReliable.Consumed;
			sendCreateDropItemInfoReliable2.RequestFrame = sendCreateDropItemInfoReliable.RequestFrame;
			sendCreateDropItemInfoReliable2.CheckEntityID = sendCreateDropItemInfoReliable.CheckEntityID;
			sendCreateDropItemInfoReliable2.CheckKeepFrame = sendCreateDropItemInfoReliable.CheckKeepFrame;
			sendCreateDropItemInfoReliable2.UnDiscard = sendCreateDropItemInfoReliable.UnDiscard;
			sendCreateDropItemInfoReliable2.WaitCheckEntity = sendCreateDropItemInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendCreateDropItemInfoReliable sendCreateDropItemInfoReliable = ComponentSerializer<SendCreateDropItemInfoReliable>.Cast(component);
		if (sendCreateDropItemInfoReliable != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt((int)math.round(sendCreateDropItemInfoReliable.SpawnPosition.x * 1000f)).AddInt((int)math.round(sendCreateDropItemInfoReliable.SpawnPosition.y * 1000f)).AddInt((int)math.round(sendCreateDropItemInfoReliable.SpawnPosition.z * 1000f));
			float3 float5 = sendCreateDropItemInfoReliable.SpawnRotation.ToEular();
			stream.AddInt((int)math.round(float5.x * 1000f)).AddInt((int)math.round(float5.y * 1000f)).AddInt((int)math.round(float5.z * 1000f));
			stream.AddInt(sendCreateDropItemInfoReliable.DropItemId);
			stream.AddUInt(sendCreateDropItemInfoReliable.CasterId);
			stream.AddUInt(sendCreateDropItemInfoReliable.OwnerId);
			stream.AddInt((int)sendCreateDropItemInfoReliable.DropItemWay);
			stream.AddUInt(sendCreateDropItemInfoReliable.RequestFrame);
			stream.AddUInt(sendCreateDropItemInfoReliable.CheckEntityID);
			stream.AddUInt(sendCreateDropItemInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendCreateDropItemInfoReliable.Consumed)
			{
				num |= 1;
			}
			if (sendCreateDropItemInfoReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendCreateDropItemInfoReliable.WaitCheckEntity)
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
		SendCreateDropItemInfoReliable sendCreateDropItemInfoReliable = ComponentSerializer<SendCreateDropItemInfoReliable>.Cast(component);
		if (sendCreateDropItemInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(3);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != sendCreateDropItemInfoReliable.SpawnPosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			sendCreateDropItemInfoReliable.SpawnPosition = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		quaternion quaternion2 = quaternion.Euler(new float3
		{
			x = (float)stream.ReadInt() / 1000f,
			y = (float)stream.ReadInt() / 1000f,
			z = (float)stream.ReadInt() / 1000f
		});
		if (sendCreateDropItemInfoReliable.SpawnRotation != quaternion2)
		{
			sendCreateDropItemInfoReliable.SpawnRotation = quaternion2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num = stream.ReadInt();
		if (num != sendCreateDropItemInfoReliable.DropItemId)
		{
			sendCreateDropItemInfoReliable.DropItemId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendCreateDropItemInfoReliable.CasterId)
		{
			sendCreateDropItemInfoReliable.CasterId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendCreateDropItemInfoReliable.OwnerId)
		{
			sendCreateDropItemInfoReliable.OwnerId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		EDropItemWayEnum eDropItemWayEnum = (EDropItemWayEnum)stream.ReadInt();
		if (eDropItemWayEnum != sendCreateDropItemInfoReliable.DropItemWay)
		{
			sendCreateDropItemInfoReliable.DropItemWay = eDropItemWayEnum;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendCreateDropItemInfoReliable.RequestFrame)
		{
			sendCreateDropItemInfoReliable.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendCreateDropItemInfoReliable.CheckEntityID)
		{
			sendCreateDropItemInfoReliable.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendCreateDropItemInfoReliable.CheckKeepFrame)
		{
			sendCreateDropItemInfoReliable.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		sendCreateDropItemInfoReliable.Consumed = (num7 & 1) != 0;
		sendCreateDropItemInfoReliable.UnDiscard = (num7 & 2) != 0;
		sendCreateDropItemInfoReliable.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
