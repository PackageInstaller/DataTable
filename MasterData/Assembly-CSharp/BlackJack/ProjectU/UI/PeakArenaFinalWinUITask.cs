using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PeakArenaFinalWinUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaFinalWinUILayer",
			m_layerResPath = ConstDefine.m_peakArenaResultFinalWinResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaFinalWinUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaFinalWinUICtrl"),
			m_ctrlName = "PeakArenaFinalWinUICtrl"
		}
	};

	private BattleResultDataCollection m_collection;

	private Action m_actionOnEnd;

	private PeakArenaFinalWinUICtrl m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaFinalWinUITask StartTask(BattleResultDataCollection p1, Action p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PeakArenaFinalWinUITask");
		uIIntentCustom.SetParam("Collection", p1);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom, p2: true) as PeakArenaFinalWinUITask;
	}

	public PeakArenaFinalWinUITask(string p1)
		: base("PeakArenaFinalWinUITask")
	{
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

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaFinalWinUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnClose = OnMainCtrlClose;
		}
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl == null || m_collection == null)
		{
			Stop();
			return;
		}
		m_mainCtrl.UpdateView(m_collection);
		m_mainCtrl.PlayShow();
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnClose = null;
		}
		m_actionOnEnd?.Invoke();
		base.OnStop();
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_collection = p1.GetClassParam<BattleResultDataCollection>("Collection");
			m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
		}
	}

	private void OnMainCtrlClose()
	{
		Stop();
	}
}
