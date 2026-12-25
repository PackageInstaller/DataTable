using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public sealed class SouShenEntryUITask(string p1) : UITask(typeof(SouShenEntryUITask).Name)
{
	private SouShenEntryUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenEntryUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodCollectionEntryPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenEntryUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenEntryUIController"),
			m_ctrlName = "SouShenEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("soushenentry", "搜神总入口", new string[] { })]
	public static SouShenEntryUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(SouShenEntryUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as SouShenEntryUITask;
	}

	public static bool HasRootRedPoint()
	{
		PlayerBasicRedPointInfo playerBasicRedPointInfo = GameStaticVar.gamePlayer._0024WkD();
		if (playerBasicRedPointInfo != null && playerBasicRedPointInfo.Inited && !playerBasicRedPointInfo._0024yKb(RedPointType.RedPointType_Card))
		{
			return false;
		}
		MentorVolumeUITask.UpdateRedPoint();
		HallUtils.UpdateRedPoint();
		bool flag = XiYouRogueEnterUIUtil.IsMissionComplete();
		bool flag2 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall) > 0;
		bool flag3 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_MENTORVOLUME) > 0;
		return !GameStaticVar.gamePlayer._0024XaD(GameFunctionType.GameFunctionType_SouShenEntry) | flag | flag2 | flag3;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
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
		m_mainCtrl = m_uiCtrlArray[0] as SouShenEntryUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = OnCloseBtnClick;
			m_mainCtrl.ActionOnEntrySouShenMap = OnEntrySouShenMap;
			m_mainCtrl.ActionOnCurrencyItemClick = OnCurrencyItemClick;
			m_mainCtrl.ActionOnQuickEnterClick = OnQuickEnterClick;
			m_mainCtrl.ActionOnRogueLickClick = OnRougeLikeClick;
			m_mainCtrl.ActionOnSouShenPVPClick = OnShowSouShenPvP;
			m_mainCtrl.ActionOnSouShenPVPRewardClick = OnWeekFirstRewardButtonClick;
			m_mainCtrl.ActionOnCardShopClick = OnCardShopClick;
			m_mainCtrl.SetButtonClickListener("m_cardLibraryBtn", OnCardLibraryButtonClick);
			m_mainCtrl.SetButtonClickListener("m_travelBtn", OnTravelButtonClick);
		}
	}

	protected override void UpdateView()
	{
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.ShowUI(p);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		SouShenUIUtility.UpdateRedPoint();
		GameStaticVar.gamePlayer._0024ZaD(GameFunctionType.GameFunctionType_SouShenEntry, 1);
	}

	private void OnTravelButtonClick(UIControllerBase p1)
	{
		if (TravelMissionUITask.IsOpen(p1: true))
		{
			TravelMissionUITask.StartUITask(m_currIntent);
			Pause();
		}
	}

	private void OnCardLibraryButtonClick(UIControllerBase p1)
	{
		SouShenCardLibraryUITask.StartUITask(m_currIntent, SouShenCardType.SouShenCardType_Monster);
		Pause();
	}

	private void OnCloseBtnClick()
	{
		m_mainCtrl.CloseUI(() =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnQuickEnterClick()
	{
		QuickEnterUITask.SetBelongUITask(this);
	}

	private void OnCurrencyItemClick(int p1, ItemType p2)
	{
		ItemGetApproachUITask.StartUITask(p2, p1, CurrentIntent);
	}

	private void OnEntrySouShenMap()
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			SouShenUIUtility.EnterSouShenMap(CurrentIntent, Pause);
		});
	}

	private void OnRougeLikeClick()
	{
		if (!XiYouRogueUIUtil.IsVeteran())
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				XiYouBeginnerTipUITask.StartUITask(CurrentIntent, Pause);
			});
			return;
		}
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			XiYouRogueEnterUITask.StartRogue(CurrentIntent);
			Pause();
		});
	}

	private void OnShowSouShenPvP()
	{
		if (SouShenPvPUITask.IsPvPFuncOpen(p1: true))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
				SouShenPvPUITask.StartUITask(CurrentIntent);
			});
		}
	}

	private void OnWeekFirstRewardButtonClick()
	{
		int p = 0;
		if (GameStaticVar.gamePlayer._0024tFe(out p))
		{
			SouShenPvpGetWeekRewardNetTask souShenPvpGetWeekRewardNetTask = new SouShenPvpGetWeekRewardNetTask();
			souShenPvpGetWeekRewardNetTask.EventOnStop += (Task task) =>
			{
				SouShenPvpGetWeekRewardNetTask souShenPvpGetWeekRewardNetTask2 = task as SouShenPvpGetWeekRewardNetTask;
				if (souShenPvpGetWeekRewardNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(souShenPvpGetWeekRewardNetTask2.Result, TipWindowUITask.TipType.Normal);
					Debug.LogError("SouShenEntryUITask.OnWeekFirstRewardButtonClick fail");
				}
				else
				{
					List<int> cardsPool = new List<int>(8);
					bool flag = false;
					foreach (BagItem reward in souShenPvpGetWeekRewardNetTask2.Rewards)
					{
						if (reward.m_type == ItemType.ItemType_SouShenOriginalCard && reward.ItemConfig.FunParams.Count > 0)
						{
							cardsPool.Add(reward.ItemConfig.FunParams.get_Item(0));
						}
						else
						{
							flag = true;
						}
					}
					if (flag)
					{
						ShowRewardUITask.StartUITask(souShenPvpGetWeekRewardNetTask2.Rewards, p2: false, () =>
						{
							if (cardsPool.Count > 0)
							{
								SouShenLotteryUITask.StartTask(cardsPool, cardsPool, p3: false);
							}
						});
					}
					else if (cardsPool.Count > 0)
					{
						SouShenLotteryUITask.StartTask(cardsPool, cardsPool, p3: false);
					}
					StartUpdatePipeLine();
				}
			};
			souShenPvpGetWeekRewardNetTask.Start();
			return;
		}
		ConfigDataSouShenPVPConstInfo value = ConfigDataLoader.Instance.GetAllConfigDataSouShenPVPConstInfo().LastOrDefault().Value;
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(value.weekFirstWinReward, list);
		List<BagItem> list2 = new List<BagItem>();
		foreach (ItemInfo item in list)
		{
			list2.Add(new BagItem(item.ItemType, item.ItemId, item.Count));
		}
		PreviewRewardUITask.StartUITask(m_currIntent, list2);
	}

	private void OnCardShopClick()
	{
		SouShenSelectCardUITask.StartUITask(CurrentIntent, (bool p1) =>
		{
			if (p1)
			{
				Pause();
			}
		});
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_HuanHaiMiCheng");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
