using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class ReplayReportUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArrayClassic = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ReplayReportUILayer",
			m_layerResPath = ConstDefine.m_replayResultResPath,
			m_isUILayer = true
		}
	};

	private readonly LayerDesc[] m_layerDescArraySouShenCard = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ReplayReportUILayer",
			m_layerResPath = ConstDefine.m_soushenReplayResultResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ReplayReportUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ReplayReportUIController"),
			m_ctrlName = "ReplayReportUIController"
		}
	};

	private ReplayReportUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray
	{
		get
		{
			if (BattleCardGameHelper.IsCardGame())
			{
				return m_layerDescArraySouShenCard;
			}
			return m_layerDescArrayClassic;
		}
	}

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ReplayReportUITask StartTask(UIIntent p1)
	{
		UIIntentReturnable p2 = new UIIntentReturnable(p1, typeof(ReplayReportUITask).Name);
		if (!(UIManager.Instance.StartUITask(p2, p2: true) is ReplayReportUITask result))
		{
			Debug.LogError("start ReplayReportUITask error! ");
			return null;
		}
		return result;
	}

	public static ReplayReportUITask StartTask()
	{
		UIIntentCustom p = new UIIntentCustom(typeof(ReplayReportUITask).Name);
		if (!(UIManager.Instance.StartUITask(p, p2: true) is ReplayReportUITask result))
		{
			Debug.LogError("start ReplayReportUITask error! ");
			return null;
		}
		return result;
	}

	public ReplayReportUITask(string p1)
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
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as ReplayReportUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnPlayBtnClicked = OnPlayBtnClicked;
			m_mainCtrl.actionOnStopBtnClicked = OnStopBtnClicked;
			m_mainCtrl.actionOnPreStepBtnClicked = OnPreStepBtnClicked;
			m_mainCtrl.actionOnPreTurnBtnClicked = OnPreTurnBtnClicked;
			m_mainCtrl.actionOnNextStepBtnClicked = OnNextStepBtnClicked;
			m_mainCtrl.actionOnNextTurnBtnClicked = OnNextTurnBtnClicked;
			m_mainCtrl.actionOnChangeWatchPlayerBtnClicked = OnChangeWatchPlayerBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnPlayBtnClicked = null;
			m_mainCtrl.actionOnStopBtnClicked = null;
			m_mainCtrl.actionOnPreStepBtnClicked = null;
			m_mainCtrl.actionOnPreTurnBtnClicked = null;
			m_mainCtrl.actionOnNextStepBtnClicked = null;
			m_mainCtrl.actionOnNextTurnBtnClicked = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		int p = 99;
		UIUtility.SetLayerProperty(MainLayer, p);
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
			m_mainCtrl.SetState(ReplayReportUIController.EState.Normal);
		}
		Singleton<BattleModeHandler>.Instance.SetUIState2BattleReplay(null);
	}

	private void OnPlayBtnClicked()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			Singleton<BattleManager>.Instance.ResumeBattle();
			Singleton<BattleManager>.Instance.IsPausedInReplayReport = false;
			Singleton<BattleManager>.Instance.ResumeProcess(ProcessHandlerState.EPauseId.Main);
			m_mainCtrl.SetState(ReplayReportUIController.EState.Normal);
			Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
		}
	}

	private void OnStopBtnClicked()
	{
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleWithdrawManager>.HasInstance)
		{
			BattleStaticVar.actionOnProcessAfterNextFocus = (Action)Delegate.Combine(BattleStaticVar.actionOnProcessAfterNextFocus, (Action)(() =>
			{
				Singleton<BattleManager>.Instance.PauseBattle();
				Singleton<BattleManager>.Instance.IsPausedInReplayReport = true;
				Singleton<BattleManager>.Instance.PauseProcess(ProcessHandlerState.EPauseId.Main);
				Singleton<BattleWithdrawManager>.Instance.StartWithdraw(p1: true, BattleWithdrawManager.EWithdrawMode.StopSkipByIndex);
				m_mainCtrl.SetState(ReplayReportUIController.EState.Pause);
			}));
		}
	}

	private void OnPreStepBtnClicked()
	{
		if (Singleton<BattleWithdrawManager>.HasInstance)
		{
			Singleton<BattleWithdrawManager>.Instance.PreStep(p1: true);
		}
	}

	private void OnPreTurnBtnClicked()
	{
		if (Singleton<BattleWithdrawManager>.HasInstance)
		{
			Singleton<BattleWithdrawManager>.Instance.PreTurn(p1: true);
		}
	}

	private void OnNextStepBtnClicked()
	{
		if (Singleton<BattleWithdrawManager>.HasInstance)
		{
			Singleton<BattleWithdrawManager>.Instance.NextStep(p1: true);
		}
	}

	private void OnNextTurnBtnClicked()
	{
		if (Singleton<BattleWithdrawManager>.HasInstance)
		{
			Singleton<BattleWithdrawManager>.Instance.NextTurn(p1: true);
		}
	}

	private void OnChangeWatchPlayerBtnClicked()
	{
		if (BattleCardGameHelper.IsCardGame())
		{
			Singleton<SouShenBattleClientManager>.Instance.SetActiveHandCardController((Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId == ControllerId.ControllerId_AttackPlayer0) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
			BattleUITask.GetUITask().RefreshAllHandCardData();
			BattleUITask.GetUITask().SetCommonButtonState(BattleUILayoutEnum.SouShenHandCard);
		}
	}
}
