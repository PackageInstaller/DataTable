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

public class JianghuPracticeEventDetailUITask(string _1) : UITask(_1)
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

	public static JianghuPracticeEventDetailUITask StartUITask(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(JianghuPracticeEventDetailUITask).Name);
		uIIntentCustom.SetParam(levelIdKey, _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as JianghuPracticeEventDetailUITask;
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

	private void OnAnalyzeParam(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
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

	private void OnSkipEvent(UIControllerBase _1)
	{
		OnConfirmDelegateClicked(m_eventCfg.ID, new List<int>());
		ClosePanel(_1: false, m_eventCfg.CliqueEventType);
		if (EventOnDelegateOrSkip != null)
		{
			EventOnDelegateOrSkip(obj: false);
		}
	}

	private void OnBackToPreviousState(UIControllerBase _1)
	{
		m_state = CliqueChallengeEventState.EnterEvent;
		StartUpdateView();
	}

	private void OnConfirmDelegate(UIControllerBase _1)
	{
		JianghuPracticeEventDetailUIController jianghuPracticeEventDetailUIController = _1 as JianghuPracticeEventDetailUIController;
		if (m_state == CliqueChallengeEventState.Editing)
		{
			List<int> curSelectedHeroGroup = jianghuPracticeEventDetailUIController.GetCurSelectedHeroGroup();
			if (!GameStaticVar.gamePlayer._0024rjD(m_levelId, curSelectedHeroGroup, out var _))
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

	private void OnConfirmDelegateClicked(int _1, List<int> _1)
	{
		JianghuPracticeConfirmOneEventNetTask jianghuPracticeConfirmOneEventNetTask = new JianghuPracticeConfirmOneEventNetTask(new JianghuEventParamInfo
		{
			eventId = _1,
			charIds = _1
		});
		jianghuPracticeConfirmOneEventNetTask.EventOnStop += (Task task) =>
		{
			JianghuPracticeConfirmOneEventNetTask jianghuPracticeConfirmOneEventNetTask2 = task as JianghuPracticeConfirmOneEventNetTask;
			m_state = CliqueChallengeEventState.EnterEvent;
			if (jianghuPracticeConfirmOneEventNetTask2.Result == 0)
			{
				if (jianghuPracticeConfirmOneEventNetTask2.m_eventInfo.IsComplete)
				{
					ClosePanel(_1: true, m_eventCfg.CliqueEventType);
				}
				else
				{
					ClosePanel(_1: false, m_eventCfg.CliqueEventType);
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

	private void ClosePanel(bool _1, CliqueChallengeEventType _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess("Close"), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
			JiangHuEventRsltPopUpUITask.StartUITask(_1, _1);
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
