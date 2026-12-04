using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;
using cfg.client;
using cfg.common;

namespace CustomGamePlay;

public static class StoreUtils
{
	private const string LogTag = "[InGame][Store]";

	public static void ChangeStoreExpToEntity(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp, int addExp)
	{
		if (world.IsRunningDedicatedServer())
		{
			ChangeStoreExpToEntity_Server(world, playerEntity, playerStoreComp, addExp);
		}
		else if (world.IsStandalone)
		{
			ChangeStoreExpToEntity_Client(world, playerEntity, playerStoreComp, addExp);
		}
	}

	private static void ChangeStoreExpToEntity_Server(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp, int addExp)
	{
		StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg = ChangeStoreExpToEntity_Common(world, playerEntity, playerStoreComp, addExp);
		if (storeLevelRefreshS2CReliableMsg != null)
		{
			PlayerIdComponent component = playerEntity.GetComponent<PlayerIdComponent, Game>();
			ReliableEventUtil.ServerSendReliableEventToPlayer(world, storeLevelRefreshS2CReliableMsg, component.PlayerId);
		}
	}

	private static void ChangeStoreExpToEntity_Client(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp, int addExp)
	{
		StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg = ChangeStoreExpToEntity_Common(world, playerEntity, playerStoreComp, addExp);
		if (storeLevelRefreshS2CReliableMsg != null)
		{
			ReliableEventUtil.ServerSendReliableEvent(world, storeLevelRefreshS2CReliableMsg);
		}
	}

	private static StoreLevelRefreshS2CReliableMsg ChangeStoreExpToEntity_Common(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp, int addExp)
	{
		int realExp = playerStoreComp.realExp;
		int num = realExp + addExp;
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
		playerStoreComp.realExp = num;
		if (num > playerStoreComp.curExp)
		{
			playerStoreComp.curExp = num;
			int num2 = playerStoreComp.curLevel - 1;
			if (num2 < 0)
			{
				num2 = 0;
			}
			for (int i = num2; i < singletonComponent.ExpIntervalList.Count; i++)
			{
				if (singletonComponent.ExpIntervalList[num2] > num)
				{
					break;
				}
				num2++;
			}
			playerStoreComp.curLevel = num2 + 1;
			PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
			if (component != null)
			{
				component.BDLevel = playerStoreComp.curLevel;
			}
			if (!(ReliableMsgManager.Alloc(ReliableEventIndex<StoreLevelRefreshS2CReliableMsg>.Index) is StoreLevelRefreshS2CReliableMsg storeLevelRefreshS2CReliableMsg))
			{
				return null;
			}
			storeLevelRefreshS2CReliableMsg.oldExp = realExp;
			storeLevelRefreshS2CReliableMsg.curExp = num;
			storeLevelRefreshS2CReliableMsg.curLv = playerStoreComp.curLevel;
			return storeLevelRefreshS2CReliableMsg;
		}
		return null;
	}

	public static void NotifyStoreChangeClient(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp, GoodsInfo goodsInfo, int goodsIndex)
	{
		StoreSingleRefreshS2CReliableMsg storeSingleRefreshS2CReliableMsg = GenStoreSingleRefreshMsg(world, playerEntity, playerStoreComp, goodsInfo, goodsIndex);
		if (storeSingleRefreshS2CReliableMsg != null)
		{
			if (world.IsRunningDedicatedServer())
			{
				PlayerIdComponent component = playerEntity.GetComponent<PlayerIdComponent, Game>();
				ReliableEventUtil.ServerSendReliableEventToPlayer(world, storeSingleRefreshS2CReliableMsg, component.PlayerId);
			}
			else if (world.IsStandalone)
			{
				ReliableEventUtil.ServerSendReliableEvent(world, storeSingleRefreshS2CReliableMsg);
			}
		}
	}

	public static void NotifyStoreChangeClient(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp, InGameGoodsType goodsType, int goodsIndex)
	{
		GoodsInfo goodsInfo = ((goodsType != InGameGoodsType.SpBD) ? playerStoreComp.normalBDGoodsList.get_Item(goodsIndex) : playerStoreComp.roleBDGoodsList.get_Item(goodsIndex));
		NotifyStoreChangeClient(world, playerEntity, playerStoreComp, goodsInfo, goodsIndex);
	}

	public static StoreSingleRefreshS2CReliableMsg GenStoreSingleRefreshMsg(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp, GoodsInfo goodsInfo, int goodsIndex)
	{
		if (!(ReliableMsgManager.Alloc(ReliableEventIndex<StoreSingleRefreshS2CReliableMsg>.Index) is StoreSingleRefreshS2CReliableMsg storeSingleRefreshS2CReliableMsg))
		{
			return null;
		}
		bool isPreorder = playerStoreComp.preorderInfo.goodsType == goodsInfo.goodsType && playerStoreComp.preorderInfo.goodsIdx == goodsIndex;
		int remainBdBuyTimes = 0;
		switch (goodsInfo.goodsType)
		{
		case InGameGoodsType.SpBD:
			remainBdBuyTimes = playerStoreComp.remainRoleBdBuyTimes;
			break;
		case InGameGoodsType.NmlBD:
			remainBdBuyTimes = playerStoreComp.remainNormalBdBuyTimes;
			break;
		}
		storeSingleRefreshS2CReliableMsg.goodsIndex = goodsIndex;
		storeSingleRefreshS2CReliableMsg.goodsInfo = goodsInfo;
		storeSingleRefreshS2CReliableMsg.isPreorder = isPreorder;
		storeSingleRefreshS2CReliableMsg.preorderSlotIdx = playerStoreComp.preorderInfo.tarSlotIdx;
		storeSingleRefreshS2CReliableMsg.remainBdBuyTimes = remainBdBuyTimes;
		return storeSingleRefreshS2CReliableMsg;
	}

	public static void NotifyStoreChangeClient(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp)
	{
		StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg = GenStoreBatchRefreshMsg(world, playerEntity, playerStoreComp);
		if (storeBatchRefreshS2CReliableMsg != null)
		{
			if (world.IsRunningDedicatedServer())
			{
				PlayerIdComponent component = playerEntity.GetComponent<PlayerIdComponent, Game>();
				ReliableEventUtil.ServerSendReliableEventToPlayer(world, storeBatchRefreshS2CReliableMsg, component.PlayerId);
			}
			else if (world.IsStandalone)
			{
				ReliableEventUtil.ServerSendReliableEvent(world, storeBatchRefreshS2CReliableMsg);
			}
		}
	}

