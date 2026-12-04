#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class TimelineNotifyReliableSerializer : ComponentSerializer<TimelineNotifyReliable>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 17;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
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
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, num3, num4);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		TimelineNotifyReliable timelineNotifyReliable = ComponentSerializer<TimelineNotifyReliable>.Cast(lhs);
		TimelineNotifyReliable timelineNotifyReliable2 = ComponentSerializer<TimelineNotifyReliable>.Cast(rhs);
		if (timelineNotifyReliable == null || timelineNotifyReliable2 == null)
		{
			return false;
		}
		bool flag = true && timelineNotifyReliable.TimelineId.Equals(timelineNotifyReliable2.TimelineId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timelineNotifyReliable.Consumed.Equals(timelineNotifyReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timelineNotifyReliable.RequestFrame.Equals(timelineNotifyReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timelineNotifyReliable.CheckEntityID.Equals(timelineNotifyReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timelineNotifyReliable.CheckKeepFrame.Equals(timelineNotifyReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && timelineNotifyReliable.UnDiscard.Equals(timelineNotifyReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && timelineNotifyReliable.WaitCheckEntity.Equals(timelineNotifyReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		TimelineNotifyReliable timelineNotifyReliable = ComponentSerializer<TimelineNotifyReliable>.Cast(from);
		TimelineNotifyReliable timelineNotifyReliable2 = ComponentSerializer<TimelineNotifyReliable>.Cast(to);
		if (timelineNotifyReliable != null && timelineNotifyReliable2 != null)
		{
			timelineNotifyReliable2.TimelineId = timelineNotifyReliable.TimelineId;
			timelineNotifyReliable2.Consumed = timelineNotifyReliable.Consumed;
			timelineNotifyReliable2.RequestFrame = timelineNotifyReliable.RequestFrame;
			timelineNotifyReliable2.CheckEntityID = timelineNotifyReliable.CheckEntityID;
			timelineNotifyReliable2.CheckKeepFrame = timelineNotifyReliable.CheckKeepFrame;
			timelineNotifyReliable2.UnDiscard = timelineNotifyReliable.UnDiscard;
			timelineNotifyReliable2.WaitCheckEntity = timelineNotifyReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		TimelineNotifyReliable timelineNotifyReliable = ComponentSerializer<TimelineNotifyReliable>.Cast(component);
		if (timelineNotifyReliable != null)
		{
			stream.BeginWriteComponent(1);
			stream.AddInt(timelineNotifyReliable.TimelineId);
			stream.AddUInt(timelineNotifyReliable.RequestFrame);
			stream.AddUInt(timelineNotifyReliable.CheckEntityID);
			stream.AddUInt(timelineNotifyReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (timelineNotifyReliable.Consumed)
			{
				num |= 1;
			}
			if (timelineNotifyReliable.UnDiscard)
			{
				num |= 2;
			}
			if (timelineNotifyReliable.WaitCheckEntity)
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
		TimelineNotifyReliable timelineNotifyReliable = ComponentSerializer<TimelineNotifyReliable>.Cast(component);
		if (timelineNotifyReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(1);
		int num = stream.ReadInt();
		if (num != timelineNotifyReliable.TimelineId)
		{
			timelineNotifyReliable.TimelineId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != timelineNotifyReliable.RequestFrame)
		{
			timelineNotifyReliable.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != timelineNotifyReliable.CheckEntityID)
		{
			timelineNotifyReliable.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != timelineNotifyReliable.CheckKeepFrame)
		{
			timelineNotifyReliable.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		timelineNotifyReliable.Consumed = (num5 & 1) != 0;
		timelineNotifyReliable.UnDiscard = (num5 & 2) != 0;
		timelineNotifyReliable.WaitCheckEntity = (num5 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
