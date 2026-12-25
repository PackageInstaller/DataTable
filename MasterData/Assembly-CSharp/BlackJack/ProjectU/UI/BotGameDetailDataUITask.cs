using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameDetailDataUITask(string p1) : UITask("BotGameDetailDataUITask")
{
	private const string ParamKeyContext = "Context";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BotGameDetailDataUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/KuiXingDetailDataUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameDetailDataUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameDetailDataUICtrl"),
			m_ctrlName = "BotGameDetailDataUICtrl"
		}
	};

	private BotGameBattleResultContext m_context;

	private BotGameDetailDataUICtrl m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameDetailDataUITask StartTask(BotGameBattleResultContext p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("BotGameDetailDataUITask");
		uIIntentCustom.SetParam("Context", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as BotGameDetailDataUITask;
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
		m_mainCtrl = m_uiCtrlArray[0] as BotGameDetailDataUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_context);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", null);
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", null);
		}
		base.OnStop();
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_context = p1.GetClassParam<BotGameBattleResultContext>("Context");
		}
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
