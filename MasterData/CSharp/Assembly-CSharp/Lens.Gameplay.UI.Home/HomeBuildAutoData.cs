using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using XLua;

namespace Lens.Gameplay.UI.Home;

public class HomeBuildAutoData : IStoreData<HomePetAutoWorkInfo>
{
	public HomeBuildData parent;

	public ulong plantPetGuid;

	public ulong waterPetGuid;

	public ulong harvestPetGuid;

	public uint wateringBuildGuid;

	public List<CommonItem> seeds = new List<CommonItem>();

	public List<CommonItem> rewards = new List<CommonItem>();

	public int HomeExp;

	public void Populate(HomePetAutoWorkInfo data)
	{
		plantPetGuid = data.plantPet;
		waterPetGuid = data.waterPet;
		harvestPetGuid = data.harvestPet;
		DataUtil.PopulateStoreDataList(seeds, data.seeds);
		HomeExp = (int)HomeUtil.ExtractHomeLevelExp(data.crops);
		rewards = DataUtil.ParseRewardConfig(data.crops, needSort: true, null, needCombine: true);
		wateringBuildGuid = data.waterTarget;
	}

	public ulong GetPetGuid(HomeLaborType labor)
	{
		return labor switch
		{
			HomeLaborType.PLANT => plantPetGuid, 
			HomeLaborType.WATER => waterPetGuid, 
			HomeLaborType.HARVEST => harvestPetGuid, 
			_ => 0uL, 
		};
	}

	public void Req_GetReward(Action callBack)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = parent.guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoGetAutoWorkCropReward, cSUint, (int errCode, object response) =>
		{
			if (errCode == 0)
			{
				if (!(response is SCGetAutoWorkCropReward sCGetAutoWorkCropReward))
				{
					MJLog.LogError("获取奖励数据失败！预期的类型：{0}；得到：{1}", "SCGetAutoWorkCropReward", response.GetType(), ELogModule.Home);
					return;
				}
				HomeUtil.ExtractHomeLevelExp(sCGetAutoWorkCropReward.reward.rewards);
				DataUtil.ParseRewardConfig(sCGetAutoWorkCropReward.reward.rewards, needSort: true);
				WorldHelper.GetRewardData(sCGetAutoWorkCropReward.reward, DataConst.tempDropRewardList);
				WorldAdapter.ShowCommonRewardsWithShowType(DataConst.tempDropRewardList, 1);
			}
			rewards.Clear();
			callBack?.Invoke();
		});
	}

	public void RequestGetHomeCrop(Action callBack = null)
	{
		StoreManager.GetStore<HomeStore>().LevelModule.RequestGetHomeCropReward(parent.guid, callBack);
	}

	public void Req_ChoosePet(ulong petGuid, uint labor, OnNetMsgCallback cb, bool isOutHomeHub, ulong replacePetGuid)
	{
		AzurWorld.HomeMgr.PerformanceModule.SetIsPlayerActivelyChangeSetPass();
		CSChoseAutoWorkPet cSChoseAutoWorkPet = ProtoFactory.Get<CSChoseAutoWorkPet>();
		cSChoseAutoWorkPet.petGuid = petGuid;
		cSChoseAutoWorkPet.buildGuid = parent.guid;
		cSChoseAutoWorkPet.workType = labor;
		cSChoseAutoWorkPet.outHub = isOutHomeHub;
		NetManager.SendMessage(CSProtoIDType.CSProtoChoseAutoWorkPet, cSChoseAutoWorkPet, cb);
	}

	public void Req_AutoSelectSeed(LuaTable seeds)
	{
		CSQuickAddSeed msg = ProtoFactory.Get<CSQuickAddSeed>();
		msg.buildGuid = parent.guid;
		seeds.ForEach((int index, LuaTable luaTable) =>
		{
			Protocal.Cs.CommonItem commonItem = ProtoFactory.Get<Protocal.Cs.CommonItem>();
			commonItem.guid = luaTable.Get<uint>("guid");
			commonItem.itemid = luaTable.Get<uint>("itemId");
			commonItem.itemnum = luaTable.Get<uint>("itemNum");
			commonItem.itemtype = luaTable.Get<uint>("itemType");
			msg.items.Add(commonItem);
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoQuickOperateSeedStore, msg);
	}

	public void Req_AutoSelectSeed(List<Protocal.Cs.CommonItem> items)
	{
		CSQuickAddSeed cSQuickAddSeed = ProtoFactory.Get<CSQuickAddSeed>();
		cSQuickAddSeed.buildGuid = parent.guid;
		cSQuickAddSeed.items.AddRange(items);
		NetManager.SendMessage(CSProtoIDType.CSProtoQuickOperateSeedStore, cSQuickAddSeed);
	}

	public void Req_OperateSeed(HomeOperateAutoWorkType op, uint itemId, uint itemNum, ulong guid, OnNetMsgCallback cb)
	{
		CSOperateSeedStorehouse cSOperateSeedStorehouse = ProtoFactory.Get<CSOperateSeedStorehouse>();
		cSOperateSeedStorehouse.operateType = (uint)op;
		cSOperateSeedStorehouse.buildGuid = parent.guid;
		cSOperateSeedStorehouse.seed = ProtoFactory.Get<Protocal.Cs.CommonItem>();
		cSOperateSeedStorehouse.seed.guid = guid;
		cSOperateSeedStorehouse.seed.itemid = itemId;
		cSOperateSeedStorehouse.seed.itemnum = itemNum;
		cSOperateSeedStorehouse.seed.itemtype = 3u;
		NetManager.SendMessage(CSProtoIDType.CSProtoOperateSeedStorehouse, cSOperateSeedStorehouse, cb);
	}

	public void Req_ExchangeSeed(uint guid1, uint guid2)
	{
		CSExchangeSeedLoc cSExchangeSeedLoc = ProtoFactory.Get<CSExchangeSeedLoc>();
		cSExchangeSeedLoc.guid = guid1;
		cSExchangeSeedLoc.targetGuid = guid2;
		cSExchangeSeedLoc.buildGuid = parent.guid;
		NetManager.SendMessage(CSProtoIDType.CSProtoExchangeSeedLoc, cSExchangeSeedLoc);
	}

	public bool OnIsHadSeed()
	{
		List<CommonItem> list = seeds;
		if (list == null)
		{
			return false;
		}
		return list.Count > 0;
	}
}
