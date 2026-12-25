using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EightDiagramDetailUITask : UITask
{
	public const string TaskName = "EightDiagramDetailUITask";

	public const string ParamKey4MountObject = "MountObject";

	public const string ParamKey4EightDiagramAssistInfo = "EightDiagramAssistInfo";

	public const string ParamKey4IsDiagramAssistLocked = "IsDiagramAssistLocked";

	private EightDiagramDetailUIController m_mainUICtrl;

	private ConfigDataEightDiagramAssistInfo m_diagramAssistInfo;

	private bool m_isDiagramAssistLocked;

	private GameObject m_mountObject;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EightDiagramDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/EightDiagramPrefab_ABS/EightDiagramDetailUIPrefab.prefab",
			m_index = 0,
			m_isUILayer = true
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_ctrlName = "EightDiagramDetailUIController",
			m_attachPath = "./",
			m_attachLayerName = "EightDiagramDetailUILayer",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EightDiagramDetailUIController")
		}
	};

	public EightDiagramDetailUITask(string p1)
		: base("EightDiagramDetailUITask")
	{
	}

	public static EightDiagramDetailUITask StartUITask(ConfigDataEightDiagramAssistInfo p1, bool p2 = false, GameObject p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("EightDiagramDetailUITask");
		uIIntentCustom.SetParam("MountObject", p3);
		uIIntentCustom.SetParam("EightDiagramAssistInfo", p1);
		uIIntentCustom.SetParam("IsDiagramAssistLocked", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is EightDiagramDetailUITask result))
		{
			Debug.LogError("start EightDiagramDetailUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		RegisterEvent();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		UnRegisterEvent();
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0 && m_uiCtrlArray[0] != null)
		{
			m_mainUICtrl = m_uiCtrlArray[0] as EightDiagramDetailUIController;
		}
		RegisterEvent();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainUICtrl.CreateUIProcess());
		}
		m_mainUICtrl.UpdateView(m_mountObject, m_diagramAssistInfo, m_isDiagramAssistLocked);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_mountObject = uIIntentCustom.GetClassParam<GameObject>("MountObject");
			m_diagramAssistInfo = uIIntentCustom.GetClassParam<ConfigDataEightDiagramAssistInfo>("EightDiagramAssistInfo");
			m_isDiagramAssistLocked = uIIntentCustom.GetStructParam<bool>("IsDiagramAssistLocked");
		}
	}

	private void RegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", OnCloseBtnClicked);
		}
	}

	private void UnRegisterEvent()
	{
		if (m_mainUICtrl != null)
		{
			m_mainUICtrl.SetButtonClickListener("m_closeButton", null);
		}
	}

	private void OnCloseBtnClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
