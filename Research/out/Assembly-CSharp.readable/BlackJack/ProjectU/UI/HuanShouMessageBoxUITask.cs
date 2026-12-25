using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouMessageBoxUITask : UITask
{
	private Action m_cancelCallback;

	private Action m_okCallback;

	private string m_content;

	private HuanShouMessageBoxUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouMessageBoxUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouTipsPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouMessageBoxUI",
			m_attachPath = "./",
			m_ctrlName = "HuanShouMessageBoxUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouMessageBoxUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouMessageBoxUITask Show(string p1, Action p2, Action p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(HuanShouMessageBoxUITask).Name);
		uIIntentCustom.SetParam("confirm", p2);
		uIIntentCustom.SetParam("cancel", p3);
		uIIntentCustom.SetParam("contentStr", p1);
		HuanShouMessageBoxUITask huanShouMessageBoxUITask = UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as HuanShouMessageBoxUITask;
		if (huanShouMessageBoxUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(HuanShouMessageBoxUITask).Name);
		}
		return huanShouMessageBoxUITask;
	}

	public HuanShouMessageBoxUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		AnalyseIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void AnalyseIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_okCallback = uIIntentCustom.GetClassParam<Action>("confirm");
			m_cancelCallback = uIIntentCustom.GetClassParam<Action>("cancel");
			m_content = uIIntentCustom.GetClassParam<string>("contentStr");
		}
		else
		{
			m_okCallback = null;
			m_cancelCallback = null;
			m_content = string.Empty;
		}
	}

	private void HandleUIAudio()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	private void AddUIEventListener()
	{
		m_mainCtrl = m_uiCtrlArray[0] as HuanShouMessageBoxUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_cancelBtn", OnCancelBtnClick);
			m_mainCtrl.SetButtonClickListener("m_okBtn", OnOkBtnClick);
		}
	}

	private void RemoveUIEventListener()
	{
		_ = (bool)m_mainCtrl;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
		}
		m_mainCtrl.RefreshView(m_content);
	}

	private void OnCancelBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (m_cancelCallback != null)
			{
				m_cancelCallback();
			}
		});
	}

	private void OnOkBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (m_okCallback != null)
			{
				m_okCallback();
			}
		});
	}
}
