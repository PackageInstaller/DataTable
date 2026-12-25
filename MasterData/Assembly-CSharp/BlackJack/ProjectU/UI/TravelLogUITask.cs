using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TravelLogUITask(string p1) : UITask(typeof(TravelLogUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TravelLogUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeTravelScrollUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TravelLogUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelLogUIController"),
			m_ctrlName = "TravelLogUIController"
		}
	};

	private TravelLogUIController m_uiCtrl;

	private TravelLogUIParam m_uiParam;

	private TravelHomeBuilding m_travelBuilding;

	public float m_timer;

	public float m_timerInterval = 1f;

	private bool m_refreshCityResReward;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(TravelLogUIParam p1)
	{
		string name = typeof(TravelLogUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is TravelLogUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string p1)
	{
		Debug.Log($"[TravelLogUITask] {p1}");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1 as UIIntentCustom);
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

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (object item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelEventTextIconEx())
		{
			CollectSprite(m_assets, (item as ConfigDataHomeTravelEventTextIcon).IconRes);
		}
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
		m_uiCtrl = m_uiCtrlArray[0] as TravelLogUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnWithdraw", OnWithdrawButtonClick);
		}
		if (m_uiParam.From == TravelLogUIFrom.Traveling)
		{
			m_playerContext.GamePlayer._0024xPd(OnEventHomeTravelEventTextTimeEnd);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_uiParam.From == TravelLogUIFrom.Traveling)
		{
			m_playerContext.GamePlayer._0024XPd(OnEventHomeTravelEventTextTimeEnd);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
		}
		RefreshViews();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_uiParam.From != TravelLogUIFrom.Traveling)
		{
			return;
		}
		m_timer += Time.unscaledDeltaTime;
		if (m_timer >= m_timerInterval)
		{
			m_timer = 0f;
			if ((bool)m_uiCtrl)
			{
				RefreshCityResReward();
			}
		}
	}

	protected override void OnReconnectInitEnd()
	{
		base.OnReconnectInitEnd();
		Log("OnReconnect");
	}

	public void OnCloseButtonClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnWithdrawButtonClick(UIControllerBase p1)
	{
		if (m_uiParam.From != TravelLogUIFrom.Traveling)
		{
			return;
		}
		int cityId = m_uiParam.CityId;
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(cityId);
		if (travelInfo == null)
		{
			return;
		}
		DateTime p2 = m_playerContext.GamePlayer._0024PUd();
		if (travelInfo.IsTravelComplete(p2))
		{
			TravelUIUtility.ShowTip6();
			return;
		}
		m_playerContext.GamePlayer._0024jCe(cityId, out var p3);
		if (p3 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
			return;
		}
		string p4 = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelLoc07);
		string p5 = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelLoc08);
		string p6 = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelLoc09);
		Action p7 = Withdraw;
		MessageBox.Show(p4, null, p7, p5, p6);
	}

	public void OnEventHomeTravelEventTextTimeEnd(HomeTravelEventTextProcess p1)
	{
		if (m_uiParam.From == TravelLogUIFrom.Traveling)
		{
			Log("※ OnEventHomeTravelEventTextTimeEnd " + p1.ToPrint());
			RefreshLogCards(m_travelBuilding.GetTravelInfo(m_uiParam.CityId), p2: true);
		}
	}

	public void InitData(UIIntentCustom p1)
	{
		m_uiParam = p1.GetClassParam<TravelLogUIParam>("data");
		Log("from " + m_uiParam.From);
		m_travelBuilding = m_playerContext.GamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		m_timer = 0f;
		m_refreshCityResReward = true;
	}

	public void Quit(Action p1 = null)
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
			if (p1 != null)
			{
				p1();
			}
		});
	}

	public void RefreshViews()
	{
		switch (m_uiParam.From)
		{
		case TravelLogUIFrom.Traveling:
			ShowAsTraveling(p1: false);
			break;
		case TravelLogUIFrom.EndReview:
			ShowAsEndReview();
			break;
		}
	}

	public void ShowAsTraveling(bool p1)
	{
		int cityId = m_uiParam.CityId;
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(cityId);
		RefreshSlider(travelInfo);
		int p2 = travelInfo.CharacterIds.get_Item(0);
		Log("travelInfo.CharacterIds: " + JsonConvert.SerializeObject(travelInfo.CharacterIds));
		UIUtility.SetHeadIcon(m_uiCtrl.m_imgHeroHead, p2);
		m_uiCtrl.SetBottomGroupActive(p1: true);
		m_uiCtrl.m_btnWithdraw.SetActiveSafely(!travelInfo.IsCustom());
		RefreshCityResReward(travelInfo);
		RefreshLogCards(travelInfo, p1);
	}

	public void RefreshSlider(HomeTravelInfo p1)
	{
		DateTime dateTime = m_playerContext.GamePlayer._0024PUd();
		float num = Mathf.Max(0f, (float)(p1.EndTime - p1.StartTime).TotalSeconds);
		float p2 = Mathf.Clamp((float)(dateTime - p1.StartTime).TotalSeconds, 0f, num);
		m_uiCtrl.AnimSlider(num, p2);
	}

	public void RefreshCityResReward(HomeTravelInfo p1)
	{
		DateTime dateTime = m_playerContext.GamePlayer._0024PUd();
		if (dateTime < p1.StartTime)
		{
			dateTime = p1.StartTime;
		}
		if (dateTime > p1.EndTime)
		{
			dateTime = p1.EndTime;
		}
		List<ItemInfo> list = m_playerContext.GamePlayer._0024NCe(p1: false, p1, dateTime);
		if (list.IsNullOrEmpty())
		{
			m_uiCtrl.m_txtResAmount.SetTextSafely(0);
			m_uiCtrl.m_imgResIcon.sprite = null;
			m_uiCtrl.m_imgResIcon.SetAlpha(0f);
			return;
		}
		ItemInfo itemInfo = list.get_Item(0);
		m_uiCtrl.m_txtResAmount.SetTextSafely(itemInfo.Count);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
		if (configDataItemInfo != null)
		{
			m_uiCtrl.m_imgResIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
			m_uiCtrl.m_imgResIcon.SetAlpha(1f);
		}
		else
		{
			m_uiCtrl.m_imgResIcon.sprite = null;
			m_uiCtrl.m_imgResIcon.SetAlpha(0f);
		}
		m_uiCtrl.SetButtonClickListener("m_btnRes", (UIControllerBase uIControllerBase) =>
		{
			CommonUITask.Instance.ShowItemDescView(itemInfo.ItemType, itemInfo.ItemId, m_uiCtrl.m_btnRes.gameObject);
		});
	}

	private void RefreshCityResReward()
	{
		if (!m_refreshCityResReward || m_uiParam == null)
		{
			return;
		}
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(m_uiParam.CityId);
		if (travelInfo != null)
		{
			RefreshCityResReward(travelInfo);
			if (travelInfo.IsTravelComplete(m_playerContext.GamePlayer._0024PUd()))
			{
				m_refreshCityResReward = false;
			}
		}
	}

	public void RefreshLogCards(HomeTravelInfo p1, bool p2)
	{
		if (p1 == null)
		{
			return;
		}
		int p3 = p1.CharacterIds.get_Item(0);
		List<HomeTravelEventTextProcess> endProcessList = p1.GetEndProcessList();
		int count = endProcessList.Count;
		for (int i = 0; i < count; i++)
		{
			HomeTravelEventTextProcess homeTravelEventTextProcess = endProcessList.get_Item(i);
			ConfigDataHomeTravelEventTextInfo configDataHomeTravelEventTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventTextInfo(homeTravelEventTextProcess.TextId);
			TravelLogCard travelLogCard = (m_uiCtrl.m_cards.IsIndexValid(i) ? m_uiCtrl.m_cards.get_Item(i) : m_uiCtrl.CreateLogCard());
			travelLogCard.SetActive(p1: true);
			travelLogCard.SetLogText(configDataHomeTravelEventTextInfo, p3);
			travelLogCard.SetLogIcon(configDataHomeTravelEventTextInfo);
			travelLogCard.SetAchievementView(TravelUIUtility.GetTravelAchievementVO(configDataHomeTravelEventTextInfo.ID));
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataHomeTravelEventTextInfo.Drop, out var p4);
			travelLogCard.ShowItemIcons(p4);
		}
		for (int j = count; j < m_uiCtrl.m_cards.Count; j++)
		{
			m_uiCtrl.m_cards.get_Item(j).SetActive(p1: false);
		}
		if (p2)
		{
			Singleton<TimerManager>.Instance.Start(0.1f, () =>
			{
				m_uiCtrl.m_scrollRect.velocity = Vector2.zero;
				m_uiCtrl.m_scrollRect.ScrollToBottom();
				m_uiCtrl.m_scrollRect.verticalNormalizedPosition = 0f;
			});
		}
	}

	public void Withdraw()
	{
		int cityId = m_uiParam.CityId;
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(cityId);
		if (travelInfo == null)
		{
			return;
		}
		if (travelInfo.IsCustom())
		{
			Debug.LogError("不能撤回自定义游历时的队伍! " + travelInfo.CustomId);
			return;
		}
		DateTime p = m_playerContext.GamePlayer._0024PUd();
		if (travelInfo.IsTravelComplete(p))
		{
			TravelUIUtility.ShowTip6();
			return;
		}
		HomeTravelCancelNetTask homeTravelCancelNetTask = new HomeTravelCancelNetTask(cityId);
		homeTravelCancelNetTask.EventOnStop += (Task task) =>
		{
			HomeTravelCancelNetTask retTask = task as HomeTravelCancelNetTask;
			if (retTask.IsNetworkError)
			{
				Log("HomeTravelCancelNetTask IsNetworkError!");
			}
			else
			{
				int result = retTask.Result;
				if (result == 0)
				{
					Quit(() =>
					{
						TravelEndUITask.StartTask(new TravelEndUIParam
						{
							HistoryInfo = retTask.RespHistoryInfo,
							AutoCompleteNext = false
						});
						Singleton<EventManager>.Instance._0024BOb(EventID.HomeTravel_RefreshCityMapByCityId, cityId);
					});
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(result);
				}
			}
		};
		homeTravelCancelNetTask.Start();
	}

	public void ShowAsEndReview()
	{
		HomeTravelHistoryInfo historyInfo = m_uiParam.HistoryInfo;
		m_uiCtrl.SetSliderAsEndStyle();
		int p = historyInfo.CharacterIds.get_Item(0);
		Log("historyInfo.CharacterIds: " + JsonConvert.SerializeObject(historyInfo.CharacterIds));
		UIUtility.SetHeadIcon(m_uiCtrl.m_imgHeroHead, p);
		m_uiCtrl.SetBottomGroupActive(p1: false);
		RefreshLogCards(historyInfo);
	}

	public void RefreshLogCards(HomeTravelHistoryInfo p1)
	{
		int p2 = p1.CharacterIds.get_Item(0);
		List<HomeTravelEventTextHistoryInfo> eventTextInfos = p1.EventTextInfos;
		int count = eventTextInfos.Count;
		for (int i = 0; i < count; i++)
		{
			HomeTravelEventTextHistoryInfo homeTravelEventTextHistoryInfo = eventTextInfos.get_Item(i);
			ConfigDataHomeTravelEventTextInfo configDataHomeTravelEventTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventTextInfo(homeTravelEventTextHistoryInfo.TextId);
			ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(homeTravelEventTextHistoryInfo.AchievementId);
			TravelLogCard travelLogCard = (m_uiCtrl.m_cards.IsIndexValid(i) ? m_uiCtrl.m_cards.get_Item(i) : m_uiCtrl.CreateLogCard());
			travelLogCard.SetActive(p1: true);
			travelLogCard.SetLogText(configDataHomeTravelEventTextInfo, p2);
			travelLogCard.SetLogIcon(configDataHomeTravelEventTextInfo);
			travelLogCard.SetAchievementView(configDataHomeTravelAchievementInfo);
			travelLogCard.ShowItemIcons(homeTravelEventTextHistoryInfo.Reward);
		}
		for (int j = count; j < m_uiCtrl.m_cards.Count; j++)
		{
			m_uiCtrl.m_cards.get_Item(j).SetActive(p1: false);
		}
	}
}