	public static StoreBatchRefreshS2CReliableMsg GenStoreBatchRefreshMsg(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp)
	{
		if (!(ReliableMsgManager.Alloc(ReliableEventIndex<StoreBatchRefreshS2CReliableMsg>.Index) is StoreBatchRefreshS2CReliableMsg storeBatchRefreshS2CReliableMsg))
		{
			return null;
		}
		storeBatchRefreshS2CReliableMsg.roleBDGoodsList.AddRange(playerStoreComp.roleBDGoodsList);
		storeBatchRefreshS2CReliableMsg.normalBDGoodsList.AddRange(playerStoreComp.normalBDGoodsList);
		storeBatchRefreshS2CReliableMsg.remainRoleBdBuyTimes = playerStoreComp.remainRoleBdBuyTimes;
		storeBatchRefreshS2CReliableMsg.remainNormalBdBuyTimes = playerStoreComp.remainNormalBdBuyTimes;
		storeBatchRefreshS2CReliableMsg.curRefreshTimes = playerStoreComp.curRefreshTimes;
		storeBatchRefreshS2CReliableMsg.refresh_times = playerStoreComp.refresh_times;
		storeBatchRefreshS2CReliableMsg.refresh_addFrame = playerStoreComp.refresh_addFrame;
		storeBatchRefreshS2CReliableMsg.preorderType = playerStoreComp.preorderInfo.goodsType;
		storeBatchRefreshS2CReliableMsg.preorderIdx = playerStoreComp.preorderInfo.goodsIdx;
		storeBatchRefreshS2CReliableMsg.preorderSlotIdx = playerStoreComp.preorderInfo.tarSlotIdx;
		return storeBatchRefreshS2CReliableMsg;
	}

	public static void NotifyStoreRefreshTimesResetClient(World world, Entity playerEntity, PlayerStoreComponent playerStoreComp)
	{
		if (ReliableMsgManager.Alloc(ReliableEventIndex<StoreRefreshTimesResetS2CReliableMsg>.Index) is StoreRefreshTimesResetS2CReliableMsg storeRefreshTimesResetS2CReliableMsg)
		{
			storeRefreshTimesResetS2CReliableMsg.refresh_times = playerStoreComp.refresh_times;
			storeRefreshTimesResetS2CReliableMsg.refresh_addFrame = playerStoreComp.refresh_addFrame;
			storeRefreshTimesResetS2CReliableMsg.remainRoleBdBuyTimes = playerStoreComp.remainRoleBdBuyTimes;
			storeRefreshTimesResetS2CReliableMsg.remainNormalBdBuyTimes = playerStoreComp.remainNormalBdBuyTimes;
			if (world.IsRunningDedicatedServer())
			{
				PlayerIdComponent component = playerEntity.GetComponent<PlayerIdComponent, Game>();
				ReliableEventUtil.ServerSendReliableEventToPlayer(world, storeRefreshTimesResetS2CReliableMsg, component.PlayerId);
			}
			else if (world.IsStandalone)
			{
				ReliableEventUtil.ServerSendReliableEvent(world, storeRefreshTimesResetS2CReliableMsg);
			}
		}
	}

	public static bool IsPerfectEquip(World world, Entity playerEntity)
	{
		TbPassiveSkillGroup tbPassiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup;
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		if (component.RoleBDGrooveList.Count <= 0 || component.RoleBDGrooveList.get_Item(0) == 0)
		{
			return false;
		}
		if (component.BDGrooveList.Count < 8)
		{
			return false;
		}
		int key = 0;
		if (component.RoleBDGrooveList.Count > 0)
		{
			key = component.RoleBDGrooveList.get_Item(0);
		}
		if (tbPassiveSkillGroup.Get(key).GradeLevel != 5)
		{
			return false;
		}
		foreach (int bDGroove in component.BDGrooveList)
		{
			if (bDGroove == 0)
			{
				return false;
			}
			if (tbPassiveSkillGroup.Get(bDGroove).GradeLevel != 5)
			{
				return false;
			}
		}
		return true;
	}

	public static void CheckRefreshTimes(World world, PlayerStoreComponent playerStoreComp)
	{
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
		if (singletonComponent.RefreshInterval < 0 || playerStoreComp.refresh_times >= playerStoreComp.refresh_timesLimit)
		{
			return;
		}
		if (playerStoreComp.refresh_addFrame == 0)
		{
			playerStoreComp.refresh_addFrame = world.CommandFrame + (uint)(singletonComponent.RefreshInterval * world.CommandFrameRate);
		}
		else
		{
			if (playerStoreComp.refresh_addFrame >= world.CommandFrame)
			{
				return;
			}
			playerStoreComp.refresh_times++;
			if (playerStoreComp.refresh_times < playerStoreComp.refresh_timesLimit)
			{
				uint num = world.CommandFrame - playerStoreComp.refresh_addFrame;
				uint num2 = (uint)(singletonComponent.RefreshInterval * world.CommandFrameRate);
				uint num3 = num / num2;
				int num4 = math.min(playerStoreComp.refresh_times + (int)num3, playerStoreComp.refresh_timesLimit);
				int num5 = 1 + num4 - playerStoreComp.refresh_times;
				playerStoreComp.refresh_times = num4;
				if (playerStoreComp.refresh_times < playerStoreComp.refresh_timesLimit)
				{
					playerStoreComp.refresh_addFrame += (uint)((int)num2 * num5);
				}
				else
				{
					playerStoreComp.refresh_addFrame = 0u;
				}
			}
			else
			{
				playerStoreComp.refresh_addFrame = 0u;
			}
		}
	}

	public static bool HasValidPreOrderShop(World world, Entity playerEntity)
	{
		if (playerEntity == null)
		{
			return false;
		}
		if (!world.GetSingletonComponent<GlobalStoreComponent>().PreorderPlayerMap.TryGetValue(playerEntity.ID, out var value))
		{
			return false;
		}
		if (value == 0)
		{
			return false;
		}
		GoodsInfo goodsInfo;
		return GetPreorderGoods(playerEntity.GetComponent<PlayerStoreComponent, Game>(), out goodsInfo);
	}

