using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ActivityStoreExchangeUITask : UITask
{
	private List<object> BuyFuncParam = new List<object>(3);

	private ActivityStoreExchangeUIController m_mainCtrl;

	public static string s_InitStoreType = "StorType";

	public ExchangeStore m_curStoreInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ActivityItemExchangeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/DreamStoreUIPrefabNEW.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ActivityItemExchangeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ActivityStoreExchangeUIController"),
			m_ctrlName = "ActivityStoreExchangeUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ActivityStoreExchangeUITask StartTask(int p1, UIIntent p2, Action p3 = null, Action<bool> p4 = null)
	{
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(p1);
		if (exchangeStore == null)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeInfo is null !!!" + p1);
			return null;
		}
		return StartTask(exchangeStore, p2, p3, p4);
	}

	public static ActivityStoreExchangeUITask StartTask(ExchangeStore p1, UIIntent p2, Action p3 = null, Action<bool> p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(ActivityStoreExchangeUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p3, p4) is ActivityStoreExchangeUITask result))
		{
			Debug.LogError("start ActivityStoreExchangeUITask error! ");
			return null;
		}
		return result;
	}

	public ActivityStoreExchangeUITask(string p1)
		: base(typeof(ActivityStoreExchangeUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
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
		InitDataFromUIIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		foreach (ExchangeStoreItem item in m_curStoreInfo._0024bib())
		{
			CollectSprite(m_assets, UIUtility.GetItemIcon(item._0024oHb().ItemId, item._0024oHb().ItemType));
			foreach (ItemInfo item2 in item._0024OHb())
			{
				CollectSprite(m_assets, UIUtility.GetItemIcon(item2.ItemId, item2.ItemType));
			}
		}
		return m_assets;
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

	protected override void OnReconnectInitEnd()
	{
		m_curStoreInfo = GameStaticVar.gamePlayer._0024Axd(m_curStoreInfo._0024Aib());
		UpdateView();
		base.OnReconnectInitEnd();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024wob(EventID.Bag_ItemChange, OnBagItemChange);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Bag_ItemChange, OnBagItemChange);
		base.UnregisterPlayerContextEvents();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ActivityStoreExchangeUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_sweepBtn", OnSweepBtnCb);
			m_mainCtrl.EventOnExchange += OnEventOnExchange;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnExchange -= OnEventOnExchange;
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState());
		}
		m_mainCtrl.UpdateView(m_curStoreInfo);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnSweepBtnCb(UIControllerBase p1)
	{
		StoreSweepUITask.StartUITask(CurrentIntent, m_curStoreInfo._0024Aib());
	}

	private void OnBagItemChange()
	{
		if (State == TaskState.Running && m_mainCtrl != null && m_curStoreInfo != null)
		{
			m_mainCtrl.UpdateView(m_curStoreInfo);
		}
	}

	public static bool CanBuyStoreItem(int p1, int p2, ExchangeStoreItem p3)
	{
		if (p3 == null)
		{
			return false;
		}
		int p4 = 0;
		bool flag = GameStaticVar.gamePlayer._0024UtD(p2, p3._0024nHb(), p1, out p3, out p4);
		if (p3 != null && p3._0024uHb() == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PrestigeLevelNoReach);
			return false;
		}
		if (p3 != null && p3._0024uHb() == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
		{
			int storeItemUnlockParam = p3._0024NHb().StoreItemUnlockParam1;
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(storeItemUnlockParam);
			if (configDataWayPointEventInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_WayPointLock), ConfigDataUtils._0024Shb(configDataWayPointEventInfo.NameStrKey)));
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointLock);
			}
			return false;
		}
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
		}
		return flag;
	}

	private int GetMaxCount(ExchangeStoreItem p1)
	{
		int num = -1;
		IEnumerable<ItemInfo> enumerable = p1._0024OHb();
		if (enumerable == null)
		{
			return 0;
		}
		foreach (ItemInfo item in enumerable)
		{
			int num2 = (int)BagUtilty.GetItemNum(item.ItemId, item.ItemType) / item.Count;
			num = ((num == -1) ? num2 : num);
			num = ((num2 < num) ? num2 : num);
		}
		return Math.Min(p1._0024PHb(), num);
	}

	private void OnEventOnExchange(ActivityItemExchangeItemUIController p1)
	{
		ExchangeStoreItem exchangeStoreItem = p1.ExchangeStoreItem;
		if (CanBuyStoreItem(1, m_curStoreInfo._0024Aib(), exchangeStoreItem))
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(exchangeStoreItem);
			int maxCount = GetMaxCount(exchangeStoreItem);
			ExchangeItemBuyUITask.StartTask(exchangeStoreItem, maxCount, StartItemExchangeNet);
		}
	}

	private bool StartItemExchangeNet(int p1)
	{
		if (BuyFuncParam.Count == 1)
		{
			if (!(BuyFuncParam.get_Item(0) is ExchangeStoreItem exchangeStoreItem))
			{
				Debug.LogError("StartItemExchangeNet error !");
				return false;
			}
			if (!CanBuyStoreItem(1, m_curStoreInfo._0024Aib(), exchangeStoreItem))
			{
				return false;
			}
			ActivityItemExchangeNetTask activityItemExchangeNetTask = new ActivityItemExchangeNetTask(m_curStoreInfo._0024Aib(), exchangeStoreItem._0024nHb(), p1);
			activityItemExchangeNetTask.EventOnStop += (Task task) =>
			{
				if (task is ActivityItemExchangeNetTask { IsNetworkError: false } activityItemExchangeNetTask2)
				{
					if (activityItemExchangeNetTask2.Result == 0)
					{
						ShowRewardUITask.StartUITask(activityItemExchangeNetTask2.m_bagItems);
						UpdateView();
					}
					else
					{
						CommonUtility.ShowErrorCodeStringInfo(activityItemExchangeNetTask2.Result);
					}
				}
			};
			activityItemExchangeNetTask.Start();
			return true;
		}
		return false;
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_curStoreInfo = uIIntentCustom.GetClassParam<ExchangeStore>(s_InitStoreType);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Market_0");
	}
}
