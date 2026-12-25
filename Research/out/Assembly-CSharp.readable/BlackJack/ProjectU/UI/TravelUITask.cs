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

public class TravelUITask(string p1) : UITask(typeof(TravelUITask).Name)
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

	public static bool StartTask(UIIntent p1, Action p2 = null)
	{
		string name = typeof(TravelUITask).Name;
		UIIntentReturnable p3 = new UIIntentReturnable(p1, name);
		if (!(UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) is TravelUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static bool CheckOpen(bool p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_Travel, p1))
		{
			Log("CheckFunctionGMTClose 'Travel' is close");
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_HomeTravel, p1))
		{
			Log("CheckFunctionOpen 'Travel' is not open");
			return false;
		}
		return true;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[TravelUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[TravelUITask] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[TravelUITask] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[TravelUITask] {p1}");
	}

	public static void LogException(Exception p1, string p2 = "")
	{
		Debug.LogError($"[TravelUITask] {p2}{p1.Message}");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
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
		m_playerContext.GamePlayer._0024yPd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024mPd(OnEventGetBagItemHomeMaterial, ItemType.ItemType_HomeMaterial, 402081001);
		Singleton<EventManager>.Instance._0024wob(EventID.HomeTravel_RefreshRedPoint, RefreshRedPoint);
		Singleton<EventManager>.Instance._0024wob(EventID.HomeTravel_RefreshCityMap, OnEventRefreshCityMap);
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.HomeTravel_RefreshCityMapByCityId, OnEventRefreshCityMapByCityId);
		Singleton<EventManager>.Instance._0024wob(EventID.HomeTravel_AutoCompleteNext, OnEventAutoCompleteNext);
		m_nextDailyRefreshDt = m_playerContext.GamePlayer._0024ZJD();
		m_timerId = Singleton<TimerManager>.Instance.Start(m_timerIntervel, OnTimer);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_playerContext.GamePlayer._0024YPd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024MPd(OnEventGetBagItemHomeMaterial, ItemType.ItemType_HomeMaterial, 402081001);
		Singleton<EventManager>.Instance._0024Yob(EventID.HomeTravel_RefreshRedPoint, RefreshRedPoint);
		Singleton<EventManager>.Instance._0024Yob(EventID.HomeTravel_RefreshCityMap, OnEventRefreshCityMap);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.HomeTravel_RefreshCityMapByCityId, OnEventRefreshCityMapByCityId);
		Singleton<EventManager>.Instance._0024Yob(EventID.HomeTravel_AutoCompleteNext, OnEventAutoCompleteNext);
		Singleton<TimerManager>.Instance.Stop(m_timerId);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
		}
		RefreshViews();
	}

	protected override void PostUpdateView()
	{
	}

	public void OnCloseButtonClick(UIControllerBase p1)
	{
		UIProcess uIProcess = m_uiCtrl.CreateUIProcess(p1: false);
		if (uIProcess == null)
		{
			Stop();
			ReturnPrevUITask();
			return;
		}
		PlayUIProcess(uIProcess, p2: true, (UIProcess uIProcess2, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void OnExplainButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeTravel);
	}

	public void OnTravelBookButtonClick(UIControllerBase p1)
	{
		TravelBookUITask.StartTask();
	}

	public void OnHistoryButtonClick(UIControllerBase p1)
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

	public void OnFoodButtonClick(UIControllerBase p1)
	{
		int p2 = 402081001;
		ItemType p3 = ItemType.ItemType_HomeMaterial;
		CommonUITask.Instance.ShowItemDescView(p3, p2, m_uiCtrl.m_currencyFoodRoot);
	}

	public void OnHomeRewardButtonClick(UIControllerBase p1)
	{
		AutoCompleteTravel(p1: true);
	}

	public void OnCityWayPointClick(UIControllerBase p1)
	{
		TravelWayPointView travelWayPointView = p1 as TravelWayPointView;
		int iD = travelWayPointView.m_cityInfo.ID;
		if (m_playerContext.GamePlayer._0024ICe(iD, out var _))
		{
			CompleteTravel(iD, p2: false, p3: true);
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

	public void OnEventRefreshCityMapByCityId(int p1)
	{
		Log("※ OnEventRefreshCityMapByCityId " + p1);
		RefreshViews(p1);
	}

	public void OnEventAutoCompleteNext()
	{
		Log("※ OnEventAutoCompleteNext");
		AutoCompleteTravel(p1: false);
	}

	public void OnEventHomeTravelComplete(int p1)
	{
		Log(string.Format("※ OnEventHomeTravelComplete! cityId {0}, realtimeSinceStartup {1}, curDt {2}", p1, Time.realtimeSinceStartup, m_playerContext.GamePlayer._0024PUd().ToString("yyyy-MM-dd HH:mm:ss:ms")));
		m_uiCtrl.StartCoroutine(WaitClientTravelComplete(p1));
	}

	public IEnumerator WaitClientTravelComplete(int p1)
	{
		bool flag = m_playerContext.GamePlayer._0024ICe(p1, out var p2);
		while (!flag)
		{
			yield return new WaitForSecondsRealtime(0.1f);
			flag = m_playerContext.GamePlayer._0024ICe(p1, out p2);
		}
		RefreshViews(p1);
	}

	public void OnEventGetBagItemHomeMaterial(BagItem p1)
	{
		RefreshItemMaterial();
		RefreshWayPointViews();
	}

	public void OnCompleteTravelNetResp(Task p1, int p2, bool p3)
	{
		if (p1 is HomeTravelCompleteNetTask { IsNetworkError: false, Result: var result } homeTravelCompleteNetTask)
		{
			if (result == 0)
			{
				HomeTravelHistoryInfo respHistoryInfo = homeTravelCompleteNetTask.RespHistoryInfo;
				if (respHistoryInfo != null)
				{
					TravelEndUITask.StartTask(new TravelEndUIParam
					{
						HistoryInfo = respHistoryInfo,
						AutoCompleteNext = p3
					});
					Singleton<EventManager>.Instance._0024BOb(EventID.HomeTravel_RefreshCityMapByCityId, p2);
				}
			}
			else if (!p3 || result != 10846)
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
		if (m_playerContext.GamePlayer._0024PUd() > m_nextDailyRefreshDt)
		{
			m_nextDailyRefreshDt = m_playerContext.GamePlayer._0024ZJD();
			Singleton<EventManager>.Instance._0024bOb(EventID.HomeTravel_RefreshCityMap);
		}
		m_timerId = Singleton<TimerManager>.Instance.Start(m_timerIntervel, OnTimer);
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		Log("OnReconnect");
		m_playerContext.GamePlayer._0024YPd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024yPd(OnEventHomeTravelComplete);
		m_playerContext.GamePlayer._0024MPd(OnEventGetBagItemHomeMaterial, ItemType.ItemType_HomeMaterial, 402081001);
		m_playerContext.GamePlayer._0024mPd(OnEventGetBagItemHomeMaterial, ItemType.ItemType_HomeMaterial, 402081001);
	}

	public void InitData(UIIntent p1)
	{
		m_travelBuilding = m_playerContext.GamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
	}

	public bool CheckCompleteTravelMaterialOverflow(int p1, out int p2)
	{
		p2 = -1;
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(p1);
		if (travelInfo == null)
		{
			return false;
		}
		DateTime p3 = m_playerContext.GamePlayer._0024PUd();
		ItemInfo itemInfo = m_playerContext.GamePlayer._0024NCe(p1: true, travelInfo, p3).Find((ItemInfo itemInfo2) => itemInfo2.ItemType == ItemType.ItemType_HomeMaterial);
		if (itemInfo == null)
		{
			return false;
		}
		p2 = itemInfo.ItemId;
		int count = itemInfo.Count;
		bool result = m_playerContext.GamePlayer._0024iID(itemInfo.ItemType, p2, count, out var p4, out var p5);
		Log($"CheckMaterialOverflow: add {itemInfo.ItemType.ToString()}-{p2}-{count}, curr {p5}, limit {p4}");
		return result;
	}

	public void AutoCompleteTravel(bool p1)
	{
		if (HasCanCompleteTravelCity(out var p2))
		{
			Log(string.Format("AutoCompleteTravel({0}): city {1}", p1 ? "M" : "E", p2));
			CompleteTravel(p2, p2: true, p1);
		}
	}

	public void CompleteTravel(int p1, bool p2, bool p3)
	{
		bool flag = CheckCompleteTravelMaterialOverflow(p1, out var p4);
		bool flag2 = MessageBox.NeedConfirm(ENMessageBoxConfirmMask.TravelMaterialOverflow);
		Log($"CompleteTravel: city {p1}, addItemId {p4}, isNeedConfirm {flag2}");
		if (flag & flag2)
		{
			Log($"CompleteTravel: city {p1}, addItemId {p4}, 对应仓库剩余空间不足! isFirstManually {p3}");
			if (!p3)
			{
				return;
			}
			string p5 = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelLoc13);
			string p6 = ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNotHint);
			Action p7 = () =>
			{
				HomeTravelCompleteNetTask homeTravelCompleteNetTask2 = new HomeTravelCompleteNetTask(p1);
				homeTravelCompleteNetTask2.EventOnStop += (Task p9) =>
				{
					OnCompleteTravelNetResp(p9, p1, p2);
				};
				homeTravelCompleteNetTask2.Start();
			};
			Action<bool> p8 = (bool flag3) =>
			{
				MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.TravelMaterialOverflow, !flag3);
			};
			MessageBox.Show(p5, p7, null, p8, p6);
		}
		else
		{
			HomeTravelCompleteNetTask homeTravelCompleteNetTask = new HomeTravelCompleteNetTask(p1);
			homeTravelCompleteNetTask.EventOnStop += (Task p9) =>
			{
				OnCompleteTravelNetResp(p9, p1, p2);
			};
			homeTravelCompleteNetTask.Start();
		}
	}

	public HomeTravelHistoryInfo FindNewestHistoryInfo(int p1)
	{
		List<HomeTravelHistoryInfo> list = new List<HomeTravelHistoryInfo>(m_travelBuilding.GetTravelHistoryInfos());
		list.Sort((HomeTravelHistoryInfo homeTravelHistoryInfo, HomeTravelHistoryInfo homeTravelHistoryInfo2) => -homeTravelHistoryInfo.EndTime.CompareTo(homeTravelHistoryInfo2.EndTime));
		return list.FirstOrDefault((HomeTravelHistoryInfo homeTravelHistoryInfo) => homeTravelHistoryInfo.CityId == p1);
	}

	public bool HasCanCompleteTravelCity()
	{
		int p;
		return HasCanCompleteTravelCity(out p);
	}

	public bool HasCanCompleteTravelCity(out int p1)
	{
		p1 = -1;
		foreach (TravelWayPointView wayPointView in m_uiCtrl.m_wayPointViews)
		{
			int cityId = wayPointView.m_cityIdScript.m_cityId;
			if (m_playerContext.GamePlayer._0024ICe(cityId, out var _))
			{
				if (!CheckCompleteTravelMaterialOverflow(cityId, out var _))
				{
					p1 = cityId;
					return true;
				}
				if (p1 == -1)
				{
					p1 = cityId;
				}
			}
		}
		return p1 != -1;
	}

	public void RefreshViews(int p1 = -1)
	{
		RefreshWayPointViews();
		if (p1 == -1)
		{
			RefreshHeroMoveableViews();
		}
		else
		{
			RefreshHeroMoveableViewsByCity(p1);
		}
		RefreshTravelBookProgress();
		RefreshPeopleNum();
		RefreshRewardTip();
		RefreshRedPoint();
		RefreshItemMaterial();
		m_uiCtrl.m_tuoGuanGroup.SetActiveSafely(GameStaticVar.gamePlayer._0024nce() != null && GameStaticVar.gamePlayer._0024nce().IsAuto);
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

	public void RefreshWayPointViewsByCity(int p1)
	{
		TravelWayPointView travelWayPointView = m_uiCtrl.FindWayPointView(p1);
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
		bool redPointActive = TravelUIUtility.HasRedPointForCity(m_travelBuilding, cityInfo, p3: false);
		travelWayPointView.SetRedPointActive(redPointActive);
		travelWayPointView.SetActive(p1: true);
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

	public void RefreshHeroMoveableViewsByCity(int p1)
	{
		HeroWayPointView orCreateHeroMoveableView = m_uiCtrl.GetOrCreateHeroMoveableView(p1);
		DateTime dateTime = m_playerContext.GamePlayer._0024PUd();
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(p1);
		if (travelInfo == null || travelInfo.IsTravelComplete(dateTime))
		{
			Log($"HeroMoveables for city {p1} hide");
			orCreateHeroMoveableView.Hide();
			return;
		}
		Log($"HeroMoveables for city {p1} display");
		orCreateHeroMoveableView.SetClickListener((UIControllerBase uIControllerBase) =>
		{
			TravelLogUITask.StartTask(new TravelLogUIParam
			{
				From = TravelLogUIFrom.Traveling,
				CityId = p1
			});
		});
		UIUtility.SetHeadIcon(orCreateHeroMoveableView.m_imgHeroHead, travelInfo.CharacterIds.get_Item(0));
		HomeTravelCityInfo cityInfo = m_travelBuilding.GetCityInfo(p1);
		string specialtyIcon = TravelUIUtility.GetSpecialtyIcon(p1, cityInfo.Level);
		orCreateHeroMoveableView.m_imgRes.SetSpriteSafely(AssetUtility.GetSprite(specialtyIcon));
		Dictionary<HomeTravelEventPoolType, TravelStageVO> stages = travelInfo.GetStages();
		orCreateHeroMoveableView.Show(p1, m_uiCtrl.GetPath(p1), stages, dateTime, travelInfo.EndTime);
	}

	public void RefreshTravelBookProgress()
	{
		int p = ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelNoteInfo().Values.ToArray().Sum((ConfigDataHomeTravelNoteInfo configDataHomeTravelNoteInfo) => m_travelBuilding.GetAchievementInfosByNoteId(configDataHomeTravelNoteInfo.ID).Count);
		int allTravelBookAchievementCount = TravelUIUtility.GetAllTravelBookAchievementCount();
		TravelUIUtility.SetTravelBookProgressText(m_uiCtrl.m_txtTravelBookProgress, p, allTravelBookAchievementCount);
	}

	public void RefreshPeopleNum()
	{
		int currTravelCharacterCount = m_travelBuilding.GetCurrTravelCharacterCount();
		int p = m_playerContext.GamePlayer._0024nCe();
		m_uiCtrl.SetPeopleNumText(currTravelCharacterCount, p);
	}

	public void RefreshRewardTip()
	{
		bool p = HasCanCompleteTravelCity();
		m_uiCtrl.m_homeWayPointView.m_btnReward.SetActiveSafely(p);
	}

	public void RefreshRedPoint()
	{
		bool p = TravelUIUtility.HasRedPointForAnyTravelNote(m_travelBuilding);
		m_uiCtrl.m_btnTravelBookRedPoint.SetActiveSafely(p);
	}

	public void RefreshItemMaterial()
	{
		int num = m_playerContext.GamePlayer._0024tud(ItemType.ItemType_HomeMaterial, 402081001);
		m_uiCtrl.m_currencyFood.SetAmountText(num.ToString());
	}
}
