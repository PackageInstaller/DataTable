#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class NotifyStoreStateS2CReliableMsgSerializer : ComponentSerializer<NotifyStoreStateS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 17;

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
		uint num7 = lhs.ReadUInt();
		uint num8 = rhs.ReadUInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		NotifyStoreStateS2CReliableMsg notifyStoreStateS2CReliableMsg = ComponentSerializer<NotifyStoreStateS2CReliableMsg>.Cast(lhs);
		NotifyStoreStateS2CReliableMsg notifyStoreStateS2CReliableMsg2 = ComponentSerializer<NotifyStoreStateS2CReliableMsg>.Cast(rhs);
		if (notifyStoreStateS2CReliableMsg == null || notifyStoreStateS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && notifyStoreStateS2CReliableMsg.playerId.Equals(notifyStoreStateS2CReliableMsg2.playerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreStateS2CReliableMsg.isOpen.Equals(notifyStoreStateS2CReliableMsg2.isOpen);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreStateS2CReliableMsg.Consumed.Equals(notifyStoreStateS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreStateS2CReliableMsg.RequestFrame.Equals(notifyStoreStateS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreStateS2CReliableMsg.CheckEntityID.Equals(notifyStoreStateS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreStateS2CReliableMsg.CheckKeepFrame.Equals(notifyStoreStateS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && notifyStoreStateS2CReliableMsg.UnDiscard.Equals(notifyStoreStateS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && notifyStoreStateS2CReliableMsg.WaitCheckEntity.Equals(notifyStoreStateS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		NotifyStoreStateS2CReliableMsg notifyStoreStateS2CReliableMsg = ComponentSerializer<NotifyStoreStateS2CReliableMsg>.Cast(from);
		NotifyStoreStateS2CReliableMsg notifyStoreStateS2CReliableMsg2 = ComponentSerializer<NotifyStoreStateS2CReliableMsg>.Cast(to);
		if (notifyStoreStateS2CReliableMsg != null && notifyStoreStateS2CReliableMsg2 != null)
		{
			notifyStoreStateS2CReliableMsg2.playerId = notifyStoreStateS2CReliableMsg.playerId;
			notifyStoreStateS2CReliableMsg2.isOpen = notifyStoreStateS2CReliableMsg.isOpen;
			notifyStoreStateS2CReliableMsg2.Consumed = notifyStoreStateS2CReliableMsg.Consumed;
			notifyStoreStateS2CReliableMsg2.RequestFrame = notifyStoreStateS2CReliableMsg.RequestFrame;
			notifyStoreStateS2CReliableMsg2.CheckEntityID = notifyStoreStateS2CReliableMsg.CheckEntityID;
			notifyStoreStateS2CReliableMsg2.CheckKeepFrame = notifyStoreStateS2CReliableMsg.CheckKeepFrame;
			notifyStoreStateS2CReliableMsg2.UnDiscard = notifyStoreStateS2CReliableMsg.UnDiscard;
			notifyStoreStateS2CReliableMsg2.WaitCheckEntity = notifyStoreStateS2CReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		NotifyStoreStateS2CReliableMsg notifyStoreStateS2CReliableMsg = ComponentSerializer<NotifyStoreStateS2CReliableMsg>.Cast(component);
		if (notifyStoreStateS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(notifyStoreStateS2CReliableMsg.playerId);
			stream.AddUInt(notifyStoreStateS2CReliableMsg.RequestFrame);
			stream.AddUInt(notifyStoreStateS2CReliableMsg.CheckEntityID);
			stream.AddUInt(notifyStoreStateS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (notifyStoreStateS2CReliableMsg.isOpen)
			{
				num |= 1;
			}
			if (notifyStoreStateS2CReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (notifyStoreStateS2CReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (notifyStoreStateS2CReliableMsg.WaitCheckEntity)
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
		NotifyStoreStateS2CReliableMsg notifyStoreStateS2CReliableMsg = ComponentSerializer<NotifyStoreStateS2CReliableMsg>.Cast(component);
		if (notifyStoreStateS2CReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != notifyStoreStateS2CReliableMsg.playerId)
		{
			notifyStoreStateS2CReliableMsg.playerId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != notifyStoreStateS2CReliableMsg.RequestFrame)
		{
			notifyStoreStateS2CReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != notifyStoreStateS2CReliableMsg.CheckEntityID)
		{
			notifyStoreStateS2CReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != notifyStoreStateS2CReliableMsg.CheckKeepFrame)
		{
			notifyStoreStateS2CReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		notifyStoreStateS2CReliableMsg.isOpen = (num5 & 1) != 0;
		notifyStoreStateS2CReliableMsg.Consumed = (num5 & 2) != 0;
		notifyStoreStateS2CReliableMsg.UnDiscard = (num5 & 4) != 0;
		notifyStoreStateS2CReliableMsg.WaitCheckEntity = (num5 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
