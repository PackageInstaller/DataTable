#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class StoreSingleRefreshS2CReliableMsgSerializer : ComponentSerializer<StoreSingleRefreshS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 45;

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
		GoodsInfo goodsInfo = lhs.ReadValueType<GoodsInfo>();
		GoodsInfo goodsInfo2 = rhs.ReadValueType<GoodsInfo>();
		flag = flag && goodsInfo.ValueEquals(goodsInfo2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, goodsInfo, goodsInfo2);
			return flag;
		}
		int num3 = lhs.ReadInt();
		int num4 = rhs.ReadInt();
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
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		uint num11 = lhs.ReadUInt();
		uint num12 = rhs.ReadUInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		StoreSingleRefreshS2CReliableMsg storeSingleRefreshS2CReliableMsg = ComponentSerializer<StoreSingleRefreshS2CReliableMsg>.Cast(lhs);
		StoreSingleRefreshS2CReliableMsg storeSingleRefreshS2CReliableMsg2 = ComponentSerializer<StoreSingleRefreshS2CReliableMsg>.Cast(rhs);
		if (storeSingleRefreshS2CReliableMsg == null || storeSingleRefreshS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && storeSingleRefreshS2CReliableMsg.goodsIndex.Equals(storeSingleRefreshS2CReliableMsg2.goodsIndex);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.goodsInfo.ValueEquals(storeSingleRefreshS2CReliableMsg2.goodsInfo);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.isPreorder.Equals(storeSingleRefreshS2CReliableMsg2.isPreorder);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.preorderSlotIdx.Equals(storeSingleRefreshS2CReliableMsg2.preorderSlotIdx);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.remainBdBuyTimes.Equals(storeSingleRefreshS2CReliableMsg2.remainBdBuyTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.Consumed.Equals(storeSingleRefreshS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.RequestFrame.Equals(storeSingleRefreshS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.CheckEntityID.Equals(storeSingleRefreshS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.CheckKeepFrame.Equals(storeSingleRefreshS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeSingleRefreshS2CReliableMsg.UnDiscard.Equals(storeSingleRefreshS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && storeSingleRefreshS2CReliableMsg.WaitCheckEntity.Equals(storeSingleRefreshS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		StoreSingleRefreshS2CReliableMsg storeSingleRefreshS2CReliableMsg = ComponentSerializer<StoreSingleRefreshS2CReliableMsg>.Cast(from);
		StoreSingleRefreshS2CReliableMsg storeSingleRefreshS2CReliableMsg2 = ComponentSerializer<StoreSingleRefreshS2CReliableMsg>.Cast(to);
		if (storeSingleRefreshS2CReliableMsg != null && storeSingleRefreshS2CReliableMsg2 != null)
		{
			storeSingleRefreshS2CReliableMsg2.goodsIndex = storeSingleRefreshS2CReliableMsg.goodsIndex;
			storeSingleRefreshS2CReliableMsg2.goodsInfo = storeSingleRefreshS2CReliableMsg.goodsInfo;
			storeSingleRefreshS2CReliableMsg2.isPreorder = storeSingleRefreshS2CReliableMsg.isPreorder;
			storeSingleRefreshS2CReliableMsg2.preorderSlotIdx = storeSingleRefreshS2CReliableMsg.preorderSlotIdx;
			storeSingleRefreshS2CReliableMsg2.remainBdBuyTimes = storeSingleRefreshS2CReliableMsg.remainBdBuyTimes;
			storeSingleRefreshS2CReliableMsg2.Consumed = storeSingleRefreshS2CReliableMsg.Consumed;
			storeSingleRefreshS2CReliableMsg2.RequestFrame = storeSingleRefreshS2CReliableMsg.RequestFrame;
			storeSingleRefreshS2CReliableMsg2.CheckEntityID = storeSingleRefreshS2CReliableMsg.CheckEntityID;
			storeSingleRefreshS2CReliableMsg2.CheckKeepFrame = storeSingleRefreshS2CReliableMsg.CheckKeepFrame;
			storeSingleRefreshS2CReliableMsg2.UnDiscard = storeSingleRefreshS2CReliableMsg.UnDiscard;
			storeSingleRefreshS2CReliableMsg2.WaitCheckEntity = storeSingleRefreshS2CReliableMsg.WaitCheckEntity;
		}
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		StoreSingleRefreshS2CReliableMsg storeSingleRefreshS2CReliableMsg = ComponentSerializer<StoreSingleRefreshS2CReliableMsg>.Cast(component);
		if (storeSingleRefreshS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(storeSingleRefreshS2CReliableMsg.goodsIndex);
			stream.AddValueType(storeSingleRefreshS2CReliableMsg.goodsInfo);
			stream.AddInt(storeSingleRefreshS2CReliableMsg.preorderSlotIdx);
			stream.AddInt(storeSingleRefreshS2CReliableMsg.remainBdBuyTimes);
			stream.AddUInt(storeSingleRefreshS2CReliableMsg.RequestFrame);
			stream.AddUInt(storeSingleRefreshS2CReliableMsg.CheckEntityID);
			stream.AddUInt(storeSingleRefreshS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (storeSingleRefreshS2CReliableMsg.isPreorder)
			{
				num |= 1;
			}
			if (storeSingleRefreshS2CReliableMsg.Consumed)
			{
				num |= 2;
			}
			if (storeSingleRefreshS2CReliableMsg.UnDiscard)
			{
				num |= 4;
			}
			if (storeSingleRefreshS2CReliableMsg.WaitCheckEntity)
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
		StoreSingleRefreshS2CReliableMsg storeSingleRefreshS2CReliableMsg = ComponentSerializer<StoreSingleRefreshS2CReliableMsg>.Cast(component);
		if (storeSingleRefreshS2CReliableMsg == null)
		{
			return flag;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != storeSingleRefreshS2CReliableMsg.goodsIndex)
		{
			storeSingleRefreshS2CReliableMsg.goodsIndex = num;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		GoodsInfo goodsInfo = stream.ReadValueType<GoodsInfo>();
		if (!goodsInfo.ValueEquals(storeSingleRefreshS2CReliableMsg.goodsInfo))
		{
			storeSingleRefreshS2CReliableMsg.goodsInfo = goodsInfo;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != storeSingleRefreshS2CReliableMsg.preorderSlotIdx)
		{
			storeSingleRefreshS2CReliableMsg.preorderSlotIdx = num2;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != storeSingleRefreshS2CReliableMsg.remainBdBuyTimes)
		{
			storeSingleRefreshS2CReliableMsg.remainBdBuyTimes = num3;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num4 = stream.ReadUInt();
		if (num4 != storeSingleRefreshS2CReliableMsg.RequestFrame)
		{
			storeSingleRefreshS2CReliableMsg.RequestFrame = num4;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num5 = stream.ReadUInt();
		if (num5 != storeSingleRefreshS2CReliableMsg.CheckEntityID)
		{
			storeSingleRefreshS2CReliableMsg.CheckEntityID = num5;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		uint num6 = stream.ReadUInt();
		if (num6 != storeSingleRefreshS2CReliableMsg.CheckKeepFrame)
		{
			storeSingleRefreshS2CReliableMsg.CheckKeepFrame = num6;
			flag = (byte)((flag ? 1u : 0u) | 1u) != 0;
		}
		ulong num7 = stream.ReadByte();
		storeSingleRefreshS2CReliableMsg.isPreorder = (num7 & 1) != 0;
		storeSingleRefreshS2CReliableMsg.Consumed = (num7 & 2) != 0;
		storeSingleRefreshS2CReliableMsg.UnDiscard = (num7 & 4) != 0;
		storeSingleRefreshS2CReliableMsg.WaitCheckEntity = (num7 & 8) != 0;
		stream.EndReadComponent();
		return flag;
	}
}
