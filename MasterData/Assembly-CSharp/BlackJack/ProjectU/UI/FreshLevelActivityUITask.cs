using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FreshLevelActivityUITask : UITask
{
	private List<object> BuyFuncParam = new List<object>(3);

	private FreshLevelActivityUIController m_mainCtrl;

	private LayerDesc[] m_layDes = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FreshLevelActivityUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/FateTravelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uictrls = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachPath = "./",
			m_attachLayerName = "FreshLevelActivityUILayer",
			m_ctrlName = "FreshLevelActivityUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FreshLevelActivityUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layDes;

	protected override UIControllerDesc[] UICtrlDescArray => m_uictrls;

	public static bool IsFreshLevelOpen(bool p1 = false)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_NoviceLevelMission, p1))
		{
			return false;
		}
		int p2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_NoviceLevelMission, out p2))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_NoviceLevelMission);
			}
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024PyD())
		{
			if (p1)
			{
				CommonUtility.ShowErrorCodeStringInfo(4614);
			}
			return false;
		}
		return true;
	}

	public static bool IsFreshLevelActivityOpen4Worldmap(bool p1 = false)
	{
		if (!IsFreshLevelOpen(p1))
		{
			return false;
		}
		if (HaveFinishAllMissionAndScore())
		{
			return false;
		}
		return true;
	}

	public static bool IsFreshLevelActivityOpen4Activity(bool p1 = false)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int p2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024QyD(out p2);
		bool flag2 = IsFreshLevelOpen(p1);
		if (flag & flag2)
		{
			return !IsFreshLevelActivityOpen4Worldmap(p1);
		}
		return false;
	}

	public static bool HaveFinishAllMissionAndScore()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionInfo())
		{
			ConfigDataNoviceLevelMissionInfo configDataNoviceLevelMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(item.Key);
			if (configDataNoviceLevelMissionInfo == null)
			{
				continue;
			}
			foreach (int item2 in configDataNoviceLevelMissionInfo.AcceptQuest)
			{
				if (!projectUPlayerContext.GamePlayer._0024tyD(item2))
				{
					return false;
				}
			}
		}
		Dictionary<int, ConfigDataNoviceLevelMissionRewardInfo> allConfigDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionRewardInfo();
		int p = 0;
		projectUPlayerContext.GamePlayer._0024QyD(out p);
		bool flag = p == 7122;
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionRewardInfo> item3 in allConfigDataNoviceLevelMissionRewardInfo)
		{
			if (projectUPlayerContext.GamePlayer._0024qyD(item3.Key, p2: true, out p))
			{
				return false;
			}
			if (p != 4617)
			{
				return false;
			}
			if (flag)
			{
				if (projectUPlayerContext.GamePlayer._0024qyD(item3.Key, p2: false, out p))
				{
					return false;
				}
				if (p != 4617)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool HaveRedMark()
	{
		if (!IsFreshLevelActivityOpen4Worldmap())
		{
			return false;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		Dictionary<int, ConfigDataNoviceLevelMissionRewardInfo> allConfigDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionRewardInfo();
		int p = 0;
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionRewardInfo> item in allConfigDataNoviceLevelMissionRewardInfo)
		{
			if (projectUPlayerContext.GamePlayer._0024qyD(item.Key, p2: true, out p))
			{
				return true;
			}
			if (projectUPlayerContext.GamePlayer._0024qyD(item.Key, p2: false, out p))
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionInfo())
		{
			if (IsLevelMissionsHaveRedMark(item2.Key))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsGiftHaveRedMark(int p1)
	{
		return false;
	}

	public static bool IsLevelMissionsHaveRedMark(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		ConfigDataNoviceLevelMissionInfo configDataNoviceLevelMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(p1);
		if (configDataNoviceLevelMissionInfo == null)
		{
			return false;
		}
		foreach (int item in configDataNoviceLevelMissionInfo.AcceptQuest)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024oyD(item);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				return true;
			}
		}
		return false;
	}

	public static int GetScoreGiftId()
	{
		Dictionary<int, ConfigDataGiftStoreItemInfo> allConfigDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo();
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item in allConfigDataGiftStoreItemInfo)
		{
			if (item.Value.GiftType == GiftType.GiftType_NoviceLevelMission && item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public static int GetLevelGiftId(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		ConfigDataNoviceLevelMissionInfo configDataNoviceLevelMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(p1);
		if (configDataNoviceLevelMissionInfo == null || configDataNoviceLevelMissionInfo.RecommendedGift == null || configDataNoviceLevelMissionInfo.RecommendedGift.Count < 1)
		{
			return 0;
		}
		int p2 = 0;
		int num = 0;
		for (int i = 0; i < configDataNoviceLevelMissionInfo.RecommendedGift.Count; i++)
		{
			int num2 = configDataNoviceLevelMissionInfo.RecommendedGift.get_Item(i);
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(num2);
			if (configDataGiftStoreItemInfo != null)
			{
				if (projectUPlayerContext.GamePlayer._0024Nae(configDataGiftStoreItemInfo.ID, out p2) && GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
				{
					return num2;
				}
				if (p2 != 7104 && num <= 0)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public static int GetFixStoreItemId(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(p1)?.FreeGift ?? 0;
	}

	public static void StartTask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(FreshLevelActivityUITask).Name);
		UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2);
	}

	public FreshLevelActivityUITask(string p1)
		: base("FreshLevelActivityUITask")
	{
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		UIUtility.RefreshUISound();
		return base.OnNewIntent(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		RegisterEvent();
		UIUtility.RefreshUISound();
		return base.OnResume(p1, p2);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterEvent();
		UIUtility.RefreshUISound();
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	private void RegisterEvent()
	{
		GameDoPay.PDSDKRequestGoodsEX();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf += PlayerContex_OnGiftStoreBuyNtf;
		}
	}

	private void UnRegisterEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGiftStoreBuyItemNtf -= PlayerContex_OnGiftStoreBuyNtf;
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as FreshLevelActivityUIController;
		m_mainCtrl.SetButtonClickListener("m_backBtn", OnCloseBtnClick);
		m_mainCtrl.EventOnMissionItemClick += OnMissionBtnClick;
		m_mainCtrl.EventOnGetScoreReward += OnGetScoreReward;
		m_mainCtrl.EventOnBuyLevelGiftClick += OnLevelGiftBuyBtnClick;
		m_mainCtrl.EventOnBuyLevelFixItemClick += OnLevelFixBuyBtnClick;
		m_mainCtrl.EventOnBuyScoreGiftClick += OnScoreGiftBuyBtnClick;
	}

	protected override void UpdateView()
	{
		UITaskPipeLineCtx pipeLineCtx = GetPipeLineCtx();
		bool flag = pipeLineCtx.m_isTaskResume || pipeLineCtx.m_isInitPipeLine;
		if (flag)
		{
			m_mainCtrl.m_stateCtrl.SetToUIStateExtra("Show");
		}
		m_mainCtrl.UpdateView(flag);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			GameDoPay.CheckOrderReward(() =>
			{
				ProcessNetResult(0);
			});
		}
	}

	private void OnGetScoreReward(int p1, bool p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int p3 = 0;
		if (!projectUPlayerContext.GamePlayer._0024qyD(p1, p2, out p3))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p3);
			return;
		}
		FreshLevelActivityGetScoreRewardTask freshLevelActivityGetScoreRewardTask = new FreshLevelActivityGetScoreRewardTask(p1, p2);
		freshLevelActivityGetScoreRewardTask.EventOnStop += (Task task) =>
		{
			FreshLevelActivityGetScoreRewardTask freshLevelActivityGetScoreRewardTask2 = task as FreshLevelActivityGetScoreRewardTask;
			if (freshLevelActivityGetScoreRewardTask2 != null && freshLevelActivityGetScoreRewardTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(freshLevelActivityGetScoreRewardTask2.m_rewadItems);
			}
			ProcessNetResult(freshLevelActivityGetScoreRewardTask2?.Result ?? 0);
		};
		freshLevelActivityGetScoreRewardTask.Start();
	}

	private void OnMissionBtnClick(int p1)
	{
		if (!OperateBackFlowUtil.CanGetMissionReward(p1))
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(p1);
			if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_DailyMission && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, p4: true))
			{
				UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
				Pause();
				WindowJumpIntent p2 = new WindowJumpIntent
				{
					m_prevIntent = prevIntent
				};
				WindowJump.JumpTo(configDataMissionInfo.GoToFunction, p2, p3: true);
			}
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
		missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = task as MissionCompletedConfirmReqNetTask;
			if (missionCompletedConfirmReqNetTask2 != null && missionCompletedConfirmReqNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask2.Rewards);
			}
			ProcessNetResult(missionCompletedConfirmReqNetTask2?.Result ?? 0);
		};
		missionCompletedConfirmReqNetTask.Start();
	}

	private void OnScoreGiftBuyBtnClick(int p1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		if (configDataGiftStoreItemInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			int p2 = 0;
			if (!projectUPlayerContext.GamePlayer._0024Nae(configDataGiftStoreItemInfo.ID, out p2))
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
			}
			else
			{
				GameDoPay.GiftStoreBuyReq(configDataGiftStoreItemInfo, 1);
			}
		}
	}

	private void OnLevelGiftBuyBtnClick(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1);
		projectUPlayerContext.GetCurrServerTime();
		if (GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
		{
			(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Nae(configDataGiftStoreItemInfo.ID, out var p2);
			if (p2 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(p2);
				return;
			}
			GiftStoreItem storeItem = projectUPlayerContext.GamePlayer._0024nae(configDataGiftStoreItemInfo.ID);
			GiftWareItemData giftWareItemData = new GiftWareItemData
			{
				ItemCfg = configDataGiftStoreItemInfo,
				StoreItem = storeItem
			};
			BuyFuncParam.Clear();
			BuyFuncParam.Add(0);
			BuyFuncParam.Add(giftWareItemData);
			StoreItemBuyUITask.StartTask(giftWareItemData, null, OnBuyCtrlRet);
		}
	}

	private void OnLevelFixBuyBtnClick(int p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(p1);
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)configDataFixedStoreItemInfo.StoreID);
		if (configDataStoreInfo == null || configDataStoreInfo.Type != StoreType.StoreType_Fixed)
		{
			return;
		}
		FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024fvD((int)configDataFixedStoreItemInfo.StoreID);
		if (fixedStore == null)
		{
			return;
		}
		FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p1);
		if (fixedStoreItem != null)
		{
			int p2 = int.MinValue;
			projectUPlayerContext.GamePlayer._0024aXd(fixedStore, fixedStoreItem, 1, out p2);
			if (p2 != 0)
			{
				StoreUITask.HandleNetError(fixedStoreItem, p2);
				return;
			}
			GoldWareItemData goldWareItemData = new GoldWareItemData
			{
				currencyType = fixedStoreItem._0024tib(),
				info = fixedStoreItem._0024Sib(),
				price = fixedStoreItem._0024Tib(currServerTime),
				storeitemId = fixedStoreItem._0024sib(),
				showrefresh = fixedStoreItem._0024DIb(),
				refreshTime = fixedStoreItem._0024eIb(),
				limittimes = fixedStoreItem._0024Zib(),
				maxtimes = fixedStoreItem._0024aIb(),
				refreshType = fixedStoreItem.RefreshType,
				resetParam = fixedStoreItem.ResetParam,
				lockedType = fixedStoreItem.LockType,
				lockParam1 = fixedStoreItem._0024jIb(),
				lockLevel = fixedStoreItem._0024JIb(),
				normalprice = fixedStoreItem._0024zib(),
				hasdiscount = fixedStoreItem._0024Vib(currServerTime),
				itemrandom = null,
				itemfix = fixedStoreItem
			};
			BuyFuncParam.Clear();
			BuyFuncParam.Add(configDataFixedStoreItemInfo.StoreID);
			BuyFuncParam.Add(goldWareItemData);
			StoreItemBuyUITask.StartTask(goldWareItemData, null, OnBuyCtrlRet);
		}
	}

	private bool OnBuyCtrlRet(int p1)
	{
		bool result = true;
		if (BuyFuncParam.Count > 1)
		{
			int p2 = (int)BuyFuncParam.get_Item(0);
			object obj = BuyFuncParam.get_Item(1);
			int p3 = -1;
			if (BuyFuncParam.Count > 2)
			{
				p3 = (int)BuyFuncParam.get_Item(2);
			}
			if (obj is GoldWareItemData goldWareItemData)
			{
				result = OnGoldBuyConfirm(p2, goldWareItemData.storeitemId, goldWareItemData.storeitemIdx, p3, p1);
			}
			else if (obj is GiftWareItemData giftWareItemData)
			{
				if (p1 > 1)
				{
					(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Nae(giftWareItemData.ItemCfg.ID, out var p4);
					if (p4 != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(p4);
						result = false;
					}
					else
					{
						ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(giftWareItemData.ItemCfg.Group);
						if (configDataGiftStoreItemInfo == null)
						{
							result = false;
							Debug.LogError("InValid Gift Group:" + giftWareItemData.ItemCfg.Group);
						}
						else
						{
							result = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg.ID, configDataGiftStoreItemInfo, 1);
						}
					}
				}
				else
				{
					result = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, p1);
				}
			}
		}
		return result;
	}

	private bool OnGoldBuyConfirm(int p1, int p2, int p3, int p4 = -1, int p5 = 1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p1);
		if (configDataStoreInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024fvD(p1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int p6 = int.MinValue;
			if (projectUPlayerContext.GamePlayer._0024aXd(fixedStore, fixedStoreItem, p5, out p6))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(p1, p2, p4, p5);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			StoreUITask.HandleNetError(fixedStoreItem, p6);
		}
		return false;
	}

	private void OnFixedStoreBuytemAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 == 0 && p4 != null)
		{
			ShowRewardUITask.StartUITask(p4);
		}
		ProcessNetResult(p1);
	}

	private void ProcessNetResult(int p1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } && State == TaskState.Running)
		{
			if (p1 != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p1);
			}
			StartUpdatePipeLine();
		}
	}
}
