#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class TimeLineCallBackMsgSerializer : ComponentSerializer<TimeLineCallBackMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 21;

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
		uint num5 = lhs.ReadUInt();
		uint num6 = rhs.ReadUInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 3, local :{1}, remote:{2}", GetType().Name, num5, num6);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		TimeLineCallBackMsg timeLineCallBackMsg = ComponentSerializer<TimeLineCallBackMsg>.Cast(lhs);
		TimeLineCallBackMsg timeLineCallBackMsg2 = ComponentSerializer<TimeLineCallBackMsg>.Cast(rhs);
		if (timeLineCallBackMsg == null || timeLineCallBackMsg2 == null)
		{
			return false;
		}
		bool flag = true && timeLineCallBackMsg.PlayerEntityId.Equals(timeLineCallBackMsg2.PlayerEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timeLineCallBackMsg.TimeLineId.Equals(timeLineCallBackMsg2.TimeLineId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timeLineCallBackMsg.Consumed.Equals(timeLineCallBackMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timeLineCallBackMsg.RequestFrame.Equals(timeLineCallBackMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timeLineCallBackMsg.CheckEntityID.Equals(timeLineCallBackMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timeLineCallBackMsg.CheckKeepFrame.Equals(timeLineCallBackMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timeLineCallBackMsg.UnDiscard.Equals(timeLineCallBackMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && timeLineCallBackMsg.WaitCheckEntity.Equals(timeLineCallBackMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		TimeLineCallBackMsg timeLineCallBackMsg = ComponentSerializer<TimeLineCallBackMsg>.Cast(from);
		TimeLineCallBackMsg timeLineCallBackMsg2 = ComponentSerializer<TimeLineCallBackMsg>.Cast(to);
		if (timeLineCallBackMsg != null && timeLineCallBackMsg2 != null)
		{
			timeLineCallBackMsg2.PlayerEntityId = timeLineCallBackMsg.PlayerEntityId;
			timeLineCallBackMsg2.TimeLineId = timeLineCallBackMsg.TimeLineId;
			timeLineCallBackMsg2.Consumed = timeLineCallBackMsg.Consumed;
			timeLineCallBackMsg2.RequestFrame = timeLineCallBackMsg.RequestFrame;
			timeLineCallBackMsg2.CheckEntityID = timeLineCallBackMsg.CheckEntityID;
			timeLineCallBackMsg2.CheckKeepFrame = timeLineCallBackMsg.CheckKeepFrame;
			timeLineCallBackMsg2.UnDiscard = timeLineCallBackMsg.UnDiscard;
			timeLineCallBackMsg2.WaitCheckEntity = timeLineCallBackMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		TimeLineCallBackMsg timeLineCallBackMsg = ComponentSerializer<TimeLineCallBackMsg>.Cast(component);
		if (timeLineCallBackMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(timeLineCallBackMsg.PlayerEntityId);
			stream.AddInt(timeLineCallBackMsg.TimeLineId);
			stream.AddUInt(timeLineCallBackMsg.RequestFrame);
			stream.AddUInt(timeLineCallBackMsg.CheckEntityID);
			stream.AddUInt(timeLineCallBackMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (timeLineCallBackMsg.Consumed)
			{
				num |= 1;
			}
			if (timeLineCallBackMsg.UnDiscard)
			{
				num |= 2;
			}
			if (timeLineCallBackMsg.WaitCheckEntity)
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
		TimeLineCallBackMsg timeLineCallBackMsg = ComponentSerializer<TimeLineCallBackMsg>.Cast(component);
		if (timeLineCallBackMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != timeLineCallBackMsg.PlayerEntityId)
		{
			timeLineCallBackMsg.PlayerEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != timeLineCallBackMsg.TimeLineId)
		{
			timeLineCallBackMsg.TimeLineId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != timeLineCallBackMsg.RequestFrame)
		{
			timeLineCallBackMsg.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != timeLineCallBackMsg.CheckEntityID)
		{
			timeLineCallBackMsg.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != timeLineCallBackMsg.CheckKeepFrame)
		{
			timeLineCallBackMsg.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		timeLineCallBackMsg.Consumed = (num6 & 1) != 0;
		timeLineCallBackMsg.UnDiscard = (num6 & 2) != 0;
		timeLineCallBackMsg.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
