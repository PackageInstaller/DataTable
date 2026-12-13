using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceOpenResultUITask(string _1) : UITask(_1)
{
	private int m_charId;

	private InnerUpgradeForceOpenResultUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "InnerUpgradeForceOpenResultLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuNeiUltimateSkillsPrefab_ABS/InsidePowerFullUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_controllerArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "InnerUpgradeForceOpenResultLayer",
			m_attachPath = "./",
			m_ctrlName = "InnerUpgradeForceOpenResultUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.InnerUpgradeForceOpenResultUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllerArray;

	public static void StartTask(int _1, UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "InnerUpgradeForceOpenResultUITask");
		uIIntentReturnable.SetParam("charId", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ResetCountText(m_charId);
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
			m_mainCtrl.StartCountAni(m_charId);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as InnerUpgradeForceOpenResultUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
	}

	private void InitPipeline(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_charId = uIIntentCustom.GetStructParam<int>("charId");
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		_ = m_currIntent;
		Pause();
	}
}
