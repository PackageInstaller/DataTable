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

public sealed class XiYouRogueStoreUITask(string p1) : UITask(typeof(XiYouRogueStoreUITask).Name)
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
	public static XiYouRogueStoreUITask StartUITask(UIIntent p1, XiyouShopEventInfo p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(XiYouRogueStoreUITask).Name);
		uIIntentReturnable.SetParam("eventInfo", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is XiYouRogueStoreUITask result))
		{
			Debug.LogError("start XiYouRogueStoreUITask error! ");
			return null;
		}
		return result;
	}

	private void ExtractParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_eventInfo = uIIntentCustom.GetClassParam<XiyouShopEventInfo>("eventInfo");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ExtractParam(p1);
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
		ExtractParam(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_eventInfo != null)
		{
			m_xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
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
		bool p = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		m_rogueStoreUI.ShowStoreUI(m_xiyouGameInfo, m_shopItemList, p);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void HandleNetReqAck(int p1, List<int> p2 = null)
	{
		int p3 = 0;
		if (!GameStaticVar.gamePlayer._0024Kbe(p1, p2, out p3))
		{
			TipWindowUITask.ShowTipWindow(p3, TipWindowUITask.TipType.Normal);
			return;
		}
		XiYouRogueBuyOrRemoveCardNetTask xiYouRogueBuyOrRemoveCardNetTask = new XiYouRogueBuyOrRemoveCardNetTask(p1, p2);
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

	private void OnCloseStoreUI(bool p1)
	{
		if (p1)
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
							Singleton<EventManager>.Instance._0024bOb(EventID.XiYouWayPointFinish);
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

	private void OnBuyItemOperation(XiyouShopEventInfo.ShopItem p1)
	{
		SceneManager.Instance.BringLayerToTop(m_layerArray[1] as UISceneLayer);
		m_buyItemCtrl.Show(p1);
	}

	private void OnCurrencyClick(int p1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			ItemGetApproachUITask.StartUITask(configDataItemInfo.ItemType, configDataItemInfo.ID, CurrentIntent, 0);
		}
	}

	private void OnCardShopClick()
	{
		XiYouCardShopUITask.StartUITask(CurrentIntent);
	}

	private void OnBuyOrRemoveCardClick(XiyouShopEventInfo.ShopItem p1)
	{
		XiYouRogueBuyOrRemoveCardUITask.StartUITask(CurrentIntent, p1.Id, p1.Price).ActionOnConfirmChoose = (int[] array) =>
		{
			if (array.Length != 0)
			{
				HandleNetReqAck(p1.Id, array.ToList());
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

	private void OnBuyItem(int p1)
	{
		HandleNetReqAck(p1);
		OnBuyItemUIClose();
	}
}
