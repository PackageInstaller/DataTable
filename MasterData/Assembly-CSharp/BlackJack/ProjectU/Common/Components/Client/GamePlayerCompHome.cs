using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompHome : GamePlayerCompHomeBase, IGamePlayerCompHome, IGamePlayerCompHomeBase, IGamePlayerComp, IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase, IGamePlayerCompHomeFlowerPoolBase, IGamePlayerCompHomeCookingBase, IGamePlayerCompHomePlantBase, IGamePlayerCompHomeTravelBase, IGamePlayerCompHomeDailyBase, IGamePlayerHome
{
	protected IGamePlayerCompBag m_compBag;

	protected IGamePlayerCharacter m_compCharacter;

	public GamePlayerCompHome(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBag = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		m_compCharacter = _0024NrB()._0024aQD<IGamePlayerCompCharacter>("Character");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public void _0024xyd(int p1, int p2, int p3, HomeTravelHistoryInfo p4)
	{
		_0024jzB(p1: true, p1, p2, p3, p4);
	}

	public void _0024Xyd(int p1, int p2, int p3, HomeTravelHistoryInfo p4)
	{
		_0024jzB(p1: false, p1, p2, p3, p4);
	}

	public void _0024yyd(Dictionary<int, int> p1, Dictionary<int, int> p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		DateTime p3 = m_compBasicCtxBase._0024PUd();
		foreach (int item in (from homeTravelInfo in travelHomeBuilding.GetTravelInfos()
			select homeTravelInfo.CityId).ToList())
		{
			int value = 0;
			p1.TryGetValue(item, out value);
			int value2 = 0;
			p2.TryGetValue(item, out value2);
			bool p4 = false;
			HomeTravelInfo travelInfo = travelHomeBuilding.GetTravelInfo(item);
			if (travelInfo != null)
			{
				p4 = travelInfo.IsTravelComplete(p3);
			}
			_0024jzB(p4, item, value, value2, null);
		}
	}

	public void _0024Yyd(int p1)
	{
		_0024OzB(p1);
	}

	protected override void _0024zyd(int p1)
	{
		IEnumerable<HomeBuildingFunctionInfo> homeBuildingFunctionInfosByLevel = ConfigDataLoader.Instance.GetHomeBuildingFunctionInfosByLevel(HomeBuildingType.HomeBuildingType_Cook, p1);
		Debug.Assert(homeBuildingFunctionInfosByLevel != null);
		List<BagItem> list = new List<BagItem>();
		foreach (HomeBuildingFunctionInfo item in homeBuildingFunctionInfosByLevel)
		{
			if (item.FuncType == HomeBuildingFuncType.HomeBuildingFuncType_AddFoodRecipes)
			{
				list.Add(new BagItem
				{
					m_count = 1,
					m_itemId = item.P1,
					m_type = ItemType.ItemType_HomeCookingRecipes
				});
			}
		}
		m_compBag._0024Rud(list, GameFunctionType.GameFunctionType_HomeCooking);
	}

	public void _0024Zyd(int p1, int p2, int p3, DateTime p4, DateTime p5, List<PlantSeedEventInfo> p6)
	{
		_0024ACe(p1, p2, p3, p4, p5);
		if (p6 != null && p6.Count > 0)
		{
			_0024Bce<IPlantHomeBuilding>(p1).AddSeedEvent(p6);
		}
	}

	public void _0024aYd(int p1, IEnumerable<PlantSeedEventInfo> p2)
	{
		_0024Bce<IPlantHomeBuilding>(p1).AddSeedEvent(p2);
	}

	public void _0024AYd(DateTime p1)
	{
		HomeAutoData homeAutoData = m_dcBase._0024AcE();
		homeAutoData.IsAuto = true;
		homeAutoData.StartTime = p1;
		m_dcBase._0024bcE(homeAutoData);
	}

	public void _0024bYd()
	{
		_0024WYB();
	}

	public void _0024BYd(HomeAutoData p1)
	{
		m_dcBase._0024bcE(p1);
	}

	public void _0024cYd(DateTime p1)
	{
		_0024XYB(p1);
	}

	public List<ItemInfo> _0024CYd()
	{
		HomeAutoData homeAutoData = _0024nce();
		if (homeAutoData == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		return _0024dYd(homeAutoData.TravelDatas, homeAutoData.FoodId);
	}

	public List<ItemInfo> _0024dYd(List<HomeAutoTravelData> p1, int p2)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		BagItem bagItem = _0024YYB(p1);
		double d = (double)_0024mjB() / (double)_0024bzB() * (double)bagItem.m_count;
		ItemInfo itemInfo = new ItemInfo();
		itemInfo.ItemType = bagItem.m_type;
		itemInfo.ItemId = bagItem.m_itemId;
		itemInfo.Count = (int)Math.Floor(d);
		list.Add(itemInfo);
		foreach (HomeAutoTravelData item in p1)
		{
			list.AddRange(_0024LjB(item, _0024mjB(), p2));
		}
		return BagItemHelper._0024XmB(list);
	}

	private List<ItemInfo> _0024LjB(HomeAutoTravelData p1, int p2, int p3)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		if (p1 == null)
		{
			return list;
		}
		List<int> list2 = new List<int>();
		if (p3 != 0)
		{
			list2.Add(p3);
		}
		double num = _0024oCe(p1.CityId, p1.CharacterIds, list2);
		HomeTravelCityInfo cityInfo = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(p1.CityId);
		if (cityInfo == null)
		{
			return list;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1.CityId, cityInfo.Level);
		foreach (ItemInfo item in homeTravelCityLevelConf.Product)
		{
			ItemInfo itemInfo = item.Copy();
			itemInfo.Count = (int)Math.Floor((double)itemInfo.Count * num * (double)p2 / (double)homeTravelCityLevelConf.ProductIntervalTime);
			list.Add(itemInfo);
		}
		return list;
	}

	private int _0024mjB()
	{
		return 3600;
	}

	public int _0024DYd(List<HomeAutoTravelData> p1)
	{
		int p2 = _0024bzB();
		BagItem bagItem = _0024zYB(p1);
		if (bagItem == null)
		{
			return -1;
		}
		int num = _0024azB(p2).m_count - bagItem.m_count;
		if (num >= 0)
		{
			return -1;
		}
		BagItem bagItem2 = m_compBag._0024liD<BagItem>(bagItem.m_type, bagItem.m_itemId);
		if (bagItem2 != null)
		{
			int num2 = Math.Abs(num);
			return bagItem2.m_count / num2 * _0024bzB();
		}
		return 0;
	}

	public void _0024eYd(List<HomeTravelInfo> p1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeTravelInfo item in travelHomeBuilding.GetTravelInfos().ToList())
		{
			travelHomeBuilding.RemoveTravelInfo(item);
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.HomeTravelEnd, item.CityId));
		}
		foreach (HomeTravelInfo item2 in p1)
		{
			travelHomeBuilding.AddTravelInfo(item2);
			EnumableGameEvent p2 = new EnumableGameEvent(GameEventIdDefine.HomeTravelStart, item2.CityId, 0, 0, 0, 0, 0, item2.CharacterIds);
			m_compEventPipeBase._0024StD(p2);
		}
	}

	public void _0024EYd(Dictionary<int, int> p1, Dictionary<int, int> p2)
	{
		TravelHomeBuilding travelHomeBuilding = _0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (KeyValuePair<int, int> item in p1)
		{
			travelHomeBuilding.AddCityExp(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, int> item2 in p2)
		{
			_0024NzB(item2.Key, item2.Value);
		}
	}

	public void _0024fYd(int p1, List<BagItem> p2, int p3)
	{
		HomeTravelCharacterInfo characterInfo = _0024bce<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(p1);
		m_compCharacter._0024svd(p1, characterInfo.DailyMission, p2, out var _);
		_0024NzB(p1, p3);
		_0024fzB(p1, characterInfo.DailyMission);
	}
}
