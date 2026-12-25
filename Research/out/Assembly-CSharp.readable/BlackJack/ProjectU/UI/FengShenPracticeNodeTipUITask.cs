using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FengShenPracticeNodeTipUITask(string p1) : UITask(typeof(FengShenPracticeNodeTipUITask).Name)
{
	private static string ParamKey_NodeId = "NodeId";

	private static string ParamKey_BuffId = "BuffId";

	private static string ParamKey_ModeName = "Mode";

	private static string ParamKey_PosObj = "PosObj";

	private int m_nodeId;

	private int m_buffId;

	private GameObject m_posObj;

	private FengShenPracticeNodeTipUIController m_mainCtrl;

	private const string m_skillModeName = "Skill";

	private const string m_singleBuffModeName = "SingleBuff";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FengShenPracticeNodeTipUILayer",
			m_layerResPath = ConstDefine.m_skillDescResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FengShenPracticeNodeTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FengShenPracticeNodeTipUIController"),
			m_ctrlName = "FengShenPracticeNodeTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FengShenPracticeNodeTipUITask StartUITask(int p1, GameObject p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FengShenPracticeNodeTipUITask).Name);
		uIIntentCustom.SetParam(ParamKey_ModeName, "Skill");
		uIIntentCustom.SetParam(ParamKey_PosObj, p2);
		uIIntentCustom.SetParam(ParamKey_NodeId, p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is FengShenPracticeNodeTipUITask result))
		{
			Debug.LogError("start FengShenPracticeNodeTipUITask error! ");
			return null;
		}
		return result;
	}

	public static FengShenPracticeNodeTipUITask StartUITaskForSingleBuff(int p1, GameObject p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FengShenPracticeNodeTipUITask).Name);
		uIIntentCustom.SetParam(ParamKey_ModeName, "SingleBuff");
		uIIntentCustom.SetParam(ParamKey_BuffId, p1);
		uIIntentCustom.SetParam(ParamKey_PosObj, p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is FengShenPracticeNodeTipUITask result))
		{
			Debug.LogError("start FengShenPracticeNodeTipUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
		UIUtility.SetLayerProperty(MainLayer, 150);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as FengShenPracticeNodeTipUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += MainCtrlOnEventOnClose;
		}
	}

	private void MainCtrlOnEventOnClose()
	{
		Pause();
	}

	protected override void UpdateView()
	{
		if (m_currMode == "Skill")
		{
			m_mainCtrl.ShowSkillDesc(m_nodeId, m_posObj);
		}
		else if (m_currMode == "SingleBuff")
		{
			m_mainCtrl.ShowSingleBufDesc(m_buffId, m_posObj);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_currMode = uIIntentCustom.GetClassParam<string>(ParamKey_ModeName);
			m_nodeId = uIIntentCustom.GetStructParam<int>(ParamKey_NodeId);
			m_buffId = uIIntentCustom.GetStructParam<int>(ParamKey_BuffId);
			m_posObj = uIIntentCustom.GetClassParam<GameObject>(ParamKey_PosObj);
		}
	}
}
