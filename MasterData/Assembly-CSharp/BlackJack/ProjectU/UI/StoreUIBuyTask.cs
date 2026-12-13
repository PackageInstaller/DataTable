using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StoreUIBuyTask(string _1) : UITask(typeof(StoreUIBuyTask).Name)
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

	public static void StartBuyTask(int _1, FixedStoreItem _1, Action<bool> _1 = null)
	{
		ConfigDataItemInfo configDataItemInfo = ((_1 != null) ? ConfigDataLoader.Instance.GetConfigDataItemInfo(_1._0024MHb().ItemId) : null);
		if (configDataItemInfo == null)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_InnerNoConfig));
			return;
		}
		m_onBuyResult = _1;
		if (configDataItemInfo.FunType == ItemFunType.ItemFunType_SelfSelectedBox)
		{
			BagGiftUITask.StartUITask(new BagItem(configDataItemInfo.ItemType, configDataItemInfo.ID, 1), null, BagGiftUITask.ItemUseType.Store, _1, _1).m_onBuyAction = OnBuySelectedBoxItem;
			return;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(StoreUIBuyTask).Name);
		uIIntentCustom.SetParam("storeId", _1);
		uIIntentCustom.SetParam("storeItem", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	private static void OnBuySelectedBoxItem(int _1, FixedStoreItem _1, int _1)
	{
		if (_1 != null)
		{
			OnBuyConfirm(_1._0024mHb(), _1, _1);
		}
	}

	private static bool OnBuyConfirm(int _1, int _1, int _1 = -1)
	{
		int num = 1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataStoreInfo configDataStoreInfo = ConfigDataLoader.Instance.GetConfigDataStoreInfo(_1);
		if (configDataStoreInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return false;
		}
		if (configDataStoreInfo.Type == StoreType.StoreType_Fixed)
		{
			FixedStore fixedStore = projectUPlayerContext.GamePlayer._0024duD(_1);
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
			if (projectUPlayerContext.GamePlayer._0024ywd(fixedStore, fixedStoreItem, num, out _2))
			{
				OnBuyFixStoreItemConfirmImp(_1, fixedStoreItem, _1);
				return true;
			}
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(_2));
		}
		return false;
	}

	private static void OnBuyFixStoreItemConfirmImp(int _1, FixedStoreItem _1, int _1 = -1)
	{
		BuyFixStoreItemNetWork buyFixStoreItemNetWork = new BuyFixStoreItemNetWork(_1, _1, _1);
		buyFixStoreItemNetWork.EventOnStop += OnBuyFixStoreItemAck;
		buyFixStoreItemNetWork.Start();
	}

	private static void OnBuyFixStoreItemAck(Task _1)
	{
		if (!(_1 is BuyFixStoreItemNetWork buyFixStoreItemNetWork))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildNetworkTypeError));
			if (m_onBuyResult != null)
			{
				m_onBuyResult(obj: false);
			}
			return;
		}
		if (buyFixStoreItemNetWork.Result != 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(buyFixStoreItemNetWork.Result));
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

	private static void OnBuyRandomStoreItemConfirmImp(int _1, FixedStoreItem _1, int _1 = -1)
	{
		BuyFixStoreItemNetWork buyFixStoreItemNetWork = new BuyFixStoreItemNetWork(_1, _1, _1);
		buyFixStoreItemNetWork.EventOnStop += OnBuyFixStoreItemAck;
		buyFixStoreItemNetWork.Start();
	}

	private static void OnBuyRandomStoreItemAck(Task _1)
	{
		if (!(_1 is BuyFixStoreItemNetWork buyFixStoreItemNetWork))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GuildNetworkTypeError));
			if (m_onBuyResult != null)
			{
				m_onBuyResult(obj: false);
			}
			return;
		}
		if (buyFixStoreItemNetWork.Result != 0)
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024NGb(buyFixStoreItemNetWork.Result));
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

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromPipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromPipeline(_1);
		return base.OnResume(_1, _1);
	}

	protected override void UpdateView()
	{
		if (m_fixStoreItem != null)
		{
			m_buyCtrl.ShowStoreItem(m_fixStoreItem);
		}
	}

	private void InitFromPipeline(UIIntent _1)
	{
		if (_1 != null && _1 is UIIntentCustom uIIntentCustom)
		{
			m_fixStoreItem = null;
			m_storeId = 0;
			m_storeId = uIIntentCustom.GetStructParam<int>("storeId");
			m_fixStoreItem = uIIntentCustom.GetClassParam<FixedStoreItem>("storeItem");
		}
	}

	private bool OnBuyConfirmAck(int _1, int _1 = -1)
	{
		return OnBuyConfirm(_1, m_storeId, _1);
	}

	private void OnCloseBtnClick()
	{
		Pause();
	}
}
