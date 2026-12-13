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

	public GamePlayerCompHome(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBag = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		m_compCharacter = _0024fQB()._0024ypD<IGamePlayerCompCharacter>("Character");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public void _0024vxd(int _1, int _1, int _1, HomeTravelHistoryInfo _1)
	{
		_0024XyB(_1: true, _1, _1, _1, _1);
	}

	public void _0024Vxd(int _1, int _1, int _1, HomeTravelHistoryInfo _1)
	{
		_0024XyB(_1: false, _1, _1, _1, _1);
	}

	public void _0024wxd(Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (int item in (from homeTravelInfo in travelHomeBuilding.GetTravelInfos()
			select homeTravelInfo.CityId).ToList())
		{
			int value = 0;
			_1.TryGetValue(item, out value);
			int value2 = 0;
			_1.TryGetValue(item, out value2);
			bool flag = false;
			HomeTravelInfo travelInfo = travelHomeBuilding.GetTravelInfo(item);
			if (travelInfo != null)
			{
				flag = travelInfo.IsTravelComplete(dateTime);
			}
			_0024XyB(flag, item, value, value2, null);
		}
	}

	public void _0024Wxd(int _1)
	{
		_0024dYB(_1);
	}

	protected override void _0024xxd(int _1)
	{
		IEnumerable<HomeBuildingFunctionInfo> homeBuildingFunctionInfosByLevel = ConfigDataLoader.Instance.GetHomeBuildingFunctionInfosByLevel(HomeBuildingType.HomeBuildingType_Cook, _1);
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
		m_compBag._0024Ptd(list, GameFunctionType.GameFunctionType_HomeCooking);
	}

	public void _0024Xxd(int _1, int _1, int _1, DateTime _1, DateTime _1, List<PlantSeedEventInfo> _1)
	{
		_0024Ybe(_1, _1, _1, _1, _1);
		if (_1 != null && _1.Count > 0)
		{
			_0024ZAe<IPlantHomeBuilding>(_1).AddSeedEvent(_1);
		}
	}

	public void _0024yxd(int _1, IEnumerable<PlantSeedEventInfo> _1)
	{
		_0024ZAe<IPlantHomeBuilding>(_1).AddSeedEvent(_1);
	}

	public void _0024Yxd(DateTime _1)
	{
		HomeAutoData homeAutoData = m_dcBase._0024LAE();
		homeAutoData.IsAuto = true;
		homeAutoData.StartTime = _1;
		m_dcBase._0024mAE(homeAutoData);
	}

	public void _0024zxd()
	{
		_0024lyB();
	}

	public void _0024Zxd(HomeAutoData _1)
	{
		m_dcBase._0024mAE(_1);
	}

	public void _0024aXd(DateTime _1)
	{
		_0024myB(_1);
	}

	public List<ItemInfo> _0024AXd()
	{
		HomeAutoData homeAutoData = _0024lbe();
		if (homeAutoData == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		return _0024bXd(homeAutoData.TravelDatas, homeAutoData.FoodId);
	}

	public List<ItemInfo> _0024bXd(List<HomeAutoTravelData> _1, int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		BagItem bagItem = _0024nyB(_1);
		double d = (double)_0024DIB() / (double)_0024PyB() * (double)bagItem.m_count;
		ItemInfo itemInfo = new ItemInfo();
		itemInfo.ItemType = bagItem.m_type;
		itemInfo.ItemId = bagItem.m_itemId;
		itemInfo.Count = (int)Math.Floor(d);
		list.Add(itemInfo);
		foreach (HomeAutoTravelData item in _1)
		{
			list.AddRange(_0024dIB(item, _0024DIB(), _1));
		}
		return BagItemHelper._0024pLB(list);
	}

	private List<ItemInfo> _0024dIB(HomeAutoTravelData _1, int _1, int _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		if (_1 == null)
		{
			return list;
		}
		List<int> list2 = new List<int>();
		if (_1 != 0)
		{
			list2.Add(_1);
		}
		double num = _0024mBe(_1.CityId, _1.CharacterIds, list2);
		HomeTravelCityInfo cityInfo = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCityInfo(_1.CityId);
		if (cityInfo == null)
		{
			return list;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1.CityId, cityInfo.Level);
		foreach (ItemInfo item in homeTravelCityLevelConf.Product)
		{
			ItemInfo itemInfo = item.Copy();
			itemInfo.Count = (int)Math.Floor((double)itemInfo.Count * num * (double)_1 / (double)homeTravelCityLevelConf.ProductIntervalTime);
			list.Add(itemInfo);
		}
		return list;
	}

	private int _0024DIB()
	{
		return 3600;
	}

	public int _0024BXd(List<HomeAutoTravelData> _1)
	{
		int num = _0024PyB();
		BagItem bagItem = _0024NyB(_1);
		if (bagItem == null)
		{
			return -1;
		}
		int num2 = _0024OyB(num).m_count - bagItem.m_count;
		if (num2 >= 0)
		{
			return -1;
		}
		BagItem bagItem2 = m_compBag._0024jhD<BagItem>(bagItem.m_type, bagItem.m_itemId);
		if (bagItem2 != null)
		{
			int num3 = Math.Abs(num2);
			return bagItem2.m_count / num3 * _0024PyB();
		}
		return 0;
	}

	public void _0024cXd(List<HomeTravelInfo> _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (HomeTravelInfo item in travelHomeBuilding.GetTravelInfos().ToList())
		{
			travelHomeBuilding.RemoveTravelInfo(item);
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.HomeTravelEnd, item.CityId));
		}
		foreach (HomeTravelInfo item2 in _1)
		{
			travelHomeBuilding.AddTravelInfo(item2);
			EnumableGameEvent enumableGameEvent = new EnumableGameEvent(GameEventIdDefine.HomeTravelStart, item2.CityId, 0, 0, 0, 0, 0, item2.CharacterIds);
			m_compEventPipeBase._0024QsD(enumableGameEvent);
		}
	}

	public void _0024CXd(Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		TravelHomeBuilding travelHomeBuilding = _0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		foreach (KeyValuePair<int, int> item in _1)
		{
			travelHomeBuilding.AddCityExp(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, int> item2 in _1)
		{
			_0024cYB(item2.Key, item2.Value);
		}
	}

	public void _0024dXd(int _1, List<BagItem> _1, int _1)
	{
		HomeTravelCharacterInfo characterInfo = _0024zAe<ITravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel).GetCharacterInfo(_1);
		m_compCharacter._0024qud(_1, characterInfo.DailyMission, _1, out var _);
		_0024cYB(_1, _1);
		_0024TyB(_1, characterInfo.DailyMission);
	}
}
