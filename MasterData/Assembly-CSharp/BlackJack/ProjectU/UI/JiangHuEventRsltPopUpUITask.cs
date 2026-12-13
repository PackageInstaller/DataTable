using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class JiangHuEventRsltPopUpUITask(string _1) : UITask(_1)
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

	public static void StartUITask(bool _1, CliqueChallengeEventType _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(JiangHuEventRsltPopUpUITask).Name);
		uIIntentCustom.SetParam(isAchievedKey, _1);
		uIIntentCustom.SetParam(EventTypeKey, _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		OnAnalyzeParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		OnAnalyzeParam(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as JiangHuEventRsltPopupUIController;
	}

	private void OnAnalyzeParam(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_isAchieved = uIIntentCustom.GetStructParam<bool>(isAchievedKey);
		m_challengeType = uIIntentCustom.GetStructParam<CliqueChallengeEventType>(EventTypeKey);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.SwitchState(m_isAchieved, m_challengeType);
		PlayUIProcess(m_mainCtrl.CreateUIProcess(m_isAchieved), _1: true, delegate
		{
			Pause();
		});
	}
}
