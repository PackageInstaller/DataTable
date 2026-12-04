#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SendCreateBulletInfoReliableSerializer : ComponentSerializer<SendCreateBulletInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 129;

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
		int3 int9 = default;
		int9.x = lhs.ReadInt();
		int9.y = lhs.ReadInt();
		int9.z = lhs.ReadInt();
		int3 int10 = default;
		int10.x = rhs.ReadInt();
		int10.y = rhs.ReadInt();
		int10.z = rhs.ReadInt();
		flag = flag && math.all(math.abs(int9 - int10) <= new float3(100f, 100f, 100f));
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, int9, int10);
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
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		FBulletDynamicParam fBulletDynamicParam = lhs.ReadValueType<FBulletDynamicParam>();
		FBulletDynamicParam fBulletDynamicParam2 = rhs.ReadValueType<FBulletDynamicParam>();
		flag = flag && fBulletDynamicParam.ValueEquals(fBulletDynamicParam2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, fBulletDynamicParam, fBulletDynamicParam2);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendCreateBulletInfoReliable sendCreateBulletInfoReliable = ComponentSerializer<SendCreateBulletInfoReliable>.Cast(lhs);
		SendCreateBulletInfoReliable sendCreateBulletInfoReliable2 = ComponentSerializer<SendCreateBulletInfoReliable>.Cast(rhs);
		if (sendCreateBulletInfoReliable == null || sendCreateBulletInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(sendCreateBulletInfoReliable.spawnPosition - sendCreateBulletInfoReliable2.spawnPosition) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(sendCreateBulletInfoReliable.spawnRotation - sendCreateBulletInfoReliable2.spawnRotation) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(sendCreateBulletInfoReliable.forwardVector - sendCreateBulletInfoReliable2.forwardVector) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.casterId.Equals(sendCreateBulletInfoReliable2.casterId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.ownerId.Equals(sendCreateBulletInfoReliable2.ownerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.bulletId.Equals(sendCreateBulletInfoReliable2.bulletId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.netOwnerId.Equals(sendCreateBulletInfoReliable2.netOwnerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.bIsClientEntity.Equals(sendCreateBulletInfoReliable2.bIsClientEntity);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.dynamicParam.ValueEquals(sendCreateBulletInfoReliable2.dynamicParam);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.Consumed.Equals(sendCreateBulletInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.RequestFrame.Equals(sendCreateBulletInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.CheckEntityID.Equals(sendCreateBulletInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.CheckKeepFrame.Equals(sendCreateBulletInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateBulletInfoReliable.UnDiscard.Equals(sendCreateBulletInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendCreateBulletInfoReliable.WaitCheckEntity.Equals(sendCreateBulletInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendCreateBulletInfoReliable sendCreateBulletInfoReliable = ComponentSerializer<SendCreateBulletInfoReliable>.Cast(from);
		SendCreateBulletInfoReliable sendCreateBulletInfoReliable2 = ComponentSerializer<SendCreateBulletInfoReliable>.Cast(to);
		if (sendCreateBulletInfoReliable != null && sendCreateBulletInfoReliable2 != null)
		{
			sendCreateBulletInfoReliable2.spawnPosition = sendCreateBulletInfoReliable.spawnPosition;
			sendCreateBulletInfoReliable2.spawnRotation = sendCreateBulletInfoReliable.spawnRotation;
			sendCreateBulletInfoReliable2.forwardVector = sendCreateBulletInfoReliable.forwardVector;
			sendCreateBulletInfoReliable2.casterId = sendCreateBulletInfoReliable.casterId;
			sendCreateBulletInfoReliable2.ownerId = sendCreateBulletInfoReliable.ownerId;
			sendCreateBulletInfoReliable2.bulletId = sendCreateBulletInfoReliable.bulletId;
			sendCreateBulletInfoReliable2.netOwnerId = sendCreateBulletInfoReliable.netOwnerId;
			sendCreateBulletInfoReliable2.bIsClientEntity = sendCreateBulletInfoReliable.bIsClientEntity;
			sendCreateBulletInfoReliable2.dynamicParam = sendCreateBulletInfoReliable.dynamicParam;
			sendCreateBulletInfoReliable2.Consumed = sendCreateBulletInfoReliable.Consumed;
			sendCreateBulletInfoReliable2.RequestFrame = sendCreateBulletInfoReliable.RequestFrame;
			sendCreateBulletInfoReliable2.CheckEntityID = sendCreateBulletInfoReliable.CheckEntityID;
			sendCreateBulletInfoReliable2.CheckKeepFrame = sendCreateBulletInfoReliable.CheckKeepFrame;
			sendCreateBulletInfoReliable2.UnDiscard = sendCreateBulletInfoReliable.UnDiscard;
			sendCreateBulletInfoReliable2.WaitCheckEntity = sendCreateBulletInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendCreateBulletInfoReliable sendCreateBulletInfoReliable = ComponentSerializer<SendCreateBulletInfoReliable>.Cast(component);
		if (sendCreateBulletInfoReliable != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt((int)math.round(sendCreateBulletInfoReliable.spawnPosition.x * 1000f)).AddInt((int)math.round(sendCreateBulletInfoReliable.spawnPosition.y * 1000f)).AddInt((int)math.round(sendCreateBulletInfoReliable.spawnPosition.z * 1000f));
			stream.AddInt((int)math.round(sendCreateBulletInfoReliable.spawnRotation.x * 1000f)).AddInt((int)math.round(sendCreateBulletInfoReliable.spawnRotation.y * 1000f)).AddInt((int)math.round(sendCreateBulletInfoReliable.spawnRotation.z * 1000f));
			stream.AddInt((int)math.round(sendCreateBulletInfoReliable.forwardVector.x * 1000f)).AddInt((int)math.round(sendCreateBulletInfoReliable.forwardVector.y * 1000f)).AddInt((int)math.round(sendCreateBulletInfoReliable.forwardVector.z * 1000f));
			stream.AddUInt(sendCreateBulletInfoReliable.casterId);
			stream.AddUInt(sendCreateBulletInfoReliable.ownerId);
			stream.AddInt(sendCreateBulletInfoReliable.bulletId);
			stream.AddUInt(sendCreateBulletInfoReliable.netOwnerId);
			stream.AddValueType(sendCreateBulletInfoReliable.dynamicParam);
			stream.AddUInt(sendCreateBulletInfoReliable.RequestFrame);
			stream.AddUInt(sendCreateBulletInfoReliable.CheckEntityID);
			stream.AddUInt(sendCreateBulletInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendCreateBulletInfoReliable.bIsClientEntity)
			{
				num |= 1;
			}
			if (sendCreateBulletInfoReliable.Consumed)
			{
				num |= 2;
			}
			if (sendCreateBulletInfoReliable.UnDiscard)
			{
				num |= 4;
			}
			if (sendCreateBulletInfoReliable.WaitCheckEntity)
			{
				num |= 8;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = false;
		SendCreateBulletInfoReliable sendCreateBulletInfoReliable = ComponentSerializer<SendCreateBulletInfoReliable>.Cast(component);
		if (sendCreateBulletInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(3);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != sendCreateBulletInfoReliable.spawnPosition;
		if (bool5.x || bool5.y || bool5.z)
		{
			sendCreateBulletInfoReliable.spawnPosition = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != sendCreateBulletInfoReliable.spawnRotation;
		if (bool6.x || bool6.y || bool6.z)
		{
			sendCreateBulletInfoReliable.spawnRotation = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float7 = default;
		float7.x = (float)stream.ReadInt() / 1000f;
		float7.y = (float)stream.ReadInt() / 1000f;
		float7.z = (float)stream.ReadInt() / 1000f;
		bool3 bool7 = float7 != sendCreateBulletInfoReliable.forwardVector;
		if (bool7.x || bool7.y || bool7.z)
		{
			sendCreateBulletInfoReliable.forwardVector = float7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != sendCreateBulletInfoReliable.casterId)
		{
			sendCreateBulletInfoReliable.casterId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendCreateBulletInfoReliable.ownerId)
		{
			sendCreateBulletInfoReliable.ownerId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != sendCreateBulletInfoReliable.bulletId)
		{
			sendCreateBulletInfoReliable.bulletId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendCreateBulletInfoReliable.netOwnerId)
		{
			sendCreateBulletInfoReliable.netOwnerId = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		FBulletDynamicParam fBulletDynamicParam = stream.ReadValueType<FBulletDynamicParam>();
		if (!fBulletDynamicParam.ValueEquals(sendCreateBulletInfoReliable.dynamicParam))
		{
			sendCreateBulletInfoReliable.dynamicParam = fBulletDynamicParam;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendCreateBulletInfoReliable.RequestFrame)
		{
			sendCreateBulletInfoReliable.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendCreateBulletInfoReliable.CheckEntityID)
		{
			sendCreateBulletInfoReliable.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != sendCreateBulletInfoReliable.CheckKeepFrame)
		{
			sendCreateBulletInfoReliable.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		sendCreateBulletInfoReliable.bIsClientEntity = (num8 & 1) != 0;
		sendCreateBulletInfoReliable.Consumed = (num8 & 2) != 0;
		sendCreateBulletInfoReliable.UnDiscard = (num8 & 4) != 0;
		sendCreateBulletInfoReliable.WaitCheckEntity = (num8 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
