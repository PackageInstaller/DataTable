#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SendCreateAoeInfoReliableSerializer : ComponentSerializer<SendCreateAoeInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 109;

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
		uint num = lhs.ReadUInt();
		uint num2 = rhs.ReadUInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		BDSource bDSource = lhs.ReadValueType<BDSource>();
		BDSource bDSource2 = rhs.ReadValueType<BDSource>();
		flag = flag && bDSource.ValueEquals(bDSource2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, bDSource, bDSource2);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && (float)math.abs(num9 - num10) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		FAoeDynSpawnParameter fAoeDynSpawnParameter = lhs.ReadValueType<FAoeDynSpawnParameter>();
		FAoeDynSpawnParameter fAoeDynSpawnParameter2 = rhs.ReadValueType<FAoeDynSpawnParameter>();
		flag = flag && fAoeDynSpawnParameter.ValueEquals(fAoeDynSpawnParameter2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, fAoeDynSpawnParameter, fAoeDynSpawnParameter2);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 13, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		uint num17 = lhs.ReadUInt();
		uint num18 = rhs.ReadUInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 14, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		uint num19 = lhs.ReadUInt();
		uint num20 = rhs.ReadUInt();
		flag = flag && num19.Equals(num20);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 15, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendCreateAoeInfoReliable sendCreateAoeInfoReliable = ComponentSerializer<SendCreateAoeInfoReliable>.Cast(lhs);
		SendCreateAoeInfoReliable sendCreateAoeInfoReliable2 = ComponentSerializer<SendCreateAoeInfoReliable>.Cast(rhs);
		if (sendCreateAoeInfoReliable == null || sendCreateAoeInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(sendCreateAoeInfoReliable.spawnPosition - sendCreateAoeInfoReliable2.spawnPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(sendCreateAoeInfoReliable.spawnRotation.x - sendCreateAoeInfoReliable2.spawnRotation.x) < 0.1f && math.abs(sendCreateAoeInfoReliable.spawnRotation.y - sendCreateAoeInfoReliable2.spawnRotation.y) < 0.1f && math.abs(sendCreateAoeInfoReliable.spawnRotation.z - sendCreateAoeInfoReliable2.spawnRotation.z) < 0.1f && math.abs(sendCreateAoeInfoReliable.spawnRotation.w - sendCreateAoeInfoReliable2.spawnRotation.w) < 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(sendCreateAoeInfoReliable.forwardVector - sendCreateAoeInfoReliable2.forwardVector) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.casterId.Equals(sendCreateAoeInfoReliable2.casterId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.ownerId.Equals(sendCreateAoeInfoReliable2.ownerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.referId.Equals(sendCreateAoeInfoReliable2.referId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.BDSource.ValueEquals(sendCreateAoeInfoReliable2.BDSource);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.aoeId.Equals(sendCreateAoeInfoReliable2.aoeId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(sendCreateAoeInfoReliable.delayCreateTime - sendCreateAoeInfoReliable2.delayCreateTime) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.CreateFromType.Equals(sendCreateAoeInfoReliable2.CreateFromType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.CreateAOEType.Equals(sendCreateAoeInfoReliable2.CreateAOEType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.AoeDynSpawnParameter.ValueEquals(sendCreateAoeInfoReliable2.AoeDynSpawnParameter);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.Consumed.Equals(sendCreateAoeInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.RequestFrame.Equals(sendCreateAoeInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.CheckEntityID.Equals(sendCreateAoeInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.CheckKeepFrame.Equals(sendCreateAoeInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateAoeInfoReliable.UnDiscard.Equals(sendCreateAoeInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendCreateAoeInfoReliable.WaitCheckEntity.Equals(sendCreateAoeInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendCreateAoeInfoReliable sendCreateAoeInfoReliable = ComponentSerializer<SendCreateAoeInfoReliable>.Cast(from);
		SendCreateAoeInfoReliable sendCreateAoeInfoReliable2 = ComponentSerializer<SendCreateAoeInfoReliable>.Cast(to);
		if (sendCreateAoeInfoReliable != null && sendCreateAoeInfoReliable2 != null)
		{
			sendCreateAoeInfoReliable2.spawnPosition = sendCreateAoeInfoReliable.spawnPosition;
			sendCreateAoeInfoReliable2.spawnRotation = sendCreateAoeInfoReliable.spawnRotation;
			sendCreateAoeInfoReliable2.forwardVector = sendCreateAoeInfoReliable.forwardVector;
			sendCreateAoeInfoReliable2.casterId = sendCreateAoeInfoReliable.casterId;
			sendCreateAoeInfoReliable2.ownerId = sendCreateAoeInfoReliable.ownerId;
			sendCreateAoeInfoReliable2.referId = sendCreateAoeInfoReliable.referId;
			sendCreateAoeInfoReliable2.BDSource = sendCreateAoeInfoReliable.BDSource;
			sendCreateAoeInfoReliable2.aoeId = sendCreateAoeInfoReliable.aoeId;
			sendCreateAoeInfoReliable2.delayCreateTime = sendCreateAoeInfoReliable.delayCreateTime;
			sendCreateAoeInfoReliable2.CreateFromType = sendCreateAoeInfoReliable.CreateFromType;
			sendCreateAoeInfoReliable2.CreateAOEType = sendCreateAoeInfoReliable.CreateAOEType;
			sendCreateAoeInfoReliable2.AoeDynSpawnParameter = sendCreateAoeInfoReliable.AoeDynSpawnParameter;
			sendCreateAoeInfoReliable2.Consumed = sendCreateAoeInfoReliable.Consumed;
			sendCreateAoeInfoReliable2.RequestFrame = sendCreateAoeInfoReliable.RequestFrame;
			sendCreateAoeInfoReliable2.CheckEntityID = sendCreateAoeInfoReliable.CheckEntityID;
			sendCreateAoeInfoReliable2.CheckKeepFrame = sendCreateAoeInfoReliable.CheckKeepFrame;
			sendCreateAoeInfoReliable2.UnDiscard = sendCreateAoeInfoReliable.UnDiscard;
			sendCreateAoeInfoReliable2.WaitCheckEntity = sendCreateAoeInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendCreateAoeInfoReliable sendCreateAoeInfoReliable = ComponentSerializer<SendCreateAoeInfoReliable>.Cast(component);
		if (sendCreateAoeInfoReliable != null)
		{
			stream.BeginWriteComponent(4);
			stream.AddInt((int)math.round(sendCreateAoeInfoReliable.spawnPosition.x * 1000f)).AddInt((int)math.round(sendCreateAoeInfoReliable.spawnPosition.y * 1000f)).AddInt((int)math.round(sendCreateAoeInfoReliable.spawnPosition.z * 1000f));
			float3 float5 = sendCreateAoeInfoReliable.spawnRotation.ToEular();
			stream.AddInt((int)math.round(float5.x * 1000f)).AddInt((int)math.round(float5.y * 1000f)).AddInt((int)math.round(float5.z * 1000f));
			stream.AddInt((int)math.round(sendCreateAoeInfoReliable.forwardVector.x * 1000f)).AddInt((int)math.round(sendCreateAoeInfoReliable.forwardVector.y * 1000f)).AddInt((int)math.round(sendCreateAoeInfoReliable.forwardVector.z * 1000f));
			stream.AddUInt(sendCreateAoeInfoReliable.casterId);
			stream.AddUInt(sendCreateAoeInfoReliable.ownerId);
			stream.AddUInt(sendCreateAoeInfoReliable.referId);
			stream.AddValueType(sendCreateAoeInfoReliable.BDSource);
			stream.AddInt(sendCreateAoeInfoReliable.aoeId);
			stream.AddInt((int)math.round(sendCreateAoeInfoReliable.delayCreateTime * 1000f));
			stream.AddInt(sendCreateAoeInfoReliable.CreateFromType);
			stream.AddInt(sendCreateAoeInfoReliable.CreateAOEType);
			stream.AddValueType(sendCreateAoeInfoReliable.AoeDynSpawnParameter);
			stream.AddUInt(sendCreateAoeInfoReliable.RequestFrame);
			stream.AddUInt(sendCreateAoeInfoReliable.CheckEntityID);
			stream.AddUInt(sendCreateAoeInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendCreateAoeInfoReliable.Consumed)
			{
				num |= 1;
			}
			if (sendCreateAoeInfoReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendCreateAoeInfoReliable.WaitCheckEntity)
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
		SendCreateAoeInfoReliable sendCreateAoeInfoReliable = ComponentSerializer<SendCreateAoeInfoReliable>.Cast(component);
		if (sendCreateAoeInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(4);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != sendCreateAoeInfoReliable.spawnPosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			sendCreateAoeInfoReliable.spawnPosition = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		quaternion quaternion2 = quaternion.Euler(new float3
		{
			x = (float)stream.ReadInt() / 1000f,
			y = (float)stream.ReadInt() / 1000f,
			z = (float)stream.ReadInt() / 1000f
		});
		if (sendCreateAoeInfoReliable.spawnRotation != quaternion2)
		{
			sendCreateAoeInfoReliable.spawnRotation = quaternion2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != sendCreateAoeInfoReliable.forwardVector;
		if (bool6.x || bool6.y || bool6.z)
		{
			sendCreateAoeInfoReliable.forwardVector = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != sendCreateAoeInfoReliable.casterId)
		{
			sendCreateAoeInfoReliable.casterId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendCreateAoeInfoReliable.ownerId)
		{
			sendCreateAoeInfoReliable.ownerId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != sendCreateAoeInfoReliable.referId)
		{
			sendCreateAoeInfoReliable.referId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		BDSource bDSource = stream.ReadValueType<BDSource>();
		if (!bDSource.ValueEquals(sendCreateAoeInfoReliable.BDSource))
		{
			sendCreateAoeInfoReliable.BDSource = bDSource;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != sendCreateAoeInfoReliable.aoeId)
		{
			sendCreateAoeInfoReliable.aoeId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num5 = (float)stream.ReadInt() / 1000f;
		if (num5 != sendCreateAoeInfoReliable.delayCreateTime)
		{
			sendCreateAoeInfoReliable.delayCreateTime = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num6 = stream.ReadInt();
		if (num6 != sendCreateAoeInfoReliable.CreateFromType)
		{
			sendCreateAoeInfoReliable.CreateFromType = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num7 = stream.ReadInt();
		if (num7 != sendCreateAoeInfoReliable.CreateAOEType)
		{
			sendCreateAoeInfoReliable.CreateAOEType = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		FAoeDynSpawnParameter fAoeDynSpawnParameter = stream.ReadValueType<FAoeDynSpawnParameter>();
		if (!fAoeDynSpawnParameter.ValueEquals(sendCreateAoeInfoReliable.AoeDynSpawnParameter))
		{
			sendCreateAoeInfoReliable.AoeDynSpawnParameter = fAoeDynSpawnParameter;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != sendCreateAoeInfoReliable.RequestFrame)
		{
			sendCreateAoeInfoReliable.RequestFrame = num8;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num9 = stream.ReadUInt();
		if (num9 != sendCreateAoeInfoReliable.CheckEntityID)
		{
			sendCreateAoeInfoReliable.CheckEntityID = num9;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num10 = stream.ReadUInt();
		if (num10 != sendCreateAoeInfoReliable.CheckKeepFrame)
		{
			sendCreateAoeInfoReliable.CheckKeepFrame = num10;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num11 = stream.ReadByte();
		sendCreateAoeInfoReliable.Consumed = (num11 & 1) != 0;
		sendCreateAoeInfoReliable.UnDiscard = (num11 & 2) != 0;
		sendCreateAoeInfoReliable.WaitCheckEntity = (num11 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
