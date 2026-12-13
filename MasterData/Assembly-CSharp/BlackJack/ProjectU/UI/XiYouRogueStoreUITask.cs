using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using IngameDebugConsole;

namespace BlackJack.ProjectU.UI;

public sealed class XiYouRogueStoreUITask(string _1) : UITask(typeof(XiYouRogueStoreUITask).Name)
{
	private XiyouGameInfo m_xiyouGameInfo;

	private XiyouShopEventInfo m_eventInfo;

	private List<XiyouShopEventInfo.ShopItem> m_shopItemList = new List<XiyouShopEventInfo.ShopItem>();

	private XiYouRogueStoreUIController m_rogueStoreUI;

	private XiYouRogueStoreItemBuyUIController m_buyItemCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "XiYouRogueStoreLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouStorePrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "XiYouRogueStoreBuyItemLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/StoreWindowUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueStoreLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueStoreUIController"),
			m_ctrlName = "XiYouRogueStoreUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouRogueStoreBuyItemLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouRogueStoreItemBuyUIController"),
			m_ctrlName = "XiYouRogueStoreItemBuyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	[ConsoleMethod("xiyouroguestore", "打开西游肉鸽商店", new string[] { })]
	public static XiYouRogueStoreUITask StartUITask(UIIntent _1, XiyouShopEventInfo _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouRogueStoreUITask).Name);
		uIIntentReturnable.SetParam("eventInfo", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is XiYouRogueStoreUITask result))
		{
			Debug.LogError("start XiYouRogueStoreUITask error! ");
			return null;
		}
		return result;
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_eventInfo = uIIntentCustom.GetClassParam<XiyouShopEventInfo>("eventInfo");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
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
		ExtractParam(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_eventInfo != null)
		{
			m_xiyouGameInfo = GameStaticVar.gamePlayer._0024lae();
			m_shopItemList = m_eventInfo.ShopItems;
		}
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
		m_rogueStoreUI = m_uiCtrlArray[0] as XiYouRogueStoreUIController;
		if (m_rogueStoreUI != null)
		{
			m_rogueStoreUI.ActionOnCloseUI = OnCloseStoreUI;
			m_rogueStoreUI.ActionOnBuyItemOperation = OnBuyItemOperation;
			m_rogueStoreUI.ActionOnCurrencyClick = OnCurrencyClick;
			m_rogueStoreUI.ActionOnBuyCardBtnClick = OnBuyOrRemoveCardClick;
			m_rogueStoreUI.ActionOnRemoveCardBtnClick = OnBuyOrRemoveCardClick;
			m_rogueStoreUI.ActionOnCardShopClick = OnCardShopClick;
		}
		m_buyItemCtrl = m_uiCtrlArray[1] as XiYouRogueStoreItemBuyUIController;
		if (m_buyItemCtrl != null)
		{
			m_buyItemCtrl.ActionClose = OnBuyItemUIClose;
			m_buyItemCtrl.ActionOnBuy = OnBuyItem;
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_rogueStoreUI.ShowStoreUI(m_xiyouGameInfo, m_shopItemList, flag);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void HandleNetReqAck(int _1, List<int> _1 = null)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024Iae(_1, _1, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		XiYouRogueBuyOrRemoveCardNetTask xiYouRogueBuyOrRemoveCardNetTask = new XiYouRogueBuyOrRemoveCardNetTask(_1, _1);
		xiYouRogueBuyOrRemoveCardNetTask.EventOnStop += (Task task) =>
		{
			if (task is XiYouRogueBuyOrRemoveCardNetTask { Result: 0 })
			{
				m_rogueStoreUI.ShowCurrencyFlash();
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_XiyouRogueStoreBuySuccess);
				StartUpdatePipeLine();
			}
		};
		xiYouRogueBuyOrRemoveCardNetTask.Start();
	}

	private void OnCloseStoreUI(bool _1)
	{
		if (_1)
		{
			MessageBox.Show(StringTableId.StringTableId_XiyouRogueStoreSkipTip, () =>
			{
				new XiYouWayPointEventCompleteNetTask().Send((XiYouWayPointEventCompleteNetTask xiYouWayPointEventCompleteNetTask) =>
				{
					if (xiYouWayPointEventCompleteNetTask.Result == 0)
					{
						m_rogueStoreUI.CloseStoreUI(() =>
						{
							Stop();
							ReturnPrevUITask();
							Singleton<EventManager>.Instance._0024vNb(EventID.XiYouWayPointFinish);
						});
					}
				});
			}, () =>
			{
			});
		}
		else
		{
			m_rogueStoreUI.CloseStoreUI(() =>
			{
				Stop();
				ReturnPrevUITask();
			});
		}
	}

	private void OnBuyItemOperation(XiyouShopEventInfo.ShopItem _1)
	{
		SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
		m_buyItemCtrl.Show(_1);
	}

	private void OnCurrencyClick(int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, CurrentIntent, 0);
		}
	}

	private void OnCardShopClick()
	{
		XiYouCardShopUITask.StartUITask(CurrentIntent);
	}

	private void OnBuyOrRemoveCardClick(XiyouShopEventInfo.ShopItem _1)
	{
		XiYouRogueBuyOrRemoveCardUITask.StartUITask(CurrentIntent, _1.Id, _1.Price).ActionOnConfirmChoose = (int[] array) =>
		{
			if (array.Length != 0)
			{
				HandleNetReqAck(_1.Id, array.ToList());
			}
		};
	}

	private void OnBuyItemUIClose()
	{
		m_buyItemCtrl.CloseUI(() =>
		{
			SceneManager.Instance.PopLayer(m_layerArray[1] as UISceneLayer);
			StartUpdatePipeLine();
		});
	}

	private void OnBuyItem(int _1)
	{
		HandleNetReqAck(_1);
		OnBuyItemUIClose();
	}
}
