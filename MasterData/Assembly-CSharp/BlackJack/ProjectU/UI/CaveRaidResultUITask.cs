using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidResultUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidResultUILayer",
			m_layerResPath = ConstDefine.m_caveRaidResultResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidResultUIController"),
			m_ctrlName = "CaveRaidResultUIController"
		}
	};

	private CaveRaidResultUIController m_mainCtrl;

	private Action m_actionOnEnd;

	private bool m_showStaticTxt;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidResultUITask StartTask(Action _1, bool _1 = true)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidResultUITask).Name);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		uIIntentCustom.SetParam("show", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is CaveRaidResultUITask result))
		{
			Debug.LogError("start CaveRaidResultUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidResultUITask(string _1)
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
		m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
		m_showStaticTxt = _1.GetStructParam<bool>("show");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidResultUIController;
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

	private void OnCloseEnd()
	{
		Pause();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_showStaticTxt);
	}
}
