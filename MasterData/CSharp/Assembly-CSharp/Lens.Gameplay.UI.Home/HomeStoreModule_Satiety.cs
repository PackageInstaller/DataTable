using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeStoreModule_Satiety : HomeStoreModuleBase
{
	private Dictionary<int, HomeBuildSatiety> m_SatietyBuildDic;

	private const int FoodBuffTplId = 20076;

	public override void OnInit()
	{
	}

	public override void OnSyncHomeStore(SCHomeSync data)
	{
		if (m_SatietyBuildDic == null)
		{
			m_SatietyBuildDic = new Dictionary<int, HomeBuildSatiety>(2);
		}
		foreach (WorldMapHomeBuild homeBuild in data.homeBuilds)
		{
			if (homeBuild.buildType == 6 && homeBuild.petCanteen != null)
			{
				int guid = (int)homeBuild.guid;
				if (m_SatietyBuildDic.TryGetValue(guid, out var value))
				{
					value.Populate(homeBuild);
					continue;
				}
				value = new HomeBuildSatiety();
				value.Populate(homeBuild);
				m_SatietyBuildDic.Add(guid, value);
			}
		}
		EventAdapter<EHomeStoreEvent>.instance.Dispatch(EHomeStoreEvent.HomeSatietyRefresh, VarList.Get());
	}

	public override void OnClear()
	{
		m_SatietyBuildDic = null;
	}

	public HomeBuildSatiety GetHomeBuildSatieyData(int guid)
	{
		if (m_SatietyBuildDic == null)
		{
			return null;
		}
		if (m_SatietyBuildDic.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	public void GetBuildingSatietyScoreInfo(int guid, ref long cur, ref long max)
	{
		GetHomeBuildSatieyData(guid)?.GetSatietyScoreInfo(ref cur, ref max);
	}

	public int GetFoodBuffAdded()
	{
		int result = 0;
		if (!StoreManager.GetStore<TechnologyStore>().isTechnologyUnlock(20076))
		{
			return result;
		}
		TechnologyData technologyInfo = StoreManager.GetStore<TechnologyStore>().getTechnologyInfo(20076);
		if (TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(2007600 + technologyInfo.subLevel) == null)
		{
			return result;
		}
		return TDBaseTable<TDHomeTechnologyTable, TDHomeTechnology, int>.GetData(2007600 + technologyInfo.subLevel).buffParams.get_Item(0).get_Item(0);
	}

	public uint GetFoodExtraValue(int guid, uint itemId)
	{
		return GetHomeBuildSatieyData(guid).foodExtraValues.GetValueOrDefault(itemId, 0u);
	}

	public List<BagManager.BagItemData> GetBagFoodItemList()
	{
		Dictionary<int, BagManager.BagItemData> allItem = AzurWorld.BagMgr.getAllItem();
		List<BagManager.BagItemData> list = new List<BagManager.BagItemData>();
		foreach (KeyValuePair<int, BagManager.BagItemData> item in allItem)
		{
			int key = item.Key;
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(key);
			if (data != null && data.type == 355)
			{
				TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(key);
				if (data2 != null && data2.satietyScore > 0)
				{
					list.Add(item.Value);
				}
			}
		}
		return list;
	}

	public int GetMaxFoodCanUseNum(int guid, int itemId)
	{
		return GetHomeBuildSatieyData(guid)?.GetMaxFoodCanUseNum(itemId, GetFoodBuffAdded()) ?? 0;
	}

	public List<CommonItem> GetPetCanteenFoods(int guid)
	{
		return GetHomeBuildSatieyData(guid)?.foodItems;
	}

	public int GetMaxFoodCanRemoveNum(int guid, int itemId)
	{
		return GetHomeBuildSatieyData(guid)?.GetMaxFoodCanRemoveNum(itemId) ?? 0;
	}

	public void GetBuildingSatiety(int guid, ref long cur, ref long max)
	{
		GetHomeBuildSatieyData(guid)?.GetSatietyScoreInfo(ref cur, ref max);
	}

	public HomeBuildSatiety GetBuildingByGroupType(EHomeBuildGroupType groupType)
	{
		foreach (KeyValuePair<int, HomeBuildSatiety> item in m_SatietyBuildDic)
		{
			if (item.Value.GetBuildGroupType() == groupType)
			{
				return item.Value;
			}
		}
		return null;
	}

	public bool IsBuildingHasPetEating(uint buildingGuid)
	{
		HomeBuildSatiety homeBuildSatieyData = GetHomeBuildSatieyData((int)buildingGuid);
		if (homeBuildSatieyData == null)
		{
			return false;
		}
		List<ulong> pets = homeBuildSatieyData.Pets;
		for (int i = 0; i < pets.Count; i++)
		{
			if (IsEating(pets.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsBuildingPause(uint buildingGuid)
	{
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData == null)
		{
			return false;
		}
		if (buildData.petGuid == 0L)
		{
			return false;
		}
		return IsWorkPause(buildData.petGuid);
	}

	public bool IsSatietyPause(uint buildingGuid, uint productGuid)
	{
		if (buildingGuid == 0 || productGuid == 0)
		{
			return false;
		}
		HomeBuildData buildData = StoreManager.GetStore<HomeStore>().GetBuildData(buildingGuid);
		if (buildData == null)
		{
			return false;
		}
		TDHomeBuildingProduction data = TDBaseTable<TDHomeBuildingProductionTable, TDHomeBuildingProduction, int>.GetData((int)buildData.buildId, showErrorTips: false);
		if (data == null || !data.reduceSatietyScoreBefore)
		{
			return false;
		}
		ulong petGuid = buildData.petGuid;
		if (petGuid == 0L)
		{
			return false;
		}
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (pet == null)
		{
			return false;
		}
		HomeBuildProductData homeBuildProductData = FindProductByGuid(buildData, productGuid);
		if (homeBuildProductData == null)
		{
			return false;
		}
		int productSatietyScore = GetProductSatietyScore((int)homeBuildProductData.productId);
		return pet.satietyVal < productSatietyScore;
	}

	private HomeBuildProductData FindProductByGuid(HomeBuildData buildData, uint productGuid)
	{
		if (buildData.products == null)
		{
			return null;
		}
		for (int i = 0; i < buildData.products.Count; i++)
		{
			if (buildData.products.get_Item(i).guid == productGuid)
			{
				return buildData.products.get_Item(i);
			}
		}
		return null;
	}

	private int GetProductSatietyScore(int productId)
	{
		TDAccessoryProduct data = TDBaseTable<TDAccessoryProductTable, TDAccessoryProduct, int>.GetData(productId, showErrorTips: false);
		if (data != null)
		{
			return data.satietyScore;
		}
		TDProducts data2 = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(productId, showErrorTips: false);
		if (data2 != null)
		{
			return data2.satietyScore;
		}
		return 0;
	}

	public double CalculateSatietyTimeStamp(PetData petData)
	{
		if (petData == null || petData.satietyVal == 0)
		{
			return 0.0;
		}
		if (petData.capacityId == 0)
		{
			return 0.0;
		}
		double num = petData.workStartTime;
		List<int> satietyScore = TDBaseTable<TDHomeLaborCapacityTable, TDHomeLaborCapacity, int>.GetData((int)petData.capacityId).satietyScore;
		if (satietyScore == null)
		{
			return 0.0;
		}
		num = ((num == 0.0) ? TimeUtility.NowServer : num);
		int num2 = satietyScore.get_Item(0) / satietyScore.get_Item(1);
		return num + (double)(num2 * petData.satietyVal);
	}

	public bool IsWorkPause(ulong petGuid)
	{
		if (IsEating(petGuid))
		{
			return true;
		}
		return StoreManager.GetStore<PetStore>().GetPet(petGuid)?.workPause ?? false;
	}

	public bool IsEating(ulong petGuid)
	{
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (pet != null)
		{
			return pet.canteenId != 0;
		}
		return false;
	}
}
