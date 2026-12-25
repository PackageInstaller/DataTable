using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceCompleteUITask(string p1) : UITask(p1)
{
	private int m_charId;

	private Action m_onCloseUI;

	private List<CommonPropertyInfo> m_propertiesSnap;

	private int m_pointSnap;

	private InnerUpgradeForceCompleteUIController m_mainCtrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "InnerUpgradeForceCompleteLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WuNeiUltimateSkillsPrefab_ABS/ProgressSucceedUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_controllerArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "InnerUpgradeForceCompleteLayer",
			m_attachPath = "./",
			m_ctrlName = "InnerUpgradeForceCompleteUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.InnerUpgradeForceCompleteUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllerArray;

	public static void StartTask(int p1, UIIntent p2 = null, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, "InnerUpgradeForceCompleteUITask");
		uIIntentReturnable.SetParam("charId", p1);
		uIIntentReturnable.SetParam("onCloseUI", p3);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	public static void StartTask(int p1, List<CommonPropertyInfo> p2, int p3, UIIntent p4 = null, Action p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p4, "InnerUpgradeForceCompleteUITask");
		uIIntentReturnable.SetParam("charId", p1);
		uIIntentReturnable.SetParam("propertiesSnap", p2);
		uIIntentReturnable.SetParam("pointSnap", p3);
		uIIntentReturnable.SetParam("onCloseUI", p5);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true), p2: true, OnPlayShowEffectEnd);
		}
		if (m_propertiesSnap != null)
		{
			m_mainCtrl.UpdateView(m_charId, m_propertiesSnap, m_pointSnap);
		}
		else
		{
			m_mainCtrl.UpdateView(m_charId);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as InnerUpgradeForceCompleteUIController;
		m_mainCtrl.SetButtonClickListener("m_closeBtn", OnCloseBtnClick);
	}

	private void InitPipeline(UIIntent p1)
	{
		m_propertiesSnap = null;
		m_pointSnap = 0;
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_charId = uIIntentCustom.GetStructParam<int>("charId");
		m_propertiesSnap = uIIntentCustom.GetClassParam<List<CommonPropertyInfo>>("propertiesSnap");
		m_pointSnap = uIIntentCustom.GetStructParam<int>("pointSnap");
		m_onCloseUI = uIIntentCustom.GetClassParam<Action>("onCloseUI");
	}

	private void OnCloseBtnClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (m_onCloseUI != null)
			{
				Action onCloseUI = m_onCloseUI;
				m_onCloseUI = null;
				onCloseUI();
			}
			else
			{
				UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
				UIIntentReturnable uIIntentReturnable2 = uIIntentReturnable.PrevTaskIntent as UIIntentReturnable;
				UIManager.Instance.PauseUITask(uIIntentReturnable.PrevTaskIntent.TargetTaskName);
				if (uIIntentReturnable2 != null)
				{
					UIManager.Instance.StartUITask(uIIntentReturnable2.PrevTaskIntent);
				}
			}
		});
	}

	private void OnPlayShowEffectEnd(UIProcess p1, bool p2)
	{
		if (p2)
		{
			UIProcess uIProcess = m_mainCtrl.CreatePointProcess();
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
	}
}
