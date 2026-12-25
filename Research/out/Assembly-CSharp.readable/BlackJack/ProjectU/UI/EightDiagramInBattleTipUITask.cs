using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class EightDiagramInBattleTipUITask(string p1) : UITask(typeof(EightDiagramInBattleTipUITask).Name)
{
	private Action m_onShowEnd;

	private EightDiagramInBattleTipUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EightDiagramInBattleTipUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/EightDiagramBattleUIPrefab/EightDiagramBattleHeroUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EightDiagramInBattleTipUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EightDiagramInBattleTipUIController"),
			m_ctrlName = "EightDiagramInBattleTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(Action p1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(EightDiagramInBattleTipUITask).Name);
		uIIntentReturnable.SetParam("onShowEnd", p1);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
		if (m_onShowEnd != null)
		{
			m_onShowEnd();
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as EightDiagramInBattleTipUIController;
		if ((bool)m_mainCtrl)
		{
			m_mainCtrl.SetButtonClickListener("m_bgBtn", OnBgBtnClick);
		}
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.RefreshUI();
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true));
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_onShowEnd = uIIntentCustom.GetClassParam<Action>("onShowEnd");
		}
	}

	private void OnBgBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}
}
