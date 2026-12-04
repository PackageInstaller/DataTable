#define LOG_PUBLISH
using CustomGamePlay;

namespace CSnap.Core;

public class PlayerStoreComponentSerializer : ComponentSerializer<PlayerStoreComponent>
{
	protected override EReplicationComponentType ReplicationType => EReplicationComponentType.AuthorityState;

	protected override EReplicationCondition ReplicationCondition => EReplicationCondition.InitRep;

	protected override ECompareMode CompareMode => ECompareMode.DontCompare;

	protected override ERollbackApplyComponentTag RollbackApplyComponentTag => ERollbackApplyComponentTag.RollbackApply;

	protected override int EstimatedSize => 52;

	public override bool Compare(ZZBitStream lhs, ZZBitStream rhs)
	{
		bool flag = true;
		int num = lhs.ReadInt();
		int num2 = rhs.ReadInt();
		flag = flag && num.Equals(num2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 1, local :{1}, remote:{2}", GetType().Name, num, num2);
			return flag;
		}
		int version = 0;
		int version2 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version2);
		flag = flag && version == version2;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 2, local :{1}, remote:{2}", GetType().Name, version, version2);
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
		int version3 = 0;
		int version4 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version3);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version4);
		flag = flag && version3 == version4;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 4, local :{1}, remote:{2}", GetType().Name, version3, version4);
			return flag;
		}
		int version5 = 0;
		int version6 = 0;
		lhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version5);
		rhs.ReadUnmanagedValueVersionListOnlyForVersion<GoodsInfo>(ref version6);
		flag = flag && version5 == version6;
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 5, local :{1}, remote:{2}", GetType().Name, version5, version6);
			return flag;
		}
		PurchaseInfo purchaseInfo = lhs.ReadValueType<PurchaseInfo>();
		PurchaseInfo purchaseInfo2 = rhs.ReadValueType<PurchaseInfo>();
		flag = flag && purchaseInfo.ValueEquals(purchaseInfo2);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 6, local :{1}, remote:{2}", GetType().Name, purchaseInfo, purchaseInfo2);
			return flag;
		}
		int num5 = lhs.ReadInt();
		int num6 = rhs.ReadInt();
		flag = flag && num5.Equals(num6);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 7, local :{1}, remote:{2}", GetType().Name, num5, num6);
			return flag;
		}
		int num7 = lhs.ReadInt();
		int num8 = rhs.ReadInt();
		flag = flag && num7.Equals(num8);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 8, local :{1}, remote:{2}", GetType().Name, num7, num8);
			return flag;
		}
		int num9 = lhs.ReadInt();
		int num10 = rhs.ReadInt();
		flag = flag && num9.Equals(num10);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 9, local :{1}, remote:{2}", GetType().Name, num9, num10);
			return flag;
		}
		int num11 = lhs.ReadInt();
		int num12 = rhs.ReadInt();
		flag = flag && num11.Equals(num12);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 10, local :{1}, remote:{2}", GetType().Name, num11, num12);
			return flag;
		}
		int num13 = lhs.ReadInt();
		int num14 = rhs.ReadInt();
		flag = flag && num13.Equals(num14);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 11, local :{1}, remote:{2}", GetType().Name, num13, num14);
			return flag;
		}
		uint num15 = lhs.ReadUInt();
		uint num16 = rhs.ReadUInt();
		flag = flag && num15.Equals(num16);
		if (!flag)
		{
			Log.Publish("compare failed !!,type {0} index = 12, local :{1}, remote:{2}", GetType().Name, num15, num16);
			return flag;
		}
		return flag && lhs.ReadByte() == rhs.ReadByte();
	}

	public override bool Compare(ISerializable lhs, ISerializable rhs)
	{
		PlayerStoreComponent playerStoreComponent = ComponentSerializer<PlayerStoreComponent>.Cast(lhs);
		PlayerStoreComponent playerStoreComponent2 = ComponentSerializer<PlayerStoreComponent>.Cast(rhs);
		if (playerStoreComponent == null || playerStoreComponent2 == null)
		{
			return false;
		}
		bool flag = true && playerStoreComponent.isInit.Equals(playerStoreComponent2.isInit);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.remainRoleBdBuyTimes.Equals(playerStoreComponent2.remainRoleBdBuyTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.roleBDGoodsList == playerStoreComponent2.roleBDGoodsList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.remainNormalBdBuyTimes.Equals(playerStoreComponent2.remainNormalBdBuyTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.normalBDGoodsList == playerStoreComponent2.normalBDGoodsList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.otherGoodsList == playerStoreComponent2.otherGoodsList;
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.preorderInfo.ValueEquals(playerStoreComponent2.preorderInfo);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.curExp.Equals(playerStoreComponent2.curExp);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.curLevel.Equals(playerStoreComponent2.curLevel);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.curRefreshTimes.Equals(playerStoreComponent2.curRefreshTimes);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.refresh_timesLimit.Equals(playerStoreComponent2.refresh_timesLimit);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.refresh_times.Equals(playerStoreComponent2.refresh_times);
		if (!flag)
		{
			return flag;
		}
		flag = flag && playerStoreComponent.refresh_addFrame.Equals(playerStoreComponent2.refresh_addFrame);
		if (!flag)
		{
			return flag;
		}
		return flag && playerStoreComponent.isStoreOpen.Equals(playerStoreComponent2.isStoreOpen);
	}

	public override void Clone(ISerializable from, ISerializable to)
	{
		PlayerStoreComponent playerStoreComponent = ComponentSerializer<PlayerStoreComponent>.Cast(from);
		PlayerStoreComponent playerStoreComponent2 = ComponentSerializer<PlayerStoreComponent>.Cast(to);
		if (playerStoreComponent == null || playerStoreComponent2 == null)
		{
			return;
		}
		playerStoreComponent2.isInit = playerStoreComponent.isInit;
		playerStoreComponent2.remainRoleBdBuyTimes = playerStoreComponent.remainRoleBdBuyTimes;
		playerStoreComponent2.roleBDGoodsList.Clear();
		foreach (GoodsInfo roleBDGoods in playerStoreComponent.roleBDGoodsList)
		{
			playerStoreComponent2.roleBDGoodsList.Add(roleBDGoods);
		}
		playerStoreComponent2.roleBDGoodsList.Version = playerStoreComponent.roleBDGoodsList.Version;
		playerStoreComponent2.remainNormalBdBuyTimes = playerStoreComponent.remainNormalBdBuyTimes;
		playerStoreComponent2.normalBDGoodsList.Clear();
		foreach (GoodsInfo normalBDGoods in playerStoreComponent.normalBDGoodsList)
		{
			playerStoreComponent2.normalBDGoodsList.Add(normalBDGoods);
		}
		playerStoreComponent2.normalBDGoodsList.Version = playerStoreComponent.normalBDGoodsList.Version;
		playerStoreComponent2.otherGoodsList.Clear();
		foreach (GoodsInfo otherGoods in playerStoreComponent.otherGoodsList)
		{
			playerStoreComponent2.otherGoodsList.Add(otherGoods);
		}
		playerStoreComponent2.otherGoodsList.Version = playerStoreComponent.otherGoodsList.Version;
		playerStoreComponent2.preorderInfo = playerStoreComponent.preorderInfo;
		playerStoreComponent2.curExp = playerStoreComponent.curExp;
		playerStoreComponent2.curLevel = playerStoreComponent.curLevel;
		playerStoreComponent2.curRefreshTimes = playerStoreComponent.curRefreshTimes;
		playerStoreComponent2.refresh_timesLimit = playerStoreComponent.refresh_timesLimit;
		playerStoreComponent2.refresh_times = playerStoreComponent.refresh_times;
		playerStoreComponent2.refresh_addFrame = playerStoreComponent.refresh_addFrame;
		playerStoreComponent2.isStoreOpen = playerStoreComponent.isStoreOpen;
	}

	public override void WriteToSnapshot(ISerializable component, DLBitStream stream, EWriteSnapShotType writeType, World world, uint entityid)
	{
		PlayerStoreComponent playerStoreComponent = ComponentSerializer<PlayerStoreComponent>.Cast(component);
		if (playerStoreComponent != null)
		{
			stream.BeginWriteComponent(2);
			stream.AddInt(playerStoreComponent.remainRoleBdBuyTimes);
			stream.AddValueVersionList(playerStoreComponent.roleBDGoodsList);
			stream.AddInt(playerStoreComponent.remainNormalBdBuyTimes);
			stream.AddValueVersionList(playerStoreComponent.normalBDGoodsList);
			stream.AddValueVersionList(playerStoreComponent.otherGoodsList);
			stream.AddValueType(playerStoreComponent.preorderInfo);
			stream.AddInt(playerStoreComponent.curExp);
			stream.AddInt(playerStoreComponent.curLevel);
			stream.AddInt(playerStoreComponent.curRefreshTimes);
			stream.AddInt(playerStoreComponent.refresh_timesLimit);
			stream.AddInt(playerStoreComponent.refresh_times);
			stream.AddUInt(playerStoreComponent.refresh_addFrame);
			ulong num = 0uL;
			if (playerStoreComponent.isInit)
			{
				num |= 1;
			}
			if (playerStoreComponent.isStoreOpen)
			{
				num |= 2;
			}
			stream.AddByte((byte)num);
			stream.EndWriteComponent();
		}
	}

	public override bool ReadFromSnapshot(ISerializable component, DLBitStream stream, EReadSnapShotType readType, World world, uint entityid)
	{
		bool flag = readType == EReadSnapShotType.kNormalApply || readType == EReadSnapShotType.kMasterNormalApply || readType == EReadSnapShotType.kInitEntityApplyRemote || readType == EReadSnapShotType.kFullApplyRemote;
		bool flag2 = false;
		PlayerStoreComponent playerStoreComponent = ComponentSerializer<PlayerStoreComponent>.Cast(component);
		if (playerStoreComponent == null)
		{
			return flag2;
		}
		stream.BeginReadComponent(2);
		int num = stream.ReadInt();
		if (num != playerStoreComponent.remainRoleBdBuyTimes)
		{
			playerStoreComponent.remainRoleBdBuyTimes = num;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerStoreComponent.roleBDGoodsList);
		}
		else
		{
			stream.ReadValueVersionList(playerStoreComponent.roleBDGoodsList);
		}
		int num2 = stream.ReadInt();
		if (num2 != playerStoreComponent.remainNormalBdBuyTimes)
		{
			playerStoreComponent.remainNormalBdBuyTimes = num2;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerStoreComponent.normalBDGoodsList);
		}
		else
		{
			stream.ReadValueVersionList(playerStoreComponent.normalBDGoodsList);
		}
		if (flag)
		{
			stream.ReadValueVersionList(playerStoreComponent.otherGoodsList);
		}
		else
		{
			stream.ReadValueVersionList(playerStoreComponent.otherGoodsList);
		}
		PurchaseInfo purchaseInfo = stream.ReadValueType<PurchaseInfo>();
		if (!purchaseInfo.ValueEquals(playerStoreComponent.preorderInfo))
		{
			playerStoreComponent.preorderInfo = purchaseInfo;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num3 = stream.ReadInt();
		if (num3 != playerStoreComponent.curExp)
		{
			playerStoreComponent.curExp = num3;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num4 = stream.ReadInt();
		if (num4 != playerStoreComponent.curLevel)
		{
			playerStoreComponent.curLevel = num4;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num5 = stream.ReadInt();
		if (num5 != playerStoreComponent.curRefreshTimes)
		{
			playerStoreComponent.curRefreshTimes = num5;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num6 = stream.ReadInt();
		if (num6 != playerStoreComponent.refresh_timesLimit)
		{
			playerStoreComponent.refresh_timesLimit = num6;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		int num7 = stream.ReadInt();
		if (num7 != playerStoreComponent.refresh_times)
		{
			playerStoreComponent.refresh_times = num7;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		uint num8 = stream.ReadUInt();
		if (num8 != playerStoreComponent.refresh_addFrame)
		{
			playerStoreComponent.refresh_addFrame = num8;
			flag2 = (byte)((flag2 ? 1u : 0u) | 1u) != 0;
		}
		ulong num9 = stream.ReadByte();
		playerStoreComponent.isInit = (num9 & 1) != 0;
		playerStoreComponent.isStoreOpen = (num9 & 2) != 0;
		stream.EndReadComponent();
		return flag2;
	}
}
