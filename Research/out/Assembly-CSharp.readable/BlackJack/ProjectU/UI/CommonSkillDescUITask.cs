using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CommonSkillDescUITask(string p1) : UITask(typeof(CommonSkillDescUITask).Name)
{
	private static string ParamKey_SkillId = "SkillId";

	private static string ParamKey_SkillType = "SkillType";

	private static string ParamKey_BuffId = "BuffId";

	private static string ParamKey_ModeName = "Mode";

	private static string ParamKey_Parent = "Parent";

	private static string ParamKey_PassPointEvent = "PassPointEvent";

	private int m_skillId;

	private SkillTypeEnum m_skillType;

	private int m_buffId;

	private GameObject m_parentObj;

	private bool m_passPointEvent = true;

	private CommonSkillDescUIControllder m_mainCtrl;

	private const string m_skillModeName = "Skill";

	private const string m_singleBuffModeName = "SingleBuff";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonSkillDescUILayer",
			m_layerResPath = ConstDefine.m_skillDescResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CommonSkillDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonSkillDescUIControllder"),
			m_ctrlName = "CommonSkillDescUIControllder"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CommonSkillDescUITask StartUITask(int p1, SkillTypeEnum p2, GameObject p3 = null, bool p4 = true)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CommonSkillDescUITask).Name);
		uIIntentCustom.SetParam(ParamKey_ModeName, "Skill");
		uIIntentCustom.SetParam(ParamKey_SkillId, p1);
		uIIntentCustom.SetParam(ParamKey_SkillType, p2);
		uIIntentCustom.SetParam(ParamKey_Parent, p3);
		uIIntentCustom.SetParam(ParamKey_PassPointEvent, p4);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CommonSkillDescUITask result))
		{
			Debug.LogError("start CommonSkillDescUITask error! ");
			return null;
		}
		return result;
	}

	public static CommonSkillDescUITask StartUITaskForSingleBuff(int p1, GameObject p2 = null, bool p3 = true)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CommonSkillDescUITask).Name);
		uIIntentCustom.SetParam(ParamKey_ModeName, "SingleBuff");
		uIIntentCustom.SetParam(ParamKey_BuffId, p1);
		uIIntentCustom.SetParam(ParamKey_Parent, p2);
		uIIntentCustom.SetParam(ParamKey_PassPointEvent, p3);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CommonSkillDescUITask result))
		{
			Debug.LogError("start CommonSkillDescUITask error! ");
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
		m_mainCtrl = m_uiCtrlArray[0] as CommonSkillDescUIControllder;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += MainCtrlOnEventOnClose;
		}
	}

	private void MainCtrlOnEventOnClose()
	{
		m_mainCtrl.ShowOrHidePanel(p1: false, Pause);
	}

	protected override void UpdateView()
	{
		if (m_currMode == "Skill")
		{
			m_mainCtrl.ShowSkillDesc(m_skillId, m_skillType, m_parentObj);
		}
		else if (m_currMode == "SingleBuff")
		{
			m_mainCtrl.ShowSingleBufDesc(m_buffId, m_parentObj);
		}
		m_mainCtrl.SetNeedExcuteEvent(m_passPointEvent);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_currMode = uIIntentCustom.GetClassParam<string>(ParamKey_ModeName);
			m_skillId = uIIntentCustom.GetStructParam<int>(ParamKey_SkillId);
			m_skillType = uIIntentCustom.GetStructParam<SkillTypeEnum>(ParamKey_SkillType);
			m_buffId = uIIntentCustom.GetStructParam<int>(ParamKey_BuffId);
			m_parentObj = uIIntentCustom.GetClassParam<GameObject>(ParamKey_Parent);
			m_passPointEvent = uIIntentCustom.GetStructParam<bool>(ParamKey_PassPointEvent);
		}
	}
}
