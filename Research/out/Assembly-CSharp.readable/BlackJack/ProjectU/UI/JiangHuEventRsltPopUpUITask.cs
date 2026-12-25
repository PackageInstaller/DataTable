using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class JiangHuEventRsltPopUpUITask(string p1) : UITask(p1)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "JianghuPracticeEventRsltLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/EventAchieveUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuPracticeEventRsltLayer",
			m_attachPath = "./",
			m_ctrlName = "JiangHuEventRsltPopupUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiangHuEventRsltPopupUIController")
		}
	};

	private JiangHuEventRsltPopupUIController m_mainCtrl;

	private bool m_isAchieved;

	private CliqueChallengeEventType m_challengeType;

	private static readonly string isAchievedKey = "isAchieved";

	private static readonly string EventTypeKey = "eventType";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public static void StartUITask(bool p1, CliqueChallengeEventType p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(JiangHuEventRsltPopUpUITask).Name);
		uIIntentCustom.SetParam(isAchievedKey, p1);
		uIIntentCustom.SetParam(EventTypeKey, p2);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		OnAnalyzeParam(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		OnAnalyzeParam(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as JiangHuEventRsltPopupUIController;
	}

	private void OnAnalyzeParam(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_isAchieved = uIIntentCustom.GetStructParam<bool>(isAchievedKey);
		m_challengeType = uIIntentCustom.GetStructParam<CliqueChallengeEventType>(EventTypeKey);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.SwitchState(m_isAchieved, m_challengeType);
		PlayUIProcess(m_mainCtrl.CreateUIProcess(m_isAchieved), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}
}
