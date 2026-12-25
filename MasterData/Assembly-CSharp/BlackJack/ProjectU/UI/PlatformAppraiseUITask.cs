using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class PlatformAppraiseUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PlatformAppraiseUILayer",
			m_layerResPath = ConstDefine.m_platformAppraiseUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PlatformAppraiseUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PlatformAppraiseUIController"),
			m_ctrlName = "PlatformAppraiseUIController"
		}
	};

	private PlatformAppraiseUIController m_mainCtrl;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PlatformAppraiseUITask StartTask(Action p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PlatformAppraiseUITask).Name);
		uIIntentCustom.SetParam("actionOnEnd", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is PlatformAppraiseUITask result))
		{
			Debug.LogError("start PlatformAppraiseUITask error! ");
			return null;
		}
		return result;
	}

	public PlatformAppraiseUITask(string p1)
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
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PlatformAppraiseUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
			m_mainCtrl.actionOnAppraiseBtnClicked = OnAppraiseBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
			m_mainCtrl.actionOnAppraiseBtnClicked = null;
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
	}

	private void OnCloseBtnClicked()
	{
		HandleReturn();
	}

	private void OnAppraiseBtnClicked()
	{
		Singleton<SDKProxy>.Instance.iOSRanking();
		HandleReturn();
	}

	private void HandleReturn()
	{
		m_mainCtrl.PlayClose(OnCloseEnd);
	}

	private void OnCloseEnd()
	{
		Pause();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}
}
