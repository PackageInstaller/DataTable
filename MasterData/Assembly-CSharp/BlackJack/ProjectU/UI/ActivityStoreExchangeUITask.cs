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

	public static ActivityStoreExchangeUITask StartTask(int _1, UIIntent _1, Action _1 = null, Action<bool> _1 = null)
	{
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024YVd(_1);
		if (exchangeStore == null)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeInfo is null !!!" + _1);
			return null;
		}
		return StartTask(exchangeStore, _1, _1, _1);
	}

	public static ActivityStoreExchangeUITask StartTask(ExchangeStore _1, UIIntent _1, Action _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ActivityStoreExchangeUITask).Name);
		uIIntentReturnable.SetParam(s_InitStoreType, _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1, _1) is ActivityStoreExchangeUITask result))
		{
			Debug.LogError("start ActivityStoreExchangeUITask error! ");
			return null;
		}
		return result;
	}

	public ActivityStoreExchangeUITask(string _1)
		: base(typeof(ActivityStoreExchangeUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		HandleUIAudio();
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
		InitDataFromUIIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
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
		foreach (ExchangeStoreItem item in m_curStoreInfo._0024vhb())
		{
			CollectSprite(m_assets, UIUtility.GetItemIcon(item._0024ihb().ItemId, item._0024ihb().ItemType));
			foreach (ItemInfo item2 in item._0024Ihb())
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
		m_curStoreInfo = GameStaticVar.gamePlayer._0024YVd(m_curStoreInfo._0024Uhb());
		UpdateView();
		base.OnReconnectInitEnd();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnBagItemChange);
	}

	protected override void UnregisterPlayerContextEvents()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnBagItemChange);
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

	private void OnCloseCb(UIControllerBase _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnSweepBtnCb(UIControllerBase _1)
	{
		StoreSweepUITask.StartUITask(CurrentIntent, m_curStoreInfo._0024Uhb());
	}

	private void OnBagItemChange()
	{
		if (State == TaskState.Running && m_mainCtrl != null && m_curStoreInfo != null)
		{
			m_mainCtrl.UpdateView(m_curStoreInfo);
		}
	}

	public static bool CanBuyStoreItem(int _1, int _1, ExchangeStoreItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int _2 = 0;
		bool flag = GameStaticVar.gamePlayer._0024SsD(_1, _1._0024hhb(), _1, out _1, out _2);
		if (_1 != null && _1._0024ohb() == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PrestigeLevelNoReach);
			return false;
		}
		if (_1 != null && _1._0024ohb() == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
		{
			int storeItemUnlockParam = _1._0024Hhb().StoreItemUnlockParam1;
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(storeItemUnlockParam);
			if (configDataWayPointEventInfo != null)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_WayPointLock), ConfigDataUtils._0024MGb(configDataWayPointEventInfo.NameStrKey)));
			}
			else
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointLock);
			}
			return false;
		}
		if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
		}
		return flag;
	}

	private int GetMaxCount(ExchangeStoreItem _1)
	{
		int num = -1;
		IEnumerable<ItemInfo> enumerable = _1._0024Ihb();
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
		return Math.Min(_1._0024Jhb(), num);
	}

	private void OnEventOnExchange(ActivityItemExchangeItemUIController _1)
	{
		ExchangeStoreItem exchangeStoreItem = _1.ExchangeStoreItem;
		if (CanBuyStoreItem(1, m_curStoreInfo._0024Uhb(), exchangeStoreItem))
		{
			BuyFuncParam.Clear();
			BuyFuncParam.Add(exchangeStoreItem);
			int maxCount = GetMaxCount(exchangeStoreItem);
			ExchangeItemBuyUITask.StartTask(exchangeStoreItem, maxCount, StartItemExchangeNet);
		}
	}

	private bool StartItemExchangeNet(int _1)
	{
		if (BuyFuncParam.Count == 1)
		{
			if (!(BuyFuncParam.get_Item(0) is ExchangeStoreItem exchangeStoreItem))
			{
				Debug.LogError("StartItemExchangeNet error !");
				return false;
			}
			if (!CanBuyStoreItem(1, m_curStoreInfo._0024Uhb(), exchangeStoreItem))
			{
				return false;
			}
			ActivityItemExchangeNetTask activityItemExchangeNetTask = new ActivityItemExchangeNetTask(m_curStoreInfo._0024Uhb(), exchangeStoreItem._0024hhb(), _1);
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

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_curStoreInfo = uIIntentCustom.GetClassParam<ExchangeStore>(s_InitStoreType);
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Market_0");
	}
}
