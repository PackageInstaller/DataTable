using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class XianJianPeotryUITask(string _1) : UITask(typeof(XianJianPeotryUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XianJianPeotryUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/XianJianEventUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XianJianPeotryUI",
			m_attachPath = "/",
			m_ctrlName = "XianJianPeotryUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XianJianPeotryUIController")
		}
	};

	private XianJianPeotryUIController m_mainCtrl;

	private string m_stateName;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XianJianPeotryUITask StartUITask(string _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(XianJianPeotryUITask).Name);
		uIIntentCustom.SetParam("StateName", _1);
		uIIntentCustom.SetParam("ActionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is XianJianPeotryUITask result))
		{
			Debug.LogError("start XianJianPeotryUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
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
		InitIntent(_1 as UIIntentCustom);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return m_assets;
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XianJianPeotryUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnClose += MainCtrlOnEventOnClose;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= MainCtrlOnEventOnClose;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(m_stateName), _1: true, OnProcessEnd);
		}
		m_mainCtrl.UpdateView();
	}

	protected override void PostUpdateView()
	{
	}

	private void MainCtrlOnEventOnClose()
	{
		Stop();
	}

	private void OnProcessEnd(UIProcess _1, bool _1)
	{
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
		Stop();
	}

	private void InitIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_stateName = _1.GetClassParam<string>("StateName");
			m_actionOnEnd = _1.GetClassParam<Action>("ActionOnEnd");
		}
	}
}
