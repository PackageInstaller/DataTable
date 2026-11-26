using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeBuildData : IStoreData<WorldMapHomeBuild>
{
	public uint guid;

	public uint buildId;

	public uint buildLevel;

	public ulong showPetGuid;

	public uint blockId;

	public uint groupType;

	public uint gridId;

	public uint rot;

	private TDHomeBuilding homeBuildingCfg;

	public WorldMapBuildStatusType status;

	public List<HomeBuildProductData> products = new List<HomeBuildProductData>();

	public HomeBuildCropData crop;

	public HomeBuildAutoData auto;

	public ulong petGuid;

	public List<ulong> stationedPetGuidList = new List<ulong>();

	private string homeDormName;

	private List<ulong> homeDormHeroGuidList = new List<ulong>();

	private Dictionary<ulong, uint> homeDormHeroIndexDic = new Dictionary<ulong, uint>();

	private Dictionary<uint, ulong> m_homeDormIndex2HeroGuid = new Dictionary<uint, ulong>();

	public Dictionary<uint, ulong> HomeDormIndex2HeroGuid => m_homeDormIndex2HeroGuid;

	public void Populate(WorldMapHomeBuild sBuild)
	{
		guid = sBuild.guid;
		buildId = sBuild.buildId;
		buildLevel = sBuild.buildLevel;
		homeBuildingCfg = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData((int)buildId);
		showPetGuid = sBuild.petShowInfo?.petGuid ?? 0;
		if (homeBuildingCfg == null)
		{
			MJLog.LogError("TDHomeBuilding is null buildId = {0}, buildGuid = {1}", buildId, guid);
		}
		blockId = sBuild.locate.blockId;
		groupType = (uint)TDBaseTable<TDHomeBlockTable, TDHomeBlock, int>.GetData((int)blockId).groupType;
		status = (WorldMapBuildStatusType)sBuild.status;
		for (int i = 0; i < sBuild.products.Count; i++)
		{
			if (i < products.Count)
			{
				products.get_Item(i).Populate(sBuild.products.get_Item(i));
				continue;
			}
			HomeBuildProductData homeBuildProductData = new HomeBuildProductData(this);
			homeBuildProductData.Populate(sBuild.products.get_Item(i));
			products.Add(homeBuildProductData);
		}
		for (int num = products.Count - 1; num >= 0; num--)
		{
			if (num >= sBuild.products.Count)
			{
				products.RemoveAt(num);
			}
		}
		petGuid = sBuild.stationPetGuid;
		foreach (SpecialProductInfos sSpecial in sBuild.specials)
		{
			HomeBuildProductData homeBuildProductData2 = products.Find((HomeBuildProductData t) => t.guid == sSpecial.productGuid);
			if (homeBuildProductData2 != null)
			{
				homeBuildProductData2.Populate(sSpecial);
			}
			else
			{
				MJLog.LogError("生产数据错误{0}", sSpecial.productGuid);
			}
		}
		if (sBuild.collectBuildData == null || sBuild.collectBuildData.buildId == 0)
		{
			if (IsFieldBuild())
			{
				if (crop == null)
				{
					crop = new HomeBuildCropData(this);
				}
				crop.Populate(sBuild.cropInfo);
			}
			if (IsFieldHouseBuild())
			{
				if (auto == null)
				{
					auto = new HomeBuildAutoData
					{
						parent = this
					};
				}
				auto.Populate(sBuild.autoInfo);
			}
		}
		stationedPetGuidList.Clear();
		if (petGuid != 0L)
		{
			stationedPetGuidList.Add(petGuid);
		}
		if (auto != null)
		{
			if (auto.plantPetGuid != 0L)
			{
				stationedPetGuidList.Add(auto.plantPetGuid);
			}
			if (auto.waterPetGuid != 0L)
			{
				stationedPetGuidList.Add(auto.waterPetGuid);
			}
			if (auto.harvestPetGuid != 0L)
			{
				stationedPetGuidList.Add(auto.harvestPetGuid);
			}
		}
		if (gridId != 0 && (gridId != sBuild.locate.anchor || rot != sBuild.locate.direction))
		{
			uint value = gridId;
			uint value2 = rot;
			VarList varList = VarList.Get();
			varList.AddUint(guid);
			varList.AddUint(sBuild.locate.anchor);
			varList.AddUint(value);
			varList.AddUint(value2);
			varList.AddUint(sBuild.locate.direction);
			EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.BuildPosChange, varList);
		}
		gridId = sBuild.locate.anchor;
		rot = sBuild.locate.direction;
		homeDormName = null;
		homeDormHeroGuidList.Clear();
		homeDormHeroIndexDic.Clear();
		m_homeDormIndex2HeroGuid.Clear();
		if (sBuild.dorm != null)
		{
			homeDormName = sBuild.dorm.name;
			if (sBuild.dorm.dormHeros != null)
			{
				foreach (DormHerosInfo dormHero in sBuild.dorm.dormHeros)
				{
					homeDormHeroGuidList.Add(dormHero.heroId);
					homeDormHeroIndexDic.Add(dormHero.heroId, dormHero.dormIndex);
					m_homeDormIndex2HeroGuid.Add(dormHero.dormIndex, dormHero.heroId);
				}
			}
		}
		VarList varList2 = VarList.Get();
		varList2.AddLong(guid);
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeBuildSingleSync, varList2);
	}

	public bool OnCheckBuildPosChange(WorldMapHomeBuild sBuild)
	{
		if (sBuild?.locate == null)
		{
			return false;
		}
		if (gridId == sBuild.locate.anchor)
		{
			return sBuild.locate.direction != rot;
		}
		return true;
	}

	public bool IsPausing()
	{
		return StoreManager.GetStore<PetStore>().GetPet(petGuid)?.IsWorkPausing() ?? false;
	}

	public bool IsProducting()
	{
		WorldMapBuildType buildType = GetBuildType();
		if (buildType == WorldMapBuildType.WmbtManage || buildType == WorldMapBuildType.WmbtHomeCollect)
		{
			return petGuid != 0;
		}
		foreach (HomeBuildProductData product in products)
		{
			if (product.totalCount != 0)
			{
				return true;
			}
		}
		return false;
	}

	public void GetRewards(List<CommonItem> rewards)
	{
		switch (GetBuildType())
		{
		case WorldMapBuildType.WmbtFieldHouse:
			rewards.AddRange(auto.rewards);
			break;
		case WorldMapBuildType.WmbtHomeCollect:
		{
			foreach (CollectRewardItem collectCommonItemReward in StoreManager.GetStore<HomeStore>().HomeCollectModule.GetCollectCommonItemRewardList(guid))
			{
				rewards.Add(new CommonItem
				{
					itemId = (uint)collectCommonItemReward.itemId,
					itemType = (uint)collectCommonItemReward.itemType,
					itemNum = (uint)collectCommonItemReward.collectNum
				});
			}
			break;
		}
		}
	}

	public bool CanReward()
	{
		switch (GetBuildType())
		{
		case WorldMapBuildType.WmbtFieldHouse:
			return auto.rewards.Count > 0;
		case WorldMapBuildType.WmbtHatch:
		{
			List<HomeBuildProductData> list2 = products;
			if (list2 != null && list2.Count == 0)
			{
				return false;
			}
			return products.get_Item(0).state == 3;
		}
		case WorldMapBuildType.WmbtHomeCollect:
			return StoreManager.GetStore<HomeStore>().HomeCollectModule.IsCanCollectCommonItemReward(guid);
		default:
		{
			List<HomeBuildProductData> list = products;
			if (list != null && list.Count > 0)
			{
				return products.get_Item(0).finishCount != 0;
			}
			return false;
		}
		}
	}

	public TDHomeBuilding GetBuildConfig()
	{
		return homeBuildingCfg;
	}

	public TDHomeBuildingGroup GetGroupConfig()
	{
		return TDBaseTable<TDHomeBuildingGroupTable, TDHomeBuildingGroup, int>.GetData(GetBuildConfig().groupId);
	}

	public WorldMapBuildType GetBuildType()
	{
		int type = GetGroupConfig().type;
		if (type == 0)
		{
			return WorldMapBuildType.WmbtHouse;
		}
		return (WorldMapBuildType)type;
	}

	public bool IsFieldBuild()
	{
		WorldMapBuildType buildType = GetBuildType();
		if (buildType != WorldMapBuildType.WmbtFieldNew)
		{
			return buildType == WorldMapBuildType.WmbtFieldNew2;
		}
		return true;
	}

	public bool IsFieldHouseBuild()
	{
		return GetBuildType() == WorldMapBuildType.WmbtFieldHouse;
	}

	public int GetBuildGroupId()
	{
		return GetBuildConfig().groupId;
	}

	public uint GetBuildingConfigId()
	{
		return buildId;
	}

	public uint GetBuildingGuid()
	{
		return guid;
	}

	public List<ulong> GetStationedPetGuidList()
	{
		return stationedPetGuidList;
	}

	public List<ulong> GetHomeDormHeroGuidList()
	{
		return homeDormHeroGuidList;
	}

	public uint GetHeroIndex(ulong guid)
	{
		if (homeDormHeroIndexDic.ContainsKey(guid))
		{
			return homeDormHeroIndexDic.get_Item(guid);
		}
		return 0u;
	}

	public string GetHomeDormName()
	{
		return homeDormName;
	}

	public HomeBuildProductState GetFirstQueueProductState()
	{
		HomeBuildProductData homeBuildProductData = products?.get_Item(0);
		if (homeBuildProductData == null)
		{
			return HomeBuildProductState.NONE;
		}
		if (homeBuildProductData.totalCount == 0)
		{
			return HomeBuildProductState.FINISH;
		}
		double nowServer = TimeUtility.NowServer;
		uint startTime = homeBuildProductData.startTime;
		if (startTime == 0 || (double)startTime > nowServer)
		{
			return HomeBuildProductState.PAUSE;
		}
		return HomeBuildProductState.RUNNING;
	}

	public uint GetCropBuildMainGuid()
	{
		if (!IsFieldBuild())
		{
			MJLog.LogError("[家园建筑] 非农田建筑不应调用GetCropBuildMainGuid", ELogModule.Home);
			return 0u;
		}
		if (crop.homeBuildCropNxNData.mainBuildGuid != 0)
		{
			return crop.homeBuildCropNxNData.mainBuildGuid;
		}
		return guid;
	}

	public long GetRewardExp()
	{
		long result = 0L;
		if (GetBuildType() == WorldMapBuildType.WmbtFieldHouse)
		{
			return auto?.HomeExp ?? 0;
		}
		return result;
	}

	public bool IsNewProduceAccessoryBuild()
	{
		if (GetBuildGroupId() == 2024)
		{
			return true;
		}
		return false;
	}
}
