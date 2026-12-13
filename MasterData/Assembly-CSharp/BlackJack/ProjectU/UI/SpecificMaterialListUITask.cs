using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SpecificMaterialListUITask(string _1) : UITask(typeof(SpecificMaterialListUITask).Name)
{
	private int m_charId;

	private SpecificMaterialType m_specificMaterialType;

	private SpecificMaterialListUIController m_yunshiListUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YunShiListUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroWuNeiPrefab_ABS/WuNeiResonancePanel.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YunShiListUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SpecificMaterialListUIController"),
			m_ctrlName = "SpecificMaterialListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SpecificMaterialListUITask StartUITask(int _1, SpecificMaterialType _1, UIIntent _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SpecificMaterialListUITask).Name);
		uIIntentReturnable.SetParam("charId", _1);
		uIIntentReturnable.SetParam("specificMaterialType", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: false, _1: false, null, _1) as SpecificMaterialListUITask;
	}

	private void ExtractParamsFromIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_charId = _1.GetStructParam<int>("charId");
			m_specificMaterialType = _1.GetStructParam<SpecificMaterialType>("specificMaterialType");
			if (m_specificMaterialType == SpecificMaterialType.UnKnow)
			{
				m_specificMaterialType = SpecificMaterialType.YunShi;
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParamsFromIntent(_1 as UIIntentCustom);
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
		ExtractParamsFromIntent(_1 as UIIntentCustom);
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
		m_yunshiListUICtrl = m_uiCtrlArray[0] as SpecificMaterialListUIController;
		if (m_yunshiListUICtrl != null)
		{
			m_yunshiListUICtrl.ActionOnClose = OnClose;
		}
	}

	protected override void UpdateView()
	{
		if (m_specificMaterialType == SpecificMaterialType.YunShi)
		{
			m_yunshiListUICtrl.ShowYunShiUI(m_charId);
		}
		else if (m_specificMaterialType == SpecificMaterialType.QiRenShi)
		{
			m_yunshiListUICtrl.ShowQiRenShi(m_charId);
		}
		else if (m_specificMaterialType == SpecificMaterialType.HuanSuiPo)
		{
			m_yunshiListUICtrl.ShowHuanSuiPo(m_charId);
		}
		else if (m_specificMaterialType == SpecificMaterialType.MiChuanShiKe)
		{
			m_yunshiListUICtrl.ShowMiChuanShiKe(m_charId);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnClose()
	{
		m_yunshiListUICtrl.CloseUI(Pause);
	}
}
