using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuPracticeEventDetailUITask(string p1) : UITask(p1)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "JianghuPracticeEventDetailLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/JiangHu_ABS/JiangHuEventDetailUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JianghuPracticeEventDetailLayer",
			m_attachPath = "./",
			m_ctrlName = "JianghuPracticeEventDetailUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JianghuPracticeEventDetailUIController")
		}
	};

	private JianghuPracticeEventDetailUIController m_mainCtrl;

	private int m_levelId;

	private ConfigDataCliqueChallengeEventInfo m_eventCfg;

	private CliqueChallengeEventState m_state;

	private JianghuPracticeDataModel m_model;

	private static readonly string levelIdKey = "levelId";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public event Action<bool> EventOnDelegateOrSkip;

	public static JianghuPracticeEventDetailUITask StartUITask(int p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(JianghuPracticeEventDetailUITask).Name);
		uIIntentCustom.SetParam(levelIdKey, p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as JianghuPracticeEventDetailUITask;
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

	private void OnAnalyzeParam(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_levelId = uIIntentCustom.GetStructParam<int>(levelIdKey);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as JianghuPracticeEventDetailUIController;
		m_mainCtrl.SetButtonClickListener("m_confirmDelegateButton", OnConfirmDelegate);
		m_mainCtrl.SetButtonClickListener("m_backToPreviousStateButton", OnBackToPreviousState);
		m_mainCtrl.SetButtonClickListener("m_skipButton", OnSkipEvent);
	}

	private void OnSkipEvent(UIControllerBase p1)
	{
		OnConfirmDelegateClicked(m_eventCfg.ID, new List<int>());
		ClosePanel(p1: false, m_eventCfg.CliqueEventType);
		if (EventOnDelegateOrSkip != null)
		{
			EventOnDelegateOrSkip(obj: false);
		}
	}

	private void OnBackToPreviousState(UIControllerBase p1)
	{
		m_state = CliqueChallengeEventState.EnterEvent;
		StartUpdateView();
	}

	private void OnConfirmDelegate(UIControllerBase p1)
	{
		JianghuPracticeEventDetailUIController jianghuPracticeEventDetailUIController = p1 as JianghuPracticeEventDetailUIController;
		if (m_state == CliqueChallengeEventState.Editing)
		{
			List<int> curSelectedHeroGroup = jianghuPracticeEventDetailUIController.GetCurSelectedHeroGroup();
			if (!GameStaticVar.gamePlayer._0024jPD(m_levelId, curSelectedHeroGroup, out var _))
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_EventConditionsNotSatisfied);
			}
			else
			{
				OnConfirmDelegateClicked(m_levelId, curSelectedHeroGroup);
			}
		}
		else if (m_state == CliqueChallengeEventState.EnterEvent)
		{
			m_state = CliqueChallengeEventState.Editing;
			StartUpdateView();
		}
	}

	private void OnConfirmDelegateClicked(int p1, List<int> p2)
	{
		JianghuPracticeConfirmOneEventNetTask jianghuPracticeConfirmOneEventNetTask = new JianghuPracticeConfirmOneEventNetTask(new JianghuEventParamInfo
		{
			eventId = p1,
			charIds = p2
		});
		jianghuPracticeConfirmOneEventNetTask.EventOnStop += (Task task) =>
		{
			JianghuPracticeConfirmOneEventNetTask jianghuPracticeConfirmOneEventNetTask2 = task as JianghuPracticeConfirmOneEventNetTask;
			m_state = CliqueChallengeEventState.EnterEvent;
			if (jianghuPracticeConfirmOneEventNetTask2.Result == 0)
			{
				if (jianghuPracticeConfirmOneEventNetTask2.m_eventInfo.IsComplete)
				{
					ClosePanel(p1: true, m_eventCfg.CliqueEventType);
				}
				else
				{
					ClosePanel(p1: false, m_eventCfg.CliqueEventType);
				}
				if (EventOnDelegateOrSkip != null)
				{
					EventOnDelegateOrSkip(obj: true);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(jianghuPracticeConfirmOneEventNetTask2.Result);
			}
		};
		jianghuPracticeConfirmOneEventNetTask.Start();
	}

	private void ClosePanel(bool p1, CliqueChallengeEventType p2)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
			JiangHuEventRsltPopUpUITask.StartUITask(p1, p2);
		});
	}

	protected override void UpdateView()
	{
		if (m_state == CliqueChallengeEventState.EnterEvent)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess("ShowEvent"));
		}
		else if (m_state == CliqueChallengeEventState.Editing)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess("ShowDetail"));
		}
		m_model = Singleton<JianghuPracticeDataModel>.Instance;
		m_model.RefreshCliqueChallengeReference();
		m_eventCfg = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeEventInfo(m_levelId);
		m_mainCtrl.UpdateView(m_eventCfg, m_model);
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (State == TaskState.Running && m_mainCtrl != null)
		{
			m_mainCtrl.SetSkipButton(!Singleton<GuideManager>.Instance.isGuiding);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_mainCtrl.UnRegisterEvent();
	}
}
