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

public class CatPickUpUITask(string _1) : RotaryTableBaseUITask(_1)
{
	private CatPickUpUIController m_mainCtrl;

	private bool m_isTen;

	private LayerDesc[] m_layerDescArray = new LayerDesc[3]
	{
		new LayerDesc
		{
			m_layerName = "CatPickUpUILayer",
			m_layerResPath = ConfigDataUtils._0024oGb(ConfigableConstId.ConfigableConstId_CatPickUpMainLayerResPath),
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

	public static CatPickUpUITask StartUITask(UIIntent _1, Action<bool> _1 = null)
	{
		if (!RotaryTableUtils.CanEnterDice(_1: true))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		CatPickUpUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1) as CatPickUpUITask;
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
		task.m_mainCtrl.Play(0, _1: false, 0, 0, _1: false, () =>
		{
			task.m_mainCtrl.SetFinalRollItem(null, () =>
			{
				task.StartUpdatePipeLine();
			});
		});
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnNewIntent(_1, _1);
	}

	protected override void AnalyseIntent(UIIntent _1)
	{
		base.AnalyseIntent(_1);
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
		if (!RotaryTableUtils.IsActivityInOperation(_1: false))
		{
			m_mainCtrl.SetOverState(_1: true);
		}
	}

	private void OnSkipWinkButtonClick(UIControllerBase _1)
	{
		m_mainCtrl.StopWink();
	}

	protected override void OnCloseBtnClick(UIControllerBase _1)
	{
		Debug.Log("CatPickUpUITask.OnCloseBtnClick");
		if (!m_mainCtrl.IsPlaying)
		{
			base.OnCloseBtnClick(_1);
		}
	}

	private bool OnBuyFixStoreItemRet(StoreId _1, int _1, int _1)
	{
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo((int)_1);
		if (configDataStoreInfo == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = GameStaticVar.gamePlayer._0024duD((int)_1);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024lib(_1);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int _2 = int.MinValue;
			if (GameStaticVar.gamePlayer._0024ywd(fixedStore, fixedStoreItem, _1, out _2))
			{
				StoreBuyFixItemNetTask storeBuyFixItemNetTask = new StoreBuyFixItemNetTask((int)_1, _1, -1, _1);
				storeBuyFixItemNetTask.OnAck = OnFixedStoreBuytemAck;
				storeBuyFixItemNetTask.Start();
				return true;
			}
			StoreUICtrl.OnStoreError(_2, fixedStoreItem);
			if (_2 == 5002)
			{
				ItemGetApproachUITask.NotEnoughToPay(ItemType.ItemType_Currency, fixedStoreItem._0024nHb(), m_currIntent, StoreUICtrl.CloseWndBuy);
			}
		}
		return false;
	}

	private void OnFixedStoreBuytemAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			StoreUITask.HandleNetError(_1, _1, _1);
		}
		else
		{
			DoRoll();
		}
	}

	protected override void OnRollButtonClick(bool _1)
	{
		Debug.Log("CatPickUpUITask.OnRollButtonClick");
		if (!RotaryTableUtils.CheckCanPlay(_1))
		{
			return;
		}
		m_isTen = _1;
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024IQD(RotaryTableUtils.GetActivityId(), m_isTen, out _2))
		{
			DoRoll();
		}
		else if (_2 == 3002)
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
				FixedStore fixedStore = GameStaticVar.gamePlayer._0024duD((int)value.StoreID);
				if (fixedStore != null)
				{
					FixedStoreItem fixedStoreItem = fixedStore._0024lib(value.ID);
					if (fixedStoreItem != null && fixedStoreItem._0024WHb(1))
					{
						storeId = value.StoreID;
						storeItemId = value.ID;
					}
				}
			}
			FixedStore fixedStore2 = GameStaticVar.gamePlayer._0024duD((int)storeId);
			FixedStoreItem fixedStoreItem2 = fixedStore2?._0024lib(storeItemId);
			if (fixedStore2 == null || fixedStoreItem2 == null)
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
				Debug.LogError("CatPickUpUITask storeInfo == null || storeItem == null");
				return;
			}
			int num = GameStaticVar.gamePlayer._0024Qtd(itemInfo.ItemId, itemInfo.ItemType);
			int num2 = ((!m_isTen) ? 1 : 10);
			int lackCount = num2 * itemInfo.Count;
			if (lackCount <= 0)
			{
				TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
				Debug.LogError("WishJewelryUITask lackCount <= 0");
				return;
			}
			int num3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DiceDrawDailyCount) - GameStaticVar.gamePlayer._0024jQD();
			if (num2 <= num3 - num / itemInfo.Count)
			{
				int num4 = fixedStoreItem2._0024oHb(lackCount, GameStaticVar.playerContext.GetCurrServerTime());
				if (GameStaticVar.gamePlayer._0024PjD(CurrencyType.CurrencyType_Crystal, num4))
				{
					MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CatPickUpBuyDrawItemTip), fixedStoreItem2.Cfg.Name, num4, lackCount, num3), () =>
					{
						OnBuyFixStoreItemRet(storeId, storeItemId, lackCount);
					}, null);
				}
				else
				{
					MessageBox.Show(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_WishJewelryBuyDrawItemLackCrystalTip), num4, lackCount, fixedStoreItem2.Cfg.Name), () =>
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
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
		}
	}

	private void DoRoll()
	{
		m_mainCtrl.SetRollButtonUIState(_1: true, m_isTen);
		int from = RotaryTableUtils.GetCurrentCell();
		new RotaryTableDiceRollReqNetTask(RotaryTableUtils.GetActivityId(), m_isTen, _1: false).Send((RotaryTableDiceRollReqNetTask rotaryTableDiceRollReqNetTask) =>
		{
			if (rotaryTableDiceRollReqNetTask.Result == 0)
			{
				m_mainCtrl.UpdateLeftTime();
				m_mainCtrl.SetRollButtonIntractable(_1: false);
				int num = ((rotaryTableDiceRollReqNetTask.stopSlot < from) ? (rotaryTableDiceRollReqNetTask.stopSlot + m_totalRewardCount) : rotaryTableDiceRollReqNetTask.stopSlot);
				m_mainCtrl.Play(rotaryTableDiceRollReqNetTask.rollNum, rotaryTableDiceRollReqNetTask.isLucky, from, num, rotaryTableDiceRollReqNetTask.isTen, () =>
				{
					OnPlayAniEnd(rotaryTableDiceRollReqNetTask.rewardItems);
				});
			}
			else
			{
				m_mainCtrl.SetRollButtonUIState(false, false);
				m_mainCtrl.SetRollButtonIntractable(_1: true);
				if (rotaryTableDiceRollReqNetTask.Result == 2008 || rotaryTableDiceRollReqNetTask.Result == 3002)
				{
					RotaryTableUtils.OnCostItemNotEnough(RotaryTableUtils.GetCurDiceConsumeItem(), m_currIntent);
				}
				else
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(rotaryTableDiceRollReqNetTask.Result);
				}
			}
		});
	}

	protected override void OnPlayAniEnd(List<BagItem> _1)
	{
		m_mainCtrl.SetFinalRollItem(_1, () =>
		{
			ShowRewardUITask.StartUITask(_1, _1: false, () =>
			{
				if (_1.Any((BagItem bagItem) => bagItem.m_type == ItemType.ItemType_Soul))
				{
					BagUtilty.TryShowBagSoulFullWarning(CurrentIntent);
				}
			});
			m_mainCtrl.SetRollButtonUIState(false, false);
			m_mainCtrl.SetRollButtonIntractable(_1: true);
			StartUpdatePipeLine();
		});
	}

	protected override void HandleUIAudio()
	{
		base.HandleUIAudio();
	}
}
