using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGamePerformanceUITask(string p1) : UITask(typeof(SimulationGamePerformanceUITask).Name)
{
	private const string TuneTitleIdParam = "TuneTitleId";

	private const string FameInfoIdParam = "FameInfoId";

	private SimulationGameStageUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SimulationGamePerformanceUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoOB68Prefab_ABS/SanGuoGameOB68UIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SimulationGamePerformanceUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimulationGameStageUIController"),
			m_ctrlName = "SimulationGameStageUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SimulationGamePerformanceUITask StartUITask(int p1, int p2, Action p3 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("SimulationGamePerformanceUITask");
		uIIntentCustom.SetParam("TuneTitleId", p1);
		uIIntentCustom.SetParam("FameInfoId", p2);
		uIIntentCustom.SetParam("OnPerformanceFinished", p3);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as SimulationGamePerformanceUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = (SimulationGameStageUIController)m_uiCtrlArray[0];
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButton);
		m_mainCtrl.EventOnPerformanceEnd += OnPerformanceEnd;
	}

	protected override void UpdateView()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		m_mainCtrl.ShowStandaloneView();
		UIIntentCustom uIIntentCustom = (UIIntentCustom)m_currIntent;
		ConfigDataSimulationGameTuneTitleInfo config = ConfigDataLoader.Instance.GetConfigDataSimulationGameTuneTitleInfo(uIIntentCustom.GetStructParam<int>("TuneTitleId"));
		ConfigDataSimulationGameFameInfo fameConfig = ConfigDataLoader.Instance.GetConfigDataSimulationGameFameInfo(uIIntentCustom.GetStructParam<int>("FameInfoId"));
		if (config == null || fameConfig == null)
		{
			Debug.LogError("[SimulationGamePerformanceUITask] 曲牌或人气配置不存在。");
			OnCloseButton(null);
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateOpeningState(), p2: true, (UIProcess p1, bool p2) =>
		{
			if (p2)
			{
				m_mainCtrl.Play(config, fameConfig);
			}
		});
		m_mainCtrl.ShowStandaloneView();
	}

	private void OnPerformanceEnd()
	{
		m_mainCtrl.ShowReturnButton();
		UIIntentCustom uIIntentCustom = (UIIntentCustom)m_currIntent;
		Action classParam = uIIntentCustom.GetClassParam<Action>("OnPerformanceFinished");
		uIIntentCustom.SetParam("OnPerformanceFinished", null);
		classParam?.Invoke();
	}

	private void OnCloseButton(UIControllerBase p1)
	{
		m_mainCtrl.Hide();
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Stop();
			}
		});
	}

	protected override void OnPause()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.Hide();
		}
		base.OnPause();
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnPerformanceEnd -= OnPerformanceEnd;
			m_mainCtrl.Hide();
			m_mainCtrl = null;
		}
		base.ClearAllContextAndRes();
	}
}
