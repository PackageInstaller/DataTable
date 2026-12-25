using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class StoreItemBuyUITask(string p1) : UITask(typeof(StoreItemBuyUITask).Name)
{
	private static string ParamStoreItemObj = "StoreItemCtrl";

	private static string ParamStoreItemOnBuy = "StoreItemOnBuy";

	private static string ParamStoreItemSelBagItem = "StoreItemBoxSel";

	private static string ParamStoreItemCount = "ParamStoreItemCount";

	public StoreItemBuyUICtrl m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "StoreItemBuyUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/StoreWindowUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "StoreItemBuyUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.StoreItemBuyUICtrl"),
			m_ctrlName = "StoreItemBuyUICtrl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static StoreItemBuyUITask StartTask(object p1, BagItem p2 = null, Func<int, bool> p3 = null, int p4 = 1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(StoreItemBuyUITask).Name);
		uIIntentCustom.SetParam(ParamStoreItemObj, p1);
		uIIntentCustom.SetParam(ParamStoreItemOnBuy, p3);
		uIIntentCustom.SetParam(ParamStoreItemCount, p4);
		if (p2 != null)
		{
			uIIntentCustom.SetParam(ParamStoreItemSelBagItem, p2);
		}
		return UIManager.Instance.StartUITask(uIIntentCustom) as StoreItemBuyUITask;
	}

	protected override void UpdateView()
	{
		UIIntentCustom uIIntentCustom = m_currIntent as UIIntentCustom;
		int num = 1;
		if (uIIntentCustom != null)
		{
			num = uIIntentCustom.GetStructParam<int>(ParamStoreItemCount);
		}
		if (uIIntentCustom.TryGetParam(ParamStoreItemObj, out var p))
		{
			if (p is GiftWareItemData)
			{
				m_mainCtrl.ShowGift((GiftWareItemData)p);
			}
			else if (p is GoldWareItemData)
			{
				if (uIIntentCustom.TryGetParam(ParamStoreItemSelBagItem, out var p2))
				{
					m_mainCtrl.ShowBagItem((GoldWareItemData)p, p2 as BagItem, num);
				}
				else
				{
					m_mainCtrl.ShowGoldItem((GoldWareItemData)p, num);
				}
			}
			else if (p is PrivilegeWareItemData)
			{
				m_mainCtrl.ShowMonthCard((PrivilegeWareItemData)p);
			}
		}
		if (uIIntentCustom.TryGetParam(ParamStoreItemOnBuy, out var p3))
		{
			m_mainCtrl.OnBuyConfirm = (Func<int, bool>)p3;
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		if (m_currIntent is UIIntentCustom uIIntentCustom && uIIntentCustom.TryGetParam(ParamStoreItemObj, out var p) && p is GiftWareItemData giftWareItemData)
		{
			if (giftWareItemData.ItemCfg != null && giftWareItemData.ItemCfg.SpecialRedPoint == SpecialRedPointType.SpecialRedPointType_UntilGiftDescShow)
			{
				int dayOfYear = UnnaturalTimeCalculator._0024ENb(GameStaticVar.playerContext.GetCurrServerTime()).DayOfYear;
				GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, giftWareItemData.ItemCfg.ID);
				GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_NewPlayerLimitGift, giftWareItemData.ItemCfg.ID, dayOfYear);
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_STORE_GIFT_NEWPLAYERLIMITGIFT_ITEM, 0, giftWareItemData.ItemCfg.ID, "pay");
				Singleton<RedPointSystem>.Instance._0024YPb(RedPointSystem.E_UIList.E_MAIN_ShenQueGift_NEWPLAYER_ITEM, 0, giftWareItemData.ItemCfg.ID, "pay");
			}
			if (giftWareItemData.ActionOnRefreshGiftNewState != null)
			{
				Debug.Log("giftWareItemData.ActionOnRefreshGiftNewState invoke...");
				giftWareItemData.ActionOnRefreshGiftNewState();
			}
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_mainCtrl == null)
		{
			m_mainCtrl = m_uiCtrlArray[0] as StoreItemBuyUICtrl;
		}
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseUI);
		m_mainCtrl.OnCloseTask = () =>
		{
			OnCloseUI(null);
		};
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
