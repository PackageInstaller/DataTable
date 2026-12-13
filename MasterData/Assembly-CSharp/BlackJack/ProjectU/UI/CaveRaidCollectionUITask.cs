using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidCollectionUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidCollectionUILayer",
			m_layerResPath = ConstDefine.m_caveRaidCollectionResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidCollectionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidCollectionUIController"),
			m_ctrlName = "CaveRaidCollectionUIController"
		}
	};

	private CaveRaidCollectionUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidCollectionUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidCollectionUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is CaveRaidCollectionUITask result))
		{
			Debug.LogError("start CaveRaidCollectionUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidCollectionUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidCollectionUIController;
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
		m_mainCtrl.UpdateView();
	}

	private void OnCloseEnd()
	{
		Pause();
	}
}
