using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidRewardPreviewUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidRewardPreviewUILayer",
			m_layerResPath = ConstDefine.m_caveRaidRewardPreviewResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidRewardPreviewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidRewardPreviewUIController"),
			m_ctrlName = "CaveRaidRewardPreviewUIController"
		}
	};

	private CaveRaidRewardPreviewUIController m_mainCtrl;

	private CaveRaidInfo m_info;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidRewardPreviewUITask StartTask(CaveRaidInfo p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidRewardPreviewUITask).Name);
		uIIntentCustom.SetParam("info", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CaveRaidRewardPreviewUITask result))
		{
			Debug.LogError("start CaveRaidRewardPreviewUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidRewardPreviewUITask(string p1)
		: base(p1)
	{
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
		m_info = p1.GetClassParam<CaveRaidInfo>("info");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidRewardPreviewUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseEnd = OnCloseEnd;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseEnd = null;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_info);
	}

	private void OnCloseEnd()
	{
		Pause();
	}
}
