using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnchartedBlessTipUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnchartedBlessTipUILayer",
			m_layerResPath = ConstDefine.m_unchartedBlessTipResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnchartedBlessTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnchartedBlessTipUIController"),
			m_ctrlName = "UnchartedBlessTipUIController"
		}
	};

	private UnchartedBlessTipUIController m_mainCtrl;

	private RectTransform m_rectTrans;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnchartedBlessTipUITask StartTask(RectTransform p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(UnchartedBlessTipUITask).Name);
		uIIntentCustom.SetParam("rectTrans", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is UnchartedBlessTipUITask result))
		{
			Debug.LogError("start UnchartedBlessTipUITask error! ");
			return null;
		}
		return result;
	}

	public UnchartedBlessTipUITask(string p1)
		: base(p1)
	{
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 200);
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
		m_rectTrans = p1.GetClassParam<RectTransform>("rectTrans");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as UnchartedBlessTipUIController;
		if (m_mainCtrl != null)
		{
			UnchartedBlessTipUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnCloseEnd = (Action)Delegate.Combine(mainCtrl.actionOnCloseEnd, new Action(OnCloseEnd));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			UnchartedBlessTipUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnCloseEnd = (Action)Delegate.Remove(mainCtrl.actionOnCloseEnd, new Action(OnCloseEnd));
		}
	}

	private void OnCloseEnd()
	{
		Pause();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_rectTrans);
	}
}
