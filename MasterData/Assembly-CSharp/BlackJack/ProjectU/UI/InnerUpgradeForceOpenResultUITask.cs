using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceOpenResultUITask(string p1) : UITask(p1)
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

	public static void StartTask(int p1, UIIntent p2 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, "InnerUpgradeForceOpenResultUITask");
		uIIntentReturnable.SetParam("charId", p1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeline(p1);
		return base.OnStart(p1, p2);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ResetCountText(m_charId);
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
			m_mainCtrl.StartCountAni(m_charId);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as InnerUpgradeForceOpenResultUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
	}

	private void InitPipeline(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_charId = uIIntentCustom.GetStructParam<int>("charId");
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		_ = m_currIntent;
		Pause();
	}
}
