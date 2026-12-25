using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public class PeakArenaDetailDataUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PeakArenaDetailDataUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ZhuLuPrefab_ABS/PeakArenaDetailDataUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaDetailDataUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PeakArenaDetailDataUICtrl"),
			m_ctrlName = "PeakArenaDetailDataUICtrl"
		}
	};

	private BattleResultDataCollection m_collection;

	private Action m_actionOnEnd;

	private PeakArenaDetailDataUICtrl m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PeakArenaDetailDataUITask StartTask(BattleResultDataCollection p1, Action p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PeakArenaDetailDataUITask");
		uIIntentCustom.SetParam("Collection", p1);
		uIIntentCustom.SetParam("actionOnEnd", p2);
		return UIManager.Instance.StartUITask(uIIntentCustom) as PeakArenaDetailDataUITask;
	}

	public PeakArenaDetailDataUITask(string p1)
		: base("PeakArenaDetailDataUITask")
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
		m_mainCtrl = m_uiCtrlArray[0] as PeakArenaDetailDataUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnDetailCloseClick);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnDetailCloseClick);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_collection);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", null);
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

	private void OnDetailCloseClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
