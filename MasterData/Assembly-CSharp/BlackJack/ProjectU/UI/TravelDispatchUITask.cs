using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.UI;

public class TravelDispatchUITask(string _1) : UITask(typeof(TravelDispatchUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TravelDispatchUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeDispatchUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TravelDispatchUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelDispatchUIController"),
			m_ctrlName = "TravelDispatchUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "TravelDispatchUILayer",
			m_attachPath = "./WayPointGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelDispatchDetailUIController"),
			m_ctrlName = "TravelDispatchDetailUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "TravelDispatchUILayer",
			m_attachPath = "./UnderGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelDispatchHeroSelectUIController"),
			m_ctrlName = "TravelDispatchHeroSelectUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "TravelDispatchUILayer",
			m_attachPath = "./Dish",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelDispatchFoodSelectUIController"),
			m_ctrlName = "TravelDispatchFoodSelectUIController"
		}
	};

	public TravelDispatchUIController m_uiCtrl;

	public TravelDispatchDetailUIController m_detailUICtrl;

	public TravelDispatchHeroSelectUIController m_heroSelectUICtrl;

	public TravelDispatchFoodSelectUIController m_foodSelectUICtrl;

	public TravelDispatchUIParam m_data;

	public TravelHomeBuilding m_travelBuilding;

	public const int MaxHeroSlotCount = 3;

	public Dictionary<int, int> m_allSelected = new Dictionary<int, int>();

	public List<int> m_allFoods = new List<int>();

	public int[] currencyItemIds;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(TravelDispatchUIParam _1)
	{
		if (_1 == null || _1.WayPoint == null)
		{
			return false;
		}
		string name = typeof(TravelDispatchUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is TravelDispatchUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1)
	{
		Debug.Log($"[TravelDispatchUITask] {_1}");
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[TravelDispatchUITask] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[TravelDispatchUITask] {_1}");
	}

	public static void LogException(Exception _1, string _1 = "")
	{
		Debug.LogError($"[TravelDispatchUITask] {_1}{_1.Message}");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as TravelDispatchUIController;
		InitCurrencyCards();
		m_detailUICtrl = m_uiCtrlArray[1] as TravelDispatchDetailUIController;
		if ((bool)m_detailUICtrl)
		{
			m_detailUICtrl.Init(m_uiCtrl);
			m_detailUICtrl.SetButtonClickListener("m_btnClose", OnCloseButtonClick);
			m_detailUICtrl.SetButtonClickListener("m_btnOpenSecondPage", OnOpenPageIIClick);
			m_detailUICtrl.SetButtonClickListener("m_btnGo", OnGoButtonClick);
			m_detailUICtrl.EventOnHeroSlotItemClicked += OnHeroSlotItemClicked;
		}
		m_heroSelectUICtrl = m_uiCtrlArray[2] as TravelDispatchHeroSelectUIController;
		if ((bool)m_heroSelectUICtrl)
		{
			m_heroSelectUICtrl.EventOnHeroCardSelect += OnHeroCardSelect;
			m_heroSelectUICtrl.InitData(m_data.CityVO, m_travelBuilding, GetAllSelectedHeroIds);
		}
		m_foodSelectUICtrl = m_uiCtrlArray[3] as TravelDispatchFoodSelectUIController;
		if ((bool)m_foodSelectUICtrl)
		{
			m_foodSelectUICtrl.EventOnFoodCardClicked += OnFoodCardClicked;
			m_foodSelectUICtrl.EventOnFoodTinyFakeCardClicked += OnFakeFoodTinyCardClicked;
		}
		if (currencyItemIds != null)
		{
			int[] array = currencyItemIds;
			foreach (int num in array)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
				m_playerContext.GamePlayer._0024kOd(OnEventGetBagItemHomeMaterial, configDataItemInfo.ItemType, num);
			}
		}
		m_playerContext.GamePlayer._0024wOd(OnEventHomeTravelComplete);
		Singleton<EventManager>.Instance._0024qNb(EventID.HomeTravel_RefreshCityMap, OnEventRefreshCityMap);
	}

	protected override void ClearAllContextAndRes()
	{
		if ((bool)m_detailUICtrl)
		{
			m_detailUICtrl.EventOnHeroSlotItemClicked -= OnHeroSlotItemClicked;
		}
		if ((bool)m_heroSelectUICtrl)
		{
			m_heroSelectUICtrl.EventOnHeroCardSelect -= OnHeroCardSelect;
			m_heroSelectUICtrl.CleanUp();
		}
		if ((bool)m_foodSelectUICtrl)
		{
			m_foodSelectUICtrl.EventOnFoodCardClicked -= OnFoodCardClicked;
			m_foodSelectUICtrl.EventOnFoodTinyFakeCardClicked -= OnFakeFoodTinyCardClicked;
		}
		m_allSelected.Clear();
		m_allFoods.Clear();
		if (currencyItemIds != null)
		{
			int[] array = currencyItemIds;
			foreach (int num in array)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
				m_playerContext.GamePlayer._0024KOd(OnEventGetBagItemHomeMaterial, configDataItemInfo.ItemType, num);
			}
		}
		m_playerContext.GamePlayer._0024WOd(OnEventHomeTravelComplete);
		Singleton<EventManager>.Instance._0024SNb(EventID.HomeTravel_RefreshCityMap, OnEventRefreshCityMap);
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			ShowDetail();
		}
	}

	protected override void PostUpdateView()
	{
	}

	public void LoadAndApplyTravelSnapshot(int _1)
	{
		TravelSnapshot travelSnapshot = Singleton<TravelLocalSaveManager>.Instance.GetTravelSnapshot(_1);
		if (travelSnapshot == null)
		{
			Log("LoadAndApplyTravelSnapshot: none travelSnapshot");
			return;
		}
		Log("LoadAndApplyTravelSnapshot");
		ApplyTravelSnapshotChars(_1, travelSnapshot.Chars);
		ApplyTravelSnapshotFoods(_1, travelSnapshot.Foods);
	}

	private void ApplyTravelSnapshotChars(int _1, int[] _1)
	{
		if (_1.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < _1.Length; i++)
		{
			int num = _1[i];
			if (num != -1)
			{
				if (m_playerContext.GamePlayer._0024omD(num) == null)
				{
					_1[i] = -1;
				}
				if (m_travelBuilding.IsCharacterInTravel(num))
				{
					_1[i] = -1;
				}
			}
		}
		int num2 = _1.Count((int num9) => num9 != -1);
		int num3 = m_playerContext.GamePlayer._0024MBe(_1);
		if (num2 > num3)
		{
			int num4 = num2 - num3;
			int num5 = _1.Length - 1;
			while (num5 >= 0 && num4 > 0)
			{
				if (_1[num5] != -1)
				{
					_1[num5] = -1;
					num4--;
				}
				num5--;
			}
			num2 = _1.Count((int num9) => num9 != -1);
		}
		int currTravelCharacterCount = m_travelBuilding.GetCurrTravelCharacterCount();
		int num6 = m_playerContext.GamePlayer._0024lBe();
		if (currTravelCharacterCount + num2 > num6)
		{
			int num7 = currTravelCharacterCount + num2 - num6;
			int num8 = _1.Length - 1;
			while (num8 >= 0 && num7 > 0)
			{
				if (_1[num8] != -1)
				{
					_1[num8] = -1;
					num7--;
				}
				num8--;
			}
			num2 = _1.Count((int num9) => num9 != -1);
		}
		if (num2 == 0)
		{
			LogWarning("ApplyTravelSnapshotChars: No available chars after check");
		}
		m_allSelected = ConvertHeroIdsWithEmptySlotToDict(_1);
	}

	private void ApplyTravelSnapshotFoods(int _1, int[] _1)
	{
		if (_1.IsNullOrEmpty())
		{
			return;
		}
		List<ConfigDataHomeTravelFoodFixInfo> foodCfgsToShow = TravelUIUtility.GetFoodCfgsToShow();
		for (int i = 0; i < _1.Length; i++)
		{
			int foodId = _1[i];
			if (foodId != -1 && !foodCfgsToShow.Exists((ConfigDataHomeTravelFoodFixInfo configDataHomeTravelFoodFixInfo) => configDataHomeTravelFoodFixInfo.ID == foodId))
			{
				_1[i] = -1;
			}
		}
		for (int num = 0; num < _1.Length; num++)
		{
			if (m_allFoods.IsIndexValid(num))
			{
				m_allFoods.set_Item(num, _1[num]);
			}
		}
		CheckFoodSlotsMatched();
		List<int> list = null;
		Dictionary<int, int> dictionary = null;
		for (int num2 = 0; num2 < m_allFoods.Count; num2++)
		{
			int num3 = m_allFoods.get_Item(num2);
			if (num3 == -1)
			{
				continue;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, int>(3);
			}
			if (dictionary.ContainsKey(num3))
			{
				dictionary.get_Item(num3)++;
			}
			else
			{
				dictionary.Add(num3, 1);
			}
			ItemInfo itemInfo = new ItemInfo
			{
				ItemType = ItemType.ItemType_HomeFood,
				ItemId = num3,
				Count = dictionary.get_Item(num3)
			};
			if (!m_playerContext.GamePlayer._0024thD(itemInfo))
			{
				if (list == null)
				{
					list = new List<int>(3);
				}
				list.Add(num3);
				m_allFoods.set_Item(num2, -1);
			}
		}
		if (!list.IsNullOrEmpty())
		{
			TravelUIUtility.ShowMultiFoodNotEnoughTips(list);
		}
		if (Enumerable.Count(m_allFoods, (int num4) => num4 != -1) == 0)
		{
			LogWarning("ApplyTravelSnapshotFoods: No available foods after check");
		}
	}

	public void OnCloseButtonClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnOpenPageIIClick(UIControllerBase _1)
	{
		m_allSelected.Clear();
		m_allFoods.Clear();
		for (int i = 0; i < TravelUIUtility.GetFoodSlotMaxCount(); i++)
		{
			m_allFoods.Add(-1);
		}
		LoadAndApplyTravelSnapshot(m_data.CityVO.ID);
		m_detailUICtrl.SetDetailPageState(TravelDispatchDetailUIController.DetailPageState.ShowSecond);
		m_detailUICtrl.SetDetailFirstPageState(TravelDispatchDetailUIController.DetailFirstPageState.Choose);
		m_detailUICtrl.AdjustDetailPanelPosForHeroSelection(m_data.ViewSetting);
		m_heroSelectUICtrl.SetSelectHeroPanelActive(true, true);
		RefreshDetailPageII();
	}

	public void OnGoButtonClick(UIControllerBase _1)
	{
		if (TravelUITask.CheckOpen(_1: true) && IsAllSelectedValid(_1: true))
		{
			List<int> allSelectedHeroIds = GetAllSelectedHeroIds();
			List<int> allSelectedFoodIds = GetAllSelectedFoodIds();
			List<int> allSelectedHeroIdsWithEmptySlot = GetAllSelectedHeroIdsWithEmptySlot();
			List<int> allSelectedFoodIdsWithEmptySlot = GetAllSelectedFoodIdsWithEmptySlot();
			int iD = m_data.CityVO.ID;
			m_playerContext.GamePlayer._0024gBe(iD, allSelectedHeroIds, allSelectedFoodIds, out var _2);
			Debug.Log("OnGoButtonClick CanStartTravel is " + _2);
			if (_2 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
			HomeTravelStartNetTask homeTravelStartNetTask = new HomeTravelStartNetTask(iD, allSelectedHeroIds, allSelectedFoodIds, allSelectedHeroIdsWithEmptySlot, allSelectedFoodIdsWithEmptySlot);
			homeTravelStartNetTask.EventOnStop += OnHomeTravelStartResp;
			homeTravelStartNetTask.Start();
		}
	}

	public void OnHeroCardSelect(UIControllerBase _1)
	{
		TravelDispatchHeroCard travelDispatchHeroCard = _1 as TravelDispatchHeroCard;
		int num = -1;
		foreach (KeyValuePair<int, int> item in m_allSelected)
		{
			if (item.Value == travelDispatchHeroCard.CharId)
			{
				num = item.Key;
				break;
			}
		}
		if (num != -1)
		{
			m_allSelected.Remove(num);
		}
		else
		{
			int num2 = m_playerContext.GamePlayer._0024MBe(m_data.CityVO.ID);
			if (num2 > 3 || num2 <= 0)
			{
				LogWarning($"Only {3} slots in TravelDispatchDetailUIController, but config max limit is {num2}");
			}
			if (m_allSelected.Keys.Count >= num2)
			{
				TravelUIUtility.ShowTip1(num2);
				return;
			}
			if (m_travelBuilding.IsCharacterInTravel(travelDispatchHeroCard.CharId))
			{
				CommonUtility.ShowErrorCodeStringInfo(10843);
				return;
			}
			List<int> allSelectedHeroIds = GetAllSelectedHeroIds();
			allSelectedHeroIds.Add(travelDispatchHeroCard.CharId);
			List<int> allSelectedFoodIds = GetAllSelectedFoodIds();
			int _2 = 0;
			m_playerContext.GamePlayer._0024gBe(m_data.CityVO.ID, allSelectedHeroIds, allSelectedFoodIds, out _2);
			if (_2 == 10851)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				if (!m_allSelected.ContainsKey(i))
				{
					m_allSelected.set_Item(i, travelDispatchHeroCard.CharId);
					break;
				}
			}
		}
		travelDispatchHeroCard.ToggleSelect();
		RefreshDetailPageII();
	}

	public void OnHeroSlotItemClicked(int _1)
	{
		if (RemoveSelectedCard(_1))
		{
			m_detailUICtrl.HideSelectedHeroItem(_1);
		}
		RefreshDetailPageII();
	}

	public void OnFoodCardClicked(TravelDispatchFoodCard _1)
	{
		if (_1.m_foodCount <= 0)
		{
			return;
		}
		int foodSlotCountByLevel = TravelUIUtility.GetFoodSlotCountByLevel(GetAllSelectedHeroLevelSum());
		for (int i = 0; i < foodSlotCountByLevel; i++)
		{
			if (!m_allFoods.IsIndexValid(i))
			{
				LogError("m_allFoods index invalid at " + i);
			}
			else if (m_allFoods.get_Item(i) == -1 && _1.ModifyFoodCount(-1))
			{
				m_allFoods.set_Item(i, _1.m_foodId);
				RefreshDetailPageII();
				break;
			}
		}
	}

	public void OnFoodTinyCardClicked(TravelDispatchFoodTinyCard _1)
	{
		switch (_1.m_state)
		{
		case TravelDispatchFoodTinyCard.State.add:
			m_foodSelectUICtrl.Show(m_detailUICtrl.m_detailPanel.transform.position.y);
			break;
		case TravelDispatchFoodTinyCard.State.dish:
			if (m_allFoods.IsIndexValid(_1.m_slot) && m_allFoods.get_Item(_1.m_slot) != -1)
			{
				m_allFoods.set_Item(_1.m_slot, -1);
				_1.SetState(TravelDispatchFoodTinyCard.State.add);
				RefreshDetailPageII();
			}
			break;
		case TravelDispatchFoodTinyCard.State.Lock:
			break;
		}
	}

	public void OnFakeFoodTinyCardClicked(TravelDispatchFoodTinyFakeCard _1)
	{
		int slot = _1.m_slot;
		if (!m_allFoods.IsIndexValid(slot))
		{
			return;
		}
		if (m_allFoods.get_Item(slot) == -1)
		{
			m_foodSelectUICtrl.Hide();
			return;
		}
		int num = m_allFoods.get_Item(slot);
		m_allFoods.set_Item(slot, -1);
		TravelDispatchFoodCard travelDispatchFoodCard = m_foodSelectUICtrl.FindCardById(num);
		if (travelDispatchFoodCard != null)
		{
			travelDispatchFoodCard.ModifyFoodCount(1);
		}
		RefreshDetailPageII();
	}

	public void OnCurrencyCardClicked(TravelCurrencyCard _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, _1, _1.gameObject);
	}

	public void OnEventGetBagItemHomeMaterial(BagItem _1)
	{
		m_uiCtrl.RefreshCurrencyCard(_1.m_itemId);
	}

	public void OnEventRefreshCityMap()
	{
		if (State == TaskState.Running)
		{
			Log("※ OnEventRefreshCityMap");
			ShowDetailBusinessesData();
		}
	}

	public void OnEventHomeTravelComplete(int _1)
	{
		if (_1 == m_data.CityVO.ID)
		{
			Log("※ OnEventHomeTravelComplete! cityId " + _1);
			Quit();
		}
	}

	public void OnHomeTravelStartResp(Task _1)
	{
		if (_1 is HomeTravelStartNetTask { IsNetworkError: false } homeTravelStartNetTask)
		{
			int cityId = m_data.CityVO.ID;
			int result = homeTravelStartNetTask.Result;
			if (result == 0)
			{
				TravelSnapshot travelSnapshot = new TravelSnapshot(cityId, homeTravelStartNetTask.CharacterRawIds, homeTravelStartNetTask.FoodRawIds);
				Singleton<TravelLocalSaveManager>.Instance.SaveTravelSnapshot(travelSnapshot);
				Singleton<TimerManager>.Instance.Start(0.1f, () =>
				{
					Singleton<EventManager>.Instance._0024VNb(EventID.HomeTravel_RefreshCityMapByCityId, cityId);
				});
				RefreshCurrencyCards();
				Quit();
				if (m_data.FromUI == "TravelEndUITask")
				{
					TravelEndUITask travelEndUITask = UIUtility.FindUITaskWithType<TravelEndUITask>();
					if (travelEndUITask != null && travelEndUITask.State == TaskState.Running)
					{
						travelEndUITask.Quit();
					}
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(result);
			}
		}
		else
		{
			Log("HomeTravelStartNetTask IsNetworkError!");
		}
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		Log("OnReconnect");
		if (currencyItemIds != null)
		{
			int[] array = currencyItemIds;
			foreach (int num in array)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
				m_playerContext.GamePlayer._0024KOd(OnEventGetBagItemHomeMaterial, configDataItemInfo.ItemType, num);
				m_playerContext.GamePlayer._0024kOd(OnEventGetBagItemHomeMaterial, configDataItemInfo.ItemType, num);
			}
		}
		m_playerContext.GamePlayer._0024WOd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024wOd(OnEventHomeTravelComplete);
	}

	private void InitData(UIIntentCustom _1)
	{
		m_data = _1.GetClassParam<TravelDispatchUIParam>("data");
		m_travelBuilding = m_playerContext.GamePlayer._0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		m_allSelected.Clear();
		m_allFoods.Clear();
	}

	public void Quit()
	{
		m_detailUICtrl.HideDetail(Stop);
		m_heroSelectUICtrl.SetSelectHeroPanelActive(false, true);
	}

	public void InitCurrencyCards()
	{
		int iD = m_data.CityVO.ID;
		HomeTravelCityInfo cityInfo = m_travelBuilding.GetCityInfo(iD);
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(iD, cityInfo.Level);
		if (homeTravelCityLevelConf != null && homeTravelCityLevelConf.Product.IsIndexValid(0))
		{
			int itemId = homeTravelCityLevelConf.Product.get_Item(0).ItemId;
			currencyItemIds = new int[2] { 402081001, itemId };
		}
		else
		{
			currencyItemIds = new int[1] { 402081001 };
		}
		m_uiCtrl.InitCurrencyCards(currencyItemIds, OnCurrencyCardClicked);
	}

	public void RefreshCurrencyCards()
	{
		if (currencyItemIds != null)
		{
			int[] array = currencyItemIds;
			foreach (int num in array)
			{
				m_uiCtrl.RefreshCurrencyCard(num);
			}
		}
	}

	public void ShowDetail()
	{
		ConfigDataHomeTravelCityInfo cityVO = m_data.CityVO;
		m_detailUICtrl.ShowDetailPageI(cityVO, m_travelBuilding, m_data.FocusTarget, GetMainLayer().LayerCamera, m_data.ViewSetting);
		m_detailUICtrl.InitDetailPageII();
		SetDetailFirstPageState();
		ShowDetailBusinessesData();
		CheckAutoEnterPageII();
	}

	public void CheckAutoEnterPageII()
	{
		if (m_data.EnterPage == 2 && m_data.CityVO.IsCityUnlock() && m_travelBuilding.GetTravelInfo(m_data.CityVO.ID) == null)
		{
			Singleton<TimerManager>.Instance.Start(0.1f, () =>
			{
				OnOpenPageIIClick(m_detailUICtrl);
			});
		}
	}

	public void SetDetailFirstPageState()
	{
		ConfigDataHomeTravelCityInfo cityVO = m_data.CityVO;
		int iD = cityVO.ID;
		if (cityVO.IsCityUnlock())
		{
			HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(iD);
			if (travelInfo == null)
			{
				m_detailUICtrl.SetDetailFirstPageState(TravelDispatchDetailUIController.DetailFirstPageState.Goto);
				return;
			}
			m_detailUICtrl.SetDetailFirstPageState(TravelDispatchDetailUIController.DetailFirstPageState.Traveling);
			m_detailUICtrl.ShowCurrentTravelingHeroIcon(travelInfo.CharacterIds.get_Item(0));
		}
		else
		{
			m_detailUICtrl.SetDetailFirstPageState(TravelDispatchDetailUIController.DetailFirstPageState.Lock);
		}
	}

	public void ShowDetailBusinessesData()
	{
		ConfigDataHomeTravelCityInfo cityVO = m_data.CityVO;
		int iD = cityVO.ID;
		HomeTravelCityInfo cityInfo = m_travelBuilding.GetCityInfo(iD);
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(iD, cityInfo.Level);
		int  = 0;
		string _2 = string.Empty;
		TravelUIUtility.GetSpecialtyHourRateAndIcon(iD, cityInfo.Level, out , out _2);
		TravelUIUtility.SetSpecialtyHourRateTextAndIcon(m_detailUICtrl.m_txtCitySpecialtySpeed, , m_detailUICtrl.m_imgCitySpecialtyIcon, _2);
		if (cityVO.IsCityUnlock())
		{
			m_detailUICtrl.SetCityLevelView(cityInfo.Level);
			if (m_travelBuilding.IsCityLevelMax(iD))
			{
				m_detailUICtrl.SetCityExpViewAsMaxLevel();
			}
			else
			{
				m_detailUICtrl.SetCityExpView(cityInfo.Exp, homeTravelCityLevelConf?.NextLevelNeedExp ?? 0);
			}
			m_detailUICtrl.SetCityEventView(TravelUIUtility.GetTodayCityDailyEventVO(cityVO.ID));
		}
		else
		{
			m_detailUICtrl.m_txtCitySpecialtySpeed.SetTextSafely("? ? ? /" + ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Hour));
		}
		List<BagItem> _3 = null;
		if (homeTravelCityLevelConf != null)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(homeTravelCityLevelConf.Preview, out _3);
		}
		else
		{
			_3 = new List<BagItem>();
		}
		m_detailUICtrl.ShowPreviewItems(_3);
		RefreshCurrencyCards();
	}

	public void RefreshDetailPageII()
	{
		int iD = m_data.CityVO.ID;
		int level = m_travelBuilding.GetCityInfo(iD).Level;
		CheckFoodSlotsMatched();
		List<int> allSelectedFoodIds = GetAllSelectedFoodIds();
		Log("travel foods: " + JsonConvert.SerializeObject(m_allFoods));
		List<int> allSelectedHeroIdsWithEmptySlot = GetAllSelectedHeroIdsWithEmptySlot();
		Log("travel heros: " + JsonConvert.SerializeObject(allSelectedHeroIdsWithEmptySlot));
		int num = m_playerContext.GamePlayer._0024kBe(allSelectedHeroIdsWithEmptySlot, allSelectedFoodIds);
		m_detailUICtrl.SetTravelTimeText(num);
		int num2 = 0;
		int num3 = 0;
		string text = string.Empty;
		int num4 = 0;
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(iD, level);
		if (homeTravelCityLevelConf != null)
		{
			num3 = homeTravelCityLevelConf.ProductIntervalTime;
			if (homeTravelCityLevelConf.Product.IsIndexValid(0))
			{
				ItemInfo itemInfo = homeTravelCityLevelConf.Product.get_Item(0);
				num2 = itemInfo.Count;
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
				if (configDataItemInfo != null)
				{
					text = configDataItemInfo.ItemIcon;
				}
			}
		}
		double num5 = m_playerContext.GamePlayer._0024mBe(iD, allSelectedHeroIdsWithEmptySlot, allSelectedFoodIds);
		num4 = TravelUIUtility.CalcSpecialtyHourRateByIntervalTimeAndFixValue(num3, num2, num5);
		TravelUIUtility.SetSpecialtyHourRateTextAndIcon(m_detailUICtrl.m_txtSpecialtySpeed, num4, m_detailUICtrl.m_imgSpecialtySpeed, text);
		ItemInfo cityConsumeFood = TravelUIUtility.GetCityConsumeFood(iD, level);
		m_detailUICtrl.SetConsumeIcon(cityConsumeFood);
		List<ItemInfo> list = m_playerContext.GamePlayer._0024KBe(iD, num, allSelectedHeroIdsWithEmptySlot);
		int num6 = ((!list.IsNullOrEmpty()) ? list.get_Item(0).Count : 0);
		int num7 = ((cityConsumeFood != null) ? m_playerContext.GamePlayer._0024Qtd(cityConsumeFood.ItemId, cityConsumeFood.ItemType) : 0);
		m_detailUICtrl.SetConsumeText(num6, num7);
		m_detailUICtrl.ShowSelectedHeroItems(m_allSelected);
		m_detailUICtrl.RefreshSelectedHeroLeaderTags(m_allSelected);
		RefreshFoodSlots();
	}

	private void CheckFoodSlotsMatched()
	{
		int foodSlotCountByLevel = TravelUIUtility.GetFoodSlotCountByLevel(GetAllSelectedHeroLevelSum());
		Log("travel foods available slot count: " + foodSlotCountByLevel);
		for (int i = 0; i < m_allFoods.Count; i++)
		{
			if (i >= foodSlotCountByLevel)
			{
				m_allFoods.set_Item(i, -1);
			}
		}
		int num = TravelUIUtility.GetFoodSlotMaxCount() - m_allFoods.Count;
		if (num > 0)
		{
			for (int j = 0; j < num; j++)
			{
				m_allFoods.Add(-1);
			}
		}
	}

	public void RefreshFoodSlots()
	{
		int foodSlotCountByLevel = TravelUIUtility.GetFoodSlotCountByLevel(GetAllSelectedHeroLevelSum());
		for (int i = 0; i < m_detailUICtrl.m_detailFoodSlotItems.Count; i++)
		{
			TravelDispatchFoodTinyCard travelDispatchFoodTinyCard = m_detailUICtrl.m_detailFoodSlotItems.get_Item(i);
			if (i < foodSlotCountByLevel)
			{
				int num = (m_allFoods.IsIndexValid(i) ? m_allFoods.get_Item(i) : (-1));
				if (num == -1)
				{
					travelDispatchFoodTinyCard.SetState(TravelDispatchFoodTinyCard.State.add);
				}
				else
				{
					travelDispatchFoodTinyCard.SetState(TravelDispatchFoodTinyCard.State.dish);
					travelDispatchFoodTinyCard.SetFoodInfo(ConfigDataLoader.Instance.GetConfigDataItemInfo(num));
				}
			}
			else
			{
				travelDispatchFoodTinyCard.SetState(TravelDispatchFoodTinyCard.State.Lock);
			}
			travelDispatchFoodTinyCard.m_slot = i;
			travelDispatchFoodTinyCard.SetCardClickListener((UIControllerBase uIControllerBase) =>
			{
				OnFoodTinyCardClicked(uIControllerBase as TravelDispatchFoodTinyCard);
			});
			travelDispatchFoodTinyCard.SetActive(_1: true);
		}
	}

	public bool RemoveSelectedCard(int _1)
	{
		if (m_allSelected.ContainsKey(_1))
		{
			int num = m_allSelected.get_Item(_1);
			m_allSelected.Remove(_1);
			TravelDispatchHeroCard travelDispatchHeroCard = m_heroSelectUICtrl.FindHeroCard(num);
			if (travelDispatchHeroCard != null)
			{
				travelDispatchHeroCard.SetCardState(TravelDispatchHeroCard.CardState.Unselect, _1: true);
			}
			return true;
		}
		return false;
	}

	public bool IsAllSelectedValid(bool _1)
	{
		if (m_allSelected.Count == 0)
		{
			if (_1)
			{
				TravelUIUtility.ShowTip2();
			}
			return false;
		}
		if (!m_allSelected.ContainsKey(0))
		{
			if (_1)
			{
				TravelUIUtility.ShowTip3();
			}
			return false;
		}
		return true;
	}

	public static List<int> GetAllSelectedHeroIds(List<int> _1)
	{
		return _1.FindAll((int num) => num != -1);
	}

	public static List<int> GetAllSelectedHeroIds(Dictionary<int, int> _1)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 3; i++)
		{
			if (_1.ContainsKey(i))
			{
				list.Add(_1.get_Item(i));
			}
		}
		return list;
	}

	public List<int> GetAllSelectedHeroIds()
	{
		return GetAllSelectedHeroIds(m_allSelected);
	}

	public static List<int> GetAllSelectedHeroIdsWithEmptySlot(Dictionary<int, int> _1)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 3; i++)
		{
			if (_1.ContainsKey(i))
			{
				list.Add(_1.get_Item(i));
			}
			else
			{
				list.Add(-1);
			}
		}
		return list;
	}

	public List<int> GetAllSelectedHeroIdsWithEmptySlot()
	{
		return GetAllSelectedHeroIdsWithEmptySlot(m_allSelected);
	}

	public static Dictionary<int, int> ConvertHeroIdsWithEmptySlotToDict(int[] _1)
	{
		if (_1.IsNullOrEmpty())
		{
			return new Dictionary<int, int>(0);
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>(_1.Length);
		for (int i = 0; i < _1.Length; i++)
		{
			int num = _1[i];
			if (num != -1)
			{
				dictionary.set_Item(i, num);
			}
		}
		return dictionary;
	}

	public int GetAllSelectedHeroLevelSum()
	{
		int num = 0;
		for (int i = 0; i < 3; i++)
		{
			if (m_allSelected.ContainsKey(i))
			{
				int num2 = m_allSelected.get_Item(i);
				HomeTravelCharacterInfo characterInfo = m_travelBuilding.GetCharacterInfo(num2);
				if (characterInfo != null)
				{
					num += characterInfo.Level;
				}
			}
		}
		return num;
	}

	public static List<int> GetAllSelectedFoodIds(List<int> _1)
	{
		return _1.FindAll((int num) => num != -1);
	}

	public List<int> GetAllSelectedFoodIds()
	{
		return GetAllSelectedFoodIds(m_allFoods);
	}

	public List<int> GetAllSelectedFoodIdsWithEmptySlot()
	{
		return m_allFoods;
	}
}
