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

public class FlopGameRandomStoreUITask(string p1) : UITask(typeof(FlopGameRandomStoreUITask).Name)
{
	public class RandomStoreItemData
	{
		public ConfigDataTearlessGateRandomStoreItemInfo Config { get; private set; }

		public TearlessGateStoreItem ItemInfo { get; private set; }

		public bool IsSellOut => Config.SellNumMax <= ItemInfo.SellNum;

		public Grid2D Pos { get; private set; }

		public RandomStoreItemData(Grid2D p1, TearlessGateStoreItem p2)
		{
			Pos = p1;
			ItemInfo = p2;
			Config = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(p2.StoreId);
		}

		public RandomStoreItemData(TearlessGateStoreItem p1)
		{
			ItemInfo = p1;
			Config = ConfigDataLoader.Instance.GetConfigDataTearlessGateRandomStoreItemInfo(p1.StoreId);
			Pos = Grid2D.Null;
		}

		public void UpdateInfo()
		{
			if (Grid2D._0024HFb(Pos, Grid2D.Null))
			{
				ItemInfo = GameStaticVar.gamePlayer._0024UDD(Pos, ItemInfo.Id);
				return;
			}
			TearlessGateResidentShopInfo tearlessGateResidentShopInfo = GameStaticVar.gamePlayer._0024rDD()?.ResidentShopInfo;
			if (tearlessGateResidentShopInfo != null)
			{
				ItemInfo = tearlessGateResidentShopInfo.StoreItems.Find((TearlessGateStoreItem p1) => p1.Id == ItemInfo.Id);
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

	public static FlopGameRandomStoreUITask StartUITask(UIIntent p1, TearlessGateGridInfo p2, Action p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FlopGameRandomStoreUITask).Name);
		if (p2 == null || !(p2 is TearlessGateRandomShopGridInfo))
		{
			Debug.LogError("FlopGamerandomStoreUITask startUITask wrong gridInfo");
			p3?.Invoke();
			return null;
		}
		uIIntentReturnable.SetParam("TearlessGateGridInfo", p2);
		uIIntentReturnable.SetParam("OnEnd", p3);
		FlopGameRandomStoreUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as FlopGameRandomStoreUITask;
		if (obj == null)
		{
			Debug.LogError("start FlopGameRandomStoreUITask failed.");
			p3?.Invoke();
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
		foreach (TearlessGateStoreItem item in GameStaticVar.gamePlayer._0024uDD(m_currGridInfo.Pos))
		{
			RandomStoreItemData randomStoreItemData = new RandomStoreItemData(m_currGridInfo.Pos, item);
			m_dataList.Add(randomStoreItemData);
			foreach (ItemInfo needItem in randomStoreItemData.Config.NeedItems)
			{
				m_currencyList.Add(needItem.ItemId);
			}
		}
		m_dataList.Sort((RandomStoreItemData p1, RandomStoreItemData p2) => (p1.Config.DisplayOrder - p2.Config.DisplayOrder != 0) ? (p1.Config.DisplayOrder - p2.Config.DisplayOrder) : (p1.Config.ID - p2.Config.ID));
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitView(m_currGridInfo, m_dataList, m_currencyList);
			m_mainCtrl.UpdateCurrency();
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		else
		{
			m_mainCtrl.UpdateCurrency();
		}
	}

	private void OnCloseButtonClicked(UIControllerBase p1)
	{
		if (Event_OnEnd != null)
		{
			Event_OnEnd();
			Event_OnEnd = null;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnItemClicked(FlopGameRandomStoreItemUIController p1)
	{
		Debug.Log("FlopGameRandomStoreUITask OnItemClicked");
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
		if (GameStaticVar.gamePlayer._0024Hde(p1.m_data.Pos, p1.m_data.ItemInfo.Id, 1, out var _, out err))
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

	private void OnCloseItemPanel(UIControllerBase p1)
	{
		Debug.Log("FlopGameRandomStoreUITask OnCloseItemPanel");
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
		Debug.Log("FlopGameRandomStoreUITask OnBuyButtonClicked");
		int p3 = 0;
		if (GameStaticVar.gamePlayer._0024Hde(p1.m_data.Pos, p1.m_data.ItemInfo.Id, p2, out var _, out p3))
		{
			TearlessGateExchangeItemNetTask tearlessGateExchangeItemNetTask = new TearlessGateExchangeItemNetTask(p1.m_data.Pos, p1.m_data.ItemInfo.Id, p2);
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
					p1.m_data.UpdateInfo();
					p1.UpdateView();
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
					StartUpdatePipeLine();
				}
			};
			return tearlessGateExchangeItemNetTask.Start();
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
		if (p1 is UIIntentCustom uIIntentCustom)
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
