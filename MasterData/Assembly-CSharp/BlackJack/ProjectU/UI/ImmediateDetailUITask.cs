using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ImmediateDetailUITask(string p1) : UITask(typeof(ImmediateDetailUITask).Name)
{
	private ImmediateDetailUIController m_mainCtrl;

	private StaticActor m_actor;

	private BagItem m_item;

	private ConfigDataShenlinjindanInfo m_configDataSJInfo;

	private GiftWareItemData m_curGiftData;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ImmediateDetailUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BagPrefab_ABS/BagOneStepUpMaterialUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ImmediateDetailUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ImmediateDetailUIController"),
			m_ctrlName = "ImmediateDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ImmediateDetailUITask StartTask(StaticActor p1, BagItem p2, UIIntent p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p3, typeof(ImmediateDetailUITask).Name);
		uIIntentReturnable.SetParam("Actor", p1);
		uIIntentReturnable.SetParam("BagItem", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is ImmediateDetailUITask result))
		{
			Debug.LogError("start ImmediateDetailUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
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
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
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
		m_mainCtrl = m_uiCtrlArray[0] as ImmediateDetailUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", ImmediateDetailUIController_OnBack);
			m_mainCtrl.SetButtonClickListener("m_purchaseButton", ImmediateDetailUIController_OnPurchase);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", (UIControllerBase p1) =>
			{
				FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_Shenlinjindan);
			});
			m_playerContext.EventOnGiftStoreItemBuyAck += EventOnGiftStoreItemBuyAck;
			m_playerContext.EventOnGiftStoreBuyItemNtf += EventOnGiftStoreBuyItemNtf;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		m_playerContext.EventOnGiftStoreItemBuyAck -= EventOnGiftStoreItemBuyAck;
		m_playerContext.EventOnGiftStoreBuyItemNtf -= EventOnGiftStoreBuyItemNtf;
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIState(), p2: true, (UIProcess p1, bool p2) =>
			{
			});
			m_mainCtrl.ResetZero();
		}
		m_mainCtrl.ShowInfo(m_actor, m_item);
	}

	protected override void PostUpdateView()
	{
	}

	private void ImmediateDetailUIController_OnBack(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.CleanCache();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void ImmediateDetailUIController_OnPurchase(UIControllerBase p1)
	{
		if (m_item.m_count > 0)
		{
			if (ImmediateGradeUtils.IsSpeicalChar(m_item.m_itemId, m_actor._0024IJC()))
			{
				MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_OneImmediateTip2), MessageSureCb, null);
			}
			else
			{
				MessageSureCb();
			}
		}
		else
		{
			OnBuyClick();
		}
	}

	private void MessageSureCb()
	{
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_ShenlinTip10), OnSure, null);
	}

	private void OnSure()
	{
		if (!GameStaticVar.gamePlayer._0024cND(m_actor._0024IJC(), m_item.m_itemId, out var p))
		{
			CommonUtility.ShowErrorCodeStringInfo(p);
			return;
		}
		List<int> p2 = new List<int> { m_actor._0024IJC() };
		List<FuncItemInfo> list = m_mainCtrl.m_funList;
		BagUtilty.UseItemNetTask(m_item, 1, 0, p2, (List<BagItem> list2) =>
		{
			ImmediateGradeSuccessUITask.StartTask(m_actor, list);
			Pause();
		});
	}

	private void OnBuyClick()
	{
		if (m_configDataSJInfo == null || m_configDataSJInfo.StoreItemId.Count == 0)
		{
			TipWindowUITask.ShowTipWindow(5001, TipWindowUITask.TipType.Normal);
			return;
		}
		int p = m_configDataSJInfo.StoreItemId.get_Item(0);
		FixedStore fixedStore = m_playerContext.GamePlayer._0024fvD(7);
		if (fixedStore == null)
		{
			return;
		}
		foreach (int item in m_configDataSJInfo.StoreItemId)
		{
			FixedStoreItem fixedStoreItem = fixedStore._0024rIb(item);
			if (fixedStoreItem != null && !fixedStoreItem._0024cIb())
			{
				p = item;
				break;
			}
		}
		StoreItemBuyUITask.StartTask(m_curGiftData = new GiftWareItemData
		{
			ItemCfg = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(p),
			StoreItem = GameStaticVar.gamePlayer._0024nae(p)
		}, null, OnBuyCallBack);
	}

	private bool OnBuyCallBack(int p1)
	{
		return GameDoPay.GiftStoreBuyReq(m_curGiftData.ItemCfg, p1);
	}

	private void EventOnGiftStoreItemBuyAck(int p1, int p2, string p3, long p4)
	{
		if (p1 != 0)
		{
			TipWindowUITask.ShowTipWindow(p1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			OnBuyStoreItemSuccess();
		}
	}

	private void EventOnGiftStoreBuyItemNtf(string p1)
	{
		OnBuyStoreItemSuccess();
	}

	private void OnBuyStoreItemSuccess()
	{
		BagItem bagItem = m_playerContext.GamePlayer._0024liD<BagItem>(m_item.m_type, m_item.m_itemId);
		if (bagItem != null)
		{
			m_item = bagItem;
			(m_currIntent as UIIntentCustom).SetParam("BagItem", m_item);
		}
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_actor = uIIntentCustom.GetClassParam<StaticActor>("Actor");
			m_item = uIIntentCustom.GetClassParam<BagItem>("BagItem");
			m_configDataSJInfo = ((m_item != null) ? ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(m_item.m_itemId) : null);
		}
	}
}
