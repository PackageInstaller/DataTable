using System;
using System.Collections;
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
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelUITask(string _1) : UITask(typeof(TravelUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TravelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeTravelMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TravelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelUIController"),
			m_ctrlName = "TravelUIController"
		}
	};

	public TravelUIController m_uiCtrl;

	public TravelHomeBuilding m_travelBuilding;

	private int m_timerId = -1;

	private readonly float m_timerIntervel = 5f;

	private DateTime m_nextDailyRefreshDt;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(UIIntent _1, Action _1 = null)
	{
		string name = typeof(TravelUITask).Name;
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is TravelUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static bool CheckOpen(bool _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Travel, _1))
		{
			Log("CheckFunctionGMTClose 'Travel' is close");
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeTravel, _1))
		{
			Log("CheckFunctionOpen 'Travel' is not open");
			return false;
		}
		return true;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[TravelUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[TravelUITask] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[TravelUITask] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[TravelUITask] {_1}");
	}

	public static void LogException(Exception _1, string _1 = "")
	{
		Debug.LogError($"[TravelUITask] {_1}{_1.Message}");
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1);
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

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		m_assets.Add(ConstDefine.m_homeTravelCarriageSpine);
		return m_assets;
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
		m_uiCtrl = m_uiCtrlArray[0] as TravelUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnExplain", OnExplainButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnTravelBook", OnTravelBookButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnHistory", OnHistoryButtonClick);
			m_uiCtrl.m_currencyFood.SetRootBtnClickListener(OnFoodButtonClick);
			m_uiCtrl.m_homeWayPointView.SetRewardButtonClickListener(OnHomeRewardButtonClick);
		}
		m_playerContext.GamePlayer._0024wOd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024kOd(OnEventGetBagItemHomeMaterial, ItemType.ItemType_HomeMaterial, 402081001);
		Singleton<EventManager>.Instance._0024qNb(EventID.HomeTravel_RefreshRedPoint, RefreshRedPoint);
		Singleton<EventManager>.Instance._0024qNb(EventID.HomeTravel_RefreshCityMap, OnEventRefreshCityMap);
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.HomeTravel_RefreshCityMapByCityId, OnEventRefreshCityMapByCityId);
		Singleton<EventManager>.Instance._0024qNb(EventID.HomeTravel_AutoCompleteNext, OnEventAutoCompleteNext);
		m_nextDailyRefreshDt = m_playerContext.GamePlayer._0024XID();
		m_timerId = Singleton<TimerManager>.Instance.Start(m_timerIntervel, OnTimer);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_playerContext.GamePlayer._0024WOd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024KOd(OnEventGetBagItemHomeMaterial, ItemType.ItemType_HomeMaterial, 402081001);
		Singleton<EventManager>.Instance._0024SNb(EventID.HomeTravel_RefreshRedPoint, RefreshRedPoint);
		Singleton<EventManager>.Instance._0024SNb(EventID.HomeTravel_RefreshCityMap, OnEventRefreshCityMap);
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.HomeTravel_RefreshCityMapByCityId, OnEventRefreshCityMapByCityId);
		Singleton<EventManager>.Instance._0024SNb(EventID.HomeTravel_AutoCompleteNext, OnEventAutoCompleteNext);
		Singleton<TimerManager>.Instance.Stop(m_timerId);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshViews();
	}

	protected override void PostUpdateView()
	{
	}

	public void OnCloseButtonClick(UIControllerBase _1)
	{
		UIProcess uIProcess = m_uiCtrl.CreateUIProcess(_1: false);
		if (uIProcess == null)
		{
			Stop();
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(uIProcess, _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void OnExplainButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeTravel);
	}

	public void OnTravelBookButtonClick(UIControllerBase _1)
	{
		TravelBookUITask.StartTask();
	}

	public void OnHistoryButtonClick(UIControllerBase _1)
	{
		if (m_travelBuilding.GetTravelHistoryInfos().Count() > 0)
		{
			TravelHistoryUITask.StartTask();
		}
		else
		{
			TravelUIUtility.ShowTip4();
		}
	}

	public void OnFoodButtonClick(UIControllerBase _1)
	{
		int num = 402081001;
		ItemType itemType = ItemType.ItemType_HomeMaterial;
		CommonUITask.Instance.ShowItemDescView(itemType, num, m_uiCtrl.m_currencyFoodRoot);
	}

	public void OnHomeRewardButtonClick(UIControllerBase _1)
	{
		AutoCompleteTravel(_1: true);
	}

	public void OnCityWayPointClick(UIControllerBase _1)
	{
		TravelWayPointView travelWayPointView = _1 as TravelWayPointView;
		int iD = travelWayPointView.m_cityInfo.ID;
		if (m_playerContext.GamePlayer._0024GBe(iD, out var _))
		{
			CompleteTravel(iD, false, true);
		}
		else
		{
			TravelDispatchUITask.StartTask(new TravelDispatchUIParam(travelWayPointView, "TravelUITask"));
		}
	}

	public void OnEventRefreshCityMap()
	{
		Log("※ OnEventRefreshCityMap");
		RefreshViews();
	}

	public void OnEventRefreshCityMapByCityId(int _1)
	{
		Log("※ OnEventRefreshCityMapByCityId " + _1);
		RefreshViews(_1);
	}

	public void OnEventAutoCompleteNext()
	{
		Log("※ OnEventAutoCompleteNext");
		AutoCompleteTravel(_1: false);
	}

	public void OnEventHomeTravelComplete(int _1)
	{
		Log(string.Format("※ OnEventHomeTravelComplete! cityId {0}, realtimeSinceStartup {1}, curDt {2}", _1, Time.realtimeSinceStartup, m_playerContext.GamePlayer._0024NTd().ToString("yyyy-MM-dd HH:mm:ss:ms")));
		m_uiCtrl.StartCoroutine(WaitClientTravelComplete(_1));
	}

	public IEnumerator WaitClientTravelComplete(int _1)
	{
		bool flag = m_playerContext.GamePlayer._0024GBe(_1, out var _2);
		while (!flag)
		{
			yield return new WaitForSecondsRealtime(0.1f);
			flag = m_playerContext.GamePlayer._0024GBe(_1, out _2);
		}
		RefreshViews(_1);
	}

	public void OnEventGetBagItemHomeMaterial(BagItem _1)
	{
		RefreshItemMaterial();
		RefreshWayPointViews();
	}

	public void OnCompleteTravelNetResp(Task _1, int _1, bool _1)
	{
		if (_1 is HomeTravelCompleteNetTask { IsNetworkError: false, Result: var result } homeTravelCompleteNetTask)
		{
			if (result == 0)
			{
				HomeTravelHistoryInfo respHistoryInfo = homeTravelCompleteNetTask.RespHistoryInfo;
				if (respHistoryInfo != null)
				{
					TravelEndUITask.StartTask(new TravelEndUIParam
					{
						HistoryInfo = respHistoryInfo,
						AutoCompleteNext = _1
					});
					Singleton<EventManager>.Instance._0024VNb(EventID.HomeTravel_RefreshCityMapByCityId, _1);
				}
			}
			else if (!_1 || result != 10846)
			{
				CommonUtility.ShowErrorCodeStringInfo(result);
			}
		}
		else
		{
			Log("HomeTravelCompleteNetTask IsNetworkError!");
		}
	}

	public void OnTimer()
	{
		if (m_playerContext.GamePlayer._0024NTd() > m_nextDailyRefreshDt)
		{
			m_nextDailyRefreshDt = m_playerContext.GamePlayer._0024XID();
			Singleton<EventManager>.Instance._0024vNb(EventID.HomeTravel_RefreshCityMap);
		}
		m_timerId = Singleton<TimerManager>.Instance.Start(m_timerIntervel, OnTimer);
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		Log("OnReconnect");
		m_playerContext.GamePlayer._0024WOd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024wOd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024KOd(OnEventGetBagItemHomeMaterial, ItemType.ItemType_HomeMaterial, 402081001);
		m_playerContext.GamePlayer._0024kOd(OnEventGetBagItemHomeMaterial, ItemType.ItemType_HomeMaterial, 402081001);
	}

	public void InitData(UIIntent _1)
	{
		m_travelBuilding = m_playerContext.GamePlayer._0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
	}

	public bool CheckCompleteTravelMaterialOverflow(int _1, out int _1)
	{
		_1 = -1;
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(_1);
		if (travelInfo == null)
		{
			return false;
		}
		DateTime dateTime = m_playerContext.GamePlayer._0024NTd();
		ItemInfo itemInfo = m_playerContext.GamePlayer._0024LBe(_1: true, travelInfo, dateTime).Find((ItemInfo itemInfo2) => itemInfo2.ItemType == ItemType.ItemType_HomeMaterial);
		if (itemInfo == null)
		{
			return false;
		}
		_1 = itemInfo.ItemId;
		int count = itemInfo.Count;
		bool result = m_playerContext.GamePlayer._0024gHD(itemInfo.ItemType, _1, count, out var _2, out var _3);
		Log($"CheckMaterialOverflow: add {itemInfo.ItemType.ToString()}-{_1}-{count}, curr {_3}, limit {_2}");
		return result;
	}

	public void AutoCompleteTravel(bool _1)
	{
		if (HasCanCompleteTravelCity(out var _2))
		{
			Log(string.Format("AutoCompleteTravel({0}): city {1}", _1 ? "M" : "E", _2));
			CompleteTravel(_2, _1: true, _1);
		}
	}

	public void CompleteTravel(int _1, bool _1, bool _1)
	{
		bool flag = CheckCompleteTravelMaterialOverflow(_1, out var _2);
		bool flag2 = MessageBox.NeedConfirm(ENMessageBoxConfirmMask.TravelMaterialOverflow);
		Log($"CompleteTravel: city {_1}, addItemId {_2}, isNeedConfirm {flag2}");
		if (flag & flag2)
		{
			Log($"CompleteTravel: city {_1}, addItemId {_2}, 对应仓库剩余空间不足! isFirstManually {_1}");
			if (!_1)
			{
				return;
			}
			string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTravelLoc13);
			string text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNotHint);
			Action action = () =>
			{
				HomeTravelCompleteNetTask homeTravelCompleteNetTask2 = new HomeTravelCompleteNetTask(_1);
				homeTravelCompleteNetTask2.EventOnStop += (Task task) =>
				{
					OnCompleteTravelNetResp(task, _1, _1);
				};
				homeTravelCompleteNetTask2.Start();
			};
			Action<bool> action2 = (bool flag3) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.TravelMaterialOverflow, !flag3);
			};
			MessageBox.Show(text, action, null, action2, text2);
		}
		else
		{
			HomeTravelCompleteNetTask homeTravelCompleteNetTask = new HomeTravelCompleteNetTask(_1);
			homeTravelCompleteNetTask.EventOnStop += (Task task) =>
			{
				OnCompleteTravelNetResp(task, _1, _1);
			};
			homeTravelCompleteNetTask.Start();
		}
	}

	public HomeTravelHistoryInfo FindNewestHistoryInfo(int _1)
	{
		List<HomeTravelHistoryInfo> list = new List<HomeTravelHistoryInfo>(m_travelBuilding.GetTravelHistoryInfos());
		list.Sort((HomeTravelHistoryInfo homeTravelHistoryInfo, HomeTravelHistoryInfo homeTravelHistoryInfo2) => -homeTravelHistoryInfo.EndTime.CompareTo(homeTravelHistoryInfo2.EndTime));
		return list.FirstOrDefault((HomeTravelHistoryInfo homeTravelHistoryInfo) => homeTravelHistoryInfo.CityId == _1);
	}

	public bool HasCanCompleteTravelCity()
	{
		int ;
		return HasCanCompleteTravelCity(out );
	}

	public bool HasCanCompleteTravelCity(out int _1)
	{
		_1 = -1;
		foreach (TravelWayPointView wayPointView in m_uiCtrl.m_wayPointViews)
		{
			int cityId = wayPointView.m_cityIdScript.m_cityId;
			if (m_playerContext.GamePlayer._0024GBe(cityId, out var _))
			{
				if (!CheckCompleteTravelMaterialOverflow(cityId, out var _))
				{
					_1 = cityId;
					return true;
				}
				if (_1 == -1)
				{
					_1 = cityId;
				}
			}
		}
		return _1 != -1;
	}

	public void RefreshViews(int _1 = -1)
	{
		RefreshWayPointViews();
		if (_1 == -1)
		{
			RefreshHeroMoveableViews();
		}
		else
		{
			RefreshHeroMoveableViewsByCity(_1);
		}
		RefreshTravelBookProgress();
		RefreshPeopleNum();
		RefreshRewardTip();
		RefreshRedPoint();
		RefreshItemMaterial();
		m_uiCtrl.m_tuoGuanGroup.SetActiveSafely(GameStaticVar.gamePlayer._0024lbe() != null && GameStaticVar.gamePlayer._0024lbe().IsAuto);
	}

	public void RefreshWayPointViews()
	{
		foreach (TravelWayPointView wayPointView in m_uiCtrl.m_wayPointViews)
		{
			if (!(wayPointView.m_cityIdScript == null))
			{
				RefreshWayPointViewsByCity(wayPointView.m_cityIdScript.m_cityId);
			}
		}
	}

	public void RefreshWayPointViewsByCity(int _1)
	{
		TravelWayPointView travelWayPointView = m_uiCtrl.FindWayPointView(_1);
		if (travelWayPointView == null)
		{
			return;
		}
		ConfigDataHomeTravelCityInfo cityInfo = travelWayPointView.m_cityInfo;
		travelWayPointView.SetTextLevel(m_travelBuilding.GetCityInfo(cityInfo.ID)?.Level ?? (-1));
		TravelWayPointView.Style style;
		if (cityInfo.IsCityUnlock())
		{
			ConfigDataHomeTravelCityDailyEventInfo todayCityDailyEventVO = TravelUIUtility.GetTodayCityDailyEventVO(cityInfo.ID);
			if (todayCityDailyEventVO == null)
			{
				style = TravelWayPointView.Style.Normal;
			}
			else
			{
				style = TravelWayPointView.Style.Activty;
				travelWayPointView.m_txtEventName.SetTextSafely(todayCityDailyEventVO.GetLocName());
			}
		}
		else
		{
			style = TravelWayPointView.Style.Gray;
		}
		travelWayPointView.SetStyle(style);
		travelWayPointView.SetClickListener(OnCityWayPointClick);
		bool redPointActive = TravelUIUtility.HasRedPointForCity(m_travelBuilding, cityInfo, _1: false);
		travelWayPointView.SetRedPointActive(redPointActive);
		travelWayPointView.SetActive(_1: true);
	}

	public void RefreshHeroMoveableViews()
	{
		foreach (TravelWayPointView wayPointView in m_uiCtrl.m_wayPointViews)
		{
			if (!(wayPointView.m_cityIdScript == null))
			{
				RefreshHeroMoveableViewsByCity(wayPointView.m_cityIdScript.m_cityId);
			}
		}
	}

	public void RefreshHeroMoveableViewsByCity(int _1)
	{
		HeroWayPointView orCreateHeroMoveableView = m_uiCtrl.GetOrCreateHeroMoveableView(_1);
		DateTime dateTime = m_playerContext.GamePlayer._0024NTd();
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(_1);
		if (travelInfo == null || travelInfo.IsTravelComplete(dateTime))
		{
			Log($"HeroMoveables for city {_1} hide");
			orCreateHeroMoveableView.Hide();
			return;
		}
		Log($"HeroMoveables for city {_1} display");
		orCreateHeroMoveableView.SetClickListener(delegate
		{
			TravelLogUITask.StartTask(new TravelLogUIParam
			{
				From = TravelLogUIFrom.Traveling,
				CityId = _1
			});
		});
		UIUtility.SetHeadIcon(orCreateHeroMoveableView.m_imgHeroHead, travelInfo.CharacterIds.get_Item(0));
		HomeTravelCityInfo cityInfo = m_travelBuilding.GetCityInfo(_1);
		string specialtyIcon = TravelUIUtility.GetSpecialtyIcon(_1, cityInfo.Level);
		orCreateHeroMoveableView.m_imgRes.SetSpriteSafely(AssetUtility.GetSprite(specialtyIcon));
		Dictionary<HomeTravelEventPoolType, TravelStageVO> stages = travelInfo.GetStages();
		orCreateHeroMoveableView.Show(_1, m_uiCtrl.GetPath(_1), stages, dateTime, travelInfo.EndTime);
	}

	public void RefreshTravelBookProgress()
	{
		int num = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelNoteInfo().Values.ToArray().Sum((ConfigDataHomeTravelNoteInfo configDataHomeTravelNoteInfo) => m_travelBuilding.GetAchievementInfosByNoteId(configDataHomeTravelNoteInfo.ID).Count);
		int allTravelBookAchievementCount = TravelUIUtility.GetAllTravelBookAchievementCount();
		TravelUIUtility.SetTravelBookProgressText(m_uiCtrl.m_txtTravelBookProgress, num, allTravelBookAchievementCount);
	}

	public void RefreshPeopleNum()
	{
		int currTravelCharacterCount = m_travelBuilding.GetCurrTravelCharacterCount();
		int num = m_playerContext.GamePlayer._0024lBe();
		m_uiCtrl.SetPeopleNumText(currTravelCharacterCount, num);
	}

	public void RefreshRewardTip()
	{
		bool flag = HasCanCompleteTravelCity();
		m_uiCtrl.m_homeWayPointView.m_btnReward.SetActiveSafely(flag);
	}

	public void RefreshRedPoint()
	{
		bool flag = TravelUIUtility.HasRedPointForAnyTravelNote(m_travelBuilding);
		m_uiCtrl.m_btnTravelBookRedPoint.SetActiveSafely(flag);
	}

	public void RefreshItemMaterial()
	{
		int num = m_playerContext.GamePlayer._0024rtd(ItemType.ItemType_HomeMaterial, 402081001);
		m_uiCtrl.m_currencyFood.SetAmountText(num.ToString());
	}
}
