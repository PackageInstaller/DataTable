#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class StoreRefreshTimesResetS2CReliableMsgSerializer : ComponentSerializer<StoreRefreshTimesResetS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 29;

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
		flag = flag && num7.Equals(num8);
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
		uint num13 = lhs.ReadUInt();
		uint num14 = rhs.ReadUInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		StoreRefreshTimesResetS2CReliableMsg storeRefreshTimesResetS2CReliableMsg = ComponentSerializer<StoreRefreshTimesResetS2CReliableMsg>.Cast(lhs);
		StoreRefreshTimesResetS2CReliableMsg storeRefreshTimesResetS2CReliableMsg2 = ComponentSerializer<StoreRefreshTimesResetS2CReliableMsg>.Cast(rhs);
		if (storeRefreshTimesResetS2CReliableMsg == null || storeRefreshTimesResetS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && storeRefreshTimesResetS2CReliableMsg.refresh_times.Equals(storeRefreshTimesResetS2CReliableMsg2.refresh_times);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeRefreshTimesResetS2CReliableMsg.refresh_addFrame.Equals(storeRefreshTimesResetS2CReliableMsg2.refresh_addFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeRefreshTimesResetS2CReliableMsg.remainRoleBdBuyTimes.Equals(storeRefreshTimesResetS2CReliableMsg2.remainRoleBdBuyTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeRefreshTimesResetS2CReliableMsg.remainNormalBdBuyTimes.Equals(storeRefreshTimesResetS2CReliableMsg2.remainNormalBdBuyTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeRefreshTimesResetS2CReliableMsg.Consumed.Equals(storeRefreshTimesResetS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeRefreshTimesResetS2CReliableMsg.RequestFrame.Equals(storeRefreshTimesResetS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeRefreshTimesResetS2CReliableMsg.CheckEntityID.Equals(storeRefreshTimesResetS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeRefreshTimesResetS2CReliableMsg.CheckKeepFrame.Equals(storeRefreshTimesResetS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeRefreshTimesResetS2CReliableMsg.UnDiscard.Equals(storeRefreshTimesResetS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && storeRefreshTimesResetS2CReliableMsg.WaitCheckEntity.Equals(storeRefreshTimesResetS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		StoreRefreshTimesResetS2CReliableMsg storeRefreshTimesResetS2CReliableMsg = ComponentSerializer<StoreRefreshTimesResetS2CReliableMsg>.Cast(from);
		StoreRefreshTimesResetS2CReliableMsg storeRefreshTimesResetS2CReliableMsg2 = ComponentSerializer<StoreRefreshTimesResetS2CReliableMsg>.Cast(to);
		if (storeRefreshTimesResetS2CReliableMsg != null && storeRefreshTimesResetS2CReliableMsg2 != null)
		{
			storeRefreshTimesResetS2CReliableMsg2.refresh_times = storeRefreshTimesResetS2CReliableMsg.refresh_times;
			storeRefreshTimesResetS2CReliableMsg2.refresh_addFrame = storeRefreshTimesResetS2CReliableMsg.refresh_addFrame;
			storeRefreshTimesResetS2CReliableMsg2.remainRoleBdBuyTimes = storeRefreshTimesResetS2CReliableMsg.remainRoleBdBuyTimes;
			storeRefreshTimesResetS2CReliableMsg2.remainNormalBdBuyTimes = storeRefreshTimesResetS2CReliableMsg.remainNormalBdBuyTimes;
			storeRefreshTimesResetS2CReliableMsg2.Consumed = storeRefreshTimesResetS2CReliableMsg.Consumed;
			storeRefreshTimesResetS2CReliableMsg2.RequestFrame = storeRefreshTimesResetS2CReliableMsg.RequestFrame;
			storeRefreshTimesResetS2CReliableMsg2.CheckEntityID = storeRefreshTimesResetS2CReliableMsg.CheckEntityID;
			storeRefreshTimesResetS2CReliableMsg2.CheckKeepFrame = storeRefreshTimesResetS2CReliableMsg.CheckKeepFrame;
			storeRefreshTimesResetS2CReliableMsg2.UnDiscard = storeRefreshTimesResetS2CReliableMsg.UnDiscard;
			storeRefreshTimesResetS2CReliableMsg2.WaitCheckEntity = storeRefreshTimesResetS2CReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		StoreRefreshTimesResetS2CReliableMsg storeRefreshTimesResetS2CReliableMsg = ComponentSerializer<StoreRefreshTimesResetS2CReliableMsg>.Cast(component);
		if (storeRefreshTimesResetS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(storeRefreshTimesResetS2CReliableMsg.refresh_times);
			stream.AddUInt(storeRefreshTimesResetS2CReliableMsg.refresh_addFrame);
			stream.AddInt(storeRefreshTimesResetS2CReliableMsg.remainRoleBdBuyTimes);
			stream.AddInt(storeRefreshTimesResetS2CReliableMsg.remainNormalBdBuyTimes);
			stream.AddUInt(storeRefreshTimesResetS2CReliableMsg.RequestFrame);
			stream.AddUInt(storeRefreshTimesResetS2CReliableMsg.CheckEntityID);
			stream.AddUInt(storeRefreshTimesResetS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (storeRefreshTimesResetS2CReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (storeRefreshTimesResetS2CReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (storeRefreshTimesResetS2CReliableMsg.WaitCheckEntity)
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
		StoreRefreshTimesResetS2CReliableMsg storeRefreshTimesResetS2CReliableMsg = ComponentSerializer<StoreRefreshTimesResetS2CReliableMsg>.Cast(component);
		if (storeRefreshTimesResetS2CReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != storeRefreshTimesResetS2CReliableMsg.refresh_times)
		{
			storeRefreshTimesResetS2CReliableMsg.refresh_times = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num2 = stream.ReadUInt();
		if (num2 != storeRefreshTimesResetS2CReliableMsg.refresh_addFrame)
		{
			storeRefreshTimesResetS2CReliableMsg.refresh_addFrame = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != storeRefreshTimesResetS2CReliableMsg.remainRoleBdBuyTimes)
		{
			storeRefreshTimesResetS2CReliableMsg.remainRoleBdBuyTimes = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != storeRefreshTimesResetS2CReliableMsg.remainNormalBdBuyTimes)
		{
			storeRefreshTimesResetS2CReliableMsg.remainNormalBdBuyTimes = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != storeRefreshTimesResetS2CReliableMsg.RequestFrame)
		{
			storeRefreshTimesResetS2CReliableMsg.RequestFrame = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != storeRefreshTimesResetS2CReliableMsg.CheckEntityID)
		{
			storeRefreshTimesResetS2CReliableMsg.CheckEntityID = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num7 = stream.ReadUInt();
		if (num7 != storeRefreshTimesResetS2CReliableMsg.CheckKeepFrame)
		{
			storeRefreshTimesResetS2CReliableMsg.CheckKeepFrame = num7;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num8 = stream.ReadByte();
		storeRefreshTimesResetS2CReliableMsg.Consumed = (num8 & 1) != 0;
		storeRefreshTimesResetS2CReliableMsg.UnDiscard = (num8 & 2) != 0;
		storeRefreshTimesResetS2CReliableMsg.WaitCheckEntity = (num8 & 4) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
