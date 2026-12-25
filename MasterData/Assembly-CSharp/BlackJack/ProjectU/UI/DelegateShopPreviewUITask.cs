using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class DelegateShopPreviewUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DelegateShopPreviewUILayer",
			m_layerResPath = ConstDefine.m_delegateShopPreviewResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateShopPreviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateShopPreviewUIController"),
			m_ctrlName = "DelegateShopPreviewUIController"
		}
	};

	private DelegateShopPreviewUIController m_mainCtrl;

	private Dictionary<int, DelegateDistrictInfo> m_districtInfoMap = new Dictionary<int, DelegateDistrictInfo>();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DelegateShopPreviewUITask StartTask(Dictionary<int, DelegateDistrictInfo> p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(DelegateShopPreviewUITask).Name);
		uIIntentCustom.SetParam("districtInfoMap", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is DelegateShopPreviewUITask result))
		{
			Debug.LogError("start DelegateShopPreviewUITask error! ");
			return null;
		}
		return result;
	}

	public DelegateShopPreviewUITask(string p1)
		: base(p1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_districtInfoMap = p1.GetClassParam<Dictionary<int, DelegateDistrictInfo>>("districtInfoMap");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as DelegateShopPreviewUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShow();
		}
		m_mainCtrl.UpdateView(m_districtInfoMap);
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(Pause);
	}
}
