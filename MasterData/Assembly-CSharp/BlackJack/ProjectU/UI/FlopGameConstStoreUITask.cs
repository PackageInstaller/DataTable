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

public class FlopGameConstStoreUITask(string _1) : UITask(typeof(FlopGameConstStoreUITask).Name)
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

	public static FlopGameConstStoreUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlopGameConstStoreUITask).Name);
		FlopGameConstStoreUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as FlopGameConstStoreUITask;
		if (obj == null)
		{
			Debug.LogError("start FlopGameConstStoreUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
		foreach (TearlessGateStoreItem item in GameStaticVar.gamePlayer._0024Jyd())
		{
			FlopGameRandomStoreUITask.RandomStoreItemData randomStoreItemData = new FlopGameRandomStoreUITask.RandomStoreItemData(item);
			m_dataList.Add(randomStoreItemData);
			foreach (ItemInfo needItem in randomStoreItemData.Config.NeedItems)
			{
				m_currencyList.Add(needItem.ItemId);
			}
		}
		m_dataList.Sort((FlopGameRandomStoreUITask.RandomStoreItemData randomStoreItemData2, FlopGameRandomStoreUITask.RandomStoreItemData randomStoreItemData3) => (randomStoreItemData2.Config.DisplayOrder - randomStoreItemData3.Config.DisplayOrder != 0) ? (randomStoreItemData2.Config.DisplayOrder - randomStoreItemData3.Config.DisplayOrder) : (randomStoreItemData2.Config.ID - randomStoreItemData3.Config.ID));
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateRefreshButton();
		m_mainCtrl.InitView(null, m_dataList, m_currencyList);
		m_mainCtrl.UpdateCurrency();
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			int  = 0;
			bool flag = GameStaticVar.gamePlayer._0024OWD(out );
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true, flag));
		}
	}

	private void OnCloseButtonClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(false, false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnRefreshButtonClicked(UIControllerBase _1)
	{
		Debug.Log("FlopGameConstStoreUITask OnRefreshButtonClicked");
		int err = 0;
		if (GameStaticVar.gamePlayer._0024pWD(out err))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_TearlessGateShopRefreshTip), () =>
			{
				TearlessGateLevelStoreRefreshNetTask tearlessGateLevelStoreRefreshNetTask = new TearlessGateLevelStoreRefreshNetTask();
				tearlessGateLevelStoreRefreshNetTask.EventOnStop += (Task task) =>
				{
					if ((task as TearlessGateLevelStoreRefreshNetTask).Result != err)
					{
						CommonUtility.ShowErrorCodeStringInfo(err);
					}
					StartUpdatePipeLine();
					Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
				};
				tearlessGateLevelStoreRefreshNetTask.Start();
			}, () =>
			{
				MessageBox.Close();
			}, MessageBoxType.Normal, _1: true);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(err);
		}
	}

	private void OnItemClicked(FlopGameRandomStoreItemUIController _1)
	{
		Debug.Log("FlopGameConstStoreUITask OnItemClicked");
		int err = 0;
		Action action = () =>
		{
			if (m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
			{
				m_panelCtrl.UpdateView(_1.m_data, err == 0, _1.m_data.Config.NeedItems, (int num) => OnBuyButtonClicked(_1, num), () =>
				{
					OnCloseItemPanel(null);
				});
				SceneManager.Instance.PushLayer(m_layerArray[1]);
				PlayUIProcess(m_panelCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		};
		if (GameStaticVar.gamePlayer._0024PWD(_1.m_data.ItemInfo.Id, 1, out var _, out err))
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

	private void OnCloseItemPanel(UIControllerBase _1)
	{
		Debug.Log("FlopGameConstStoreUITask OnCloseItemPanel");
		if (m_layerArray[1].State == SceneLayerBase.LayerState.InStack)
		{
			PlayUIProcess(m_panelCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
			});
			m_panelCtrl.Clean();
		}
	}

	private bool OnBuyButtonClicked(FlopGameRandomStoreItemUIController _1, int _1)
	{
		Debug.Log("FlopGameConstStoreUITask OnBuyButtonClicked");
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024PWD(_1.m_data.ItemInfo.Id, _1, out var _, out _2))
		{
			TearlessGateLevelStoreExchangeItemNetTask tearlessGateLevelStoreExchangeItemNetTask = new TearlessGateLevelStoreExchangeItemNetTask(_1.m_data.ItemInfo.Id, _1);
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
					Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
					StartUpdatePipeLine();
				}
			};
			return tearlessGateLevelStoreExchangeItemNetTask.Start();
		}
		CommonUtility.ShowErrorCodeStringInfo(_2);
		return false;
	}

	private void OnCurrecnyClicked(FlopGameRandomStoreCurrencyUIController _1)
	{
		if (_1 != null && _1.m_itemConfig != null)
		{
			ItemGetApproachUITask.StartUITask(_1.m_itemConfig.ItemType, _1.m_itemConfig.ID, m_currIntent);
		}
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GateRandomShop);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