	public static bool FilterBDGoods(World world, Entity playerEntity, bool isSp, bool filterRecommend, bool filterPre, int filterQuality, out int goodsIndex, out int realId, out int goodsId)
	{
		goodsIndex = 0;
		realId = 0;
		goodsId = 0;
		PlayerBDDataComponent component = playerEntity.GetComponent<PlayerBDDataComponent, Game>();
		PlayerStoreComponent component2 = playerEntity.GetComponent<PlayerStoreComponent, Game>();
		TbPassiveSkillGroup tbPassiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup;
		TbPassiveSkillGroupWeight tbPassiveSkillGroupWeight = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroupWeight;
		VersionList<GoodsInfo> versionList = (isSp ? component2.roleBDGoodsList : component2.normalBDGoodsList);
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
		for (int i = 0; i < versionList.Count; i++)
		{
			GoodsInfo goodsInfo = versionList.get_Item(i);
			PassiveSkillGroup passiveSkillGroup = tbPassiveSkillGroup.Get(goodsInfo.actuaId);
			if (passiveSkillGroup == null)
			{
				continue;
			}
			PassiveSkillGroupWeight passiveSkillGroupWeight = tbPassiveSkillGroupWeight.Get(goodsInfo.actuaId);
			if (passiveSkillGroupWeight == null || (filterRecommend && goodsInfo.weight <= 0) || passiveSkillGroup.GradeLevel < filterQuality)
			{
				continue;
			}
			if (filterPre)
			{
				List<int> prerequisiteGroup = passiveSkillGroupWeight.PrerequisiteGroup;
				if (prerequisiteGroup.Count <= 0)
				{
					continue;
				}
				foreach (int item in prerequisiteGroup)
				{
					if (component.BDGrooveList.Contains(item))
					{
						goodsIndex = i;
						realId = goodsInfo.actuaId;
						goodsId = singletonComponent.GetGoodsIdByBD(world, isSp ? InGameGoodsType.SpBD : InGameGoodsType.NmlBD, realId);
						return true;
					}
				}
				continue;
			}
			goodsIndex = i;
			realId = goodsInfo.actuaId;
			goodsId = singletonComponent.GetGoodsIdByBD(world, isSp ? InGameGoodsType.SpBD : InGameGoodsType.NmlBD, realId);
			return true;
		}
		return false;
	}

