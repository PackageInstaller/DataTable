using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FaBaoLingBaoTipUITask : UITask
{
	private int m_lingBaoId;

	private GameObject m_targetObjForPos;

	private FaBaoLingBaoTipUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FaBaoLingBaoTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/MagicWeaponPrefab_ABS/NewMainInterfacePanel.Prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FaBaoLingBaoTipUI",
			m_attachPath = "./",
			m_ctrlName = "FaBaoLingBaoTipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FaBaoLingBaoTipUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FaBaoLingBaoTipUITask StartTask(UIIntent p1, int p2, GameObject p3, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(FaBaoLingBaoTipUITask).Name);
		uIIntentReturnable.SetParam("LingBaoId", p2);
		uIIntentReturnable.SetParam("TargetObj", p3);
		FaBaoLingBaoTipUITask faBaoLingBaoTipUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, p4) as FaBaoLingBaoTipUITask;
		if (faBaoLingBaoTipUITask == null)
		{
			Debug.LogErrorFormat("{0} start failed!", typeof(FaBaoLingBaoTipUITask).Name);
		}
		return faBaoLingBaoTipUITask;
	}

	public FaBaoLingBaoTipUITask(string p1)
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
			m_lingBaoId = uIIntentCustom.GetStructParam<int>("LingBaoId");
			m_targetObjForPos = uIIntentCustom.GetClassParam<GameObject>("TargetObj");
		}
		else
		{
			m_lingBaoId = 0;
			m_targetObjForPos = null;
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
		m_mainCtrl = m_uiCtrlArray[0] as FaBaoLingBaoTipUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_bgBtn", OnCloseBtnClick);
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
			PlayUIProcess(m_mainCtrl.GetUIProcess(p1: true));
		}
		m_mainCtrl.RefreshView(m_lingBaoId, m_targetObjForPos);
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void UpdateData()
	{
	}
}
