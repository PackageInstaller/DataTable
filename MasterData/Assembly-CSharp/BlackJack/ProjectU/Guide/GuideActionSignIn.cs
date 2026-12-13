using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.UI.BackFlow;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_SignIn)]
public class GuideActionSignIn : GuideAction
{
	public enum SignInStep
	{
		Start,
		AfterSign,
		AfterLostRewardRetrieval,
		AfterTreasureBox,
		AfterOperationalNotice,
		End
	}

	private SignInStep m_currentStep;

	private bool CanShowBackFlowRewardTipThisLogin()
	{
		List<ConfigDataBackFlowActivity>  = new List<ConfigDataBackFlowActivity>();
		if (OperateBackFlowUtil.CheckActvityValid(_1: false) && OperateBackFlowUtil.GetValidActivity(ref ))
		{
			return OperateBackFlowUtil.CanSignGetReward();
		}
		return false;
	}

	protected override List<int> CreateEnableInputList()
	{
		return new List<int> { 0 };
	}

	protected override void OnHandle()
	{
		ShowWorldUI(_1: false);
		bool signInGuideLocalState = GuideConditionCanSignIn.GetSignInGuideLocalState(out var );
		if (GameStaticVar.gamePlayer._0024cnD())
		{
			m_currentStep = SignInStep.Start;
		}
		else if (signInGuideLocalState &&  < 5 &&  >= 0)
		{
			m_currentStep = (SignInStep);
		}
		else
		{
			m_currentStep = SignInStep.End;
		}
		ExecuteFromCurrentStep();
	}

	private void ExecuteFromCurrentStep()
	{
		switch (m_currentStep)
		{
		case SignInStep.Start:
			if (GameStaticVar.gamePlayer._0024cnD())
			{
				SignUITask.StartTask(null, OnSignEnd);
			}
			else
			{
				OnSignEnd();
			}
			break;
		case SignInStep.AfterSign:
		{
			if (LostRewardRetrievalUITask.CanRetrieval(out var _))
			{
				LostRewardRetrievalUITask.StartUITask((UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name) as WorldMapUITask).CurrentIntent, OnLostRewardRetrievalEnd);
			}
			else
			{
				OnLostRewardRetrievalEnd();
			}
			break;
		}
		case SignInStep.AfterLostRewardRetrieval:
		{
			TreasureBoxAutoDecomposeUITask treasureBoxAutoDecomposeUITask = TreasureBoxAutoDecomposeUITask.TryStartUITaskFromWorldCamp();
			if (treasureBoxAutoDecomposeUITask != null)
			{
				treasureBoxAutoDecomposeUITask.EventOnStop += delegate
				{
					OnTreasureBoxEnd();
				};
			}
			else
			{
				OnTreasureBoxEnd();
			}
			break;
		}
		case SignInStep.AfterTreasureBox:
			if (!OperationalNoticeUtil.HaveNotice() || OperationalNoticeUtil.HaveGotNoticeReward())
			{
				OnOperationalNoticeCallback(_1: true);
			}
			else
			{
				OperationalNoticeUtil.OpenNotHaveSharedNotices(OnOperationalNoticeCallback);
			}
			break;
		case SignInStep.AfterOperationalNotice:
			if (CanShowBackFlowRewardTipThisLogin())
			{
				OperateLongTimeBackFlowUITask.StartTask((UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name) as WorldMapUITask).CurrentIntent, null, OnBackFlowEnd);
			}
			else
			{
				OnBackFlowEnd(_1: true);
			}
			break;
		case SignInStep.End:
			EndAction();
			break;
		}
	}

	private void OnSignEnd()
	{
		m_currentStep = SignInStep.AfterSign;
		ExecuteFromCurrentStep();
	}

	private void OnOperationalNoticeCallback(bool _1)
	{
		Singleton<GuideManager>.Instance.SetCanTriggerNextGuide(_1);
		m_currentStep = SignInStep.AfterOperationalNotice;
		if (_1)
		{
			ExecuteFromCurrentStep();
		}
		else
		{
			EndAction();
		}
	}

	private void OnLostRewardRetrievalEnd()
	{
		m_currentStep = SignInStep.AfterLostRewardRetrieval;
		ExecuteFromCurrentStep();
	}

	private void OnTreasureBoxEnd()
	{
		m_currentStep = SignInStep.AfterTreasureBox;
		ExecuteFromCurrentStep();
	}

	private void OnBackFlowEnd(bool _1)
	{
		Singleton<GuideManager>.Instance.SetCanTriggerNextGuide(_1);
		m_currentStep = SignInStep.End;
		ExecuteFromCurrentStep();
	}

	private void EndAction()
	{
		GuideConditionCanSignIn.SetSignInGuideLocalState((int)m_currentStep);
		ShowWorldUI(_1: true);
		End();
	}

	private void ShowWorldUI(bool _1)
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(WorldMapUITask).Name) is WorldMapUITask worldMapUITask)
		{
			worldMapUITask.SetMapUIActive(WorldMapUITask.MapUIActiveType.GuideSign, _1);
		}
	}
}
