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

public class FlopGameRandomStoreUITask(string _1) : UITask(typeof(FlopGameRandomStoreUITask).Name)
{
	public class RandomStoreItemData
	{
		public ConfigDataTearlessGateRandomStoreItemInfo Config { get; private set; }

		public TearlessGateStoreItem ItemInfo { get; private set; }

		public bool IsSellOut => Config.SellNumMax <= ItemInfo.SellNum;

		public Grid2D Pos { get; private set; }

		public RandomStoreItemData(Grid2D _1, TearlessGateStoreItem _1)
		{
			Pos = _1;
			ItemInfo = _1;
			Config = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(_1.StoreId);
		}

		public RandomStoreItemData(TearlessGateStoreItem _1)
		{
			ItemInfo = _1;
			Config = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(_1.StoreId);
			Pos = Grid2D.Null;
		}

		public void UpdateInfo()
		{
			if (Grid2D._0024Bfb(Pos, Grid2D.Null))
			{
				ItemInfo = GameStaticVar.gamePlayer._0024SCD(Pos, ItemInfo.Id);
				return;
			}
			TearlessGateResidentShopInfo tearlessGateResidentShopInfo = GameStaticVar.gamePlayer._0024pCD()?.ResidentShopInfo;
			if (tearlessGateResidentShopInfo != null)
			{
				ItemInfo = tearlessGateResidentShopInfo.StoreItems.Find((TearlessGateStoreItem tearlessGateStoreItem) => tearlessGateStoreItem.Id == ItemInfo.Id);
			}
		}
	}

	private FlopGameRandomStoreUIController m_mainCtrl;

	private FlopGameRandomStorePanelUIController m_panelCtrl;

	private TearlessGateRandomShopGridInfo m_currGridInfo;

	private List<RandomStoreItemData> m_dataList = new List<RandomStoreItemData>();

	private HashSet<int> m_currencyList = new HashSet<int>();

	private Action Event_OnEnd;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "FlopGameRandomStoreUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsStorePrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "FlopGameRandomStorePanelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorStorePanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameRandomStoreUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameRandomStoreUIController"),
			m_ctrlName = "FlopGameRandomStoreUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "FlopGameRandomStorePanelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FlopGameRandomStorePanelUIController"),
			m_ctrlName = "FlopGameRandomStorePanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FlopGameRandomStoreUITask StartUITask(UIIntent _1, TearlessGateGridInfo _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(FlopGameRandomStoreUITask).Name);
		if (_1 == null || !(_1 is TearlessGateRandomShopGridInfo))
		{
			Debug.LogError("FlopGamerandomStoreUITask startUITask wrong gridInfo");
			_1?.Invoke();
			return null;
		}
		uIIntentReturnable.SetParam("TearlessGateGridInfo", _1);
		uIIntentReturnable.SetParam("OnEnd", _1);
		FlopGameRandomStoreUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as FlopGameRandomStoreUITask;
		if (obj == null)
		{
			Debug.LogError("start FlopGameRandomStoreUITask failed.");
			_1?.Invoke();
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
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_dataList.Clear();
		m_currencyList.Clear();
		if (m_currGridInfo == null)
		{
			return;
		}
		foreach (TearlessGateStoreItem item in GameStaticVar.gamePlayer._0024sCD(m_currGridInfo.Pos))
		{
			RandomStoreItemData randomStoreItemData = new RandomStoreItemData(m_currGridInfo.Pos, item);
			m_dataList.Add(randomStoreItemData);
			foreach (ItemInfo needItem in randomStoreItemData.Config.NeedItems)
			{
				m_currencyList.Add(needItem.ItemId);
			}
		}
		m_dataList.Sort((RandomStoreItemData randomStoreItemData2, RandomStoreItemData randomStoreItemData3) => (randomStoreItemData2.Config.DisplayOrder - randomStoreItemData3.Config.DisplayOrder != 0) ? (randomStoreItemData2.Config.DisplayOrder - randomStoreItemData3.Config.DisplayOrder) : (randomStoreItemData2.Config.ID - randomStoreItemData3.Config.ID));
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitView(m_currGridInfo, m_dataList, m_currencyList);
			m_mainCtrl.UpdateCurrency();
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(true, false));
		}
		else
		{
			m_mainCtrl.UpdateCurrency();
		}
	}

	private void OnCloseButtonClicked(UIControllerBase _1)
	{
		if (Event_OnEnd != null)
		{
			Event_OnEnd();
			Event_OnEnd = null;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(false, false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnItemClicked(FlopGameRandomStoreItemUIController _1)
	{
		Debug.Log("FlopGameRandomStoreUITask OnItemClicked");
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
		if (GameStaticVar.gamePlayer._0024Fce(_1.m_data.Pos, _1.m_data.ItemInfo.Id, 1, out var _, out err))
		{
			action();
		}
		else if (err == 5603)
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
		Debug.Log("FlopGameRandomStoreUITask OnCloseItemPanel");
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
		Debug.Log("FlopGameRandomStoreUITask OnBuyButtonClicked");
		int _2 = 0;
		if (GameStaticVar.gamePlayer._0024Fce(_1.m_data.Pos, _1.m_data.ItemInfo.Id, _1, out var _, out _2))
		{
			TearlessGateExchangeItemNetTask tearlessGateExchangeItemNetTask = new TearlessGateExchangeItemNetTask(_1.m_data.Pos, _1.m_data.ItemInfo.Id, _1);
			tearlessGateExchangeItemNetTask.EventOnStop += (Task task) =>
			{
				if (task is TearlessGateExchangeItemNetTask tearlessGateExchangeItemNetTask2)
				{
					if (tearlessGateExchangeItemNetTask2.Result != 0)
					{
						CommonUtility.ShowErrorCodeStringInfo(tearlessGateExchangeItemNetTask2.Result);
					}
					else
					{
						ShowRewardUITask.StartUITask(tearlessGateExchangeItemNetTask2.m_returnItems);
					}
					_1.m_data.UpdateInfo();
					_1.UpdateView();
					Singleton<EventManager>.Instance._0024vNb(EventID.Bag_ItemChange);
					StartUpdatePipeLine();
				}
			};
			return tearlessGateExchangeItemNetTask.Start();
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
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_currGridInfo = uIIntentCustom.GetClassParam<TearlessGateRandomShopGridInfo>("TearlessGateGridInfo");
			Event_OnEnd = uIIntentCustom.GetClassParam<Action>("OnEnd");
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
