using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class EightDiagramInBattleTipUITask(string _1) : UITask(typeof(EightDiagramInBattleTipUITask).Name)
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

	public static void StartUITask(Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(EightDiagramInBattleTipUITask).Name);
		uIIntentReturnable.SetParam("onShowEnd", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, true);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: true));
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_onShowEnd = uIIntentCustom.GetClassParam<Action>("onShowEnd");
		}
	}

	private void OnBgBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(_1: false), _1: true, delegate
		{
			Stop();
		});
	}
}
