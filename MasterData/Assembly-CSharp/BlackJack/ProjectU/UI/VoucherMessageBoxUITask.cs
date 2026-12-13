using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class VoucherMessageBoxUITask(string _1) : UITask(typeof(VoucherMessageBoxUITask).Name)
{
	public Action<bool> ActionOnUseVoucherResult;

	private VoucherMessageBoxUIController m_msgBoxCtrl;

	private int m_price;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "VoucherMessageBoxUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/CashPointsUIPrefabPanel.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "VoucherMessageBoxUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.VoucherMessageBoxUIController"),
			m_ctrlName = "VoucherMessageBoxUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static VoucherMessageBoxUITask StartUITask(int _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(VoucherMessageBoxUITask).Name);
		uIIntentCustom.SetParam("price", _1 * 10);
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, _1) as VoucherMessageBoxUITask;
	}

	private void ExtractParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_price = uIIntentCustom.GetStructParam<int>("price");
			if (m_price <= 0)
			{
				m_price = 1;
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1);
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
		ExtractParam(_1);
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
		m_msgBoxCtrl = m_uiCtrlArray[0] as VoucherMessageBoxUIController;
		if (m_msgBoxCtrl != null)
		{
			m_msgBoxCtrl.ActionOnConfirm = OnUseVoucherConfirm;
			m_msgBoxCtrl.ActionOnCancel = OnClose;
		}
	}

	protected override void UpdateView()
	{
		m_msgBoxCtrl.ShowUI(m_price);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnUseVoucherConfirm(bool _1)
	{
		if (ActionOnUseVoucherResult != null)
		{
			ActionOnUseVoucherResult(_1);
		}
		m_msgBoxCtrl.Close(Stop);
	}

	private void OnClose()
	{
		m_msgBoxCtrl.Close(Stop);
	}
}