	public static void RefreshPlayerStore(World world, Entity playerEntity, GlobalStoreComponent globalStoreComp, PlayerStoreComponent playerStoreComp, PlayerBDDataComponent playerBdComp)
	{
		playerStoreComp.curRefreshTimes++;
		playerStoreComp.otherGoodsList.Clear();
		Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, playerEntity);
		if (playerControlRole != null)
		{
			RoleAvatarInfoComponent component = playerControlRole.GetComponent<RoleAvatarInfoComponent>();
			if (component != null)
			{
				RefreshRoleBdGoods(world, playerEntity, component.m_PlayerRoleId, globalStoreComp, playerStoreComp, playerBdComp, triggerDemotion: true);
			}
		}
		RefreshNormalBdGoods(world, playerEntity, globalStoreComp, playerStoreComp, playerBdComp, eStoreScope.All, 0, triggerDemotion: true);
	}

	private static bool GetPreorderGoods(PlayerStoreComponent playerStore, out GoodsInfo goodsInfo)
	{
		List<GoodsInfo> list;
		switch (playerStore.preorderInfo.goodsType)
		{
		case InGameGoodsType.SpBD:
			list = playerStore.roleBDGoodsList;
			break;
		case InGameGoodsType.NmlBD:
			list = playerStore.normalBDGoodsList;
			break;
		default:
			goodsInfo = default;
			return false;
		}
		if (playerStore.preorderInfo.goodsIdx < 0 || playerStore.preorderInfo.goodsIdx >= list.Count)
		{
			goodsInfo = default;
			return false;
		}
		goodsInfo = list[playerStore.preorderInfo.goodsIdx];
		return true;
	}

	private static int GetBDModeId(GameStoreGroup storeGroup, int index)
	{
		int result = 0;
		if (storeGroup != null && storeGroup.ReferenceBDMode.Count > 0)
		{
			result = ((storeGroup.ReferenceBDMode.Count <= index) ? storeGroup.ReferenceBDMode[0] : storeGroup.ReferenceBDMode[index]);
		}
		return result;
	}

	private static GoodsInfo? CreateGoodsInfo(World world, GlobalStoreComponent globalStore, InGameGoodsType goodsType, int bdId)
	{
		PassiveSkillGroup passiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(bdId);
		if (passiveSkillGroup == null)
		{
			return null;
		}
		if (!((goodsType == InGameGoodsType.SpBD) ? globalStore.RoleBDGradeGoodsIdMap : globalStore.NormalBDGradeGoodsIdMap).TryGetValue(passiveSkillGroup.GradeLevel, out var value))
		{
			return null;
		}
		return new GoodsInfo
		{
			goodsId = value,
			actuaId = bdId,
			goodsType = goodsType,
			goodsStat = InGameGoodsStat.Normal,
			nextRefreshFrame = 0u
		};
	}

	private static GoodsInfo? CreateGoodsInfo(World world, GlobalStoreComponent globalStore, InGameGoodsType goodsType, BdWeightData bdData)
	{
		PassiveSkillGroup passiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(bdData.BdId);
		if (passiveSkillGroup == null)
		{
			return null;
		}
		if (!((goodsType == InGameGoodsType.SpBD) ? globalStore.RoleBDGradeGoodsIdMap : globalStore.NormalBDGradeGoodsIdMap).TryGetValue(passiveSkillGroup.GradeLevel, out var value))
		{
			return null;
		}
		return new GoodsInfo
		{
			goodsId = value,
			actuaId = bdData.BdId,
			goodsType = goodsType,
			goodsStat = InGameGoodsStat.Normal,
			nextRefreshFrame = 0u,
			weight = bdData.RecommendWeight
		};
	}

	public static void RefreshRoleBdGoods(World world, Entity playerEntity, uint roleBaseId, GlobalStoreComponent globalStoreComp, PlayerStoreComponent playerStoreComp, PlayerBDDataComponent playerBdComp, bool triggerDemotion)
	{
		if (!globalStoreComp.GoodsTypeGroupDic.TryGetValue(InGameGoodsType.SpBD, out GameStoreGroup value))
		{
			return;
		}
		bool flag = false;
		int num = globalStoreComp.RoleBDGoodsNum;
		GoodsInfo goodsInfo;
		if (playerStoreComp.preorderInfo.goodsType == InGameGoodsType.SpBD)
		{
			flag = GetPreorderGoods(playerStoreComp, out goodsInfo);
			num--;
		}
		else
		{
			goodsInfo = default;
		}
		List<BdWeightData> list = null;
		List<int> list2 = CollectionPool<List<int>, int>.Get();
		foreach (GoodsInfo roleBDGoods in playerStoreComp.roleBDGoodsList)
		{
			if (triggerDemotion)
			{
				playerStoreComp.DemotionSet.Add(roleBDGoods.actuaId);
			}
			list2.Add(roleBDGoods.actuaId);
		}
		list2.AddRange(playerBdComp.RoleBDGrooveList);
		playerStoreComp.roleBDGoodsList.Clear();
		int bdModeId = value.ReferenceBDMode[0];
		int maxRecommand = 0;
		int num2 = 0;
		List<uint> list3 = null;
		if (CheckRecommandValid(world, globalStoreComp))
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntity);
			list3 = GetCounterEnemyPlayerIds(world, teamGroupId, globalStoreComp.CounterNum, globalStoreComp.CounterEconomicValue);
		}
		list = BDUtils.DrawStoreCards(world, playerEntity, globalStoreComp, bdModeId, playerStoreComp.curLevel, isRoleBD: true, num, list2, playerStoreComp.DemotionSet, list3, out maxRecommand);
		playerStoreComp.maxRoleRecommand = maxRecommand;
		num2 = (int)((float)(maxRecommand * globalStoreComp.RecommendFactor) / 1000f);
		if (flag)
		{
			int playerRoleId = BDUtils.GetPlayerRoleId(playerEntity);
			goodsInfo = BDUtils.CalculateRecommand(world, playerEntity, goodsInfo, isRole: true, playerRoleId, globalStoreComp.CounterRatio, list3);
			if (goodsInfo.weight < num2)
			{
				goodsInfo.weight = 0;
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			BdWeightData bdWeightData = list[i];
			if (list[i].BdId != 0)
			{
				if (flag && playerStoreComp.preorderInfo.goodsIdx == i)
				{
					flag = false;
					playerStoreComp.roleBDGoodsList.Add(goodsInfo);
				}
				if (bdWeightData.RecommendWeight < num2)
				{
					bdWeightData.RecommendWeight = 0;
				}
				GoodsInfo? goodsInfo2 = CreateGoodsInfo(world, globalStoreComp, InGameGoodsType.SpBD, list[i]);
				if (goodsInfo2.HasValue)
				{
					playerStoreComp.roleBDGoodsList.Add(goodsInfo2.Value);
				}
			}
		}
		if (flag)
		{
			playerStoreComp.roleBDGoodsList.Add(goodsInfo);
		}
		CollectionPool<List<BdWeightData>, BdWeightData>.Release(list);
		CollectionPool<List<int>, int>.Release(list2);
		if (list3 != null)
		{
			CollectionPool<List<uint>, uint>.Release(list3);
		}
	}

	public static void RefreshRoleBdGoods_Single(World world, Entity playerEntity, uint roleBaseId, GlobalStoreComponent globalStoreComp, PlayerStoreComponent playerStoreComp, PlayerBDDataComponent playerBdComp, int index, bool triggerDemotion)
	{
		if (!globalStoreComp.GoodsTypeGroupDic.TryGetValue(InGameGoodsType.SpBD, out GameStoreGroup value))
		{
			return;
		}
		int num = 1;
		List<BdWeightData> list = null;
		List<int> list2 = CollectionPool<List<int>, int>.Get();
		foreach (GoodsInfo roleBDGoods in playerStoreComp.roleBDGoodsList)
		{
			list2.Add(roleBDGoods.actuaId);
		}
		list2.AddRange(playerBdComp.RoleBDGrooveList);
		if (triggerDemotion)
		{
			playerStoreComp.DemotionSet.Add(playerStoreComp.roleBDGoodsList.get_Item(index).actuaId);
		}
		int bdModeId = value.ReferenceBDMode[0];
		int maxRecommand = 0;
		int num2 = 0;
		List<uint> list3 = null;
		if (CheckRecommandValid(world, globalStoreComp))
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntity);
			list3 = GetCounterEnemyPlayerIds(world, teamGroupId, globalStoreComp.CounterNum, globalStoreComp.CounterEconomicValue);
		}
		list = BDUtils.DrawStoreCards(world, playerEntity, globalStoreComp, bdModeId, playerStoreComp.curLevel, isRoleBD: true, num, list2, playerStoreComp.DemotionSet, list3, out maxRecommand);
		playerStoreComp.maxRoleRecommand = maxRecommand;
		num2 = (int)((float)(maxRecommand * globalStoreComp.RecommendFactor) / 1000f);
		int num3 = 0;
		if (list.Count > 0)
		{
			num3 = list[0].BdId;
		}
		if (num3 > 0)
		{
			BdWeightData bdData = list[0];
			if (bdData.RecommendWeight < num2)
			{
				bdData.RecommendWeight = 0;
			}
			GoodsInfo? goodsInfo = CreateGoodsInfo(world, globalStoreComp, InGameGoodsType.SpBD, bdData);
			if (goodsInfo.HasValue)
			{
				playerStoreComp.roleBDGoodsList.set_Item(index, goodsInfo.Value);
			}
		}
		CollectionPool<List<BdWeightData>, BdWeightData>.Release(list);
		CollectionPool<List<int>, int>.Release(list2);
		if (list3 != null)
		{
			CollectionPool<List<uint>, uint>.Release(list3);
		}
	}

	public static void RefreshNormalBdGoods(World world, Entity playerEntity, GlobalStoreComponent globalStoreComp, PlayerStoreComponent playerStoreComp, PlayerBDDataComponent playerBdComp, eStoreScope scope, int index = 0, bool triggerDemotion = false)
	{
		if (!globalStoreComp.GoodsTypeGroupDic.TryGetValue(InGameGoodsType.NmlBD, out GameStoreGroup value))
		{
			return;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		foreach (GoodsInfo normalBDGoods in playerStoreComp.normalBDGoodsList)
		{
			list.Add(normalBDGoods.actuaId);
		}
		int maxRecommand = 0;
		int num = 0;
		if (scope <= eStoreScope.Tag)
		{
			if (triggerDemotion)
			{
				playerStoreComp.DemotionSet.Add(playerStoreComp.normalBDGoodsList.get_Item(index).actuaId);
			}
			RefreshNormalBdGoods_Internal(world, playerEntity, globalStoreComp, playerStoreComp, value, index, list, out maxRecommand);
		}
		else
		{
			if (triggerDemotion)
			{
				for (int i = 0; i < playerStoreComp.normalBDGoodsList.Count; i++)
				{
					playerStoreComp.DemotionSet.Add(playerStoreComp.normalBDGoodsList.get_Item(i).actuaId);
				}
			}
			bool flag = false;
			GoodsInfo goodsInfo;
			if (playerStoreComp.preorderInfo.goodsType == InGameGoodsType.NmlBD)
			{
				flag = GetPreorderGoods(playerStoreComp, out goodsInfo);
			}
			else
			{
				goodsInfo = default;
			}
			for (int j = 0; j < value.ItemCount; j++)
			{
				if (flag && playerStoreComp.preorderInfo.goodsIdx == j)
				{
					flag = false;
					int playerRoleId = BDUtils.GetPlayerRoleId(playerEntity);
					uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntity);
					List<uint> counterEnemyPlayerIds = GetCounterEnemyPlayerIds(world, teamGroupId, globalStoreComp.CounterNum, globalStoreComp.CounterEconomicValue);
					goodsInfo = BDUtils.CalculateRecommand(world, playerEntity, goodsInfo, isRole: false, playerRoleId, globalStoreComp.CounterRatio, counterEnemyPlayerIds);
				}
				else
				{
					RefreshNormalBdGoods_Internal(world, playerEntity, globalStoreComp, playerStoreComp, value, j, list, out var maxRecommand2);
					if (maxRecommand2 > maxRecommand)
					{
						maxRecommand = maxRecommand2;
					}
				}
			}
			num = (int)((float)(maxRecommand * globalStoreComp.RecommendFactor) / 1000f);
			for (int k = 0; k < playerStoreComp.normalBDGoodsList.Count; k++)
			{
				if (playerStoreComp.normalBDGoodsList.get_Item(k).weight < num)
				{
					GoodsInfo value2 = playerStoreComp.normalBDGoodsList.get_Item(k);
					value2.weight = 0;
					playerStoreComp.normalBDGoodsList.set_Item(k, value2);
				}
			}
		}
		playerStoreComp.maxNormalRecommand = maxRecommand;
		CollectionPool<List<int>, int>.Release(list);
	}

	private static void RefreshNormalBdGoods_Internal(World world, Entity playerEntity, GlobalStoreComponent globalStoreComp, PlayerStoreComponent playerStoreComp, GameStoreGroup nmlGroup, int index, List<int> exclusion, out int maxRecommand)
	{
		maxRecommand = 0;
		int bdModeId = 0;
		if (nmlGroup != null && nmlGroup.ReferenceBDMode.Count > 0)
		{
			bdModeId = ((nmlGroup.ReferenceBDMode.Count <= index) ? nmlGroup.ReferenceBDMode[0] : nmlGroup.ReferenceBDMode[index]);
		}
		List<uint> list = null;
		if (CheckRecommandValid(world, globalStoreComp))
		{
			uint teamGroupId = TeamUtils.GetTeamGroupId(world, playerEntity);
			list = GetCounterEnemyPlayerIds(world, teamGroupId, globalStoreComp.CounterNum, globalStoreComp.CounterEconomicValue);
		}
		List<BdWeightData> list2 = BDUtils.DrawStoreCards(world, playerEntity, globalStoreComp, bdModeId, playerStoreComp.curLevel, isRoleBD: false, 1, exclusion, playerStoreComp.DemotionSet, list, out maxRecommand);
		BdWeightData bdData = default;
		if (list2.Count > 0)
		{
			bdData = list2[0];
		}
		if (bdData.BdId > 0)
		{
			GoodsInfo? goodsInfo = CreateGoodsInfo(world, globalStoreComp, InGameGoodsType.NmlBD, bdData);
			if (goodsInfo.HasValue)
			{
				while (playerStoreComp.normalBDGoodsList.Count <= index)
				{
					playerStoreComp.normalBDGoodsList.Add(default);
				}
				playerStoreComp.normalBDGoodsList.set_Item(index, goodsInfo.Value);
			}
		}
		CollectionPool<List<BdWeightData>, BdWeightData>.Release(list2);
		if (list != null)
		{
			CollectionPool<List<uint>, uint>.Release(list);
		}
	}

	public static bool PurchaseGoods(World world, uint playerEntityId, int goodsIndex, int goodsId, int actuaId, int slotIndex, ePurchaseType purchaseType)
	{
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			return PurchaseGoods_Server(world, playerEntityId, goodsIndex, goodsId, actuaId, slotIndex, purchaseType);
		}
		world.IsRunningClient();
		return false;
	}

	private static bool PurchaseGoods_Server(World world, uint playerEntityId, int goodsIndex, int goodsId, int actuaId, int slotIndex, ePurchaseType purchaseType)
	{
		Entity entity = world.GetEntity(playerEntityId);
		if (entity == null)
		{
			return false;
		}
		PlayerStoreComponent component = entity.GetComponent<PlayerStoreComponent, Game>();
		if (component == null)
		{
			return false;
		}
		PlayerBDDataComponent component2 = entity.GetComponent<PlayerBDDataComponent, Game>();
		if (component2 == null)
		{
			return false;
		}
		GlobalStoreComponent singletonComponent = world.GetSingletonComponent<GlobalStoreComponent>();
		GameStore gameStore = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore.Get(goodsId);
		if (gameStore == null)
		{
			return false;
		}
		InGameGoodsType inGameGoodsType = (InGameGoodsType)gameStore.ItemType;
		GoodsInfo goodsInfo = default;
		if (!singletonComponent.GoodsTypeGroupDic.TryGetValue(inGameGoodsType, out GameStoreGroup value))
		{
			return false;
		}
		switch (inGameGoodsType)
		{
		case InGameGoodsType.SpBD:
			if (component.remainRoleBdBuyTimes <= 0)
			{
				return false;
			}
			if (!ValidateRoleBDGoods(component, goodsIndex, actuaId, ref goodsInfo))
			{
				return false;
			}
			slotIndex = 0;
			break;
		case InGameGoodsType.NmlBD:
			if (component.remainNormalBdBuyTimes <= 0)
			{
				return false;
			}
			if (!ValidateNormalBDGoods(component, goodsIndex, actuaId, ref goodsInfo))
			{
				return false;
			}
			if (component2.BDGrooveList.Contains(actuaId))
			{
				return false;
			}
			slotIndex = AdjustBDSlot(component2, slotIndex);
			break;
		default:
			return false;
		case InGameGoodsType.Buff:
		case InGameGoodsType.SpBuff:
			break;
		}
		int itemNum = BackPackUtils.GetItemNum(world, entity, singletonComponent.CurrencyID);
		if (itemNum < gameStore.ItemPrice)
		{
			if ((purchaseType & ePurchaseType.Preorder) > ePurchaseType.Normal)
			{
				component.preorderInfo = GenPurchaseInfo(purchaseType, inGameGoodsType, goodsIndex, slotIndex);
				if (singletonComponent.PreorderPlayerMap.ContainsKey(playerEntityId))
				{
					singletonComponent.PreorderPlayerMap[playerEntityId] = gameStore.ItemPrice;
				}
				else
				{
					singletonComponent.PreorderPlayerMap.Add(playerEntityId, gameStore.ItemPrice);
				}
				NotifyStoreChangeClient(world, entity, component, inGameGoodsType, goodsIndex);
			}
			return false;
		}
		component.preorderInfo = GenPurchaseInfo();
		if (singletonComponent.PreorderPlayerMap.ContainsKey(playerEntityId))
		{
			singletonComponent.PreorderPlayerMap[playerEntityId] = 0;
		}
		BackPackUtils.ChangeBackPackItemToEntity(world, entity.ID, EBackPackItemType.Item, singletonComponent.CurrencyID, -gameStore.ItemPrice, EEnterBackPackWay.None);
		if (inGameGoodsType == InGameGoodsType.SpBD && gameStore.Args == 5)
		{
			component.GoldRoleBdBuyTimes++;
		}
		switch (singletonComponent.DemotionType)
		{
		case eStoreScope.Tag:
		{
			int num = 0;
			num = ((value.ReferenceBDMode.Count <= goodsIndex) ? value.ReferenceBDMode[0] : value.ReferenceBDMode[goodsIndex]);
			ModePassiveSkillGroupGradePick modePassiveSkillGroupGradePick = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbModePassiveSkillGroupGradePick.Get(num);
			if (modePassiveSkillGroupGradePick == null)
			{
				break;
			}
			PassiveSkillGrouping passiveSkillGrouping = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGrouping.Get(modePassiveSkillGroupGradePick.BDGroup);
			if (passiveSkillGrouping == null)
			{
				break;
			}
			foreach (int key in passiveSkillGrouping.BdMap.Keys)
			{
				component.DemotionSet.Remove(key);
			}
			break;
		}
		case eStoreScope.Group:
			switch (inGameGoodsType)
			{
			case InGameGoodsType.SpBD:
			{
				TbPassiveSkillGroup tbPassiveSkillGroup2 = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup;
				component.DemotionSet.RemoveWhere((int bdId) =>
				{
					PassiveSkillGroup passiveSkillGroup = tbPassiveSkillGroup2.Get(bdId);
					return passiveSkillGroup != null && passiveSkillGroup.RoleBaseID > 0;
				});
				break;
			}
			case InGameGoodsType.NmlBD:
			{
				TbPassiveSkillGroup tbPassiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup;
				component.DemotionSet.RemoveWhere((int bdId) =>
				{
					PassiveSkillGroup passiveSkillGroup = tbPassiveSkillGroup.Get(bdId);
					return passiveSkillGroup != null && passiveSkillGroup.RoleBaseID == 0;
				});
				break;
			}
			}
			break;
		case eStoreScope.All:
			component.DemotionSet.Clear();
			break;
		}
		SendShopBuyTrackingEvent(world, playerEntityId, goodsId, actuaId, (InGameGoodsType)gameStore.ItemType, 1, purchaseType, itemNum, itemNum - gameStore.ItemPrice);
		return inGameGoodsType switch
		{
			InGameGoodsType.SpBD => ProcessSpBDPurchase(world, entity, actuaId, singletonComponent, component, component2, goodsIndex), 
			InGameGoodsType.NmlBD => ProcessNmlBDPurchase(world, entity, slotIndex, actuaId, singletonComponent, component, component2, goodsIndex), 
			_ => false, 
		};
	}

	public static bool ValidateRoleBDGoods(PlayerStoreComponent storeComp, int index, int actuaId, ref GoodsInfo goodsInfo)
	{
		if (index >= storeComp.roleBDGoodsList.Count)
		{
			return false;
		}
		goodsInfo = storeComp.roleBDGoodsList.get_Item(index);
		_ = goodsInfo.actuaId;
		if (goodsInfo.goodsStat != InGameGoodsStat.Normal)
		{
			return false;
		}
		return true;
	}

	public static bool ValidateNormalBDGoods(PlayerStoreComponent storeComp, int index, int actuaId, ref GoodsInfo goodsInfo)
	{
		if (index >= storeComp.normalBDGoodsList.Count)
		{
			return false;
		}
		goodsInfo = storeComp.normalBDGoodsList.get_Item(index);
		_ = goodsInfo.actuaId;
		if (goodsInfo.goodsStat != InGameGoodsStat.Normal)
		{
			return false;
		}
		return true;
	}

	public static int AdjustBDSlot(PlayerBDDataComponent bdData, int slotIndex)
	{
		if (slotIndex < bdData.BDGrooveList.Count && bdData.BDGrooveList.get_Item(slotIndex) > 0)
		{
			int num = -1;
			for (int i = 0; i < bdData.BDGrooveList.Count; i++)
			{
				if (bdData.BDGrooveList.get_Item(i) <= 0)
				{
					num = i;
				}
			}
			if (num < 0 && 8 > bdData.BDGrooveList.Count)
			{
				num = bdData.BDGrooveList.Count;
			}
			if (num >= 0)
			{
				slotIndex = num;
			}
		}
		return slotIndex;
	}

	private static bool ProcessSpBDPurchase(World world, Entity player, int actuaId, GlobalStoreComponent globalStore, PlayerStoreComponent storeComp, PlayerBDDataComponent bdData, int goodsIndex)
	{
		if (!BDUtils.EquipSpBD(world, player, actuaId, out var uninstallBdId))
		{
			return false;
		}
		storeComp.remainRoleBdBuyTimes--;
		storeComp.roleBdBuyTimes++;
		SellUninstalledBD(world, player, globalStore, storeComp, isSpBD: true, uninstallBdId);
		Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, player);
		if (playerControlRole == null)
		{
			return false;
		}
		RoleAvatarInfoComponent component = playerControlRole.GetComponent<RoleAvatarInfoComponent>();
		if (component == null)
		{
			return false;
		}
		switch (globalStore.AutoRefreshType)
		{
		case eStoreScope.Def:
		{
			RefreshRoleBdGoods_Single(world, player, component.m_PlayerRoleId, globalStore, storeComp, bdData, goodsIndex, triggerDemotion: false);
			int playerRoleId2 = BDUtils.GetPlayerRoleId(player);
			List<uint> conuterPlayerIds2 = null;
			if (CheckRecommandValid(world, globalStore))
			{
				uint teamGroupId2 = TeamUtils.GetTeamGroupId(world, player);
				conuterPlayerIds2 = GetCounterEnemyPlayerIds(world, teamGroupId2, globalStore.CounterNum, globalStore.CounterEconomicValue);
			}
			BDUtils.CheckAndCalcuRecommand(world, player, globalStore, storeComp, isRole: true, playerRoleId2, conuterPlayerIds2);
			BDUtils.CheckAndCalcuRecommand(world, player, globalStore, storeComp, isRole: false, playerRoleId2, conuterPlayerIds2);
			break;
		}
		case eStoreScope.Tag:
		case eStoreScope.Group:
		{
			RefreshRoleBdGoods(world, player, component.m_PlayerRoleId, globalStore, storeComp, bdData, triggerDemotion: false);
			int playerRoleId = BDUtils.GetPlayerRoleId(player);
			List<uint> conuterPlayerIds = null;
			if (CheckRecommandValid(world, globalStore))
			{
				uint teamGroupId = TeamUtils.GetTeamGroupId(world, player);
				conuterPlayerIds = GetCounterEnemyPlayerIds(world, teamGroupId, globalStore.CounterNum, globalStore.CounterEconomicValue);
			}
			BDUtils.CheckAndCalcuRecommand(world, player, globalStore, storeComp, isRole: false, playerRoleId, conuterPlayerIds);
			break;
		}
		case eStoreScope.All:
			RefreshRoleBdGoods(world, player, component.m_PlayerRoleId, globalStore, storeComp, bdData, triggerDemotion: false);
			RefreshNormalBdGoods(world, player, globalStore, storeComp, bdData, eStoreScope.All);
			break;
		}
		return true;
	}

	private static bool ProcessNmlBDPurchase(World world, Entity player, int slotIndex, int actuaId, GlobalStoreComponent globalStore, PlayerStoreComponent storeComp, PlayerBDDataComponent bdData, int goodsIndex)
	{
		BDUtils.EquipNormalBD(world, player, slotIndex, actuaId, out var uninstallBdId);
		storeComp.remainNormalBdBuyTimes--;
		storeComp.normalBdBuyTimes++;
		SellUninstalledBD(world, player, globalStore, storeComp, isSpBD: false, uninstallBdId);
		globalStore.GoodsTypeGroupDic.TryGetValue(InGameGoodsType.NmlBD, out GameStoreGroup _);
		switch (globalStore.AutoRefreshType)
		{
		case eStoreScope.Def:
		case eStoreScope.Tag:
		{
			RefreshNormalBdGoods(world, player, globalStore, storeComp, bdData, eStoreScope.Def, goodsIndex);
			int playerRoleId2 = BDUtils.GetPlayerRoleId(player);
			List<uint> conuterPlayerIds2 = null;
			if (CheckRecommandValid(world, globalStore))
			{
				uint teamGroupId2 = TeamUtils.GetTeamGroupId(world, player);
				conuterPlayerIds2 = GetCounterEnemyPlayerIds(world, teamGroupId2, globalStore.CounterNum, globalStore.CounterEconomicValue);
			}
			BDUtils.CheckAndCalcuRecommand(world, player, globalStore, storeComp, isRole: true, playerRoleId2, conuterPlayerIds2);
			BDUtils.CheckAndCalcuRecommand(world, player, globalStore, storeComp, isRole: false, playerRoleId2, conuterPlayerIds2);
			break;
		}
		case eStoreScope.Group:
		{
			RefreshNormalBdGoods(world, player, globalStore, storeComp, bdData, eStoreScope.All);
			int playerRoleId = BDUtils.GetPlayerRoleId(player);
			List<uint> conuterPlayerIds = null;
			if (CheckRecommandValid(world, globalStore))
			{
				uint teamGroupId = TeamUtils.GetTeamGroupId(world, player);
				conuterPlayerIds = GetCounterEnemyPlayerIds(world, teamGroupId, globalStore.CounterNum, globalStore.CounterEconomicValue);
			}
			BDUtils.CheckAndCalcuRecommand(world, player, globalStore, storeComp, isRole: true, playerRoleId, conuterPlayerIds);
			break;
		}
		case eStoreScope.All:
		{
			Entity playerControlRole = GamePlayStaticUtils.GetPlayerControlRole(world, player);
			if (playerControlRole != null)
			{
				RoleAvatarInfoComponent component = playerControlRole.GetComponent<RoleAvatarInfoComponent>();
				if (component != null)
				{
					RefreshRoleBdGoods(world, player, component.m_PlayerRoleId, globalStore, storeComp, bdData, triggerDemotion: false);
				}
			}
			RefreshNormalBdGoods(world, player, globalStore, storeComp, bdData, eStoreScope.All);
			break;
		}
		}
		return true;
	}

	private static void SellUninstalledBD(World world, Entity player, GlobalStoreComponent globalStore, PlayerStoreComponent playerStoreComp, bool isSpBD, int bdId)
	{
		if (bdId > 0)
		{
			GameStore goodsCfg = GetGoodsCfg(world, globalStore, isSpBD, bdId);
			int salePrice = goodsCfg.SalePrice;
			int entityCurCurrencyNum = PawnUtil.GetEntityCurCurrencyNum(world, player.ID);
			SendSellTrackingEvent(world, player.ID, 0, bdId, isSpBD ? InGameGoodsType.SpBD : InGameGoodsType.NmlBD, 1, entityCurCurrencyNum, entityCurCurrencyNum + salePrice);
			BackPackUtils.ChangeBackPackItemToEntity(world, player.ID, EBackPackItemType.Item, globalStore.CurrencyID, salePrice, EEnterBackPackWay.Sell);
			ChangeStoreExpToEntity(world, player, playerStoreComp, -goodsCfg.Exp);
		}
	}

	private static void SendSellTrackingEvent(World world, uint playerId, int goodsId, int actuaId, InGameGoodsType goodsType, int num, int frontCurrencyNum, int afterCurrencyNum)
	{
		GameStoreTransactionEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameStoreTransactionEvent>();
		oneObject.playerId = playerId;
		oneObject.isSell = true;
		oneObject.goodsId = goodsId;
		oneObject.actuaId = actuaId;
		oneObject.goodsType = goodsType;
		oneObject.num = num;
		oneObject.frontCurrencyNum = frontCurrencyNum;
		oneObject.afterCurrencyNum = afterCurrencyNum;
		GameStatisEventUtil.AddEvent(world, oneObject);
	}

	private static void SendShopBuyTrackingEvent(World world, uint playerId, int goodsId, int actuaId, InGameGoodsType goodsType, int num, ePurchaseType purchaseType, int frontCurrencyNum, int afterCurrencyNum)
	{
		GameStoreTransactionEvent oneObject = CommonObjectPool.Instance().GetOneObject<GameStoreTransactionEvent>();
		oneObject.playerId = playerId;
		oneObject.goodsId = goodsId;
		oneObject.actuaId = actuaId;
		oneObject.goodsType = goodsType;
		oneObject.num = num;
		oneObject.purchaseType = purchaseType;
		oneObject.frontCurrencyNum = frontCurrencyNum;
		oneObject.afterCurrencyNum = afterCurrencyNum;
		GameStatisEventUtil.AddEvent(world, oneObject);
	}

	private static GameStore GetGoodsCfg(World world, GlobalStoreComponent globalStoreComponent, bool isRole, int bdId)
	{
		PassiveSkillGroup passiveSkillGroup = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbPassiveSkillGroup.Get(bdId);
		if (passiveSkillGroup == null)
		{
			return null;
		}
		int gradeLevel = passiveSkillGroup.GradeLevel;
		if (isRole)
		{
			if (globalStoreComponent.RoleBDGradeGoodsIdMap.ContainsKey(gradeLevel))
			{
				return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore.Get(globalStoreComponent.RoleBDGradeGoodsIdMap[gradeLevel]);
			}
		}
		else if (globalStoreComponent.NormalBDGradeGoodsIdMap.ContainsKey(gradeLevel))
		{
			return world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbGameStore.Get(globalStoreComponent.NormalBDGradeGoodsIdMap[gradeLevel]);
		}
		return null;
	}

	public static bool CheckRecommandValid(World world, GlobalStoreComponent globalStoreComp)
	{
		if (globalStoreComp.isRecommendValid)
		{
			return true;
		}
		if ((short)world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false).CurrentMatchPhase == 7 && world.CommandFrameTime - LevelUtils.GetMathPhaseStartTime(world) > (float)globalStoreComp.CounterDelayTime)
		{
			globalStoreComp.isRecommendValid = true;
		}
		return globalStoreComp.isRecommendValid;
	}

	public static List<uint> GetCounterEnemyPlayerIds(World world, uint teamGrpId, int counterSlot, int exceedNum)
	{
		List<(uint, int)> list = new List<(uint, int)>();
		int num = 0;
		int num2 = 0;
		IMatcher allPawnNotOBMatcher = CommonMatcher.AllPawnNotOBMatcher;
		Entity[] array = world?.GetContexts()?.GetContext<Game>()?.GetEntities(allPawnNotOBMatcher);
		if (array == null)
		{
			return null;
		}
		Entity[] array2 = array;
		foreach (Entity entity in array2)
		{
			PlayerGameStatisticDataComponent component = entity.GetComponent<PlayerGameStatisticDataComponent, Game>();
			if (component != null)
			{
				int num3 = component.StatisList.get_Item(1);
				if (TeamUtils.GetTeamGroupId(world, entity) == teamGrpId)
				{
					num += num3;
					num2++;
				}
				else
				{
					list.Add((entity.ID, num3));
				}
			}
		}
		int num4 = ((num2 > 0) ? (num / num2) : 0);
		List<uint> list2 = CollectionPool<List<uint>, uint>.Get();
		int num5 = counterSlot;
		int num6 = Mathf.Min(list.Count, counterSlot);
		for (int j = 0; j < num6; j++)
		{
			int num7 = j;
			for (int k = j + 1; k < list.Count; k++)
			{
				if (list[k].Item2 > list[num7].Item2)
				{
					num7 = k;
				}
			}
			if (list[num7].Item2 <= num4 + exceedNum)
			{
				break;
			}
			list2.Add(list[num7].Item1);
			List<(uint, int)> list3 = list;
			int i = j;
			int index = num7;
			(uint, int) value = list[num7];
			(uint, int) value2 = list[j];
			list3[i] = value;
			list[index] = value2;
			num5--;
			if (num5 <= 0)
			{
				break;
			}
		}
		return list2;
	}

	public static PurchaseInfo GenPurchaseInfo()
	{
		return default;
	}

	public static PurchaseInfo GenPurchaseInfo(ePurchaseType buy_Type, InGameGoodsType goods_Type, int goods_Idx, int tarSlot_Idx)
	{
		return new PurchaseInfo
		{
			buyType = buy_Type,
			goodsType = goods_Type,
			goodsIdx = goods_Idx,
			tarSlotIdx = tarSlot_Idx
		};
	}

	public static void SetRoundRefreshTimes(World world, GlobalStoreComponent globalStoreComp, PlayerStoreComponent playerStoreComp, int roundIdx)
	{
		int num = 0;
		CheckRefreshTimes(world, playerStoreComp);
		switch (globalStoreComp.RoundRefreshType)
		{
		case 0:
			if (roundIdx == 0)
			{
				num = ((globalStoreComp.RoundRefreshTimesArr == null || globalStoreComp.RoundRefreshTimesArr.Count <= 0) ? globalStoreComp.RefreshTimes : globalStoreComp.RoundRefreshTimesArr[0]);
			}
			break;
		case 1:
			if (globalStoreComp.RoundRefreshTimesArr != null && globalStoreComp.RoundRefreshTimesArr.Count > roundIdx)
			{
				num = globalStoreComp.RoundRefreshTimesArr[roundIdx];
			}
			num = ((num >= 0) ? (num + playerStoreComp.refresh_times) : playerStoreComp.refresh_timesLimit);
			break;
		case 2:
			if (globalStoreComp.RoundRefreshTimesArr != null && globalStoreComp.RoundRefreshTimesArr.Count > roundIdx)
			{
				num = globalStoreComp.RoundRefreshTimesArr[roundIdx];
			}
			if (num < 0)
			{
				num = playerStoreComp.refresh_timesLimit;
			}
			break;
		}
		if (playerStoreComp.vipRefreshCount > 0 && globalStoreComp.RoundVipRefreshTimesArr != null && globalStoreComp.RoundVipRefreshTimesArr.Count > roundIdx && globalStoreComp.RoundVipRefreshTimesArr[roundIdx] > 0)
		{
			num += globalStoreComp.RoundVipRefreshTimesArr[roundIdx];
		}
		playerStoreComp.refresh_times = math.min(num, playerStoreComp.refresh_timesLimit);
		if (playerStoreComp.refresh_times == playerStoreComp.refresh_timesLimit)
		{
			playerStoreComp.refresh_addFrame = 0u;
		}
	}
}
