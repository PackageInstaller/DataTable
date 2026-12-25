using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class WorldMapEnterScenarioUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WorldMapEnterScenarioUILayer",
			m_layerResPath = ConstDefine.m_enterScenarioUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMapEnterScenarioUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapEnterScenarioUIController"),
			m_ctrlName = "WorldMapEnterScenarioUIController"
		}
	};

	private WorldMapEnterScenarioUIController m_mainCtrl;

	private int m_chapId;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WorldMapEnterScenarioUITask StartTask(int p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(WorldMapEnterScenarioUITask).Name);
		uIIntentCustom.SetParam("chapId", p1);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is WorldMapEnterScenarioUITask result))
		{
			Debug.LogError("start WorldMapEnterScenarioUITask error! ");
			return null;
		}
		return result;
	}

	public WorldMapEnterScenarioUITask(string p1)
		: base(p1)
	{
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 200);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_chapId = p1.GetStructParam<int>("chapId");
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as WorldMapEnterScenarioUIController;
		if (m_mainCtrl != null)
		{
			WorldMapEnterScenarioUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnEnd = (Action)Delegate.Combine(mainCtrl.actionOnEnd, new Action(OnMainCtrlEnd));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			WorldMapEnterScenarioUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnEnd = (Action)Delegate.Remove(mainCtrl.actionOnEnd, new Action(OnMainCtrlEnd));
		}
		base.ClearAllContextAndRes();
	}

	private void OnMainCtrlEnd()
	{
		AudioPlayUtility.ExitCurrentUIAndPlayLastMusic();
		Pause();
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().EnterScenarioEnd(m_chapId, m_actionOnEnd);
		}
		else if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}

	protected override void UpdateView()
	{
		if (WorldMapTask.IsActive)
		{
			WorldMapTask.Instance().SetCloundActive(m_chapId, p2: true);
		}
		m_mainCtrl.UpdateView(m_chapId);
	}
}
