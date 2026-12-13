using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class InnerUpgradeForceCompleteUITask(string _1) : UITask(_1)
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

	public static void StartTask(int _1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "InnerUpgradeForceCompleteUITask");
		uIIntentReturnable.SetParam("charId", _1);
		uIIntentReturnable.SetParam("onCloseUI", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	public static void StartTask(int _1, List<CommonPropertyInfo> _1, int _1, UIIntent _1 = null, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, "InnerUpgradeForceCompleteUITask");
		uIIntentReturnable.SetParam("charId", _1);
		uIIntentReturnable.SetParam("propertiesSnap", _1);
		uIIntentReturnable.SetParam("pointSnap", _1);
		uIIntentReturnable.SetParam("onCloseUI", _1);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true), _1: true, OnPlayShowEffectEnd);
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

	private void InitPipeline(UIIntent _1)
	{
		m_propertiesSnap = null;
		m_pointSnap = 0;
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_charId = uIIntentCustom.GetStructParam<int>("charId");
		m_propertiesSnap = uIIntentCustom.GetClassParam<List<CommonPropertyInfo>>("propertiesSnap");
		m_pointSnap = uIIntentCustom.GetStructParam<int>("pointSnap");
		m_onCloseUI = uIIntentCustom.GetClassParam<Action>("onCloseUI");
	}

	private void OnCloseBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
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

	private void OnPlayShowEffectEnd(UIProcess _1, bool _1)
	{
		if (_1)
		{
			UIProcess uIProcess = m_mainCtrl.CreatePointProcess();
			if (uIProcess != null)
			{
				PlayUIProcess(uIProcess);
			}
		}
	}
}
