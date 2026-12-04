#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class StoreBatchRefreshS2CReliableMsgSerializer : ComponentSerializer<StoreBatchRefreshS2CReliableMsg>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.NotReplicated;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.All;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 47;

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
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version, version2);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		InGameGoodsType inGameGoodsType = (InGameGoodsType)lhs.ReadUShort();
		InGameGoodsType inGameGoodsType2 = (InGameGoodsType)rhs.ReadUShort();
		flag = flag && inGameGoodsType.ValueEquals(inGameGoodsType2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, inGameGoodsType, inGameGoodsType2);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		uint num17 = lhs.ReadUInt();
		uint num18 = rhs.ReadUInt();
		flag = flag && num17.Equals(num18);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, num17, num18);
			return flag;
		}
		uint num19 = lhs.ReadUInt();
		uint num20 = rhs.ReadUInt();
		flag = flag && num19.Equals(num20);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 13, local :{1}, remote:{2}", GetType().Name, num19, num20);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg = ComponentSerializer<StoreBatchRefreshS2CReliableMsg>.Cast(lhs);
		StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg2 = ComponentSerializer<StoreBatchRefreshS2CReliableMsg>.Cast(rhs);
		if (storeBatchRefreshS2CReliableMsg == null || storeBatchRefreshS2CReliableMsg2 == null)
		{
			return false;
		}
		bool flag = true && storeBatchRefreshS2CReliableMsg.curRefreshTimes.Equals(storeBatchRefreshS2CReliableMsg2.curRefreshTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.refresh_times.Equals(storeBatchRefreshS2CReliableMsg2.refresh_times);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.refresh_addFrame.Equals(storeBatchRefreshS2CReliableMsg2.refresh_addFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.remainRoleBdBuyTimes.Equals(storeBatchRefreshS2CReliableMsg2.remainRoleBdBuyTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.roleBDGoodsList == storeBatchRefreshS2CReliableMsg2.roleBDGoodsList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.remainNormalBdBuyTimes.Equals(storeBatchRefreshS2CReliableMsg2.remainNormalBdBuyTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.normalBDGoodsList == storeBatchRefreshS2CReliableMsg2.normalBDGoodsList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.preorderType.ValueEquals(storeBatchRefreshS2CReliableMsg2.preorderType);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.preorderIdx.Equals(storeBatchRefreshS2CReliableMsg2.preorderIdx);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.preorderSlotIdx.Equals(storeBatchRefreshS2CReliableMsg2.preorderSlotIdx);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.Consumed.Equals(storeBatchRefreshS2CReliableMsg2.Consumed);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.RequestFrame.Equals(storeBatchRefreshS2CReliableMsg2.RequestFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.CheckEntityID.Equals(storeBatchRefreshS2CReliableMsg2.CheckEntityID);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.CheckKeepFrame.Equals(storeBatchRefreshS2CReliableMsg2.CheckKeepFrame);
		if (!flag)
		{
			return flag;
		}
		flag = flag && storeBatchRefreshS2CReliableMsg.UnDiscard.Equals(storeBatchRefreshS2CReliableMsg2.UnDiscard);
		if (!flag)
		{
			return flag;
		}
		return flag && storeBatchRefreshS2CReliableMsg.WaitCheckEntity.Equals(storeBatchRefreshS2CReliableMsg2.WaitCheckEntity);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg = ComponentSerializer<StoreBatchRefreshS2CReliableMsg>.Cast(from);
		StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg2 = ComponentSerializer<StoreBatchRefreshS2CReliableMsg>.Cast(to);
		if (storeBatchRefreshS2CReliableMsg == null || storeBatchRefreshS2CReliableMsg2 == null)
		{
			return;
		}
		storeBatchRefreshS2CReliableMsg2.curRefreshTimes = storeBatchRefreshS2CReliableMsg.curRefreshTimes;
		storeBatchRefreshS2CReliableMsg2.refresh_times = storeBatchRefreshS2CReliableMsg.refresh_times;
		storeBatchRefreshS2CReliableMsg2.refresh_addFrame = storeBatchRefreshS2CReliableMsg.refresh_addFrame;
		storeBatchRefreshS2CReliableMsg2.remainRoleBdBuyTimes = storeBatchRefreshS2CReliableMsg.remainRoleBdBuyTimes;
		storeBatchRefreshS2CReliableMsg2.roleBDGoodsList.Clear();
		foreach (GoodsInfo roleBDGoods in storeBatchRefreshS2CReliableMsg.roleBDGoodsList)
		{
			storeBatchRefreshS2CReliableMsg2.roleBDGoodsList.Add(roleBDGoods);
		}
		storeBatchRefreshS2CReliableMsg2.roleBDGoodsList.Version = storeBatchRefreshS2CReliableMsg.roleBDGoodsList.Version;
		storeBatchRefreshS2CReliableMsg2.remainNormalBdBuyTimes = storeBatchRefreshS2CReliableMsg.remainNormalBdBuyTimes;
		storeBatchRefreshS2CReliableMsg2.normalBDGoodsList.Clear();
		foreach (GoodsInfo normalBDGoods in storeBatchRefreshS2CReliableMsg.normalBDGoodsList)
		{
			storeBatchRefreshS2CReliableMsg2.normalBDGoodsList.Add(normalBDGoods);
		}
		storeBatchRefreshS2CReliableMsg2.normalBDGoodsList.Version = storeBatchRefreshS2CReliableMsg.normalBDGoodsList.Version;
		storeBatchRefreshS2CReliableMsg2.preorderType = storeBatchRefreshS2CReliableMsg.preorderType;
		storeBatchRefreshS2CReliableMsg2.preorderIdx = storeBatchRefreshS2CReliableMsg.preorderIdx;
		storeBatchRefreshS2CReliableMsg2.preorderSlotIdx = storeBatchRefreshS2CReliableMsg.preorderSlotIdx;
		storeBatchRefreshS2CReliableMsg2.Consumed = storeBatchRefreshS2CReliableMsg.Consumed;
		storeBatchRefreshS2CReliableMsg2.RequestFrame = storeBatchRefreshS2CReliableMsg.RequestFrame;
		storeBatchRefreshS2CReliableMsg2.CheckEntityID = storeBatchRefreshS2CReliableMsg.CheckEntityID;
		storeBatchRefreshS2CReliableMsg2.CheckKeepFrame = storeBatchRefreshS2CReliableMsg.CheckKeepFrame;
		storeBatchRefreshS2CReliableMsg2.UnDiscard = storeBatchRefreshS2CReliableMsg.UnDiscard;
		storeBatchRefreshS2CReliableMsg2.WaitCheckEntity = storeBatchRefreshS2CReliableMsg.WaitCheckEntity;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg = ComponentSerializer<StoreBatchRefreshS2CReliableMsg>.Cast(component);
		if (storeBatchRefreshS2CReliableMsg != null)
		{
			stream.BeginWriteComponent(3);
			stream.AddInt(storeBatchRefreshS2CReliableMsg.curRefreshTimes);
			stream.AddInt(storeBatchRefreshS2CReliableMsg.refresh_times);
			stream.AddUInt(storeBatchRefreshS2CReliableMsg.refresh_addFrame);
			stream.AddInt(storeBatchRefreshS2CReliableMsg.remainRoleBdBuyTimes);
			stream.AddValueVersionList(storeBatchRefreshS2CReliableMsg.roleBDGoodsList);
			stream.AddInt(storeBatchRefreshS2CReliableMsg.remainNormalBdBuyTimes);
			stream.AddValueVersionList(storeBatchRefreshS2CReliableMsg.normalBDGoodsList);
			stream.AddUShort((ushort)storeBatchRefreshS2CReliableMsg.preorderType);
			stream.AddInt(storeBatchRefreshS2CReliableMsg.preorderIdx);
			stream.AddInt(storeBatchRefreshS2CReliableMsg.preorderSlotIdx);
			stream.AddUInt(storeBatchRefreshS2CReliableMsg.RequestFrame);
			stream.AddUInt(storeBatchRefreshS2CReliableMsg.CheckEntityID);
			stream.AddUInt(storeBatchRefreshS2CReliableMsg.CheckKeepFrame);
			ulong num = 0uL;
			if (storeBatchRefreshS2CReliableMsg.Consumed)
			{
				num |= 1;
			}
			if (storeBatchRefreshS2CReliableMsg.UnDiscard)
			{
				num |= 2;
			}
			if (storeBatchRefreshS2CReliableMsg.WaitCheckEntity)
			{
				num |= 4;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg = ComponentSerializer<StoreBatchRefreshS2CReliableMsg>.Cast(component);
		if (storeBatchRefreshS2CReliableMsg == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(3);
		int num = stream.ReadInt();
		if (num != storeBatchRefreshS2CReliableMsg.curRefreshTimes)
		{
			storeBatchRefreshS2CReliableMsg.curRefreshTimes = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num2 = stream.ReadInt();
		if (num2 != storeBatchRefreshS2CReliableMsg.refresh_times)
		{
			storeBatchRefreshS2CReliableMsg.refresh_times = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num3 = stream.ReadUInt();
		if (num3 != storeBatchRefreshS2CReliableMsg.refresh_addFrame)
		{
			storeBatchRefreshS2CReliableMsg.refresh_addFrame = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != storeBatchRefreshS2CReliableMsg.remainRoleBdBuyTimes)
		{
			storeBatchRefreshS2CReliableMsg.remainRoleBdBuyTimes = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(storeBatchRefreshS2CReliableMsg.roleBDGoodsList);
		}
		else
		{
			stream.ReadValueVersionList(storeBatchRefreshS2CReliableMsg.roleBDGoodsList);
		}
		int num5 = stream.ReadInt();
		if (num5 != storeBatchRefreshS2CReliableMsg.remainNormalBdBuyTimes)
		{
			storeBatchRefreshS2CReliableMsg.remainNormalBdBuyTimes = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(storeBatchRefreshS2CReliableMsg.normalBDGoodsList);
		}
		else
		{
			stream.ReadValueVersionList(storeBatchRefreshS2CReliableMsg.normalBDGoodsList);
		}
		InGameGoodsType inGameGoodsType = (InGameGoodsType)stream.ReadUShort();
		if (inGameGoodsType != storeBatchRefreshS2CReliableMsg.preorderType)
		{
			storeBatchRefreshS2CReliableMsg.preorderType = inGameGoodsType;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num6 = stream.ReadInt();
		if (num6 != storeBatchRefreshS2CReliableMsg.preorderIdx)
		{
			storeBatchRefreshS2CReliableMsg.preorderIdx = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num7 = stream.ReadInt();
		if (num7 != storeBatchRefreshS2CReliableMsg.preorderSlotIdx)
		{
			storeBatchRefreshS2CReliableMsg.preorderSlotIdx = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != storeBatchRefreshS2CReliableMsg.RequestFrame)
		{
			storeBatchRefreshS2CReliableMsg.RequestFrame = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num9 = stream.ReadUInt();
		if (num9 != storeBatchRefreshS2CReliableMsg.CheckEntityID)
		{
			storeBatchRefreshS2CReliableMsg.CheckEntityID = num9;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num10 = stream.ReadUInt();
		if (num10 != storeBatchRefreshS2CReliableMsg.CheckKeepFrame)
		{
			storeBatchRefreshS2CReliableMsg.CheckKeepFrame = num10;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num11 = stream.ReadByte();
		storeBatchRefreshS2CReliableMsg.Consumed = (num11 & 1) != 0;
		storeBatchRefreshS2CReliableMsg.UnDiscard = (num11 & 2) != 0;
		storeBatchRefreshS2CReliableMsg.WaitCheckEntity = (num11 & 4) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
