using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class NewPlayerGiftUITask(string _1) : UITask(typeof(NewPlayerGiftUITask).Name)
{
	private ILBOperationalActivityBase m_missionInfo;

	private List<GiftWareItemData> m_giftItemsData = new List<GiftWareItemData>(0);

	private NewPlayerGiftUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "NewPlayerGiftLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab02_ABS/ShenQuePrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "NewPlayerGiftLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewPlayerGiftUIController"),
			m_ctrlName = "NewPlayerGiftUIController"
		}
	};

	public int SelectTabIdx { get; private set; }

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static NewPlayerGiftUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(NewPlayerGiftUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as NewPlayerGiftUITask;
	}

	public static void UpdateRedPoint()
	{
		int dayOfYear = UnnaturalTimeCalculator._0024YMb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		int num = 0;
		if (!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, -1, out var ) ||  != dayOfYear)
		{
			ILBOperationalActivityBase missionInfo = NewPlayerGiftUtility.GetNewPlayerGiftActivityInfo();
			if (missionInfo != null && missionInfo._0024QIe().OperationalActivityParms.Any((ActivityParam activityParam) => OperateActivityUIUtil.GetMissionStatus(missionInfo, activityParam) == OperationalActivityMissionStatus.Completed))
			{
				num = 1;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift_LEVELMISSION, num);
		foreach (GiftWareItemData giftItem in GetGiftItems())
		{
			int num2 = 0;
			if (giftItem.IsFixStoreItem)
			{
				num2 = ((!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, giftItem.ItemGold.itemfix.Cfg.ID, out var _)) ? 1 : 0);
				Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift_NEWPLAYER_ITEM, num2, giftItem.ItemGold.itemfix.Cfg.ID.ToString(), "free");
			}
			else
			{
				num2 = ((!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_NewPlayerLimitGift, giftItem.ItemCfg.ID, out var _) && !giftItem.SellOut) ? 1 : 0);
				Singleton<RedPointSystem>.Instance._0024rpb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift_NEWPLAYER_ITEM, num2, giftItem.ItemCfg.ID.ToString(), "pay");
			}
		}
		int num3 = 0;
		if (!GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_ShenQueGift, 0, out var _4) || _4 != dayOfYear)
		{
			num3 = 1;
		}
		int num4 = Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift, Math.Min(1, num4 + num3));
	}

	public static bool NeedShowForCurrentUser()
	{
		if (!AnyMissionReward())
		{
			return AnyGift();
		}
		return true;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		return base.OnResume(_1, _1);
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		GameStaticVar.playerContext.EventOnGiftStoreBuyItemNtf += PlayerContext_OnGiftStoreBuyNtf;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		GameStaticVar.playerContext.EventOnGiftStoreBuyItemNtf -= PlayerContext_OnGiftStoreBuyNtf;
		base.UnregisterPlayerContextEvents();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_missionInfo = NewPlayerGiftUtility.GetNewPlayerGiftActivityInfo();
		m_giftItemsData = GetGiftItems();
		m_giftItemsData.Sort(NewPlayerGiftUtility.SortForNewPlayerLimitGift);
	}

	private static List<GiftWareItemData> GetGiftItems()
	{
		List<GiftWareItemData> list = new List<GiftWareItemData>();
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024duD(118);
		if (fixedStore != null)
		{
			foreach (FixedStoreItem item in fixedStore._0024kib().Where(StoreGoldPanel.IsShouldShow))
			{
				list.Add(new GiftWareItemData
				{
					ItemCfg = null,
					StoreItem = null,
					ItemGold = new GoldWareItemData
					{
						currencyType = item._0024nHb(),
						info = item._0024MHb(),
						price = item._0024NHb(currServerTime),
						storeitemId = item._0024mHb(),
						storeitemIdx = list.Count,
						showrefresh = item._0024XHb(),
						refreshTime = item._0024yHb(),
						limittimes = item._0024THb(),
						maxtimes = item._0024uHb(),
						refreshType = item.RefreshType,
						resetParam = item.ResetParam,
						lockedType = item.LockType,
						lockParam1 = item._0024dib(),
						lockLevel = item._0024Dib(),
						normalprice = item._0024tHb(),
						hasdiscount = item._0024PHb(currServerTime),
						itemrandom = null,
						itemfix = item
					}
				});
			}
		}
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item2 in from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo()
			where keyValuePair.Value.StoreId == StoreId.StoreId_NewPlayerLimitGift && keyValuePair.Value.GiftType == GiftType.GiftType_Item
			select keyValuePair)
		{
			ConfigDataGiftStoreItemInfo value = item2.Value;
			if (GameDoPay.CheckGoods(value.CommodityID))
			{
				GiftStoreItem giftStoreItem = GameStaticVar.gamePlayer._0024lzD(value.ID);
				if (StoreGiftPanel.IsValidGiftGood(value, giftStoreItem, currServerTime, _1: true))
				{
					list.Add(new GiftWareItemData
					{
						ItemCfg = value,
						StoreItem = giftStoreItem
					});
				}
			}
		}
		return list;
	}

	public static bool AnyGift()
	{
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024duD(118);
		if (fixedStore != null && fixedStore._0024kib().Where(StoreGoldPanel.IsShouldShow).Any())
		{
			return true;
		}
		ConfigDataGiftStoreItemInfo selloutcfg = null;
		GiftStoreItem selloutitem = null;
		DateTime datetime = GameStaticVar.playerContext.GetCurrServerTime();
		return (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo()
			where keyValuePair.Value.StoreId == StoreId.StoreId_NewPlayerLimitGift && keyValuePair.Value.GiftType == GiftType.GiftType_Item && GameDoPay.CheckGoods(keyValuePair.Value.CommodityID)
			select keyValuePair).Where((KeyValuePair<int, ConfigDataGiftStoreItemInfo> keyValuePair) =>
		{
			GiftStoreItem giftStoreItem = GameStaticVar.gamePlayer._0024lzD(keyValuePair.Value.ID);
			return StoreGiftPanel.IsValidGiftGood(keyValuePair.Value, giftStoreItem, datetime) && !StoreGiftWareItem.IsGiftItemSellOut(giftStoreItem, keyValuePair.Value, ref selloutcfg, ref selloutitem);
		}).Any();
	}

	public static bool AnyMissionReward()
	{
		ILBOperationalActivityBase missionInfo = NewPlayerGiftUtility.GetNewPlayerGiftActivityInfo();
		if (missionInfo == null)
		{
			return false;
		}
		return missionInfo._0024QIe().OperationalActivityParms.Any((ActivityParam activityParam) => OperateActivityUIUtil.GetMissionStatus(missionInfo, activityParam) != OperationalActivityMissionStatus.GetReward);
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
		m_mainCtrl = m_uiCtrlArray[0] as NewPlayerGiftUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClose = OnUIClose;
			m_mainCtrl.ActionOnMissionItemClick = OnGetMissionReward;
			m_mainCtrl.ActionOnGiftItemClick = OnGiftItemClick;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.ShowUI(m_missionInfo, m_giftItemsData, 0, flag);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		int dayOfYear = UnnaturalTimeCalculator._0024YMb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		GameStaticVar.gamePlayer._0024zzd(GameFunctionType.GameFunctionType_ShenQueGift, 0);
		GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_ShenQueGift, 0, dayOfYear);
		Singleton<RedPointSystem>.Instance._0024Vpb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift);
	}

	private void OnGiftItemClick(StoreGiftWareItem _1)
	{
		if (_1.m_bSeldOut)
		{
			Debug.LogError("storeItem sellout :" + _1.m_data.ItemCfg.ID);
			return;
		}
		GiftWareItemData data = _1.m_data;
		if (_1.m_data.IsFixStoreItem)
		{
			FixedStore fixedStore = GameStaticVar.gamePlayer._0024duD((int)_1.m_data.ItemGold.itemfix.Cfg.StoreID);
			ShowGoldItemBuyUI(fixedStore, _1.m_data.ItemGold.itemfix, _1.m_data.ItemGold);
		}
		else
		{
			ShowGiftItemBuyUI(data);
		}
	}

	private static void ShowGiftItemBuyUI(GiftWareItemData _1)
	{
		StoreItemBuyUITask.StartTask(_1, null, (int num) =>
		{
			bool result;
			if (num > 1)
			{
				GameStaticVar.gamePlayer._0024LzD(_1.ItemCfg.ID, out var _2);
				if (_2 != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(_2);
					result = false;
				}
				else
				{
					ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1.ItemCfg.Group);
					if (configDataGiftStoreItemInfo == null)
					{
						result = false;
						Debug.LogError("InValid Gift Group:" + _1.ItemCfg.Group);
					}
					else
					{
						result = GameDoPay.GiftStoreBuyReq(_1.ItemCfg.ID, configDataGiftStoreItemInfo, 1);
					}
				}
			}
			else
			{
				result = GameDoPay.GiftStoreBuyReq(_1.ItemCfg, num);
			}
			return result;
		});
	}

	private void ShowGoldItemBuyUI(FixedStore _1, FixedStoreItem _1, GoldWareItemData _1)
	{
		StoreItemBuyUITask.StartTask(_1, null, (int num) =>
		{
			if (GameStaticVar.gamePlayer._0024ywd(_1, _1, num, out var _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(_1._0024Jib(), _1._0024mHb(), -1, num);
				storeBuyFixItemNetTask.OnAck = (int num2, int num3, int num4, List<BagItem> list) =>
				{
					if (num2 != 0)
					{
						TipWindowUITask.ShowTipWindow(num2, TipWindowUITask.TipType.Normal);
					}
					ShowRewardUITask.StartUITask(list, _1: false, () =>
					{
						UpdateDataCache();
						m_mainCtrl.ShowUI(m_missionInfo, m_giftItemsData, m_mainCtrl.CurrentSelectTabIndex);
					});
				};
				storeBuyFixItemNetTask.Start();
				return true;
			}
			if (_2 != 0)
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			}
			return false;
		});
	}

	private void PlayerContext_OnGiftStoreBuyNtf(string _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext)
		{
			GameDoPay.CheckOrderReward(() =>
			{
				UpdateDataCache();
				m_mainCtrl.ShowUI(m_missionInfo, m_giftItemsData, m_mainCtrl.CurrentSelectTabIndex);
			});
			m_mainCtrl.ShowUI(m_missionInfo, m_giftItemsData, m_mainCtrl.CurrentSelectTabIndex);
		}
	}

	private void OnUIClose()
	{
		m_mainCtrl.CloseUI(() =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnGetMissionReward(ILBOperationalActivityBase _1, ActivityParam _1, int _1 = 0)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		OperationalActivityGainRewardNetTask operationalActivityGainRewardNetTask = new OperationalActivityGainRewardNetTask(_1, _1, _1);
		operationalActivityGainRewardNetTask.EventOnStop += (Task task) =>
		{
			OperationalActivityGainRewardNetTask operationalActivityGainRewardNetTask2 = task as OperationalActivityGainRewardNetTask;
			if (operationalActivityGainRewardNetTask2 != null && operationalActivityGainRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(operationalActivityGainRewardNetTask2.RewardItems, _1: false, () =>
				{
					m_mainCtrl.ShowUI(m_missionInfo, m_giftItemsData, m_mainCtrl.CurrentSelectTabIndex);
				});
			}
			else
			{
				TipWindowUITask.ShowTipWindow(operationalActivityGainRewardNetTask2?.Result ?? (-99), TipWindowUITask.TipType.Normal);
			}
		};
		operationalActivityGainRewardNetTask.Start();
	}
}
