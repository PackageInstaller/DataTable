using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CatPickUpUITask(string p1) : RotaryTableBaseUITask(p1)
{
	private CatPickUpUIController m_mainCtrl;

	private bool m_isTen;

	private LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "CatPickUpUILayer",
			m_layerResPath = ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_CatPickUpMainLayerResPath),
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CatPickUpTicketExchangeUILayer",
			m_layerResPath = ConstDefine.m_activityCatDiceExchangeUIResPath,
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "CatPickUpRewardRecordUILayer",
			m_layerResPath = ConstDefine.m_activityCatDiceRecordUIResPath,
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[4]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CatPickUpUILayer",
			m_attachPath = "./",
			m_ctrlName = "CatPickUpUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CatPickUpUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CatPickUpTicketExchangeUILayer",
			m_attachPath = "./",
			m_ctrlName = "RotaryTableTicketExchangeUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RotaryTableTicketExchangeUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CatPickUpTicketExchangeUILayer",
			m_attachPath = "./PlayerCurrency",
			m_ctrlName = "PlayerCurrencyUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlayerCurrencyUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "CatPickUpRewardRecordUILayer",
			m_attachPath = "./",
			m_ctrlName = "RotaryTableRewardRecordUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RotaryTableRewardRecordUIController")
		}
	};

	private static string TaskName = "CatPickUpUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CatPickUpUITask StartUITask(UIIntent p1, Action<bool> p2 = null)
	{
		if (!RotaryTableUtils.CanEnterDice(p1: true))
		{
			return null;
		}
		UIIntentReturnable p3 = new UIIntentReturnable(p1, TaskName);
		CatPickUpUITask obj = UIManager.Instance.StartUITask(p3, p2: true, p3: false, null, p2) as CatPickUpUITask;
		if (obj == null)
		{
			Debug.LogError("CatPickUpUITask.StartUITask fail");
		}
		return obj;
	}

	public static void TestWink()
	{
		CatPickUpUITask task = UIManager.Instance.FindUITaskWithName(TaskName) as CatPickUpUITask;
		if (task == null || task.State != TaskState.Running)
		{
			return;
		}
		task.m_mainCtrl.Play(0, p2: false, 0, 0, p5: false, () =>
		{
			task.m_mainCtrl.SetFinalRollItem(null, () =>
			{
				task.StartUpdatePipeLine();
			});
		});
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnNewIntent(p1, p2);
	}

	protected override void AnalyseIntent(UIIntent p1)
	{
		base.AnalyseIntent(p1);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (ItemInfo curActivityReward in RotaryTableUtils.GetCurActivityRewardList())
		{
			string itemIcon = UIUtility.GetItemIcon(curActivityReward.ItemId, curActivityReward.ItemType);
			list.Add(itemIcon);
		}
		return list;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CatPickUpUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_skipWinkButton", OnSkipWinkButtonClick);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	protected override void AddUIEventListener()
	{
		base.AddUIEventListener();
	}

	protected override void RemoveUIEventListener()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_skipWinkButton", null);
		}
		base.RemoveUIEventListener();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel();
		}
		base.UpdateView();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (!RotaryTableUtils.IsActivityInOperation(p1: false))
		{
			m_mainCtrl.SetOverState(p1: true);
		}
	}

	private void OnSkipWinkButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.StopWink();
	}

	protected override void OnCloseBtnClick(UIControllerBase p1)
	{
		Debug.Log("CatPickUpUITask.OnCloseBtnClick");
		if (!m_mainCtrl.IsPlaying)
		{
			base.OnCloseBtnClick(p1);
		}
	}

	private bool OnBuyFixStoreItemRet(StoreId p1, int p2, int p3)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)p1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD((int)p1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p2);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int p4 = int.MinValue;
			if (GameStaticVar.gamePlayer._0024aXd(fixedStore, fixedStoreItem, p3, out p4))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask((int)p1, p2, -1, p3);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			StoreUICtrl.OnStoreError(p4, fixedStoreItem);
			if (p4 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024tib(), m_currIntent, StoreUICtrl.CloseWndBuy);
			}
		}
		return false;
	}

	private void OnFixedStoreBuytemAck(int p1, int p2, int p3, List<BagItem> p4)
	{
		if (p1 != 0)
		{
			StoreUITask.HandleNetError(p2, p3, p1);
		}
		else
		{
			DoRoll();
		}
	}

	protected override void OnRollButtonClick(bool p1)
	{
		Debug.Log("CatPickUpUITask.OnRollButtonClick");
		if (!RotaryTableUtils.CheckCanPlay(p1))
		{
			return;
		}
		m_isTen = p1;
		int p2 = 0;
		if (GameStaticVar.gamePlayer._0024KRD(RotaryTableUtils.GetActivityId(), m_isTen, out p2))
		{
			DoRoll();
		}
		else if (p2 == 3002)
		{
			ItemInfo itemInfo = RotaryTableUtils.GetCurDiceTableSetting().DiceConsumeItemInfos.get_Item(0);
			StoreId storeId = StoreId.StoreId_None;
			int storeItemId = 0;
			foreach (ConfigDataFixedStoreItemInfo value in ConfigDataLoader.Instance.GetAllConfigDataFixedStoreItemInfo().Values)
			{
				if (value.ItemId != itemInfo.ItemId)
				{
					continue;
				}
				FixedStore fixedStore = GameStaticVar.gamePlayer._0024fvD((int)value.StoreID);
				if (fixedStore != null)
				{
					FixedStoreItem fixedStoreItem = fixedStore._0024rIb(value.ID);
					if (fixedStoreItem != null && fixedStoreItem._0024CIb(1))
					{
						storeId = value.StoreID;
						storeItemId = value.ID;
					}
				}
			}
			FixedStore fixedStore2 = GameStaticVar.gamePlayer._0024fvD((int)storeId);
			FixedStoreItem fixedStoreItem2 = fixedStore2?._0024rIb(storeItemId);
			if (fixedStore2 == null || fixedStoreItem2 == null)
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
				Debug.LogError("CatPickUpUITask storeInfo == null || storeItem == null");
				return;
			}
			int num = GameStaticVar.gamePlayer._0024Sud(itemInfo.ItemId, itemInfo.ItemType);
			int num2 = ((!m_isTen) ? 1 : 10);
			int lackCount = num2 * itemInfo.Count;
			if (lackCount <= 0)
			{
				TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
				Debug.LogError("WishJewelryUITask lackCount <= 0");
				return;
			}
			int num3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceDrawDailyCount) - GameStaticVar.gamePlayer._0024lRD();
			if (num2 <= num3 - num / itemInfo.Count)
			{
				int num4 = fixedStoreItem2._0024uib(lackCount, GameStaticVar.playerContext.GetCurrServerTime());
				if (GameStaticVar.gamePlayer._0024RkD(CurrencyType.CurrencyType_Crystal, num4))
				{
					MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_CatPickUpBuyDrawItemTip), fixedStoreItem2.Cfg.Name, num4, lackCount, num3), () =>
					{
						OnBuyFixStoreItemRet(storeId, storeItemId, lackCount);
					}, null);
				}
				else
				{
					MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WishJewelryBuyDrawItemLackCrystalTip), num4, lackCount, fixedStoreItem2.Cfg.Name), () =>
					{
						ItemGetApproachUITask.StartUITask(ItemType.ItemType_Currency, 2, m_currIntent);
					}, null);
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CatPickUpTimeLackTip);
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
		}
	}

	private void DoRoll()
	{
		m_mainCtrl.SetRollButtonUIState(p1: true, m_isTen);
		int from = RotaryTableUtils.GetCurrentCell();
		new RotaryTableDiceRollReqNetTask(RotaryTableUtils.GetActivityId(), m_isTen, p3: false).Send((RotaryTableDiceRollReqNetTask p1) =>
		{
			if (p1.Result == 0)
			{
				m_mainCtrl.UpdateLeftTime();
				m_mainCtrl.SetRollButtonIntractable(p1: false);
				int p2 = ((p1.stopSlot < from) ? (p1.stopSlot + m_totalRewardCount) : p1.stopSlot);
				m_mainCtrl.Play(p1.rollNum, p1.isLucky, from, p2, p1.isTen, () =>
				{
					OnPlayAniEnd(p1.rewardItems);
				});
			}
			else
			{
				m_mainCtrl.SetRollButtonUIState(p1: false, p2: false);
				m_mainCtrl.SetRollButtonIntractable(p1: true);
				if (p1.Result == 2008 || p1.Result == 3002)
				{
					RotaryTableUtils.OnCostItemNotEnough(RotaryTableUtils.GetCurDiceConsumeItem(), m_currIntent);
				}
				else
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(p1.Result);
				}
			}
		});
	}

	protected override void OnPlayAniEnd(List<BagItem> p1)
	{
		m_mainCtrl.SetFinalRollItem(p1, () =>
		{
			ShowRewardUITask.StartUITask(p1, p2: false, () =>
			{
				if (p1.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul))
				{
					BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
				}
			});
			m_mainCtrl.SetRollButtonUIState(p1: false, p2: false);
			m_mainCtrl.SetRollButtonIntractable(p1: true);
			StartUpdatePipeLine();
		});
	}

	protected override void HandleUIAudio()
	{
		base.HandleUIAudio();
	}
}
