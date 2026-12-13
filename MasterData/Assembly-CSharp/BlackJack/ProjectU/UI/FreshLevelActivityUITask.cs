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

	public static bool IsFreshLevelOpen(bool _1 = false)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_NoviceLevelMission, _1))
		{
			return false;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_NoviceLevelMission, out _2))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_NoviceLevelMission);
			}
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024wRD())
		{
			if (_1)
			{
				CommonUtility.ShowErrorCodeStringInfo(4614);
			}
			return false;
		}
		return true;
	}

	public static bool IsFreshLevelActivityOpen4Worldmap(bool _1 = false)
	{
		if (!IsFreshLevelOpen(_1))
		{
			return false;
		}
		if (HaveFinishAllMissionAndScore())
		{
			return false;
		}
		return true;
	}

	public static bool IsFreshLevelActivityOpen4Activity(bool _1 = false)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		int _2 = 0;
		bool flag = projectUPlayerContext.GamePlayer._0024xRD(out _2);
		bool flag2 = IsFreshLevelOpen(_1);
		if (flag & flag2)
		{
			return !IsFreshLevelActivityOpen4Worldmap(_1);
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
				if (!projectUPlayerContext.GamePlayer._0024ZRD(item2))
				{
					return false;
				}
			}
		}
		Dictionary<int, ConfigDataNoviceLevelMissionRewardInfo> allConfigDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataNoviceLevelMissionRewardInfo();
		int  = 0;
		projectUPlayerContext.GamePlayer._0024xRD(out );
		bool flag =  == 7122;
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionRewardInfo> item3 in allConfigDataNoviceLevelMissionRewardInfo)
		{
			if (projectUPlayerContext.GamePlayer._0024WRD(item3.Key, _1: true, out ))
			{
				return false;
			}
			if ( != 4617)
			{
				return false;
			}
			if (flag)
			{
				if (projectUPlayerContext.GamePlayer._0024WRD(item3.Key, _1: false, out ))
				{
					return false;
				}
				if ( != 4617)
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
		int  = 0;
		foreach (KeyValuePair<int, ConfigDataNoviceLevelMissionRewardInfo> item in allConfigDataNoviceLevelMissionRewardInfo)
		{
			if (projectUPlayerContext.GamePlayer._0024WRD(item.Key, _1: true, out ))
			{
				return true;
			}
			if (projectUPlayerContext.GamePlayer._0024WRD(item.Key, _1: false, out ))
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

	public static bool IsGiftHaveRedMark(int _1)
	{
		return false;
	}

	public static bool IsLevelMissionsHaveRedMark(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		ConfigDataNoviceLevelMissionInfo configDataNoviceLevelMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(_1);
		if (configDataNoviceLevelMissionInfo == null)
		{
			return false;
		}
		foreach (int item in configDataNoviceLevelMissionInfo.AcceptQuest)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024URD(item);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024hBe())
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

	public static int GetLevelGiftId(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		ConfigDataNoviceLevelMissionInfo configDataNoviceLevelMissionInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(_1);
		if (configDataNoviceLevelMissionInfo == null || configDataNoviceLevelMissionInfo.RecommendedGift == null || configDataNoviceLevelMissionInfo.RecommendedGift.Count < 1)
		{
			return 0;
		}
		int _2 = 0;
		int num = 0;
		for (int i = 0; i < configDataNoviceLevelMissionInfo.RecommendedGift.Count; i++)
		{
			int num2 = configDataNoviceLevelMissionInfo.RecommendedGift.get_Item(i);
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(num2);
			if (configDataGiftStoreItemInfo != null)
			{
				if (projectUPlayerContext.GamePlayer._0024uTD(configDataGiftStoreItemInfo.ID, out _2) && GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
				{
					return num2;
				}
				if (_2 != 7104 && num <= 0)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public static int GetFixStoreItemId(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null }))
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionInfo(_1)?.FreeGift ?? 0;
	}

	public static void StartTask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FreshLevelActivityUITask).Name);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1);
	}

	public FreshLevelActivityUITask(string _1)
		: base("FreshLevelActivityUITask")
	{
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		UIUtility.RefreshUISound();
		return base.OnNewIntent(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		RegisterEvent();
		UIUtility.RefreshUISound();
		return base.OnResume(_1, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterEvent();
		UIUtility.RefreshUISound();
		return base.OnStart(_1, _1);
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

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void PlayerContex_OnGiftStoreBuyNtf(string _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			GameDoPay.CheckOrderReward(() =>
			{
				ProcessNetResult(0);
			});
		}
	}

	private void OnGetScoreReward(int _1, bool _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int _2 = 0;
		if (!projectUPlayerContext.GamePlayer._0024WRD(_1, _1, out _2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
			return;
		}
		FreshLevelActivityGetScoreRewardTask freshLevelActivityGetScoreRewardTask = new FreshLevelActivityGetScoreRewardTask(_1, _1);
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

	private void OnMissionBtnClick(int _1)
	{
		if (!OperateBackFlowUtil.CanGetMissionReward(_1))
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(_1);
			if (configDataMissionInfo != null && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_DailyMission && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && configDataMissionInfo.GoToFunction != GameFunctionType.GameFunctionType_None && WindowJump.CanOpenJumpFunction(configDataMissionInfo.GoToFunction, 0, 0, _1: true))
			{
				UIIntentReturnable prevIntent = m_currIntent as UIIntentReturnable;
				Pause();
				WindowJumpIntent windowJumpIntent = new WindowJumpIntent
				{
					m_prevIntent = prevIntent
				};
				WindowJump.JumpTo(configDataMissionInfo.GoToFunction, windowJumpIntent, true);
			}
			return;
		}
		MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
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

	private void OnScoreGiftBuyBtnClick(int _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		if (configDataGiftStoreItemInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			int _2 = 0;
			if (!projectUPlayerContext.GamePlayer._0024uTD(configDataGiftStoreItemInfo.ID, out _2))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			else
			{
				GameDoPay.GiftStoreBuyReq(configDataGiftStoreItemInfo, 1);
			}
		}
	}

	private void OnLevelGiftBuyBtnClick(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1);
		projectUPlayerContext.GetCurrServerTime();
		if (GameDoPay.CheckGoods(configDataGiftStoreItemInfo.CommodityID))
		{
			(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024uTD(configDataGiftStoreItemInfo.ID, out var _2);
			if (_2 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
				return;
			}
			GiftStoreItem storeItem = projectUPlayerContext.GamePlayer._0024TTD(configDataGiftStoreItemInfo.ID);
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

	private void OnLevelFixBuyBtnClick(int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ConfigDataFixedStoreItemInfo configDataFixedStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataFixedStoreItemInfo(_1);
		DateTime currServerTime = projectUPlayerContext.GetCurrServerTime();
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)configDataFixedStoreItemInfo.StoreID);
		if (configDataStoreInfo == null || configDataStoreInfo.Type != StoreType.StoreType_Fixed)
		{
			return;
		}
		FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024nOD((int)configDataFixedStoreItemInfo.StoreID);
		if (fixedStore == null)
		{
			return;
		}
		FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1);
		if (fixedStoreItem != null)
		{
			int _2 = int.MinValue;
			projectUPlayerContext.GamePlayer._0024uRd(fixedStore, fixedStoreItem, 1, out _2);
			if (_2 != 0)
			{
				StoreUITask.HandleNetError(fixedStoreItem, _2);
				return;
			}
			GoldWareItemData goldWareItemData = new GoldWareItemData
			{
				currencyType = fixedStoreItem._0024KHb(),
				info = fixedStoreItem._0024kHb(),
				price = fixedStoreItem._0024lHb(currServerTime),
				storeitemId = fixedStoreItem._0024JHb(),
				showrefresh = fixedStoreItem._0024vHb(),
				refreshTime = fixedStoreItem._0024VHb(),
				limittimes = fixedStoreItem._0024rHb(),
				maxtimes = fixedStoreItem._0024RHb(),
				refreshType = fixedStoreItem.RefreshType,
				resetParam = fixedStoreItem.ResetParam,
				lockedType = fixedStoreItem.LockType,
				lockParam1 = fixedStoreItem._0024Aib(),
				lockLevel = fixedStoreItem._0024bib(),
				normalprice = fixedStoreItem._0024QHb(),
				hasdiscount = fixedStoreItem._0024nHb(currServerTime),
				itemrandom = null,
				itemfix = fixedStoreItem
			};
			BuyFuncParam.Clear();
			BuyFuncParam.Add(configDataFixedStoreItemInfo.StoreID);
			BuyFuncParam.Add(goldWareItemData);
			StoreItemBuyUITask.StartTask(goldWareItemData, null, OnBuyCtrlRet);
		}
	}

	private bool OnBuyCtrlRet(int _1)
	{
		bool result = true;
		if (BuyFuncParam.Count > 1)
		{
			int num = (int)BuyFuncParam.get_Item(0);
			object obj = BuyFuncParam.get_Item(1);
			int num2 = -1;
			if (BuyFuncParam.Count > 2)
			{
				num2 = (int)BuyFuncParam.get_Item(2);
			}
			if (obj is GoldWareItemData goldWareItemData)
			{
				result = OnGoldBuyConfirm(num, goldWareItemData.storeitemId, goldWareItemData.storeitemIdx, num2, _1);
			}
			else if (obj is GiftWareItemData giftWareItemData)
			{
				if (_1 > 1)
				{
					(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024uTD(giftWareItemData.ItemCfg.ID, out var _2);
					if (_2 != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(_2);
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
					result = GameDoPay.GiftStoreBuyReq(giftWareItemData.ItemCfg, _1);
				}
			}
		}
		return result;
	}

	private bool OnGoldBuyConfirm(int _1, int _1, int _1, int _1 = -1, int _1 = 1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024nOD(_1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(_1);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int _2 = int.MinValue;
			if (projectUPlayerContext.GamePlayer._0024uRd(fixedStore, fixedStoreItem, _1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(_1, _1, _1, _1);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			StoreUITask.HandleNetError(fixedStoreItem, _2);
		}
		return false;
	}

	private void OnFixedStoreBuytemAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 == 0 && _1 != null)
		{
			ShowRewardUITask.StartUITask(_1);
		}
		ProcessNetResult(_1);
	}

	private void ProcessNetResult(int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } && State == TaskState.Running)
		{
			if (_1 != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
			}
			StartUpdatePipeLine();
		}
	}
}
