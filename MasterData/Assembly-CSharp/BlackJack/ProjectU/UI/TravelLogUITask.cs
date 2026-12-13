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

public class TravelLogUITask(string _1) : UITask(typeof(TravelLogUITask).Name)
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

	public static bool StartTask(TravelLogUIParam _1)
	{
		string name = typeof(TravelLogUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is TravelLogUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1)
	{
		Debug.Log($"[TravelLogUITask] {_1}");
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
			m_playerContext.GamePlayer._0024vOd(OnEventHomeTravelEventTextTimeEnd);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_uiParam.From == TravelLogUIFrom.Traveling)
		{
			m_playerContext.GamePlayer._0024VOd(OnEventHomeTravelEventTextTimeEnd);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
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

	public void OnCloseButtonClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnWithdrawButtonClick(UIControllerBase _1)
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
		DateTime dateTime = m_playerContext.GamePlayer._0024NTd();
		if (travelInfo.IsTravelComplete(dateTime))
		{
			TravelUIUtility.ShowTip6();
			return;
		}
		m_playerContext.GamePlayer._0024hBe(cityId, out var _2);
		if (_2 != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTravelLoc07);
		string text2 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTravelLoc08);
		string text3 = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTravelLoc09);
		Action action = Withdraw;
		MessageBox.Show(text, null, action, text2, text3);
	}

	public void OnEventHomeTravelEventTextTimeEnd(HomeTravelEventTextProcess _1)
	{
		if (m_uiParam.From == TravelLogUIFrom.Traveling)
		{
			Log("※ OnEventHomeTravelEventTextTimeEnd " + _1.ToPrint());
			RefreshLogCards(m_travelBuilding.GetTravelInfo(m_uiParam.CityId), _1: true);
		}
	}

	public void InitData(UIIntentCustom _1)
	{
		m_uiParam = _1.GetClassParam<TravelLogUIParam>("data");
		Log("from " + m_uiParam.From);
		m_travelBuilding = m_playerContext.GamePlayer._0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		m_timer = 0f;
		m_refreshCityResReward = true;
	}

	public void Quit(Action _1 = null)
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
			if (_1 != null)
			{
				_1();
			}
		});
	}

	public void RefreshViews()
	{
		switch (m_uiParam.From)
		{
		case TravelLogUIFrom.Traveling:
			ShowAsTraveling(_1: false);
			break;
		case TravelLogUIFrom.EndReview:
			ShowAsEndReview();
			break;
		}
	}

	public void ShowAsTraveling(bool _1)
	{
		int cityId = m_uiParam.CityId;
		HomeTravelInfo travelInfo = m_travelBuilding.GetTravelInfo(cityId);
		RefreshSlider(travelInfo);
		int num = travelInfo.CharacterIds.get_Item(0);
		Log("travelInfo.CharacterIds: " + JsonConvert.SerializeObject(travelInfo.CharacterIds));
		UIUtility.SetHeadIcon(m_uiCtrl.m_imgHeroHead, num);
		m_uiCtrl.SetBottomGroupActive(_1: true);
		m_uiCtrl.m_btnWithdraw.SetActiveSafely(!travelInfo.IsCustom());
		RefreshCityResReward(travelInfo);
		RefreshLogCards(travelInfo, _1);
	}

	public void RefreshSlider(HomeTravelInfo _1)
	{
		DateTime dateTime = m_playerContext.GamePlayer._0024NTd();
		float num = Mathf.Max(0f, (float)(_1.EndTime - _1.StartTime).TotalSeconds);
		float num2 = Mathf.Clamp((float)(dateTime - _1.StartTime).TotalSeconds, 0f, num);
		m_uiCtrl.AnimSlider(num, num2);
	}

	public void RefreshCityResReward(HomeTravelInfo _1)
	{
		DateTime dateTime = m_playerContext.GamePlayer._0024NTd();
		if (dateTime < _1.StartTime)
		{
			dateTime = _1.StartTime;
		}
		if (dateTime > _1.EndTime)
		{
			dateTime = _1.EndTime;
		}
		List<ItemInfo> list = m_playerContext.GamePlayer._0024LBe(_1: false, _1, dateTime);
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
		m_uiCtrl.SetButtonClickListener("m_btnRes", delegate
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
			if (travelInfo.IsTravelComplete(m_playerContext.GamePlayer._0024NTd()))
			{
				m_refreshCityResReward = false;
			}
		}
	}

	public void RefreshLogCards(HomeTravelInfo _1, bool _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1.CharacterIds.get_Item(0);
		List<HomeTravelEventTextProcess> endProcessList = _1.GetEndProcessList();
		int count = endProcessList.Count;
		for (int i = 0; i < count; i++)
		{
			HomeTravelEventTextProcess homeTravelEventTextProcess = endProcessList.get_Item(i);
			ConfigDataHomeTravelEventTextInfo configDataHomeTravelEventTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventTextInfo(homeTravelEventTextProcess.TextId);
			TravelLogCard travelLogCard = (m_uiCtrl.m_cards.IsIndexValid(i) ? m_uiCtrl.m_cards.get_Item(i) : m_uiCtrl.CreateLogCard());
			travelLogCard.SetActive(_1: true);
			travelLogCard.SetLogText(configDataHomeTravelEventTextInfo, num);
			travelLogCard.SetLogIcon(configDataHomeTravelEventTextInfo);
			travelLogCard.SetAchievementView(TravelUIUtility.GetTravelAchievementVO(configDataHomeTravelEventTextInfo.ID));
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataHomeTravelEventTextInfo.Drop, out var _2);
			travelLogCard.ShowItemIcons(_2);
		}
		for (int j = count; j < m_uiCtrl.m_cards.Count; j++)
		{
			m_uiCtrl.m_cards.get_Item(j).SetActive(_1: false);
		}
		if (_1)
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
		DateTime dateTime = m_playerContext.GamePlayer._0024NTd();
		if (travelInfo.IsTravelComplete(dateTime))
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
						Singleton<EventManager>.Instance._0024VNb(EventID.HomeTravel_RefreshCityMapByCityId, cityId);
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
		int num = historyInfo.CharacterIds.get_Item(0);
		Log("historyInfo.CharacterIds: " + JsonConvert.SerializeObject(historyInfo.CharacterIds));
		UIUtility.SetHeadIcon(m_uiCtrl.m_imgHeroHead, num);
		m_uiCtrl.SetBottomGroupActive(_1: false);
		RefreshLogCards(historyInfo);
	}

	public void RefreshLogCards(HomeTravelHistoryInfo _1)
	{
		int num = _1.CharacterIds.get_Item(0);
		List<HomeTravelEventTextHistoryInfo> eventTextInfos = _1.EventTextInfos;
		int count = eventTextInfos.Count;
		for (int i = 0; i < count; i++)
		{
			HomeTravelEventTextHistoryInfo homeTravelEventTextHistoryInfo = eventTextInfos.get_Item(i);
			ConfigDataHomeTravelEventTextInfo configDataHomeTravelEventTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelEventTextInfo(homeTravelEventTextHistoryInfo.TextId);
			ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(homeTravelEventTextHistoryInfo.AchievementId);
			TravelLogCard travelLogCard = (m_uiCtrl.m_cards.IsIndexValid(i) ? m_uiCtrl.m_cards.get_Item(i) : m_uiCtrl.CreateLogCard());
			travelLogCard.SetActive(_1: true);
			travelLogCard.SetLogText(configDataHomeTravelEventTextInfo, num);
			travelLogCard.SetLogIcon(configDataHomeTravelEventTextInfo);
			travelLogCard.SetAchievementView(configDataHomeTravelAchievementInfo);
			travelLogCard.ShowItemIcons(homeTravelEventTextHistoryInfo.Reward);
		}
		for (int j = count; j < m_uiCtrl.m_cards.Count; j++)
		{
			m_uiCtrl.m_cards.get_Item(j).SetActive(_1: false);
		}
	}
}
