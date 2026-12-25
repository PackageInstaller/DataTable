using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StoreUIBuyTask(string p1) : UITask(typeof(StoreUIBuyTask).Name)
{
	private static Action<bool> m_onBuyResult;

	private int m_storeId;

	private FixedStoreItem m_fixStoreItem;

	private const string m_storeIdKeyStr = "storeId";

	private const string m_storeItemKeyStr = "storeItem";

	private StoreUIBuyCtrl m_buyCtrl;

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StoreUIBuyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StoreUIBuyCtrl"),
			m_ctrlName = "StoreUIBuyUIController"
		}
	};

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "StoreUIBuyUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/StorePrefab_ABS/BuyPanel.prefab",
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	public static void StartBuyTask(int p1, FixedStoreItem p2, Action<bool> p3 = null)
	{
		ConfigDataItemInfo configDataItemInfo = ((p2 != null) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(p2._0024Sib().ItemId) : null);
		if (configDataItemInfo == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_InnerNoConfig));
			return;
		}
		m_onBuyResult = p3;
		if (configDataItemInfo.FunType == ItemFunType.ItemFunType_SelfSelectedBox)
		{
			BagGiftUITask.StartUITask(new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, 1), null, BagGiftUITask.ItemUseType.Store, p2, p1).m_onBuyAction = OnBuySelectedBoxItem;
			return;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(StoreUIBuyTask).Name);
		uIIntentCustom.SetParam("storeId", p1);
		uIIntentCustom.SetParam("storeItem", p2);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	private static void OnBuySelectedBoxItem(int p1, FixedStoreItem p2, int p3)
	{
		if (p2 != null)
		{
			OnBuyConfirm(p2._0024sib(), p3, p1);
		}
	}

	private static bool OnBuyConfirm(int p1, int p2, int p3 = -1)
	{
		int p4 = 1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(p2);
		if (configDataStoreInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024fvD(p2);
			if (fixedStore == null)
			{
				return false;
			}
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(p1);
			if (fixedStoreItem == null)
			{
				return false;
			}
			int p5 = int.MinValue;
			if (projectUPlayerContext.GamePlayer._0024aXd(fixedStore, fixedStoreItem, p4, out p5))
			{
				OnBuyFixStoreItemConfirmImp(p2, fixedStoreItem, p3);
				return true;
			}
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(p5));
		}
		return false;
	}

	private static void OnBuyFixStoreItemConfirmImp(int p1, FixedStoreItem p2, int p3 = -1)
	{
		BuyFixStoreItemNetWork buyFixStoreItemNetWork = new BuyFixStoreItemNetWork(p1, p2, p3);
		buyFixStoreItemNetWork.EventOnStop += OnBuyFixStoreItemAck;
		buyFixStoreItemNetWork.Start();
	}

	private static void OnBuyFixStoreItemAck(Task p1)
	{
		if (!(p1 is BuyFixStoreItemNetWork buyFixStoreItemNetWork))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildNetworkTypeError));
			if (m_onBuyResult != null)
			{
				m_onBuyResult(obj: false);
			}
			return;
		}
		if (buyFixStoreItemNetWork.Result != 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(buyFixStoreItemNetWork.Result));
		}
		else
		{
			ShowRewardUITask.StartUITask(buyFixStoreItemNetWork.RewardList);
		}
		if (m_onBuyResult != null)
		{
			m_onBuyResult(buyFixStoreItemNetWork.Result == 0);
		}
	}

	private static void OnBuyRandomStoreItemConfirmImp(int p1, FixedStoreItem p2, int p3 = -1)
	{
		BuyFixStoreItemNetWork buyFixStoreItemNetWork = new BuyFixStoreItemNetWork(p1, p2, p3);
		buyFixStoreItemNetWork.EventOnStop += OnBuyFixStoreItemAck;
		buyFixStoreItemNetWork.Start();
	}

	private static void OnBuyRandomStoreItemAck(Task p1)
	{
		if (!(p1 is BuyFixStoreItemNetWork buyFixStoreItemNetWork))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_GuildNetworkTypeError));
			if (m_onBuyResult != null)
			{
				m_onBuyResult(obj: false);
			}
			return;
		}
		if (buyFixStoreItemNetWork.Result != 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024Thb(buyFixStoreItemNetWork.Result));
		}
		else
		{
			ShowRewardUITask.StartUITask(buyFixStoreItemNetWork.RewardList);
		}
		if (m_onBuyResult != null)
		{
			m_onBuyResult(buyFixStoreItemNetWork.Result == 0);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_buyCtrl = m_uiCtrlArray[0] as StoreUIBuyCtrl;
		m_buyCtrl.OnBuyConfirm = OnBuyConfirmAck;
		m_buyCtrl.m_onCloseCallbackAction = OnCloseBtnClick;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromPipeline(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromPipeline(p1);
		return base.OnResume(p1, p2);
	}

	protected override void UpdateView()
	{
		if (m_fixStoreItem != null)
		{
			m_buyCtrl.ShowStoreItem(m_fixStoreItem);
		}
	}

	private void InitFromPipeline(UIIntent p1)
	{
		if (p1 != null && p1 is UIIntentCustom uIIntentCustom)
		{
			m_fixStoreItem = null;
			m_storeId = 0;
			m_storeId = uIIntentCustom.GetStructParam<int>("storeId");
			m_fixStoreItem = uIIntentCustom.GetClassParam<FixedStoreItem>("storeItem");
		}
	}

	private bool OnBuyConfirmAck(int p1, int p2 = -1)
	{
		return OnBuyConfirm(p1, m_storeId, p2);
	}

	private void OnCloseBtnClick()
	{
		Pause();
	}
}
