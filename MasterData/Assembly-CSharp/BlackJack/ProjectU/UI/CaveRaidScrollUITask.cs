using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CaveRaidScrollUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidScrollUILayer",
			m_layerResPath = ConstDefine.m_caveRaidScrollResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[8]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidScrollUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidScrollUIController"),
			m_ctrlName = "CaveRaidScrollUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidScrollUILayer",
			m_attachPath = "./EventSelectGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidEventSelectUIController"),
			m_ctrlName = "CaveRaidEventSelectUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidScrollUILayer",
			m_attachPath = "./DialogGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidDialogUIController"),
			m_ctrlName = "CaveRaidDialogUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidScrollUILayer",
			m_attachPath = "./LevelInfo",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidLevelInfoUIController"),
			m_ctrlName = "CaveRaidLevelInfoUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidScrollUILayer",
			m_attachPath = "./LotteryGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidLotteryUIController"),
			m_ctrlName = "CaveRaidLotteryUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidScrollUILayer",
			m_attachPath = "./Margin",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidActorListUIController"),
			m_ctrlName = "CaveRaidActorListUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidScrollUILayer",
			m_attachPath = "./BattleChoiceGroup",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidBattleChoiceUIController"),
			m_ctrlName = "CaveRaidBattleChoiceUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidScrollUILayer",
			m_attachPath = "./BuffTip",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidBuffTipUIController"),
			m_ctrlName = "CaveRaidBuffTipUIController"
		}
	};

	private CaveRaidScrollUIController m_mainCtrl;

	private CaveRaidEventSelectUIController m_selectCtrl;

	private CaveRaidDialogUIController m_dialogCtrl;

	private CaveRaidLevelInfoUIController m_levelCtrl;

	private CaveRaidLotteryUIController m_lotteryCtrl;

	private CaveRaidBattleChoiceUIController m_battleChoiceCtrl;

	private CaveRaidActorListUIController m_actorListCtrl;

	private CaveRaidBuffTipUIController m_buffTipCtrl;

	private CaveRaidInfo m_info;

	private bool m_needJump;

	private CaveRaidSceneTask m_sceneTask;

	private bool m_waitLoadScene;

	private BattleResultDataCollection m_collection;

	private CaveRaidProcesserChapterGroup m_groupProcesser;

	private CaveRaidProcesserContext m_processerContext = new CaveRaidProcesserContext();

	private CaveRaidBattleNodeInfo m_curBattleNodeInfo;

	private bool m_returnHome;

	private bool m_needReturnCamp;

	private bool m_isEventBtnShow;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidScrollUITask StartTask(UIIntent p1, bool p2, BattleResultDataCollection p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CaveRaidScrollUITask).Name);
		uIIntentReturnable.SetParam("needJump", p2);
		uIIntentReturnable.SetParam("collection", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is CaveRaidScrollUITask result))
		{
			Debug.LogError("start CaveRaidScrollUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidScrollUITask(string p1)
		: base(p1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.ResetStaticTimeScale(ETimeScaleId.CaveRaid);
		base.OnStop();
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.ResetStaticTimeScale(ETimeScaleId.CaveRaid);
		base.OnPause();
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_QianNianZhiYou");
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_info = p1.GetClassParam<CaveRaidInfo>("info");
		m_needJump = p1.GetStructParam<bool>("needJump");
		m_collection = p1.GetClassParam<BattleResultDataCollection>("collection");
		p1.SetParam("collection", null);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidScrollUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
			m_mainCtrl.actionOnRewardPreviewBtnClicked = OnRewardPreviewBtnClicked;
			m_mainCtrl.actionOnCollectionBtnClicked = OnCollectionBtnClicked;
			m_mainCtrl.actionOnBattleBtnClicked = OnBattleBtnClicked;
			m_mainCtrl.actionOnEventBtnClicked = OnEventBtnClicked;
			m_mainCtrl.actionOnPickBtnClicked = OnPickBtnClicked;
			m_mainCtrl.actionOnItemClicked = OnItemClicked;
			m_mainCtrl.actionOnSpeedBtnClicked = OnSpeedBtnClicked;
			m_mainCtrl.actionOnTeamBtnClicked = OnTeamBtnClicked;
			m_mainCtrl.actionOnExplainBtnClicked = OnExplainBtnClicked;
		}
		m_selectCtrl = m_uiCtrlArray[1] as CaveRaidEventSelectUIController;
		if (m_selectCtrl != null)
		{
			m_selectCtrl.actionOnEventSelectBtnClicked = OnEventSelectBtnClicked;
		}
		m_dialogCtrl = m_uiCtrlArray[2] as CaveRaidDialogUIController;
		if (m_dialogCtrl != null)
		{
			m_dialogCtrl.actionOnSelectionClicked = OnDialogSelectBtnClicked;
			m_dialogCtrl.actionOnReturnBtnClicked = OnDialogReturnBtnClicked;
		}
		m_levelCtrl = m_uiCtrlArray[3] as CaveRaidLevelInfoUIController;
		if (m_levelCtrl != null)
		{
			m_levelCtrl.actionOnStartBtnClicked = OnLevelStartBtnClicked;
			m_levelCtrl.actionOnItemClicked = OnLevelItemClicked;
			m_levelCtrl.actionOnCloseEnd = OnLevelCloseEnd;
		}
		m_lotteryCtrl = m_uiCtrlArray[4] as CaveRaidLotteryUIController;
		if (m_lotteryCtrl != null)
		{
			m_lotteryCtrl.actionOnConfirmBtnClicked = OnLotteryConfirmBtnClicked;
			m_lotteryCtrl.actionOnCancelBtnClicked = OnLotteryCancelBtnClicked;
			m_lotteryCtrl.actionOnReturnBtnClicked = OnLotteryReturnBtnClicked;
		}
		m_actorListCtrl = m_uiCtrlArray[5] as CaveRaidActorListUIController;
		if (m_actorListCtrl != null)
		{
			m_actorListCtrl.actionOnActorItemClicked = OnActorListItemClicked;
			m_actorListCtrl.actionOnCloseBtnClicked = OnActorListCloseBtnClicked;
		}
		m_battleChoiceCtrl = m_uiCtrlArray[6] as CaveRaidBattleChoiceUIController;
		if (m_battleChoiceCtrl != null)
		{
			m_battleChoiceCtrl.actionOnExportBtnClicked = OnBattleChoiceExportBtnClicked;
			m_battleChoiceCtrl.actionOnFreeBtnClicked = OnBattleChoiceFreeBtnClicked;
			m_battleChoiceCtrl.actionOnReturnBtnClicked = OnBattleChoiceReturnBtnClicked;
		}
		m_buffTipCtrl = m_uiCtrlArray[7] as CaveRaidBuffTipUIController;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
			m_mainCtrl.actionOnRewardPreviewBtnClicked = null;
			m_mainCtrl.actionOnCollectionBtnClicked = null;
			m_mainCtrl.actionOnBattleBtnClicked = null;
			m_mainCtrl.actionOnEventBtnClicked = null;
			m_mainCtrl.actionOnPickBtnClicked = null;
			m_mainCtrl.actionOnItemClicked = null;
			m_mainCtrl.actionOnSpeedBtnClicked = null;
			m_mainCtrl.actionOnTeamBtnClicked = null;
			m_mainCtrl.actionOnExplainBtnClicked = null;
		}
		if (m_selectCtrl != null)
		{
			m_selectCtrl.actionOnEventSelectBtnClicked = null;
		}
		if (m_dialogCtrl != null)
		{
			m_dialogCtrl.actionOnSelectionClicked = null;
			m_dialogCtrl.actionOnReturnBtnClicked = null;
		}
		if (m_levelCtrl != null)
		{
			m_levelCtrl.actionOnStartBtnClicked = null;
			m_levelCtrl.actionOnItemClicked = null;
			m_levelCtrl.actionOnCloseEnd = null;
		}
		if (m_lotteryCtrl != null)
		{
			m_lotteryCtrl.actionOnConfirmBtnClicked = null;
			m_lotteryCtrl.actionOnCancelBtnClicked = null;
			m_lotteryCtrl.actionOnReturnBtnClicked = null;
		}
		if (m_actorListCtrl != null)
		{
			m_actorListCtrl.actionOnActorItemClicked = null;
			m_actorListCtrl.actionOnCloseBtnClicked = null;
		}
		if (m_battleChoiceCtrl != null)
		{
			m_battleChoiceCtrl.actionOnExportBtnClicked = null;
			m_battleChoiceCtrl.actionOnFreeBtnClicked = null;
			m_battleChoiceCtrl.actionOnReturnBtnClicked = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void RegisterListener()
	{
		GameStaticVar.gamePlayer._0024oPd(OnSeasonRefresh);
		Singleton<EventManager>.Instance._0024Wob<float>(EventID.CaveRaid_ScrollPosUpdate, OnScrollPosUpdate);
		Singleton<EventManager>.Instance._0024wob(EventID.CaveRaid_RefreshItemList, OnRefreshItemList);
		Singleton<EventManager>.Instance._0024xob<int, ItemType>(EventID.Bag_ItemUseSuccess, OnItemUseSuccess);
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	private void UnregisterListener()
	{
		GameStaticVar.gamePlayer._0024OPd(OnSeasonRefresh);
		Singleton<EventManager>.Instance._0024zob<float>(EventID.CaveRaid_ScrollPosUpdate, OnScrollPosUpdate);
		Singleton<EventManager>.Instance._0024Yob(EventID.CaveRaid_RefreshItemList, OnRefreshItemList);
		Singleton<EventManager>.Instance._0024Zob<int, ItemType>(EventID.Bag_ItemUseSuccess, OnItemUseSuccess);
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, OnReconnectPlayerInfoInitEnd);
	}

	protected override void UpdateView()
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		m_info = Singleton<UnchartedManager>.Instance.GetGroupItem(GameFunctionType.GameFunctionType_Mountain, projectUPlayerContext.GamePlayer._0024Kzd()) as CaveRaidInfo;
		m_processerContext.uiTask = this;
		m_processerContext.isSkipping = m_needJump;
		m_processerContext.collection = m_collection;
		m_collection = null;
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
		m_returnHome = false;
		if (WorldMapUtil.CurrentStateIsCamp)
		{
			if (CampMapTask.Instance != null)
			{
				m_needReturnCamp = true;
				CampMapTask.Instance.Pause();
			}
		}
		else if (WorldMapUtil.CurrentStateIsActivityCamp)
		{
			if (ActivityCampMapTask.Instance != null)
			{
				m_needReturnCamp = true;
				ActivityCampMapTask.Instance.Pause();
			}
		}
		else if (CommonUITask.Instance.EnterMapType == EnterMapType.Home)
		{
			UIManager.Instance.PauseUITask(typeof(HomeMainUITask).Name);
		}
		else
		{
			m_needReturnCamp = false;
			WorldMapTask.PauseTask();
		}
		m_waitLoadScene = true;
		m_sceneTask = TaskManager.Instance.FindTaskByName<CaveRaidSceneTask>(typeof(CaveRaidSceneTask).Name);
		if (m_sceneTask == null)
		{
			m_sceneTask = new CaveRaidSceneTask(typeof(CaveRaidSceneTask).Name);
			m_sceneTask.Start();
		}
		m_processerContext.sceneTask = m_sceneTask;
		m_mainCtrl.SetSpeedToggle(LocalUserConfig.Instance.Data.CaveRaidSppedUp);
		m_mainCtrl.RefreshItemList();
	}

	protected override void OnTick()
	{
		if (m_sceneTask != null)
		{
			if (m_sceneTask.isLoadComplete && m_waitLoadScene)
			{
				m_sceneTask.RefreshActors();
				m_mainCtrl.SetCamera(m_sceneTask.mainCamera, m_sceneTask.charCamera);
				m_sceneTask.actionOnEnemyClicked = OnEnemyClicked;
				m_sceneTask.actionOnSceneObjClicked = OnSceneObjClicked;
				m_mainCtrl.HideBtns();
				m_isEventBtnShow = false;
				m_selectCtrl.SetActiveSafely(p2: false);
				m_dialogCtrl.SetActiveSafely(p2: false);
				m_levelCtrl.SetActiveSafely(p2: false);
				m_lotteryCtrl.SetActiveSafely(p2: false);
				m_battleChoiceCtrl.SetActiveSafely(p2: false);
				m_actorListCtrl.SetActiveSafely(p2: false);
				m_buffTipCtrl.SetActiveSafely(p2: false);
				m_sceneTask.ClearSceneObj();
				m_sceneTask.SetActive(p1: true);
				m_processerContext.isSkipping = m_needJump;
				m_waitLoadScene = false;
				m_mainCtrl.PlayShow();
				StartProcesser();
			}
			m_sceneTask.Tick(Time.deltaTime);
		}
		base.OnTick();
	}

	public void RefreshChapter(CaveRaidChapterInfo p1, int p2)
	{
		int p3 = m_info.chapterList.IndexOf(p1);
		int count = m_info.chapterList.Count;
		m_mainCtrl.RefreshChapter(p1, p3, count, p2);
	}

	public void SetSliderFillAmmount(CaveRaidNodeInfo p1, float p2)
	{
		m_mainCtrl.SetSliderFillAmmount(p1, p2);
	}

	public void SetSliderItemState(int p1, CaveRaidSliderItemUIController.EState p2)
	{
		m_mainCtrl.SetSliderItemState(p1, p2);
	}

	public void AddSliderNode(int p1, float p2, float p3, float p4, float p5)
	{
		m_mainCtrl.AddSliderNode(p1, p2, p3, p4, p5);
	}

	public void ShowSelectEvent(CaveRaidEventNodeInfo p1)
	{
		m_actorListCtrl.PlayClose(null);
		m_selectCtrl.UpdateView(p1);
		m_mainCtrl.PlayHide();
	}

	public void ShowDialogEvent(CaveRaidEventNodeInfo p1, MountainEventInfo p2)
	{
		m_actorListCtrl.PlayClose(null);
		m_dialogCtrl.UpdateView(p1, p2);
		m_mainCtrl.PlayHide();
	}

	public void ShowBattleChoice(CaveRaidBattleNodeInfo p1)
	{
		m_actorListCtrl.PlayClose(null);
		m_battleChoiceCtrl.PlayShow(p1);
		m_mainCtrl.PlayHide();
	}

	public void ShowPray(MountainEventInfo p1)
	{
		m_mainCtrl.PlayHide();
		CaveRaidPrayUITask.StartTask(p1, () =>
		{
			m_sceneTask.PlayPray(() =>
			{
				m_groupProcesser.Continue("Success");
				m_mainCtrl.RefreshItemList();
			}, p2: false);
			m_mainCtrl.PlayShow();
		}, () =>
		{
			m_groupProcesser.Continue("Fail");
			m_mainCtrl.PlayShow();
		});
	}

	public void ShowShop(MountainEventInfo p1)
	{
		CaveRaidShopUITask.StartTask(p1, () =>
		{
			m_groupProcesser.Continue("Success");
		}, () =>
		{
			m_groupProcesser.Continue("Fail");
		});
	}

	public void ShowMain()
	{
		m_mainCtrl.PlayShow();
	}

	public void ShowLottery(MountainEventInfo p1)
	{
		m_lotteryCtrl.UpdateView(p1);
		m_mainCtrl.PlayHide();
	}

	public void ShowRewards(List<BagItem> p1, Action p2)
	{
		List<BagItem> artifactList = new List<BagItem>();
		foreach (BagItem item in p1)
		{
			if (item.m_type == ItemType.ItemType_MountainArtifact)
			{
				artifactList.Add(item);
			}
		}
		if (artifactList.Count > 0)
		{
			ShowRewardUITask.StartUITask(p1, p2: false, () =>
			{
				CaveRaidRewardFlyUITask.StartTask(artifactList, p2);
			});
		}
		else
		{
			ShowRewardUITask.StartUITask(p1, p2: false, p2);
		}
	}

	public void ShowBattleBtn(CaveRaidBattleNodeInfo p1, Vector3 p2)
	{
		m_curBattleNodeInfo = p1;
		m_mainCtrl.ShowBattleBtn(p1, p2);
	}

	public void ShowEventBtn(Vector3 p1)
	{
		m_mainCtrl.ShowEventBtn(p1);
		m_isEventBtnShow = true;
	}

	public void ShowPickBtn()
	{
		m_mainCtrl.ShowPickBtn();
	}

	public void ShowLevelInfo()
	{
		m_mainCtrl.ShowUseItemTip(p1: true);
		m_levelCtrl.UpdateView(m_curBattleNodeInfo);
		m_mainCtrl.ShowLevelInfo(p1: true);
	}

	private void OnSeasonRefresh(DateTime p1)
	{
		if (State == TaskState.Running)
		{
			HandleReturn();
		}
	}

	private void OnReconnectPlayerInfoInitEnd()
	{
		if (State == TaskState.Running && GameStaticVar.gamePlayer._0024Ozd() == MountainSeasonState.NotStart)
		{
			HandleReturn();
		}
	}

	private void OnScrollPosUpdate(float p1)
	{
		m_mainCtrl.SetPos(p1);
	}

	private void OnRefreshItemList()
	{
		m_mainCtrl.RefreshItemList();
	}

	private void OnItemUseSuccess(int p1, ItemType p2)
	{
		if (p2 == ItemType.ItemType_MountainArtifact)
		{
			m_mainCtrl.RefreshItemList();
		}
	}

	private void OnCloseBtnClicked()
	{
		HandleReturn();
	}

	private void OnRewardPreviewBtnClicked()
	{
		CaveRaidRewardPreviewUITask.StartTask(m_info);
	}

	private void OnCollectionBtnClicked()
	{
		CaveRaidCollectionUITask.StartTask();
	}

	private void OnBattleBtnClicked()
	{
		m_mainCtrl.HideBtns();
		m_groupProcesser.Continue(null);
	}

	private void OnEventBtnClicked()
	{
		m_groupProcesser.Continue(null);
		m_mainCtrl.HideBtns();
		m_isEventBtnShow = false;
	}

	private void OnPickBtnClicked()
	{
		m_groupProcesser.Continue(null);
		m_mainCtrl.HideBtns();
	}

	private void OnEnemyClicked()
	{
		OnBattleBtnClicked();
	}

	private void OnSceneObjClicked()
	{
		if (m_isEventBtnShow)
		{
			OnEventBtnClicked();
		}
	}

	private void OnEventSelectBtnClicked(int p1)
	{
		new MountainEventNodeSelectIndexNetTask(p1).Start(() =>
		{
			m_selectCtrl.PlayClose(() =>
			{
				m_selectCtrl.SetActiveSafely(p2: false);
			});
			m_mainCtrl.PlayShow();
			m_groupProcesser.Continue(null);
		});
	}

	private void OnDialogSelectBtnClicked(int p1)
	{
		MountainDialogFinishNetTask netTask = new MountainDialogFinishNetTask(p1);
		netTask.Start(() =>
		{
			m_groupProcesser.Continue(netTask);
			m_dialogCtrl.PlayClose(() =>
			{
				m_dialogCtrl.SetActiveSafely(p2: false);
			});
			m_mainCtrl.PlayShow();
		});
	}

	private void OnLevelStartBtnClicked(int p1, int p2)
	{
		if (UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, p1))
		{
			return;
		}
		if (BagUtilty.CheckBagOverflowWithBagType(BagType.BagType_EnchantmentScroll))
		{
			BagFullTipUITask.StartBagFullTipUITask(BagType.BagType_EnchantmentScroll, m_currIntent, () =>
			{
				TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidBuyUITask).Name);
				TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidCollectionUITask).Name);
				TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidPrayUITask).Name);
				TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidRewardPreviewUITask).Name);
				TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidShopUITask).Name);
				TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidResultUITask).Name);
				TaskManager.Instance.PauseTaskWithTaskName(typeof(ShowRewardUITask).Name);
				TaskManager.Instance.PauseTaskWithTaskName(typeof(FunctionDescUITask).Name);
				if (CommonUITask.Instance != null)
				{
					CommonUITask.Instance.HideItemDescView();
				}
				DialogUITask.PauseUITask();
				CaveRaidSceneTask.StopTask();
				Pause();
			});
		}
		else
		{
			new MountainBattleStartNetTask(p2).Start(() =>
			{
				Singleton<BattleManager>.Instance.StartBattle(p1);
			});
		}
	}

	private void OnLevelItemClicked()
	{
		m_mainCtrl.ClearSelectedItem();
		m_mainCtrl.ShowUseItemTip(p1: true);
	}

	private void OnLevelCloseEnd()
	{
		m_mainCtrl.ShowLevelInfo(p1: false);
		m_mainCtrl.ClearSelectedItem();
		m_groupProcesser.Continue("Failed");
		m_mainCtrl.ShowUseItemTip(p1: false);
	}

	private void OnLotteryConfirmBtnClicked()
	{
		MountainLotteryNetTask task = new MountainLotteryNetTask();
		task.Start(() =>
		{
			m_mainCtrl.PlayShow();
			m_mainCtrl.RefreshItemList();
			m_lotteryCtrl.PlayClose(() =>
			{
				m_lotteryCtrl.SetActiveSafely(p2: false);
				m_sceneTask.PlayLottery(() =>
				{
					ShowRewardUITask.StartUITask(task.rewardList, p2: false, () =>
					{
						m_groupProcesser.Continue("Success");
					});
				}, p2: false);
			});
		});
	}

	private void OnBattleChoiceExportBtnClicked()
	{
		SelectBattleChoice(MountainBattleBeforeChoice.Extort);
	}

	private void OnBattleChoiceFreeBtnClicked()
	{
		SelectBattleChoice(MountainBattleBeforeChoice.Free);
	}

	private void OnBattleChoiceReturnBtnClicked()
	{
		m_mainCtrl.PlayShow();
		m_battleChoiceCtrl.PlayClose(() =>
		{
			m_battleChoiceCtrl.SetActiveSafely(p2: false);
			m_mainCtrl.ShowBattleBtn(m_curBattleNodeInfo);
			m_groupProcesser.Continue("Failed");
		});
	}

	private void OnActorListItemClicked(CaveRaidActorUIController p1)
	{
		if (GameStaticVar.gamePlayer._0024nzd().TryGetValue(p1.actorId, out var value) && ConfigDataLoader.Instance.GetConfigDataActorBufInfo(value) != null)
		{
			m_buffTipCtrl.UpdateView(value, p1.transform as RectTransform);
		}
	}

	private void OnLotteryCancelBtnClicked()
	{
		new MountainEventNodeFinishNetTask().Start(() =>
		{
			m_lotteryCtrl.PlayClose(() =>
			{
				m_lotteryCtrl.SetActiveSafely(p2: false);
				m_groupProcesser.Continue("Success");
			});
			m_mainCtrl.PlayShow();
		});
	}

	private void OnLotteryReturnBtnClicked()
	{
		m_lotteryCtrl.PlayClose(() =>
		{
			m_lotteryCtrl.SetActiveSafely(p2: false);
			m_groupProcesser.Continue("Fail");
		});
		m_mainCtrl.PlayShow();
	}

	private void OnDialogReturnBtnClicked()
	{
		m_dialogCtrl.PlayClose(() =>
		{
			m_dialogCtrl.SetActiveSafely(p2: false);
			m_groupProcesser.Continue("Failed");
		});
		m_mainCtrl.PlayShow();
	}

	private void OnActorListCloseBtnClicked()
	{
		m_actorListCtrl.PlayClose(null);
	}

	private void OnItemClicked(BagItem p1)
	{
		m_levelCtrl.SetUseItem(p1);
		m_mainCtrl.ShowUseItemTip(p1 == null);
	}

	private void OnSpeedBtnClicked()
	{
	}

	private void OnTeamBtnClicked()
	{
		m_actorListCtrl.PlayShow();
		m_actorListCtrl.UpdateView();
	}

	private void OnExplainBtnClicked()
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_MountainPlay);
	}

	private void OnProcessEnd()
	{
		HandleReturn();
	}

	private void StartProcesser()
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		m_info.UpdateState(projectUPlayerContext.GamePlayer._0024ozd());
		m_groupProcesser = new CaveRaidProcesserChapterGroup();
		m_groupProcesser.info = m_info;
		m_groupProcesser.Start(m_processerContext, OnProcessEnd);
	}

	public void HandleReturn()
	{
		Action p = () =>
		{
			ReturnPrevUITask();
			CloseScrollUITask();
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Normal, p);
	}

	public void CloseScrollUITask()
	{
		if (CommonUITask.Instance.EnterMapType != EnterMapType.Home)
		{
			if (CommonUITask.Instance.EnterMapType == EnterMapType.World)
			{
				WorldMapTask.StartTask(p1: true);
			}
			else if (CampMapTask.Instance != null)
			{
				CampMapTask.ResumeMapTask(-1);
				CampMapTask.Instance.OnReturn();
			}
		}
		TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidBuyUITask).Name);
		TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidCollectionUITask).Name);
		TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidPrayUITask).Name);
		TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidRewardPreviewUITask).Name);
		TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidShopUITask).Name);
		TaskManager.Instance.PauseTaskWithTaskName(typeof(CaveRaidResultUITask).Name);
		TaskManager.Instance.PauseTaskWithTaskName(typeof(ShowRewardUITask).Name);
		TaskManager.Instance.PauseTaskWithTaskName(typeof(FunctionDescUITask).Name);
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.HideItemDescView();
		}
		DialogUITask.PauseUITask();
		CaveRaidSceneTask.StopTask();
		LoadingUITask.StopLoadingUITask();
		Pause();
	}

	private void SelectBattleChoice(MountainBattleBeforeChoice p1)
	{
		MountainBattleBeforeSelectNetTask task = new MountainBattleBeforeSelectNetTask(p1);
		task.Start(() =>
		{
			if (task.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(task.Result);
			}
			else
			{
				m_battleChoiceCtrl.PlayClose(() =>
				{
					m_battleChoiceCtrl.SetActiveSafely(p2: false);
					m_groupProcesser.Continue(task);
				});
			}
		});
	}
}
