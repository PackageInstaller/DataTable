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

public sealed class NewPlayerGiftUITask(string p1) : UITask(typeof(NewPlayerGiftUITask).Name)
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

	public static NewPlayerGiftUITask StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(NewPlayerGiftUITask).Name);
		return UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2) as NewPlayerGiftUITask;
	}

	public static void UpdateRedPoint()
	{
		int dayOfYear = UnnaturalTimeCalculator._0024ENb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		int p = 0;
		if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, -1, out var p2) || p2 != dayOfYear)
		{
			ILBOperationalActivityBase missionInfo = NewPlayerGiftUtility.GetNewPlayerGiftActivityInfo();
			if (missionInfo != null && missionInfo._0024Fke().OperationalActivityParms.Any((ActivityParam p6) => OperateActivityUIUtil.GetMissionStatus(missionInfo, p6) == OperationalActivityMissionStatus.Completed))
			{
				p = 1;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift_LEVELMISSION, p);
		foreach (GiftWareItemData giftItem in GetGiftItems())
		{
			int num = 0;
			if (giftItem.IsFixStoreItem)
			{
				num = ((!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_NewPlayerLimitGiftFree, giftItem.ItemGold.itemfix.Cfg.ID, out var _)) ? 1 : 0);
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift_NEWPLAYER_ITEM, num, giftItem.ItemGold.itemfix.Cfg.ID.ToString(), "free");
			}
			else
			{
				num = ((!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, giftItem.ItemCfg.ID, out var _) && !giftItem.SellOut) ? 1 : 0);
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift_NEWPLAYER_ITEM, num, giftItem.ItemCfg.ID.ToString(), "pay");
			}
		}
		int num2 = 0;
		if (!GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_ShenQueGift, 0, out var p5) || p5 != dayOfYear)
		{
			num2 = 1;
		}
		int num3 = Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift, Math.Min(1, num3 + num2));
	}

	public static bool NeedShowForCurrentUser()
	{
		if (!AnyMissionReward())
		{
			return AnyGift();
		}
		return true;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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
		return base.OnResume(p1, p2);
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
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD(118);
		if (fixedStore != null)
		{
			foreach (FixedStoreItem item in fixedStore._0024qIb().Where(StoreGoldPanel.IsShouldShow))
			{
				list.Add(new GiftWareItemData
				{
					ItemCfg = null,
					StoreItem = null,
					ItemGold = new GoldWareItemData
					{
						currencyType = item._0024tib(),
						info = item._0024Sib(),
						price = item._0024Tib(currServerTime),
						storeitemId = item._0024sib(),
						storeitemIdx = list.Count,
						showrefresh = item._0024DIb(),
						refreshTime = item._0024eIb(),
						limittimes = item._0024Zib(),
						maxtimes = item._0024aIb(),
						refreshType = item.RefreshType,
						resetParam = item.ResetParam,
						lockedType = item.LockType,
						lockParam1 = item._0024jIb(),
						lockLevel = item._0024JIb(),
						normalprice = item._0024zib(),
						hasdiscount = item._0024Vib(currServerTime),
						itemrandom = null,
						itemfix = item
					}
				});
			}
		}
		foreach (KeyValuePair<int, ConfigDataGiftStoreItemInfo> item2 in from p1 in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo()
			where p1.Value.StoreId == StoreId.StoreId_NewPlayerLimitGift && p1.Value.GiftType == GiftType.GiftType_Item
			select p1)
		{
			ConfigDataGiftStoreItemInfo value = item2.Value;
			if (GameDoPay.CheckGoods(value.CommodityID))
			{
				GiftStoreItem giftStoreItem = GameStaticVar.gamePlayer._0024nae(value.ID);
				if (StoreGiftPanel.IsValidGiftGood(value, giftStoreItem, currServerTime, p4: true))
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
		FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD(118);
		if (fixedStore != null && fixedStore._0024qIb().Where(StoreGoldPanel.IsShouldShow).Any())
		{
			return true;
		}
		ConfigDataGiftStoreItemInfo selloutcfg = null;
		GiftStoreItem selloutitem = null;
		DateTime datetime = GameStaticVar.playerContext.GetCurrServerTime();
		return (from p1 in ConfigDataLoader.Instance.GetAllConfigDataGiftStoreItemInfo()
			where p1.Value.StoreId == StoreId.StoreId_NewPlayerLimitGift && p1.Value.GiftType == GiftType.GiftType_Item && GameDoPay.CheckGoods(p1.Value.CommodityID)
			select p1).Where((KeyValuePair<int, ConfigDataGiftStoreItemInfo> p1) =>
		{
			GiftStoreItem giftStoreItem = GameStaticVar.gamePlayer._0024nae(p1.Value.ID);
			return StoreGiftPanel.IsValidGiftGood(p1.Value, giftStoreItem, datetime) && !StoreGiftWareItem.IsGiftItemSellOut(giftStoreItem, p1.Value, ref selloutcfg, ref selloutitem);
		}).Any();
	}

	public static bool AnyMissionReward()
	{
		ILBOperationalActivityBase missionInfo = NewPlayerGiftUtility.GetNewPlayerGiftActivityInfo();
		if (missionInfo == null)
		{
			return false;
		}
		return missionInfo._0024Fke().OperationalActivityParms.Any((ActivityParam p1) => OperateActivityUIUtil.GetMissionStatus(missionInfo, p1) != OperationalActivityMissionStatus.GetReward);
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
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_mainCtrl.ShowUI(m_missionInfo, m_giftItemsData, 0, p);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		int dayOfYear = UnnaturalTimeCalculator._0024ENb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
		GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_ShenQueGift, 0);
		GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_ShenQueGift, 0, dayOfYear);
		Singleton<RedPointSystem>.Instance._0024dqb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift);
	}

	private void OnGiftItemClick(StoreGiftWareItem p1)
	{
		if (p1.m_bSeldOut)
		{
			Debug.LogError("storeItem sellout :" + p1.m_data.ItemCfg.ID);
			return;
		}
		GiftWareItemData data = p1.m_data;
		if (p1.m_data.IsFixStoreItem)
		{
			FixedStore p2 = GameStaticVar.gamePlayer._0024fvD((int)p1.m_data.ItemGold.itemfix.Cfg.StoreID);
			ShowGoldItemBuyUI(p2, p1.m_data.ItemGold.itemfix, p1.m_data.ItemGold);
		}
		else
		{
			ShowGiftItemBuyUI(data);
		}
	}

	private static void ShowGiftItemBuyUI(GiftWareItemData p1)
	{
		StoreItemBuyUITask.StartTask(p1, null, (int num) =>
		{
			bool result;
			if (num > 1)
			{
				GameStaticVar.gamePlayer._0024Nae(p1.ItemCfg.ID, out var p2);
				if (p2 != 0)
				{
					CommonUtility.ShowErrorCodeStringInfo(p2);
					result = false;
				}
				else
				{
					ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p1.ItemCfg.Group);
					if (configDataGiftStoreItemInfo == null)
					{
						result = false;
						Debug.LogError("InValid Gift Group:" + p1.ItemCfg.Group);
					}
					else
					{
						result = GameDoPay.GiftStoreBuyReq(p1.ItemCfg.ID, configDataGiftStoreItemInfo, 1);
					}
				}
			}
			else
			{
				result = GameDoPay.GiftStoreBuyReq(p1.ItemCfg, num);
			}
			return result;
		});
	}

	private void ShowGoldItemBuyUI(FixedStore p1, FixedStoreItem p2, GoldWareItemData p3)
	{
		StoreItemBuyUITask.StartTask(p3, null, (int num) =>
		{
			if (GameStaticVar.gamePlayer._0024aXd(p1, p2, num, out var p4))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask(p1._0024PIb(), p2._0024sib(), -1, num);
				storeBuyFixItemNetTask.OnAck = (int num2, int num3, int num4, List<BagItem> p5) =>
				{
					if (num2 != 0)
					{
						TipWindowUITask.ShowTipWindow(num2, TipWindowUITask.TipType.Normal);
					}
					ShowRewardUITask.StartUITask(p5, p2: false, () =>
					{
						UpdateDataCache();
						m_mainCtrl.ShowUI(m_missionInfo, m_giftItemsData, m_mainCtrl.CurrentSelectTabIndex);
					});
				};
				storeBuyFixItemNetTask.Start();
				return true;
			}
			if (p4 != 0)
			{
				TipWindowUITask.ShowTipWindow(p4, TipWindowUITask.TipType.Normal);
			}
			return false;
		});
	}

	private void PlayerContext_OnGiftStoreBuyNtf(string p1)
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

	private void OnGetMissionReward(ILBOperationalActivityBase p1, ActivityParam p2, int p3 = 0)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		OperationalActivityGainRewardNetTask operationalActivityGainRewardNetTask = new OperationalActivityGainRewardNetTask(p1, p2, p3);
		operationalActivityGainRewardNetTask.EventOnStop += (Task task) =>
		{
			OperationalActivityGainRewardNetTask operationalActivityGainRewardNetTask2 = task as OperationalActivityGainRewardNetTask;
			if (operationalActivityGainRewardNetTask2 != null && operationalActivityGainRewardNetTask2.Result == 0)
			{
				ShowRewardUITask.StartUITask(operationalActivityGainRewardNetTask2.RewardItems, p2: false, () =>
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
