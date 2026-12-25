using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HomeXianLinMainUITask(string p1) : UITask(typeof(HomeXianLinMainUITask).Name)
{
	private float m_tickTime;

	private List<ItemInfo> m_itemInfos = new List<ItemInfo>();

	private HomeXianLinMainUIController m_mainCtrl;

	private HomeAutoData m_autoData;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HomeXianLinMainUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuaJingXianLing_ABS/HuaJingXianLingMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeXianLinMainUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeXianLinMainUIController"),
			m_ctrlName = "HomeXianLinMainUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HomeXianLinMainUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(HomeXianLinMainUITask).Name);
		return UIManager.Instance.StartUITask(p2, p2: true) as HomeXianLinMainUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
		}
		base.OnStop();
	}

	protected override void ClearAllContextAndRes()
	{
		m_mainCtrl.EventFuncClick = null;
		m_mainCtrl.EventHeroItemClick = null;
		m_mainCtrl.EventItemClick = null;
		m_mainCtrl.m_xianLinStoreCtrl.EventOnRewardCb = null;
		Singleton<EventManager>.Instance._0024Yob(EventID.HomeAuto_Update, OnHomeAutoUpdate);
		base.ClearAllContextAndRes();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HomeXianLinMainUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_settingButton", OnSettingClick);
			m_mainCtrl.SetButtonClickListener("m_presentButton", OnPresentClick);
			m_mainCtrl.SetButtonClickListener("m_tuoGuanButton", OnAutoClick);
			m_mainCtrl.SetButtonClickListener("m_bubbleButton", OnBubbleClick);
			m_mainCtrl.EventFuncClick = OnFuncClick;
			m_mainCtrl.EventHeroItemClick = OnHeroClick;
			m_mainCtrl.EventItemClick = OnItemClick;
			m_mainCtrl.m_xianLinStoreCtrl.EventOnRewardCb = OnRewardCb;
		}
		Singleton<EventManager>.Instance._0024wob(EventID.HomeAuto_Update, OnHomeAutoUpdate);
	}

	private void OnHomeAutoUpdate()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_autoData = GameStaticVar.gamePlayer._0024nce();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		HomeUtility.UpdateHomeRedPoint();
		m_mainCtrl.UpdateView(m_autoData);
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnSettingClick(UIControllerBase p1)
	{
		HomeXianSetUITask.StartUITask(m_currIntent);
	}

	private void OnPresentClick(UIControllerBase p1)
	{
		if (!UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeReputation))
		{
			Pause();
			HomeHeroReputationUITask.StartTask(m_currIntent);
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		float deltaTime = Time.deltaTime;
		if (m_mainCtrl != null && m_tickTime >= 60f)
		{
			m_mainCtrl.m_xianLinStoreCtrl.ShowItem(m_autoData);
			m_tickTime = 0f;
		}
		m_tickTime += deltaTime;
	}

	private void OnRewardCb()
	{
		DateTime dateTime = m_autoData.StartTime.AddSeconds(ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeAutoProductIntervalTime));
		if (!(GameStaticVar.playerContext.GetCurrServerTime() > dateTime))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelSetTip10);
		}
		else
		{
			HomeUtility.CheckAutoReward(HomeAutoGetRewardNetTask);
		}
	}

	private void OnItemClick(HomeBuilding p1)
	{
		if (p1 != null)
		{
			if (p1.BuildingType == HomeBuildingType.HomeBuildingType_Travel)
			{
				HomeXianLinYouLiOutputUITask.StartUITask();
			}
			else
			{
				DishOutputTipUITask.StartUITask();
			}
		}
	}

	private void OnFuncClick(HomeBuilding p1)
	{
		HomeBuildingClick(p1.GetBuildingType());
	}

	private void OnHeroClick(StaticActor p1)
	{
		if (!m_autoData.IsAuto)
		{
			MessageBox.Show(StringTableId.StringTableId_HomeTravelSetTip6, OnNoAutoHeroClick, null);
		}
		else
		{
			HomeXianLianTravelSetUITask.StartTask(m_currIntent);
		}
	}

	private void OnNoAutoHeroClick()
	{
		OnAutoClick(null);
	}

	private void OnAutoClick(UIControllerBase p1)
	{
		if (m_autoData.IsAuto)
		{
			StopBuildingAutoCloseNetTask();
			return;
		}
		TravelHomeBuilding travelBuilding = m_playerContext.GamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		List<int> p2 = new List<int>();
		List<int> p3 = new List<int>();
		bool autoMutex = m_playerContext.GamePlayer._0024HCe(out var _, out p2, out p3);
		if (travelBuilding.m_delegates.Count == 0 && Enumerable.Count(p3) == 0 && p2.Count == 0)
		{
			StartBuildingAutoOpenNetTask();
			return;
		}
		MessageBox.Show(StringTableId.StringTableId_HomeTravelSetTip5, () =>
		{
			OnCloseTravel(travelBuilding.m_delegates.Count != 0, autoMutex);
		}, null);
	}

	private void OnCloseTravel(bool p1, bool p2)
	{
		if (p1 & p2)
		{
			StartBuildingPlantCancelNetTask((HomePlantCancelAllTask homePlantCancelAllTask) =>
			{
				StartBuildingTravelEndNetTask((HomeTravelCancelAllTask homeTravelCancelAllTask) =>
				{
					List<BagItem> list = new List<BagItem>();
					if (homePlantCancelAllTask.m_rewardItems != null)
					{
						foreach (KeyValuePair<int, List<BagItem>> rewardItem in homePlantCancelAllTask.m_rewardItems)
						{
							list.AddRange(rewardItem.Value);
						}
					}
					list.AddRange(homeTravelCancelAllTask.m_items);
					if (list.Count != 0)
					{
						ShowRewardUITask.StartUITask(homeTravelCancelAllTask.m_items);
					}
					StartBuildingAutoOpenNetTask();
				});
			});
			return;
		}
		if (p1)
		{
			StartBuildingTravelEndNetTask((HomeTravelCancelAllTask homeTravelCancelAllTask) =>
			{
				if (homeTravelCancelAllTask.m_items.Count != 0)
				{
					ShowRewardUITask.StartUITask(homeTravelCancelAllTask.m_items);
				}
				StartBuildingAutoOpenNetTask();
			});
			return;
		}
		StartBuildingPlantCancelNetTask((HomePlantCancelAllTask homePlantCancelAllTask) =>
		{
			if (homePlantCancelAllTask.m_items.Count != 0)
			{
				ShowRewardUITask.StartUITask(homePlantCancelAllTask.m_items);
			}
			StartBuildingAutoOpenNetTask();
		});
	}

	private void OnBubbleClick(UIControllerBase p1)
	{
		IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> enumerable = GameStaticVar.gamePlayer._0024fce();
		List<int> list = new List<int>();
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in enumerable)
		{
			if (item.Value.HasGift)
			{
				list.Add((int)item.Key);
			}
		}
		GetHomeSceneObjectGiftNetTask getHomeSceneObjectGiftNetTask = new GetHomeSceneObjectGiftNetTask(list);
		getHomeSceneObjectGiftNetTask.EventOnStop += (Task task) =>
		{
			GetHomeSceneObjectGiftNetTask getHomeSceneObjectGiftNetTask2 = task as GetHomeSceneObjectGiftNetTask;
			if (getHomeSceneObjectGiftNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(getHomeSceneObjectGiftNetTask2.Result);
			}
			else
			{
				if (getHomeSceneObjectGiftNetTask2.m_rewardItems != null && getHomeSceneObjectGiftNetTask2.m_rewardItems.Count > 0)
				{
					ShowRewardUITask.StartUITask(getHomeSceneObjectGiftNetTask2.m_rewardItems);
				}
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024bOb(EventID.HomeBuilding_Refresh);
			}
		};
		getHomeSceneObjectGiftNetTask.Start();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void StartBuildingAutoOpenNetTask()
	{
		HomeBuildingAutoOpenNetTask homeBuildingAutoOpenNetTask = new HomeBuildingAutoOpenNetTask();
		homeBuildingAutoOpenNetTask.EventOnStop += (Task p1) =>
		{
			HomeBuildingAutoOpenNetTask homeBuildingAutoOpenNetTask2 = p1 as HomeBuildingAutoOpenNetTask;
			if (homeBuildingAutoOpenNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(homeBuildingAutoOpenNetTask2.Result);
			}
			else
			{
				StartUpdatePipeLine();
			}
		};
		homeBuildingAutoOpenNetTask.Start();
	}

	private void StartBuildingTravelEndNetTask(Action<HomeTravelCancelAllTask> p1)
	{
		HomeTravelCancelAllTask homeTravelCancelAllTask = new HomeTravelCancelAllTask();
		homeTravelCancelAllTask.EventOnStop += (Task task) =>
		{
			HomeTravelCancelAllTask homeTravelCancelAllTask2 = task as HomeTravelCancelAllTask;
			if (homeTravelCancelAllTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(homeTravelCancelAllTask2.Result);
			}
			else if (p1 != null)
			{
				p1(homeTravelCancelAllTask2);
			}
		};
		homeTravelCancelAllTask.Start();
	}

	private void StartBuildingPlantCancelNetTask(Action<HomePlantCancelAllTask> p1)
	{
		HomePlantCancelAllTask homePlantCancelAllTask = new HomePlantCancelAllTask();
		homePlantCancelAllTask.EventOnStop += (Task task) =>
		{
			HomePlantCancelAllTask homePlantCancelAllTask2 = task as HomePlantCancelAllTask;
			if (homePlantCancelAllTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(homePlantCancelAllTask2.Result);
			}
			else if (p1 != null)
			{
				p1(homePlantCancelAllTask2);
			}
		};
		homePlantCancelAllTask.Start();
	}

	private void StopBuildingAutoCloseNetTask()
	{
		HomeBuildingAutoCloseNetTask homeBuildingAutoCloseNetTask = new HomeBuildingAutoCloseNetTask();
		homeBuildingAutoCloseNetTask.EventOnStop += (Task p1) =>
		{
			HomeBuildingAutoCloseNetTask homeBuildingAutoCloseNetTask2 = p1 as HomeBuildingAutoCloseNetTask;
			if (homeBuildingAutoCloseNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(homeBuildingAutoCloseNetTask2.Result);
			}
			else
			{
				_ = homeBuildingAutoCloseNetTask2.m_items.Count;
				if (homeBuildingAutoCloseNetTask2.m_items.Count > 0)
				{
					ShowRewardUITask.StartUITask(homeBuildingAutoCloseNetTask2.m_items);
				}
				StartUpdatePipeLine();
			}
		};
		homeBuildingAutoCloseNetTask.Start();
	}

	private void HomeAutoGetRewardNetTask()
	{
		HomeAutoGetRewardNetTask homeAutoGetRewardNetTask = new HomeAutoGetRewardNetTask();
		homeAutoGetRewardNetTask.EventOnStop += (Task p1) =>
		{
			HomeAutoGetRewardNetTask homeAutoGetRewardNetTask2 = p1 as HomeAutoGetRewardNetTask;
			if (homeAutoGetRewardNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(homeAutoGetRewardNetTask2.Result);
			}
			else
			{
				if (homeAutoGetRewardNetTask2.m_items.Count != 0)
				{
					ShowRewardUITask.StartUITask(homeAutoGetRewardNetTask2.m_items);
				}
				StartUpdatePipeLine();
			}
		};
		homeAutoGetRewardNetTask.Start();
	}

	private void HomeBuildingClick(HomeBuildingType p1)
	{
		if (!HomeUtility.CanShowBuildSign(p1))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelSetTip8);
			return;
		}
		if (!HomeUtility.IsEntryBuildingType(p1))
		{
			IHomeBuilding homeBuilding = m_playerContext.GamePlayer._0024bce<IHomeBuilding>(p1);
			if (homeBuilding != null)
			{
				switch (homeBuilding.GetState(m_playerContext.GetCurrServerTime()))
				{
				case HomeBuildingState.LevelUpTimeEnd:
					StartUpgradeCompleteNetTask(homeBuilding.GetId());
					return;
				case HomeBuildingState.Unlock:
				case HomeBuildingState.Normal:
				{
					if (homeBuilding.GetLevel() == 0 && GameStaticVar.gamePlayer._0024cce(homeBuilding.GetId(), out var _))
					{
						BuildingUpgradeDescUITask.StartUITask(m_currIntent, homeBuilding.GetBuildingType());
						return;
					}
					break;
				}
				}
			}
		}
		if (HomeUtility.IsFuncBuildingType(p1))
		{
			BuildingUpgradePopUpUITask.StartUITask(p1);
			return;
		}
		switch (p1)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FlowerPool))
			{
				break;
			}
			StartShowFadeOutLoadingFadeIn(() =>
			{
				FlowerPoolUITask.StartUITask(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(FlowerPoolUITask));
					Pause();
				});
			});
			break;
		case HomeBuildingType.HomeBuildingType_Store:
			StartShowFadeOutLoadingFadeIn(() =>
			{
				HomeStoreUITask.StartUITask(StoreId.StoreId_HomeJournalStore, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(HomeStoreUITask));
					Pause();
				}, m_currIntent);
			});
			break;
		case HomeBuildingType.HomeBuildingType_WareHouse:
			StartShowFadeOutLoadingFadeIn(() =>
			{
				HomeBagUITask.StartUITask(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(HomeBagUITask));
					Pause();
				});
			});
			break;
		case HomeBuildingType.HomeBuildingType_Travel:
			OnClickTravelBuilding();
			break;
		case HomeBuildingType.HomeBuildingType_Plant:
			OnClickHomePlantBuilding();
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			OnClickCookingBuilding();
			break;
		case HomeBuildingType.HomeBuildingType_MusicGame:
			OnClickMusicGameBuilding();
			break;
		case HomeBuildingType.HomeBuildingType_MusicChange:
			OnClickBGMBuilding();
			break;
		default:
			Debug.LogError("OnHomeBuildingClick , type is " + p1);
			break;
		}
	}

	private void OnClickHomePlantBuilding()
	{
		if (!FarmUtility.IsFuncOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			FarmUITask.StartTask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FarmUITask));
				Pause();
			});
		});
	}

	private void OnClickCookingBuilding()
	{
		if (!MiniGameUtility.IsMiniGameOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			CookingMiniGameEntryUITask.StartUITask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(CookingMiniGameEntryUITask));
				Pause();
			});
		});
	}

	private void OnClickTravelBuilding()
	{
		if (!TravelUITask.CheckOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			TravelUITask.StartTask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(TravelUITask));
				Pause();
			});
		});
	}

	private void OnClickMusicGameBuilding()
	{
		if (!MusicGameUITask.CheckOpen(p1: true))
		{
			return;
		}
		StartShowFadeOutLoadingFadeIn(() =>
		{
			MusicGameUITask.StartTask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(MusicGameUITask));
				Pause();
			});
		});
	}

	private void OnClickBGMBuilding()
	{
		HomeBGMUITask.StartTask(m_currIntent);
	}

	public void StartShowFadeOutLoadingFadeIn(Action p1, FadeStyle p2 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p1, p2);
	}

	private void StartUpgradeCompleteNetTask(int p1)
	{
		HomeMainUITask homeMainUITask = UIUtility.FindUITaskWithType<HomeMainUITask>();
		if (homeMainUITask != null)
		{
			Stop();
			homeMainUITask.StartUpgradeCompleteNetTask(p1);
			return;
		}
		HomeBuildingUpgradeCompleteNetTask homeBuildingUpgradeCompleteNetTask = new HomeBuildingUpgradeCompleteNetTask(p1);
		homeBuildingUpgradeCompleteNetTask.EventOnStop += (Task task) =>
		{
			HomeBuildingUpgradeCompleteNetTask homeBuildingUpgradeCompleteNetTask2 = task as HomeBuildingUpgradeCompleteNetTask;
			if (homeBuildingUpgradeCompleteNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(homeBuildingUpgradeCompleteNetTask2.Result);
			}
			else
			{
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024bOb(EventID.HomeBuilding_Refresh);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTip2);
			}
		};
		homeBuildingUpgradeCompleteNetTask.Start();
	}
}
