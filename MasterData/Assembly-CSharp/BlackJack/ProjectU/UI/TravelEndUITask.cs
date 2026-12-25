using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class TravelEndUITask(string p1) : UITask(typeof(TravelEndUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TravelEndUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeTravelBackUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TravelEndUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TravelEndUIController"),
			m_ctrlName = "TravelEndUIController"
		}
	};

	public TravelEndUIController m_uiCtrl;

	public TravelEndUIParam m_uiParam;

	public TravelHomeBuilding m_travelBuilding;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(TravelEndUIParam p1)
	{
		string name = typeof(TravelEndUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is TravelEndUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[TravelEndUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[TravelEndUITask] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[TravelEndUITask] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[TravelEndUITask] {p1}");
	}

	public static void LogException(Exception p1, string p2 = "")
	{
		Debug.LogError($"[TravelEndUITask] {p2}{p1.Message}");
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		GetPipeLineCtx().m_blockGlobalUIInput = false;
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
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as TravelEndUIController;
		if ((bool)m_uiCtrl)
		{
			m_uiCtrl.SetButtonClickListener("m_btnBg", OnBlackBgButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnLog", OnLogButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnConfirm", OnConfirmButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnSkipAnim", OnSkipAnimButtonClick);
			m_uiCtrl.SetButtonClickListener("m_btnAgain", OnAgainButtonClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_uiCtrl.m_btnSkipAnim.SetActiveSafely(p2: true);
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true), p2: false, (UIProcess p1, bool p2) =>
			{
				m_uiCtrl.m_btnSkipAnim.SetActiveSafely(p2: false);
			});
		}
		RefreshViews();
	}

	private void OnBlackBgButtonClick(UIControllerBase p1)
	{
	}

	private void OnLogButtonClick(UIControllerBase p1)
	{
		if (m_uiParam != null && m_uiParam.HistoryInfo != null)
		{
			HomeTravelHistoryInfo historyInfo = m_uiParam.HistoryInfo;
			TravelLogUITask.StartTask(new TravelLogUIParam
			{
				From = TravelLogUIFrom.EndReview,
				HistoryInfo = historyInfo,
				CityId = historyInfo.CityId
			});
		}
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
		Quit();
	}

	private void OnSkipAnimButtonClick(UIControllerBase p1)
	{
		Log("Skip Show Anim");
		m_uiCtrl.PlayShowPanelImmediately();
	}

	private void OnAgainButtonClick(UIControllerBase p1)
	{
		Log("Click Travel Again");
		HomeTravelHistoryInfo historyInfo = m_uiParam.HistoryInfo;
		int cityId = historyInfo.CityId;
		bool flag = false;
		TravelSnapshot travelSnapshot = Singleton<TravelLocalSaveManager>.Instance.GetTravelSnapshot(cityId);
		if (travelSnapshot == null)
		{
			LogWarning("TravelSnapshot data is missing! Try to Recover from historyInfo...");
			travelSnapshot = new TravelSnapshot(historyInfo);
			flag = true;
		}
		List<int> characterIds = historyInfo.CharacterIds;
		List<int> foodIds = historyInfo.FoodIds;
		List<int> allSelectedHeroIds = TravelDispatchUITask.GetAllSelectedHeroIds(characterIds);
		List<int> allSelectedFoodIds = TravelDispatchUITask.GetAllSelectedFoodIds(foodIds);
		if (allSelectedHeroIds.Count == 0 && historyInfo.CharacterIds.Count > 0)
		{
			allSelectedHeroIds.AddRange(historyInfo.CharacterIds);
			travelSnapshot.Chars = historyInfo.CharacterIds.ToArray();
			flag = true;
			LogWarning("Overwrite missing charIds from historyInfo");
		}
		if (allSelectedFoodIds.Count == 0 && historyInfo.FoodIds.Count > 0)
		{
			allSelectedFoodIds.AddRange(historyInfo.FoodIds);
			travelSnapshot.Foods = historyInfo.FoodIds.ToArray();
			flag = true;
			LogWarning("Overwrite missing foodIds from historyInfo");
		}
		if (flag)
		{
			Singleton<TravelLocalSaveManager>.Instance.SaveTravelSnapshot(travelSnapshot);
		}
		if (allSelectedHeroIds.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc15);
			LogError("Travel again failed! charIds count is 0");
		}
		else if (CheckCanTravelAgain(cityId, allSelectedHeroIds, allSelectedFoodIds, p4: true))
		{
			SendTravelAgainRequest(cityId, allSelectedHeroIds, allSelectedFoodIds, characterIds, foodIds);
		}
	}

	private bool CheckCanTravelAgain(int p1, List<int> p2, List<int> p3, bool p4)
	{
		m_playerContext.GamePlayer._0024iCe(p1, p2, p3, out var p5);
		if (p5 != 0)
		{
			Log("charIds  is " + p2);
			Log("m_uiParam.HistoryInfo is " + m_uiParam.HistoryInfo.CharacterIds);
			if (!p4)
			{
				return false;
			}
			switch (p5)
			{
			case 10858:
				TravelDispatchUITask.StartTask(new TravelDispatchUIParam(UIUtility.FindUITaskWithType<TravelUITask>().m_uiCtrl.FindWayPointView(p1), "TravelEndUITask", 2));
				break;
			case 10844:
				CommonUtility.ShowErrorCodeStringInfo(p5);
				Quit();
				break;
			default:
				CommonUtility.ShowErrorCodeStringInfo(p5);
				break;
			}
			return false;
		}
		return true;
	}

	private void SendTravelAgainRequest(int p1, List<int> p2, List<int> p3, List<int> p4, List<int> p5)
	{
		HomeTravelStartNetTask homeTravelStartNetTask = new HomeTravelStartNetTask(p1, p2, p3, p4, p5);
		homeTravelStartNetTask.EventOnStop += (Task task) =>
		{
			if (task is HomeTravelStartNetTask { IsNetworkError: false, Result: var result })
			{
				Log("Travel Again! resultCode " + result);
				if (result == 0)
				{
					Quit();
					Singleton<TimerManager>.Instance.Start(0.1f, () =>
					{
						Singleton<EventManager>.Instance._0024BOb(EventID.HomeTravel_RefreshCityMapByCityId, p1);
					});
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
		};
		homeTravelStartNetTask.Start();
	}

	private void InitData(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_uiParam = uIIntentCustom.GetClassParam<TravelEndUIParam>("data");
		m_travelBuilding = m_playerContext.GamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
	}

	public void Quit()
	{
		bool autoCompleteNext = m_uiParam != null && m_uiParam.AutoCompleteNext;
		PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
			ReturnPrevUITask();
			if (autoCompleteNext)
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.HomeTravel_AutoCompleteNext);
			}
		});
	}

	public void RefreshViews()
	{
		if (m_uiParam != null && m_uiParam.HistoryInfo != null)
		{
			RefreshCityInfos();
			RefreshHeroInfos();
			RefreshAchievements();
			RefreshRewards();
			RefreshAgainBtn();
		}
	}

	public void RefreshCityInfos()
	{
		int cityId = m_uiParam.HistoryInfo.CityId;
		ConfigDataHomeTravelCityInfo configDataHomeTravelCityInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCityInfo(cityId);
		m_uiCtrl.SetCityName(configDataHomeTravelCityInfo.GetLocName());
		HomeTravelCityInfo cityInfo = m_travelBuilding.GetCityInfo(cityId);
		m_uiCtrl.SetCityLevelText(cityInfo.Level);
		if (m_travelBuilding.IsCityLevelMax(cityId))
		{
			m_uiCtrl.SetCityExpSlider(1f);
			m_uiCtrl.SetCityExpText(ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelLoc11));
			return;
		}
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(cityId, cityInfo.Level);
		if (homeTravelCityLevelConf != null)
		{
			m_uiCtrl.SetCityExpSlider(1f * (float)cityInfo.Exp / (float)homeTravelCityLevelConf.NextLevelNeedExp);
			m_uiCtrl.SetCityExpText(cityInfo.Exp, homeTravelCityLevelConf.NextLevelNeedExp);
		}
		else
		{
			m_uiCtrl.SetCityExpSlider(1f);
			m_uiCtrl.SetCityExpText(cityInfo.Exp, 0);
		}
	}

	public void RefreshHeroInfos()
	{
		HomeTravelHistoryInfo historyInfo = m_uiParam.HistoryInfo;
		m_uiCtrl.HideAllHeroCards();
		for (int i = 0; i < historyInfo.CharacterIds.Count; i++)
		{
			int num = historyInfo.CharacterIds.get_Item(i);
			HomeTravelCharacterInfo characterInfo = m_travelBuilding.GetCharacterInfo(num);
			TravelEndHeroCard travelEndHeroCard = (m_uiCtrl.m_heroCards.IsIndexValid(i) ? m_uiCtrl.m_heroCards.get_Item(i) : m_uiCtrl.CreateHeroCard());
			travelEndHeroCard.SetActive(p1: true);
			travelEndHeroCard.SetLeaderStyle(i == 0);
			UIUtility.SetHeadIcon(travelEndHeroCard.m_imgHead, num);
			travelEndHeroCard.SetLevelText(characterInfo.Level);
			travelEndHeroCard.SetExpIncreaseText(historyInfo.CharacterExp);
			if (m_travelBuilding.IsCharacterLevelMax(num))
			{
				travelEndHeroCard.SetExpSlider(1f);
				continue;
			}
			ConfigDataHomeTravelCharacterLevelInfo configDataHomeTravelCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterLevelInfo(characterInfo.Level);
			travelEndHeroCard.SetExpSlider((configDataHomeTravelCharacterLevelInfo == null) ? 1f : (1f * (float)characterInfo.Exp / (float)configDataHomeTravelCharacterLevelInfo.NextLevelNeedExp));
		}
	}

	public void RefreshAchievements()
	{
		List<HomeTravelEventTextHistoryInfo> eventTextInfos = m_uiParam.HistoryInfo.EventTextInfos;
		int num = eventTextInfos?.Count ?? 0;
		m_uiCtrl.HideAllAchievementCards();
		for (int i = 0; i < num; i++)
		{
			HomeTravelEventTextHistoryInfo homeTravelEventTextHistoryInfo = eventTextInfos.get_Item(i);
			ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(homeTravelEventTextHistoryInfo.AchievementId);
			if (configDataHomeTravelAchievementInfo != null)
			{
				bool isNewAchievement = homeTravelEventTextHistoryInfo.IsNewAchievement;
				TravelLogAchievementItem travelLogAchievementItem = ((!m_uiCtrl.m_achievementCards.IsIndexValid(i)) ? TravelLogAchievementItem.Create(m_uiCtrl.m_prefabAchievement, m_uiCtrl.m_achievementLayout.transform, m_uiCtrl.m_achievementCards) : m_uiCtrl.m_achievementCards.get_Item(i));
				travelLogAchievementItem.SetActive(p1: true);
				travelLogAchievementItem.Inflate(configDataHomeTravelAchievementInfo.GetLocTitle(), isNewAchievement);
			}
		}
		Log($"RefreshAchievementsLayout {num}");
	}

	public void RefreshRewards()
	{
		HomeTravelHistoryInfo historyInfo = m_uiParam.HistoryInfo;
		List<ItemInfo> list = BagItemHelper._0024XmB(historyInfo.CityReward);
		list.RemoveAll((ItemInfo p1) => p1.Count <= 0);
		List<ItemInfo> eventRewards = new List<ItemInfo>();
		historyInfo.EventTextInfos.ForEach((HomeTravelEventTextHistoryInfo p1) =>
		{
			eventRewards.AddRange(p1.Reward);
		});
		eventRewards.AddRange(historyInfo.CitySpecialReward);
		eventRewards = BagItemHelper._0024XmB(eventRewards);
		eventRewards.RemoveAll((ItemInfo p1) => p1.Count <= 0);
		int count = list.Count;
		int count2 = eventRewards.Count;
		int num = count + count2;
		Log($"| {count} | {count2} & {historyInfo.CitySpecialReward.Count} |");
		for (int num2 = 0; num2 < num; num2++)
		{
			ItemInfo itemInfo = null;
			RewardItemWithTagUIController.ERewardState eRewardState = RewardItemWithTagUIController.ERewardState.Travel;
			try
			{
				if (num2 >= 0 && num2 <= count - 1)
				{
					eRewardState = RewardItemWithTagUIController.ERewardState.Travel;
					itemInfo = list.get_Item(num2);
				}
				else if (num2 >= count && num2 <= num - 1)
				{
					eRewardState = RewardItemWithTagUIController.ERewardState.Unexpected;
					itemInfo = eventRewards.get_Item(num2 - count);
				}
			}
			catch (Exception ex)
			{
				Log(ex.ToString(), p2: true);
			}
			if (itemInfo != null)
			{
				RewardItemWithTagUIController rewardItemWithTagUIController;
				if (m_uiCtrl.m_rewardTagCtrlList.IsIndexValid(num2))
				{
					rewardItemWithTagUIController = m_uiCtrl.m_rewardTagCtrlList.get_Item(num2);
				}
				else
				{
					rewardItemWithTagUIController = UIUtility.AttachRewardItemWithTagCtrl(m_uiCtrl.m_rewardLayout, p2: true, p3: true);
					m_uiCtrl.m_rewardTagCtrlList.Add(rewardItemWithTagUIController);
				}
				rewardItemWithTagUIController.SetActiveSafely(p2: true);
				rewardItemWithTagUIController.Init();
				rewardItemWithTagUIController.ItemCtrl.SetItemInfo(itemInfo);
				rewardItemWithTagUIController.SetRewardState(eRewardState);
				m_uiCtrl.AdjustRewardTagPos(rewardItemWithTagUIController, eRewardState);
			}
		}
		for (int num3 = num; num3 < m_uiCtrl.m_rewardTagCtrlList.Count; num3++)
		{
			m_uiCtrl.m_rewardTagCtrlList.get_Item(num3).SetActiveSafely(p2: false);
		}
		m_uiCtrl.AdjustRewardLayout(num);
	}

	public void RefreshAgainBtn()
	{
		bool p = true;
		if (m_uiParam.HistoryInfo.CustomId != 0)
		{
			ConfigDataHomeTravelFirstCustomInfo configDataHomeTravelFirstCustomInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelFirstCustomInfo(m_uiParam.HistoryInfo.CustomId);
			if (configDataHomeTravelFirstCustomInfo != null && configDataHomeTravelFirstCustomInfo.ID == 1)
			{
				p = false;
			}
		}
		m_uiCtrl.m_btnAgain.SetActiveSafely(p);
	}
}
