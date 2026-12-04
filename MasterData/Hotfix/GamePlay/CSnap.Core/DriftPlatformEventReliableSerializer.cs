#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class DriftPlatformEventReliableSerializer : ComponentSerializer<DriftPlatformEventReliable>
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
		uint num3 = lhs.ReadUInt();
		uint num4 = rhs.ReadUInt();
		flag = flag && num3.Equals(num4);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num3, num4);
			return flag;
		}
		EDriftPlatformEventNotifyType eDriftPlatformEventNotifyType = (EDriftPlatformEventNotifyType)lhs.ReadInt();
		EDriftPlatformEventNotifyType eDriftPlatformEventNotifyType2 = (EDriftPlatformEventNotifyType)rhs.ReadInt();
		flag = flag && eDriftPlatformEventNotifyType.ValueEquals(eDriftPlatformEventNotifyType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, eDriftPlatformEventNotifyType, eDriftPlatformEventNotifyType2);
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
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		DriftPlatformEventReliable driftPlatformEventReliable = ComponentSerializer<DriftPlatformEventReliable>.Cast(lhs);
		DriftPlatformEventReliable driftPlatformEventReliable2 = ComponentSerializer<DriftPlatformEventReliable>.Cast(rhs);
		if (driftPlatformEventReliable == null || driftPlatformEventReliable2 == null)
		{
			return false;
		}
		bool flag = true && driftPlatformEventReliable.DpEntityId.Equals(driftPlatformEventReliable2.DpEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftPlatformEventReliable.RoleEntityId.Equals(driftPlatformEventReliable2.RoleEntityId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftPlatformEventReliable.EventType.ValueEquals(driftPlatformEventReliable2.EventType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftPlatformEventReliable.Consumed.Equals(driftPlatformEventReliable2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftPlatformEventReliable.RequestFrame.Equals(driftPlatformEventReliable2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftPlatformEventReliable.CheckEntityID.Equals(driftPlatformEventReliable2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftPlatformEventReliable.CheckKeepFrame.Equals(driftPlatformEventReliable2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && driftPlatformEventReliable.UnDiscard.Equals(driftPlatformEventReliable2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && driftPlatformEventReliable.WaitCheckEntity.Equals(driftPlatformEventReliable2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		DriftPlatformEventReliable driftPlatformEventReliable = ComponentSerializer<DriftPlatformEventReliable>.Cast(from);
		DriftPlatformEventReliable driftPlatformEventReliable2 = ComponentSerializer<DriftPlatformEventReliable>.Cast(to);
		if (driftPlatformEventReliable != null && driftPlatformEventReliable2 != null)
		{
			driftPlatformEventReliable2.DpEntityId = driftPlatformEventReliable.DpEntityId;
			driftPlatformEventReliable2.RoleEntityId = driftPlatformEventReliable.RoleEntityId;
			driftPlatformEventReliable2.EventType = driftPlatformEventReliable.EventType;
			driftPlatformEventReliable2.Consumed = driftPlatformEventReliable.Consumed;
			driftPlatformEventReliable2.RequestFrame = driftPlatformEventReliable.RequestFrame;
			driftPlatformEventReliable2.CheckEntityID = driftPlatformEventReliable.CheckEntityID;
			driftPlatformEventReliable2.CheckKeepFrame = driftPlatformEventReliable.CheckKeepFrame;
			driftPlatformEventReliable2.UnDiscard = driftPlatformEventReliable.UnDiscard;
			driftPlatformEventReliable2.WaitCheckEntity = driftPlatformEventReliable.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		DriftPlatformEventReliable driftPlatformEventReliable = ComponentSerializer<DriftPlatformEventReliable>.Cast(component);
		if (driftPlatformEventReliable != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(driftPlatformEventReliable.DpEntityId);
			stream.AddUInt(driftPlatformEventReliable.RoleEntityId);
			stream.AddInt((int)driftPlatformEventReliable.EventType);
			stream.AddUInt(driftPlatformEventReliable.RequestFrame);
			stream.AddUInt(driftPlatformEventReliable.CheckEntityID);
			stream.AddUInt(driftPlatformEventReliable.CheckKeepFrame);
			ulong num = 0uL;
			if (driftPlatformEventReliable.Consumed)
			{
				num |= 1;
			}
			if (driftPlatformEventReliable.UnDiscard)
			{
				num |= 2;
			}
			if (driftPlatformEventReliable.WaitCheckEntity)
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
		DriftPlatformEventReliable driftPlatformEventReliable = ComponentSerializer<DriftPlatformEventReliable>.Cast(component);
		if (driftPlatformEventReliable == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != driftPlatformEventReliable.DpEntityId)
		{
			driftPlatformEventReliable.DpEntityId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != driftPlatformEventReliable.RoleEntityId)
		{
			driftPlatformEventReliable.RoleEntityId = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		EDriftPlatformEventNotifyType eDriftPlatformEventNotifyType = (EDriftPlatformEventNotifyType)stream.ReadInt();
		if (eDriftPlatformEventNotifyType != driftPlatformEventReliable.EventType)
		{
			driftPlatformEventReliable.EventType = eDriftPlatformEventNotifyType;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != driftPlatformEventReliable.RequestFrame)
		{
			driftPlatformEventReliable.RequestFrame = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != driftPlatformEventReliable.CheckEntityID)
		{
			driftPlatformEventReliable.CheckEntityID = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != driftPlatformEventReliable.CheckKeepFrame)
		{
			driftPlatformEventReliable.CheckKeepFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num6 = stream.ReadByte();
		driftPlatformEventReliable.Consumed = (num6 & 1) != 0;
		driftPlatformEventReliable.UnDiscard = (num6 & 2) != 0;
		driftPlatformEventReliable.WaitCheckEntity = (num6 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
