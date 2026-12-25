using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMapEnterSmallScenarioUITask(string p1) : UITask(typeof(WorldMapEnterSmallScenarioUITask).Name)
{
	public WorldMapEnterSmallScenarioUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "WorldMapEnterSmallScenario",
			m_layerResPath = ConstDefine.m_smallScenarioUIResPath
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMapEnterSmallScenario",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapEnterSmallScenarioUIController"),
			m_ctrlName = "WorldMapEnterSmallScenarioUIController"
		}
	};

	private int m_scenarioId;

	private Action m_endAction;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WorldMapEnterSmallScenarioUITask StartUITask(int p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(WorldMapEnterSmallScenarioUITask).Name);
		uIIntentCustom.SetParam("ScenarioId", p1);
		uIIntentCustom.SetParam("ActionOnEnd", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is WorldMapEnterSmallScenarioUITask result))
		{
			Debug.LogError("start WorldMapEnterSmallScenarioUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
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
		InitIntent(p1 as UIIntentCustom);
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
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as WorldMapEnterSmallScenarioUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventonClose += WorldMapEnterSmallScenarioUIController_OnEventonClose;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventonClose -= WorldMapEnterSmallScenarioUIController_OnEventonClose;
		}
		base.ClearAllContextAndRes();
	}

	private void WorldMapEnterSmallScenarioUIController_OnEventonClose()
	{
		m_scenarioId = 0;
		m_endAction = null;
		Stop();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowEnterScenario(m_scenarioId, m_endAction);
	}

	protected override void PostUpdateView()
	{
	}

	private void InitIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_scenarioId = p1.GetStructParam<int>("ScenarioId");
			m_endAction = p1.GetClassParam<Action>("ActionOnEnd");
		}
	}
}
