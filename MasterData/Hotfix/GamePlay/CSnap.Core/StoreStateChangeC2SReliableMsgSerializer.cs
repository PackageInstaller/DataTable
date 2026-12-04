#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class StoreStateChangeC2SReliableMsgSerializer : ComponentSerializer<StoreStateChangeC2SReliableMsg>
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
		StoreStateChangeC2SReliableMsg storeStateChangeC2SReliableMsg = ComponentSerializer<StoreStateChangeC2SReliableMsg>.Cast(lhs);
		StoreStateChangeC2SReliableMsg storeStateChangeC2SReliableMsg2 = ComponentSerializer<StoreStateChangeC2SReliableMsg>.Cast(rhs);
		if (storeStateChangeC2SReliableMsg == null || storeStateChangeC2SReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && storeStateChangeC2SReliableMsg.playerId.Equals(storeStateChangeC2SReliableMsg2.playerId);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeStateChangeC2SReliableMsg.isOpen.Equals(storeStateChangeC2SReliableMsg2.isOpen);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeStateChangeC2SReliableMsg.Consumed.Equals(storeStateChangeC2SReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeStateChangeC2SReliableMsg.RequestFrame.Equals(storeStateChangeC2SReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeStateChangeC2SReliableMsg.CheckEntityID.Equals(storeStateChangeC2SReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeStateChangeC2SReliableMsg.CheckKeepFrame.Equals(storeStateChangeC2SReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeStateChangeC2SReliableMsg.UnDiscard.Equals(storeStateChangeC2SReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && storeStateChangeC2SReliableMsg.WaitCheckEntity.Equals(storeStateChangeC2SReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		StoreStateChangeC2SReliableMsg storeStateChangeC2SReliableMsg = ComponentSerializer<StoreStateChangeC2SReliableMsg>.Cast(from);
		StoreStateChangeC2SReliableMsg storeStateChangeC2SReliableMsg2 = ComponentSerializer<StoreStateChangeC2SReliableMsg>.Cast(to);
		if (storeStateChangeC2SReliableMsg != null && storeStateChangeC2SReliableMsg2 != null)
		{
			storeStateChangeC2SReliableMsg2.playerId = storeStateChangeC2SReliableMsg.playerId;
			storeStateChangeC2SReliableMsg2.isOpen = storeStateChangeC2SReliableMsg.isOpen;
			storeStateChangeC2SReliableMsg2.Consumed = storeStateChangeC2SReliableMsg.Consumed;
			storeStateChangeC2SReliableMsg2.RequestFrame = storeStateChangeC2SReliableMsg.RequestFrame;
			storeStateChangeC2SReliableMsg2.CheckEntityID = storeStateChangeC2SReliableMsg.CheckEntityID;
			storeStateChangeC2SReliableMsg2.CheckKeepFrame = storeStateChangeC2SReliableMsg.CheckKeepFrame;
			storeStateChangeC2SReliableMsg2.UnDiscard = storeStateChangeC2SReliableMsg.UnDiscard;
			storeStateChangeC2SReliableMsg2.WaitCheckEntity = storeStateChangeC2SReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		StoreStateChangeC2SReliableMsg storeStateChangeC2SReliableMsg = ComponentSerializer<StoreStateChangeC2SReliableMsg>.Cast(component);
		if (storeStateChangeC2SReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddUInt(storeStateChangeC2SReliableMsg.playerId);
			stream.AddUInt(storeStateChangeC2SReliableMsg.RequestFrame);
			stream.AddUInt(storeStateChangeC2SReliableMsg.CheckEntityID);
			stream.AddUInt(storeStateChangeC2SReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (storeStateChangeC2SReliableMsg.isOpen)
			{
				num |= 1;
			}
			if (storeStateChangeC2SReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (storeStateChangeC2SReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (storeStateChangeC2SReliableMsg.WaitCheckEntity)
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
		StoreStateChangeC2SReliableMsg storeStateChangeC2SReliableMsg = ComponentSerializer<StoreStateChangeC2SReliableMsg>.Cast(component);
		if (storeStateChangeC2SReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		uint num = stream.ReadUInt();
		if (num != storeStateChangeC2SReliableMsg.playerId)
		{
			storeStateChangeC2SReliableMsg.playerId = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != storeStateChangeC2SReliableMsg.RequestFrame)
		{
			storeStateChangeC2SReliableMsg.RequestFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != storeStateChangeC2SReliableMsg.CheckEntityID)
		{
			storeStateChangeC2SReliableMsg.CheckEntityID = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != storeStateChangeC2SReliableMsg.CheckKeepFrame)
		{
			storeStateChangeC2SReliableMsg.CheckKeepFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num5 = stream.ReadByte();
		storeStateChangeC2SReliableMsg.isOpen = (num5 & 1) != 0;
		storeStateChangeC2SReliableMsg.Consumed = (num5 & 2) != 0;
		storeStateChangeC2SReliableMsg.UnDiscard = (num5 & 4) != 0;
		storeStateChangeC2SReliableMsg.WaitCheckEntity = (num5 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
