#define LOG_PUBLISH
using CSnap.Math;
using CustomGamePlay;

namespace CSnap.Core;

public class SendAccumulateEnergyInfoReliableSerializer : ComponentSerializer<SendAccumulateEnergyInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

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
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && (float)math.abs(num7 - num8) <= 100f;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num7, num8);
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
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendAccumulateEnergyInfoReliable sendAccumulateEnergyInfoReliable = ComponentSerializer<SendAccumulateEnergyInfoReliable>.Cast(lhs);
		SendAccumulateEnergyInfoReliable sendAccumulateEnergyInfoReliable2 = ComponentSerializer<SendAccumulateEnergyInfoReliable>.Cast(rhs);
		if (sendAccumulateEnergyInfoReliable == null || sendAccumulateEnergyInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendAccumulateEnergyInfoReliable.targetEntityId.Equals(sendAccumulateEnergyInfoReliable2.targetEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAccumulateEnergyInfoReliable.senderEntityId.Equals(sendAccumulateEnergyInfoReliable2.senderEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAccumulateEnergyInfoReliable.energyProgressId.Equals(sendAccumulateEnergyInfoReliable2.energyProgressId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && math.abs(sendAccumulateEnergyInfoReliable.accumulateNum - sendAccumulateEnergyInfoReliable2.accumulateNum) <= 0.1f;
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAccumulateEnergyInfoReliable.refreshDecreasePreTime.Equals(sendAccumulateEnergyInfoReliable2.refreshDecreasePreTime);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAccumulateEnergyInfoReliable.Consumed.Equals(sendAccumulateEnergyInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAccumulateEnergyInfoReliable.RequestFrame.Equals(sendAccumulateEnergyInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAccumulateEnergyInfoReliable.CheckEntityID.Equals(sendAccumulateEnergyInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAccumulateEnergyInfoReliable.CheckKeepFrame.Equals(sendAccumulateEnergyInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendAccumulateEnergyInfoReliable.UnDiscard.Equals(sendAccumulateEnergyInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendAccumulateEnergyInfoReliable.WaitCheckEntity.Equals(sendAccumulateEnergyInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendAccumulateEnergyInfoReliable sendAccumulateEnergyInfoReliable = ComponentSerializer<SendAccumulateEnergyInfoReliable>.Cast(from);
		SendAccumulateEnergyInfoReliable sendAccumulateEnergyInfoReliable2 = ComponentSerializer<SendAccumulateEnergyInfoReliable>.Cast(to);
		if (sendAccumulateEnergyInfoReliable != null && sendAccumulateEnergyInfoReliable2 != null)
		{
			sendAccumulateEnergyInfoReliable2.targetEntityId = sendAccumulateEnergyInfoReliable.targetEntityId;
			sendAccumulateEnergyInfoReliable2.senderEntityId = sendAccumulateEnergyInfoReliable.senderEntityId;
			sendAccumulateEnergyInfoReliable2.energyProgressId = sendAccumulateEnergyInfoReliable.energyProgressId;
			sendAccumulateEnergyInfoReliable2.accumulateNum = sendAccumulateEnergyInfoReliable.accumulateNum;
			sendAccumulateEnergyInfoReliable2.refreshDecreasePreTime = sendAccumulateEnergyInfoReliable.refreshDecreasePreTime;
			sendAccumulateEnergyInfoReliable2.Consumed = sendAccumulateEnergyInfoReliable.Consumed;
			sendAccumulateEnergyInfoReliable2.RequestFrame = sendAccumulateEnergyInfoReliable.RequestFrame;
			sendAccumulateEnergyInfoReliable2.CheckEntityID = sendAccumulateEnergyInfoReliable.CheckEntityID;
			sendAccumulateEnergyInfoReliable2.CheckKeepFrame = sendAccumulateEnergyInfoReliable.CheckKeepFrame;
			sendAccumulateEnergyInfoReliable2.UnDiscard = sendAccumulateEnergyInfoReliable.UnDiscard;
			sendAccumulateEnergyInfoReliable2.WaitCheckEntity = sendAccumulateEnergyInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendAccumulateEnergyInfoReliable sendAccumulateEnergyInfoReliable = ComponentSerializer<SendAccumulateEnergyInfoReliable>.Cast(component);
		if (sendAccumulateEnergyInfoReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(sendAccumulateEnergyInfoReliable.targetEntityId);
			stream.AddUInt(sendAccumulateEnergyInfoReliable.senderEntityId);
			stream.AddInt(sendAccumulateEnergyInfoReliable.energyProgressId);
			stream.AddInt((int)math.round(sendAccumulateEnergyInfoReliable.accumulateNum * 1000f));
			stream.AddUInt(sendAccumulateEnergyInfoReliable.RequestFrame);
			stream.AddUInt(sendAccumulateEnergyInfoReliable.CheckEntityID);
			stream.AddUInt(sendAccumulateEnergyInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendAccumulateEnergyInfoReliable.refreshDecreasePreTime)
			{
				num |= 1;
			}
			if (sendAccumulateEnergyInfoReliable.Consumed)
			{
				num |= 2;
			}
			if (sendAccumulateEnergyInfoReliable.UnDiscard)
			{
				num |= 4;
			}
			if (sendAccumulateEnergyInfoReliable.WaitCheckEntity)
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
		SendAccumulateEnergyInfoReliable sendAccumulateEnergyInfoReliable = ComponentSerializer<SendAccumulateEnergyInfoReliable>.Cast(component);
		if (sendAccumulateEnergyInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != sendAccumulateEnergyInfoReliable.targetEntityId)
		{
			sendAccumulateEnergyInfoReliable.targetEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != sendAccumulateEnergyInfoReliable.senderEntityId)
		{
			sendAccumulateEnergyInfoReliable.senderEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != sendAccumulateEnergyInfoReliable.energyProgressId)
		{
			sendAccumulateEnergyInfoReliable.energyProgressId = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		float num4 = (float)stream.ReadInt() / 1000f;
		if (num4 != sendAccumulateEnergyInfoReliable.accumulateNum)
		{
			sendAccumulateEnergyInfoReliable.accumulateNum = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendAccumulateEnergyInfoReliable.RequestFrame)
		{
			sendAccumulateEnergyInfoReliable.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendAccumulateEnergyInfoReliable.CheckEntityID)
		{
			sendAccumulateEnergyInfoReliable.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != sendAccumulateEnergyInfoReliable.CheckKeepFrame)
		{
			sendAccumulateEnergyInfoReliable.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		sendAccumulateEnergyInfoReliable.refreshDecreasePreTime = (num8 & 1) != 0;
		sendAccumulateEnergyInfoReliable.Consumed = (num8 & 2) != 0;
		sendAccumulateEnergyInfoReliable.UnDiscard = (num8 & 4) != 0;
		sendAccumulateEnergyInfoReliable.WaitCheckEntity = (num8 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
