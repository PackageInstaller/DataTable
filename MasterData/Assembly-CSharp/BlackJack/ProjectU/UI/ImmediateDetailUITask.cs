using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ImmediateDetailUITask(string _1) : UITask(typeof(ImmediateDetailUITask).Name)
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

	public static ImmediateDetailUITask StartTask(StaticActor _1, BagItem _1, UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(ImmediateDetailUITask).Name);
		uIIntentReturnable.SetParam("Actor", _1);
		uIIntentReturnable.SetParam("BagItem", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is ImmediateDetailUITask result))
		{
			Debug.LogError("start ImmediateDetailUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
			m_mainCtrl.SetButtonClickListener("m_explainBtn", delegate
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
			PlayUIProcess(m_mainCtrl.CreateUIState(), _1: true, delegate
			{
			});
			m_mainCtrl.ResetZero();
		}
		m_mainCtrl.ShowInfo(m_actor, m_item);
	}

	protected override void PostUpdateView()
	{
	}

	private void ImmediateDetailUIController_OnBack(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIState(_1: false), _1: true, delegate
		{
			m_mainCtrl.CleanCache();
			Pause();
			ReturnPrevUITask();
		});
	}

	private void ImmediateDetailUIController_OnPurchase(UIControllerBase _1)
	{
		if (m_item.m_count > 0)
		{
			if (ImmediateGradeUtils.IsSpeicalChar(m_item.m_itemId, m_actor._0024QeC()))
			{
				MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_OneImmediateTip2), MessageSureCb, null);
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
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ShenlinTip10), OnSure, null);
	}

	private void OnSure()
	{
		if (!GameStaticVar.gamePlayer._0024khD(m_actor._0024QeC(), m_item.m_itemId, out var ))
		{
			CommonUtility.ShowErrorCodeStringInfo();
			return;
		}
		List<int> list = new List<int> { m_actor._0024QeC() };
		List<FuncItemInfo> list2 = m_mainCtrl.m_funList;
		BagUtilty.UseItemNetTask(m_item, 1, 0, list, delegate
		{
			ImmediateGradeSuccessUITask.StartTask(m_actor, list2);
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
		int num = m_configDataSJInfo.StoreItemId.get_Item(0);
		FixedStore fixedStore = m_playerContext.GamePlayer._0024nOD(7);
		if (fixedStore == null)
		{
			return;
		}
		foreach (int item in m_configDataSJInfo.StoreItemId)
		{
			FixedStoreItem fixedStoreItem = fixedStore._0024Iib(item);
			if (fixedStoreItem != null && !fixedStoreItem._0024THb())
			{
				num = item;
				break;
			}
		}
		StoreItemBuyUITask.StartTask(m_curGiftData = new GiftWareItemData
		{
			ItemCfg = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(num),
			StoreItem = GameStaticVar.gamePlayer._0024TTD(num)
		}, null, OnBuyCallBack);
	}

	private bool OnBuyCallBack(int _1)
	{
		return GameDoPay.GiftStoreBuyReq(m_curGiftData.ItemCfg, _1);
	}

	private void EventOnGiftStoreItemBuyAck(int _1, int _1, string _1, long _1)
	{
		if (_1 != 0)
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
		else
		{
			OnBuyStoreItemSuccess();
		}
	}

	private void EventOnGiftStoreBuyItemNtf(string _1)
	{
		OnBuyStoreItemSuccess();
	}

	private void OnBuyStoreItemSuccess()
	{
		BagItem bagItem = m_playerContext.GamePlayer._0024KcD<BagItem>(m_item.m_type, m_item.m_itemId);
		if (bagItem != null)
		{
			m_item = bagItem;
			(m_currIntent as UIIntentCustom).SetParam("BagItem", m_item);
		}
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_actor = uIIntentCustom.GetClassParam<StaticActor>("Actor");
			m_item = uIIntentCustom.GetClassParam<BagItem>("BagItem");
			m_configDataSJInfo = ((m_item != null) ? ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(m_item.m_itemId) : null);
		}
	}
}
