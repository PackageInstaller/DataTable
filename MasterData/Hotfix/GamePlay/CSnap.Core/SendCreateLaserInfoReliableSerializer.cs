#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SendCreateLaserInfoReliableSerializer : ComponentSerializer<SendCreateLaserInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 53;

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
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num7, num8);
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
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendCreateLaserInfoReliable sendCreateLaserInfoReliable = ComponentSerializer<SendCreateLaserInfoReliable>.Cast(lhs);
		SendCreateLaserInfoReliable sendCreateLaserInfoReliable2 = ComponentSerializer<SendCreateLaserInfoReliable>.Cast(rhs);
		if (sendCreateLaserInfoReliable == null || sendCreateLaserInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && math.all(math.abs(sendCreateLaserInfoReliable.startPoint - sendCreateLaserInfoReliable2.startPoint) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.all(math.abs(sendCreateLaserInfoReliable.endPoint - sendCreateLaserInfoReliable2.endPoint) <= new float3(0.1f, 0.1f, 0.1f));
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.casterID.Equals(sendCreateLaserInfoReliable2.casterID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.ownerID.Equals(sendCreateLaserInfoReliable2.ownerID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.laserID.Equals(sendCreateLaserInfoReliable2.laserID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.bIsClientEntity.Equals(sendCreateLaserInfoReliable2.bIsClientEntity);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.NetOwnerID.Equals(sendCreateLaserInfoReliable2.NetOwnerID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.Consumed.Equals(sendCreateLaserInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.RequestFrame.Equals(sendCreateLaserInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.CheckEntityID.Equals(sendCreateLaserInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.CheckKeepFrame.Equals(sendCreateLaserInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendCreateLaserInfoReliable.UnDiscard.Equals(sendCreateLaserInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendCreateLaserInfoReliable.WaitCheckEntity.Equals(sendCreateLaserInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendCreateLaserInfoReliable sendCreateLaserInfoReliable = ComponentSerializer<SendCreateLaserInfoReliable>.Cast(from);
		SendCreateLaserInfoReliable sendCreateLaserInfoReliable2 = ComponentSerializer<SendCreateLaserInfoReliable>.Cast(to);
		if (sendCreateLaserInfoReliable != null && sendCreateLaserInfoReliable2 != null)
		{
			sendCreateLaserInfoReliable2.startPoint = sendCreateLaserInfoReliable.startPoint;
			sendCreateLaserInfoReliable2.endPoint = sendCreateLaserInfoReliable.endPoint;
			sendCreateLaserInfoReliable2.casterID = sendCreateLaserInfoReliable.casterID;
			sendCreateLaserInfoReliable2.ownerID = sendCreateLaserInfoReliable.ownerID;
			sendCreateLaserInfoReliable2.laserID = sendCreateLaserInfoReliable.laserID;
			sendCreateLaserInfoReliable2.bIsClientEntity = sendCreateLaserInfoReliable.bIsClientEntity;
			sendCreateLaserInfoReliable2.NetOwnerID = sendCreateLaserInfoReliable.NetOwnerID;
			sendCreateLaserInfoReliable2.Consumed = sendCreateLaserInfoReliable.Consumed;
			sendCreateLaserInfoReliable2.RequestFrame = sendCreateLaserInfoReliable.RequestFrame;
			sendCreateLaserInfoReliable2.CheckEntityID = sendCreateLaserInfoReliable.CheckEntityID;
			sendCreateLaserInfoReliable2.CheckKeepFrame = sendCreateLaserInfoReliable.CheckKeepFrame;
			sendCreateLaserInfoReliable2.UnDiscard = sendCreateLaserInfoReliable.UnDiscard;
			sendCreateLaserInfoReliable2.WaitCheckEntity = sendCreateLaserInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendCreateLaserInfoReliable sendCreateLaserInfoReliable = ComponentSerializer<SendCreateLaserInfoReliable>.Cast(component);
		if (sendCreateLaserInfoReliable != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt((int)math.round(sendCreateLaserInfoReliable.startPoint.x * 1000f)).AddInt((int)math.round(sendCreateLaserInfoReliable.startPoint.y * 1000f)).AddInt((int)math.round(sendCreateLaserInfoReliable.startPoint.z * 1000f));
			stream.AddInt((int)math.round(sendCreateLaserInfoReliable.endPoint.x * 1000f)).AddInt((int)math.round(sendCreateLaserInfoReliable.endPoint.y * 1000f)).AddInt((int)math.round(sendCreateLaserInfoReliable.endPoint.z * 1000f));
			stream.AddUInt(sendCreateLaserInfoReliable.casterID);
			stream.AddUInt(sendCreateLaserInfoReliable.ownerID);
			stream.AddInt(sendCreateLaserInfoReliable.laserID);
			stream.AddUInt(sendCreateLaserInfoReliable.NetOwnerID);
			stream.AddUInt(sendCreateLaserInfoReliable.RequestFrame);
			stream.AddUInt(sendCreateLaserInfoReliable.CheckEntityID);
			stream.AddUInt(sendCreateLaserInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendCreateLaserInfoReliable.bIsClientEntity)
			{
				num |= 1;
			}
			if (sendCreateLaserInfoReliable.Consumed)
			{
				num |= 2;
			}
			if (sendCreateLaserInfoReliable.UnDiscard)
			{
				num |= 4;
			}
			if (sendCreateLaserInfoReliable.WaitCheckEntity)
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
		SendCreateLaserInfoReliable sendCreateLaserInfoReliable = ComponentSerializer<SendCreateLaserInfoReliable>.Cast(component);
		if (sendCreateLaserInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(3);
		float3 float5 = default;
		float5.x = (float)stream.ReadInt() / 1000f;
		float5.y = (float)stream.ReadInt() / 1000f;
		float5.z = (float)stream.ReadInt() / 1000f;
		bool3 bool5 = float5 != sendCreateLaserInfoReliable.startPoint;
		if (bool5.x || bool5.y || bool5.z)
		{
			sendCreateLaserInfoReliable.startPoint = float5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float3 float6 = default;
		float6.x = (float)stream.ReadInt() / 1000f;
		float6.y = (float)stream.ReadInt() / 1000f;
		float6.z = (float)stream.ReadInt() / 1000f;
		bool3 bool6 = float6 != sendCreateLaserInfoReliable.endPoint;
		if (bool6.x || bool6.y || bool6.z)
		{
			sendCreateLaserInfoReliable.endPoint = float6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num = stream.ReadUInt();
		if (num != sendCreateLaserInfoReliable.casterID)
		{
			sendCreateLaserInfoReliable.casterID = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendCreateLaserInfoReliable.ownerID)
		{
			sendCreateLaserInfoReliable.ownerID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != sendCreateLaserInfoReliable.laserID)
		{
			sendCreateLaserInfoReliable.laserID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendCreateLaserInfoReliable.NetOwnerID)
		{
			sendCreateLaserInfoReliable.NetOwnerID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendCreateLaserInfoReliable.RequestFrame)
		{
			sendCreateLaserInfoReliable.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendCreateLaserInfoReliable.CheckEntityID)
		{
			sendCreateLaserInfoReliable.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != sendCreateLaserInfoReliable.CheckKeepFrame)
		{
			sendCreateLaserInfoReliable.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		sendCreateLaserInfoReliable.bIsClientEntity = (num8 & 1) != 0;
		sendCreateLaserInfoReliable.Consumed = (num8 & 2) != 0;
		sendCreateLaserInfoReliable.UnDiscard = (num8 & 4) != 0;
		sendCreateLaserInfoReliable.WaitCheckEntity = (num8 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
