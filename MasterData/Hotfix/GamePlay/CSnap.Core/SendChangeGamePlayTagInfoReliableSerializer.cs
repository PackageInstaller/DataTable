#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class SendChangeGamePlayTagInfoReliableSerializer : ComponentSerializer<SendChangeGamePlayTagInfoReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 25;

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
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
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
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		uint num9 = lhs.ReadUInt();
		uint num10 = rhs.ReadUInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		SendChangeGamePlayTagInfoReliable sendChangeGamePlayTagInfoReliable = ComponentSerializer<SendChangeGamePlayTagInfoReliable>.Cast(lhs);
		SendChangeGamePlayTagInfoReliable sendChangeGamePlayTagInfoReliable2 = ComponentSerializer<SendChangeGamePlayTagInfoReliable>.Cast(rhs);
		if (sendChangeGamePlayTagInfoReliable == null || sendChangeGamePlayTagInfoReliable2 == null)
		{
			return false;
		}
		bool flag = true && sendChangeGamePlayTagInfoReliable.targetEntityId.Equals(sendChangeGamePlayTagInfoReliable2.targetEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeGamePlayTagInfoReliable.tagID.Equals(sendChangeGamePlayTagInfoReliable2.tagID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeGamePlayTagInfoReliable.controlType.Equals(sendChangeGamePlayTagInfoReliable2.controlType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeGamePlayTagInfoReliable.Consumed.Equals(sendChangeGamePlayTagInfoReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeGamePlayTagInfoReliable.RequestFrame.Equals(sendChangeGamePlayTagInfoReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeGamePlayTagInfoReliable.CheckEntityID.Equals(sendChangeGamePlayTagInfoReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeGamePlayTagInfoReliable.CheckKeepFrame.Equals(sendChangeGamePlayTagInfoReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && sendChangeGamePlayTagInfoReliable.UnDiscard.Equals(sendChangeGamePlayTagInfoReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && sendChangeGamePlayTagInfoReliable.WaitCheckEntity.Equals(sendChangeGamePlayTagInfoReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		SendChangeGamePlayTagInfoReliable sendChangeGamePlayTagInfoReliable = ComponentSerializer<SendChangeGamePlayTagInfoReliable>.Cast(from);
		SendChangeGamePlayTagInfoReliable sendChangeGamePlayTagInfoReliable2 = ComponentSerializer<SendChangeGamePlayTagInfoReliable>.Cast(to);
		if (sendChangeGamePlayTagInfoReliable != null && sendChangeGamePlayTagInfoReliable2 != null)
		{
			sendChangeGamePlayTagInfoReliable2.targetEntityId = sendChangeGamePlayTagInfoReliable.targetEntityId;
			sendChangeGamePlayTagInfoReliable2.tagID = sendChangeGamePlayTagInfoReliable.tagID;
			sendChangeGamePlayTagInfoReliable2.controlType = sendChangeGamePlayTagInfoReliable.controlType;
			sendChangeGamePlayTagInfoReliable2.Consumed = sendChangeGamePlayTagInfoReliable.Consumed;
			sendChangeGamePlayTagInfoReliable2.RequestFrame = sendChangeGamePlayTagInfoReliable.RequestFrame;
			sendChangeGamePlayTagInfoReliable2.CheckEntityID = sendChangeGamePlayTagInfoReliable.CheckEntityID;
			sendChangeGamePlayTagInfoReliable2.CheckKeepFrame = sendChangeGamePlayTagInfoReliable.CheckKeepFrame;
			sendChangeGamePlayTagInfoReliable2.UnDiscard = sendChangeGamePlayTagInfoReliable.UnDiscard;
			sendChangeGamePlayTagInfoReliable2.WaitCheckEntity = sendChangeGamePlayTagInfoReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		SendChangeGamePlayTagInfoReliable sendChangeGamePlayTagInfoReliable = ComponentSerializer<SendChangeGamePlayTagInfoReliable>.Cast(component);
		if (sendChangeGamePlayTagInfoReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(sendChangeGamePlayTagInfoReliable.targetEntityId);
			stream.AddInt(sendChangeGamePlayTagInfoReliable.tagID);
			stream.AddInt(sendChangeGamePlayTagInfoReliable.controlType);
			stream.AddUInt(sendChangeGamePlayTagInfoReliable.RequestFrame);
			stream.AddUInt(sendChangeGamePlayTagInfoReliable.CheckEntityID);
			stream.AddUInt(sendChangeGamePlayTagInfoReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (sendChangeGamePlayTagInfoReliable.Consumed)
			{
				num |= 1;
			}
			if (sendChangeGamePlayTagInfoReliable.UnDiscard)
			{
				num |= 2;
			}
			if (sendChangeGamePlayTagInfoReliable.WaitCheckEntity)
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
		SendChangeGamePlayTagInfoReliable sendChangeGamePlayTagInfoReliable = ComponentSerializer<SendChangeGamePlayTagInfoReliable>.Cast(component);
		if (sendChangeGamePlayTagInfoReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != sendChangeGamePlayTagInfoReliable.targetEntityId)
		{
			sendChangeGamePlayTagInfoReliable.targetEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != sendChangeGamePlayTagInfoReliable.tagID)
		{
			sendChangeGamePlayTagInfoReliable.tagID = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != sendChangeGamePlayTagInfoReliable.controlType)
		{
			sendChangeGamePlayTagInfoReliable.controlType = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != sendChangeGamePlayTagInfoReliable.RequestFrame)
		{
			sendChangeGamePlayTagInfoReliable.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != sendChangeGamePlayTagInfoReliable.CheckEntityID)
		{
			sendChangeGamePlayTagInfoReliable.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != sendChangeGamePlayTagInfoReliable.CheckKeepFrame)
		{
			sendChangeGamePlayTagInfoReliable.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		sendChangeGamePlayTagInfoReliable.Consumed = (num7 & 1) != 0;
		sendChangeGamePlayTagInfoReliable.UnDiscard = (num7 & 2) != 0;
		sendChangeGamePlayTagInfoReliable.WaitCheckEntity = (num7 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
