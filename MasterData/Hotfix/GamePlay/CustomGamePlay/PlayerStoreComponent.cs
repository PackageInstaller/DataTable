using System;
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AuthorityState, EReplicationCondition.InitRep, true)]
public class PlayerStoreComponent : BaseComponent
{
	public bool isInit;

	public int remainRoleBdBuyTimes;

	[DontSerialize]
	public int roleBdBuyTimes;

	public VersionList<GoodsInfo> roleBDGoodsList = new VersionList<GoodsInfo>();

	[DontSerialize]
	public int maxRoleRecommand;

	public int remainNormalBdBuyTimes;

	[DontSerialize]
	public int normalBdBuyTimes;

	public VersionList<GoodsInfo> normalBDGoodsList = new VersionList<GoodsInfo>();

	[DontSerialize]
	public int maxNormalRecommand;

	public VersionList<GoodsInfo> otherGoodsList = new VersionList<GoodsInfo>();

	[DontSerialize]
	public HashSet<int> DemotionSet = new HashSet<int>();

	[DontSerialize]
	public int GoldRoleBdBuyTimes;

	public PurchaseInfo preorderInfo;

	public int curExp;

	[DontSerialize]
	public int realExp;

	public int curLevel;

	public int curRefreshTimes;

	public int refresh_timesLimit;

	public int refresh_times;

	public uint refresh_addFrame;

	[DontSerialize]
	public int vipRefreshCount;

	public bool isStoreOpen;

	[DontSerialize]
	public Action action;

	[DontSerialize]
	public PreferGoodsType buyGoodsType;

	[DontSerialize]
	public float lastBoughtTime;

	public override void OnReset()
	{
		isInit = false;
		remainRoleBdBuyTimes = 0;
		remainNormalBdBuyTimes = 0;
		roleBdBuyTimes = 0;
		roleBDGoodsList.Clear();
		maxRoleRecommand = 0;
		normalBdBuyTimes = 0;
		normalBDGoodsList.Clear();
		maxNormalRecommand = 0;
		otherGoodsList.Clear();
		curExp = 0;
		realExp = 0;
		curLevel = 0;
		curRefreshTimes = 0;
		refresh_timesLimit = 0;
		refresh_times = 0;
		refresh_addFrame = 0u;
		vipRefreshCount = 0;
		buyGoodsType = PreferGoodsType.Slot1Only;
		preorderInfo = default;
		DemotionSet.Clear();
		GoldRoleBdBuyTimes = 0;
		lastBoughtTime = 0f;
		isStoreOpen = false;
	}
}
