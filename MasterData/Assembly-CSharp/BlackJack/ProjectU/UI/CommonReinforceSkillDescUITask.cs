using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CommonReinforceSkillDescUITask(string p1) : UITask("CommonReinforceSkillDescUITask")
{
	private static string ParamKey_SkillId = "SkillId";

	private static string ParamKey_CharId = "CharId";

	private static string ParamKey_SkinId = "SkinId";

	private static string ParamKey_StarId = "StarId";

	private static string ParamKey_Parent = "Parent";

	private static string ParamKey_PassPointEvent = "PassPointEvent";

	private int m_skillId;

	private SkillTypeEnum m_skillType;

	private int m_charId;

	private int m_skinId;

	private int m_star;

	private GameObject m_parentObj;

	private bool m_passPointEvent = true;

	private CommonReinforceSkillDescUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonReinforceSkillDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab01_ABS/YuanxipanelPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CommonReinforceSkillDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonReinforceSkillDescUIController"),
			m_ctrlName = "CommonReinforceSkillDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CommonReinforceSkillDescUITask StartUITask(int p1, int p2, int p3 = 0, int p4 = 4, GameObject p5 = null, bool p6 = true)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("CommonReinforceSkillDescUITask");
		uIIntentCustom.SetParam(ParamKey_SkillId, p1);
		uIIntentCustom.SetParam(ParamKey_CharId, p2);
		uIIntentCustom.SetParam(ParamKey_SkinId, p3);
		uIIntentCustom.SetParam(ParamKey_StarId, p4);
		uIIntentCustom.SetParam(ParamKey_Parent, p5);
		uIIntentCustom.SetParam(ParamKey_PassPointEvent, p6);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CommonReinforceSkillDescUITask result))
		{
			Debug.LogError("start CommonReinforceSkillDescUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopUITask()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName("CommonReinforceSkillDescUITask");
		if (uITaskBase != null && uITaskBase.State == TaskState.Running)
		{
			uITaskBase.Stop();
		}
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
		m_mainCtrl = m_uiCtrlArray[0] as CommonReinforceSkillDescUIController;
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
		m_mainCtrl.ShowSkillDesc(m_skillId, m_charId, m_skinId, m_star, m_parentObj);
		m_mainCtrl.SetNeedExecuteEvent(m_passPointEvent);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_skillId = uIIntentCustom.GetStructParam<int>(ParamKey_SkillId);
			m_charId = uIIntentCustom.GetStructParam<int>(ParamKey_CharId);
			m_skinId = uIIntentCustom.GetStructParam<int>(ParamKey_SkinId);
			m_star = uIIntentCustom.GetStructParam<int>(ParamKey_StarId);
			m_parentObj = uIIntentCustom.GetClassParam<GameObject>(ParamKey_Parent);
			m_passPointEvent = uIIntentCustom.GetStructParam<bool>(ParamKey_PassPointEvent);
		}
	}
}
