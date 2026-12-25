using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class ChangeSetReminderUITask(string p1) : UITask(p1)
{
	private Dictionary<int, int> m_enchantmentIdCharIdPairs;

	private Action m_confirmCallBack;

	private static readonly string pairsKey = "charIDEnchantmentIdPairs";

	private static string callBackKey = "callBackKey";

	private ChangeSetReminderUIController m_ctrl;

	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "ChangeSetReminderUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/SoulInsetTipUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ChangeSetReminderUILayer",
			m_ctrlName = "ChangeSetReminderUIController",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ChangeSetReminderUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTask(Dictionary<int, int> p1, Action p2)
	{
		if (p1.Count > 4)
		{
			Debug.Log("ChangeSetReminderUITask :: pair num should not exceed 4");
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ChangeSetReminderUITask).Name);
		uIIntentCustom.SetParam(pairsKey, p1);
		uIIntentCustom.SetParam(callBackKey, p2);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyseParam(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2 = null)
	{
		AnalyseParam(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = m_uiCtrlArray[0] as ChangeSetReminderUIController;
		m_ctrl.SetButtonClickListener("m_quitButton", OnQuitPanel);
		m_ctrl.SetButtonClickListener("m_closeButton", OnQuitPanel);
		m_ctrl.SetButtonClickListener("m_confirmButton", OnConfirmApply);
		m_ctrl.SetButtonClickListener("m_coveredButton", OnQuitPanel);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_ctrl.CreateUIProcess("Open"));
		}
		m_ctrl.UpdateView(m_enchantmentIdCharIdPairs);
	}

	private void AnalyseParam(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_enchantmentIdCharIdPairs = uIIntentCustom.GetClassParam<Dictionary<int, int>>(pairsKey);
		m_confirmCallBack = uIIntentCustom.GetClassParam<Action>(callBackKey);
	}

	private void OnQuitPanel(UIControllerBase p1)
	{
		ChangeSetReminderUIController changeSetReminderUIController = p1 as ChangeSetReminderUIController;
		PlayUIProcess(changeSetReminderUIController.CreateUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnConfirmApply(UIControllerBase p1)
	{
		OnQuitPanel(p1);
		if (m_confirmCallBack != null)
		{
			m_confirmCallBack();
		}
	}
}
