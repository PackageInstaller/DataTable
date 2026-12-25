using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class FlopGameConstStoreUITask(string p1) : UITask(typeof(FlopGameConstStoreUITask).Name)
{
	private FlopGameRandomStoreUIController m_mainCtrl;

	private FlopGameRandomStorePanelUIController m_panelCtrl;

	private List<FlopGameRandomStoreUITask.RandomStoreItemData> m_dataList = new List<FlopGameRandomStoreUITask.RandomStoreItemData>();

	private HashSet<int> m_currencyList = new HashSet<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameConstStoreUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsStorePrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FlopGameConstStorePanelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorStorePanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameConstStoreUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameRandomStoreUIController"),
			m_ctrlName = "FlopGameRandomStoreUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameConstStorePanelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameRandomStorePanelUIController"),
			m_ctrlName = "FlopGameRandomStorePanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameConstStoreUITask StartUITask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(FlopGameConstStoreUITask).Name);
		FlopGameConstStoreUITask obj = UIManager.Instance.StartUITask(p2, p2: true) as FlopGameConstStoreUITask;
		if (obj == null)
		{
			Debug.LogError("start FlopGameConstStoreUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			FlopGameRandomStoreUIController mainCtrl = m_mainCtrl;
			mainCtrl.Event_OnCurrencyClicked = (Action<FlopGameRandomStoreCurrencyUIController>)Delegate.Remove(mainCtrl.Event_OnCurrencyClicked, new Action<FlopGameRandomStoreCurrencyUIController>(OnCurrecnyClicked));
			FlopGameRandomStoreUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.Event_OnItemClicked = (Action<FlopGameRandomStoreItemUIController>)Delegate.Remove(mainCtrl2.Event_OnItemClicked, new Action<FlopGameRandomStoreItemUIController>(OnItemClicked));
			m_mainCtrl.CleanComponent();
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as FlopGameRandomStoreUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClicked);
			m_mainCtrl.SetButtonClickListener("m_refreshButton", OnRefreshButtonClicked);
			m_mainCtrl.SetButtonClickListener("m_explainButton", OnDescButtonClick);
			FlopGameRandomStoreUIController mainCtrl = m_mainCtrl;
			mainCtrl.Event_OnCurrencyClicked = (Action<FlopGameRandomStoreCurrencyUIController>)Delegate.Combine(mainCtrl.Event_OnCurrencyClicked, new Action<FlopGameRandomStoreCurrencyUIController>(OnCurrecnyClicked));
			FlopGameRandomStoreUIController mainCtrl2 = m_mainCtrl;
			mainCtrl2.Event_OnItemClicked = (Action<FlopGameRandomStoreItemUIController>)Delegate.Combine(mainCtrl2.Event_OnItemClicked, new Action<FlopGameRandomStoreItemUIController>(OnItemClicked));
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_panelCtrl = m_uiCtrlArray[1] as FlopGameRandomStorePanelUIController;
		}
		if (m_panelCtrl != null)
		{
			m_panelCtrl.SetButtonClickListener("m_closeButton", OnCloseItemPanel);
			m_panelCtrl.SetButtonClickListener("m_blackBGButton", OnCloseItemPanel);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_dataList.Clear();
		m_currencyList.Clear();
		foreach (TearlessGateStoreItem item in GameStaticVar.gamePlayer._0024VDD())
		{
			FlopGameRandomStoreUITask.RandomStoreItemData randomStoreItemData = new FlopGameRandomStoreUITask.RandomStoreItemData(item);
			m_dataList.Add(randomStoreItemData);
			foreach (ItemInfo needItem in randomStoreItemData.Config.NeedItems)
			{
				m_currencyList.Add(needItem.ItemId);
			}
		}
		m_dataList.Sort((FlopGameRandomStoreUITask.RandomStoreItemData p1, FlopGameRandomStoreUITask.RandomStoreItemData p2) => (p1.Config.DisplayOrder - p2.Config.DisplayOrder != 0) ? (p1.Config.DisplayOrder - p2.Config.DisplayOrder) : (p1.Config.ID - p2.Config.ID));
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateRefreshButton();
		m_mainCtrl.InitView(null, m_dataList, m_currencyList);
		m_mainCtrl.UpdateCurrency();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			int p = 0;
			bool p2 = GameStaticVar.gamePlayer._0024ide(out p);
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, p2));
		}
	}

	private void OnCloseButtonClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnRefreshButtonClicked(UIControllerBase p1)
	{
		Debug.Log("FlopGameConstStoreUITask OnRefreshButtonClicked");
		int err = 0;
		if (GameStaticVar.gamePlayer._0024Ide(out err))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateShopRefreshTip), () =>
			{
				TearlessGateLevelStoreRefreshNetTask tearlessGateLevelStoreRefreshNetTask = new TearlessGateLevelStoreRefreshNetTask();
				tearlessGateLevelStoreRefreshNetTask.EventOnStop += (Task task) =>
				{
					if ((task as TearlessGateLevelStoreRefreshNetTask).Result != err)
					{
						CommonUtility.ShowErrorCodeStringInfo(err);
					}
					StartUpdatePipeLine();
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
				};
				tearlessGateLevelStoreRefreshNetTask.Start();
			}, () =>
			{
				MessageBox.Close();
			}, MessageBoxType.Normal, p5: true);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(err);
		}
	}

	private void OnItemClicked(FlopGameRandomStoreItemUIController p1)
	{
		Debug.Log("FlopGameConstStoreUITask OnItemClicked");
		int err = 0;
		Action action = () =>
		{
			if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				m_panelCtrl.UpdateView(p1.m_data, err == 0, p1.m_data.Config.NeedItems, (int p3) => OnBuyButtonClicked(p1, p3), () =>
				{
					OnCloseItemPanel(null);
				});
				SceneManager.Instance.PushLayer(m_layerArray[1]);
				PlayUIProcess(m_panelCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		};
		if (GameStaticVar.gamePlayer._0024jde(p1.m_data.ItemInfo.Id, 1, out var _, out err))
		{
			action();
		}
		else if (err == 12757)
		{
			action();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(err);
		}
	}

	private void OnCloseItemPanel(UIControllerBase p1)
	{
		Debug.Log("FlopGameConstStoreUITask OnCloseItemPanel");
		if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
		{
			PlayUIProcess(m_panelCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			});
			m_panelCtrl.Clean();
		}
	}

	private bool OnBuyButtonClicked(FlopGameRandomStoreItemUIController p1, int p2)
	{
		Debug.Log("FlopGameConstStoreUITask OnBuyButtonClicked");
		int p3 = 0;
		if (GameStaticVar.gamePlayer._0024jde(p1.m_data.ItemInfo.Id, p2, out var _, out p3))
		{
			TearlessGateLevelStoreExchangeItemNetTask tearlessGateLevelStoreExchangeItemNetTask = new TearlessGateLevelStoreExchangeItemNetTask(p1.m_data.ItemInfo.Id, p2);
			tearlessGateLevelStoreExchangeItemNetTask.EventOnStop += (Task task) =>
			{
				if (task is TearlessGateLevelStoreExchangeItemNetTask tearlessGateLevelStoreExchangeItemNetTask2)
				{
					if (tearlessGateLevelStoreExchangeItemNetTask2.Result != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(tearlessGateLevelStoreExchangeItemNetTask2.Result);
					}
					else
					{
						ShowRewardUITask.StartUITask(tearlessGateLevelStoreExchangeItemNetTask2.m_returnItems);
					}
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
					StartUpdatePipeLine();
				}
			};
			return tearlessGateLevelStoreExchangeItemNetTask.Start();
		}
		CommonUtility.ShowErrorCodeStringInfo(p3);
		return false;
	}

	private void OnCurrecnyClicked(FlopGameRandomStoreCurrencyUIController p1)
	{
		if (p1 != null && p1.m_itemConfig != null)
		{
			ItemGetApproachUITask.StartUITask(p1.m_itemConfig.ItemType, p1.m_itemConfig.ID, m_currIntent);
		}
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GateRandomShop);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
