using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PeakArenaFinalEndUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaFinalEndUILayer",
			m_layerResPath = ConstDefine.m_peakArenaResultFinalEndResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaFinalEndUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaFinalEndUICtrl"),
			m_ctrlName = "PeakArenaFinalEndUICtrl"
		}
	};

	private BattleResultDataCollection m_collection;

	private Action m_actionOnEnd;

	private PeakArenaFinalEndUICtrl m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaFinalEndUITask StartTask(BattleResultDataCollection _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PeakArenaFinalEndUITask");
		uIIntentCustom.SetParam("Collection", _1);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, true) as PeakArenaFinalEndUITask;
	}

	public PeakArenaFinalEndUITask(string _1)
		: base("PeakArenaFinalEndUITask")
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaFinalEndUICtrl;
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

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_collection = _1.GetClassParam<BattleResultDataCollection>("Collection");
			m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
		}
	}

	private void OnMainCtrlClose()
	{
		Stop();
	}
}
