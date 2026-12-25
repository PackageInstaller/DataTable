using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ArrestWarrantSweepUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ArrestWarrantSweepUILayer",
			m_layerResPath = ConstDefine.m_unchartedMoneySweepResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ArrestWarrantSweepUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArrestWarrantSweepUIController"),
			m_ctrlName = "ArrestWarrantSweepUIController"
		}
	};

	private ArrestWarrantSweepUIController m_mainCtrl;

	private ArrestWarrantInfo m_info;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ArrestWarrantSweepUITask StartTask(ArrestWarrantInfo p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ArrestWarrantSweepUITask).Name);
		uIIntentCustom.SetParam("info", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is ArrestWarrantSweepUITask result))
		{
			Debug.LogError("start ArrestWarrantSweepUITask error! ");
			return null;
		}
		return result;
	}

	public ArrestWarrantSweepUITask(string p1)
		: base(p1)
	{
		RegisterListener();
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

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_info = p1.GetClassParam<ArrestWarrantInfo>("info");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ArrestWarrantSweepUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
			m_mainCtrl.actionOnCancelBtnClicked = OnCancelBtnClicked;
			m_mainCtrl.actionOnConfirmBtnClicked = OnConfirmBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
			m_mainCtrl.actionOnCancelBtnClicked = null;
			m_mainCtrl.actionOnConfirmBtnClicked = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShow();
		}
		m_mainCtrl.UpdateView(m_info, GetLastCount(), GetFullCount());
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(Pause);
	}

	private void OnCancelBtnClicked()
	{
		m_mainCtrl.PlayClose(Pause);
	}

	private void OnConfirmBtnClicked()
	{
		SecretsCopyType secretsType = m_info.secretsType;
		int id = m_info.id;
		if (UnchartedUIUtility.SendSweepSecretsDailyCopyNetTask(secretsType, id))
		{
			m_mainCtrl.PlayClose(Pause);
		}
	}

	private int GetFullCount()
	{
		return m_info.config.FullMoney;
	}

	private int GetLastCount()
	{
		return GameStaticVar.gamePlayer._0024EzD(m_info.id);
	}
}
