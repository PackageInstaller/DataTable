using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerResultUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XuanYuanSwordTowerResultUILayer",
			m_layerResPath = ConstDefine.m_XYSResultUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XuanYuanSwordTowerResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XuanYuanSwordTowerResultUIController"),
			m_ctrlName = "XuanYuanSwordTowerResultUIController"
		}
	};

	private XuanYuanSwordTowerResultUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XuanYuanSwordTowerResultUITask StartTask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XuanYuanSwordTowerResultUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is XuanYuanSwordTowerResultUITask result))
		{
			Debug.LogError("start XuanYuanSwordTowerResultUITask error! ");
			return null;
		}
		return result;
	}

	public static XuanYuanSwordTowerResultUITask StartTask()
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(XuanYuanSwordTowerResultUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is XuanYuanSwordTowerResultUITask result))
		{
			Debug.LogError("start XuanYuanSwordTowerResultUITask error! ");
			return null;
		}
		return result;
	}

	public XuanYuanSwordTowerResultUITask(string _1)
		: base(_1)
	{
		RegisterListener();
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
		XuanYuanSwordTowerClimbData.Instance.OpenedTowerResultUITask = true;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XuanYuanSwordTowerResultUIController;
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
		m_mainCtrl.UpdateView();
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(Pause);
	}
}
