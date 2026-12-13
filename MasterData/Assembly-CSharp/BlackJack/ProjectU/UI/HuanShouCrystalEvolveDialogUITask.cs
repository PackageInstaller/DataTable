using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouCrystalEvolveDialogUITask : UITask
{
	private int[] m_citiaoIds;

	private Action m_cancelCallback;

	private Action m_okCallback;

	private HuanShouCrystalEvolveDialogUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HuanShouCrystalEvolveDialogUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanShouPrefab_ABS/HuanShouPromptPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HuanShouCrystalEvolveDialogUI",
			m_attachPath = "./",
			m_ctrlName = "HuanShouCrystalEvolveDialogUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HuanShouCrystalEvolveDialogUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HuanShouCrystalEvolveDialogUITask Show(int[] _1, Action _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(HuanShouCrystalEvolveDialogUITask).Name);
		uIIntentCustom.SetParam("confirm", _1);
		uIIntentCustom.SetParam("cancel", _1);
		uIIntentCustom.SetParam("ciTiaoIds", _1);
		HuanShouCrystalEvolveDialogUITask huanShouCrystalEvolveDialogUITask = UIManager.Instance.StartUITask(uIIntentCustom, true) as HuanShouCrystalEvolveDialogUITask;
		if (huanShouCrystalEvolveDialogUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(HuanShouCrystalEvolveDialogUITask).Name);
		}
		return huanShouCrystalEvolveDialogUITask;
	}

	public HuanShouCrystalEvolveDialogUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		AnalyseIntent(_1);
		return base.OnNewIntent(_1, _1);
	}

	private void AnalyseIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_citiaoIds = uIIntentCustom.GetClassParam<int[]>("ciTiaoIds");
			m_okCallback = uIIntentCustom.GetClassParam<Action>("confirm");
			m_cancelCallback = uIIntentCustom.GetClassParam<Action>("cancel");
		}
		else
		{
			m_citiaoIds = null;
			m_okCallback = null;
			m_cancelCallback = null;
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
		m_mainCtrl = m_uiCtrlArray[0] as HuanShouCrystalEvolveDialogUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGBtn", OnCancelBtnClick);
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
		UpdateData();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
			m_mainCtrl.RefreshView(m_citiaoIds);
		}
		else
		{
			m_mainCtrl.RefreshView(m_citiaoIds);
		}
	}

	private void OnCancelBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (m_cancelCallback != null)
			{
				m_cancelCallback();
			}
		});
	}

	private void OnOkBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
			if (m_okCallback != null)
			{
				m_okCallback();
			}
		});
	}

	private void UpdateData()
	{
	}
}
