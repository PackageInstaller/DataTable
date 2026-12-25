using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ExchangeItemBuyUITask(string p1) : UITask(typeof(ExchangeItemBuyUITask).Name)
{
	private static string ParamStoreItemObj = "StoreItemCtrl";

	private static string ParamStoreItemOnBuy = "StoreItemOnBuy";

	private static string ParamStoreItemSelBagItem = "StoreItemBoxSel";

	private static string ParamStoreItemMaxCount = "StoreItemMaxCount";

	public ExchangeStoreItemBuyUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ExchangeStoreItemBuyUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/StoreWindowUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ExchangeStoreItemBuyUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ExchangeStoreItemBuyUICtrl"),
			m_ctrlName = "ExchangeStoreItemBuyUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ExchangeItemBuyUITask StartTask(object p1, int p2 = 1, Func<int, bool> p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ExchangeItemBuyUITask).Name);
		uIIntentCustom.SetParam(ParamStoreItemObj, p1);
		uIIntentCustom.SetParam(ParamStoreItemOnBuy, p3);
		uIIntentCustom.SetParam(ParamStoreItemMaxCount, p2);
		return UIManager.Instance.StartUITask(uIIntentCustom) as ExchangeItemBuyUITask;
	}

	protected override void UpdateView()
	{
		UIIntentCustom obj = m_currIntent as UIIntentCustom;
		int structParam = obj.GetStructParam<int>(ParamStoreItemMaxCount);
		if (obj.TryGetParam(ParamStoreItemObj, out var p))
		{
			if (p is ExchangeStoreItem)
			{
				m_mainCtrl.ShowExchangeItem((ExchangeStoreItem)p, structParam);
			}
			else if (p is FixedStoreItem)
			{
				m_mainCtrl.ShowExchangeItem((FixedStoreItem)p, structParam);
			}
		}
		if (obj.TryGetParam(ParamStoreItemOnBuy, out var p2))
		{
			m_mainCtrl.OnBuyConfirm = (Func<int, bool>)p2;
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as ExchangeStoreItemBuyUICtrl;
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseUI);
			m_mainCtrl.OnCloseTask = () =>
			{
				OnCloseUI(null);
			};
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	public void OnCloseUI(UIControllerBase p1)
	{
		m_mainCtrl.OnClose(Pause);
	}
}
