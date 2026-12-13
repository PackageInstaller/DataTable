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

	public EightDiagramDetailUITask(string _1)
		: base("EightDiagramDetailUITask")
	{
	}

	public static EightDiagramDetailUITask StartUITask(ConfigDataEightDiagramAssistInfo _1, bool _1 = false, GameObject _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("EightDiagramDetailUITask");
		uIIntentCustom.SetParam("MountObject", _1);
		uIIntentCustom.SetParam("EightDiagramAssistInfo", _1);
		uIIntentCustom.SetParam("IsDiagramAssistLocked", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is EightDiagramDetailUITask result))
		{
			Debug.LogError("start EightDiagramDetailUITask failure");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override void OnPause()
	{
		UnRegisterEvent();
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterEvent();
		return base.OnResume(_1, _1);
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

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_mainUICtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}
}
