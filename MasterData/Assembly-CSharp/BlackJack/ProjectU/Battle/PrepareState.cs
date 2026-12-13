using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class PrepareState : BattleStateBase
{
	public override EBattleStateType battleStateType => EBattleStateType.Prepare;

	protected override bool needShowLoadViewOnExit => false;

	protected override BattleStateLoader CreateLoader()
	{
		return new PrepareLoader();
	}

	protected override void OnPostExit(object[] _1)
	{
		SendMsgFormationStart();
	}

	protected override void OnSetListener()
	{
		base.OnSetListener();
		m_listener.RegisterListener<BattleTeamPlayer>(EBattleEventID.TeamFormationSetupStart, OnTeamFormationSetupStart);
		m_listener.RegisterListener<ControllerId>(EBattleEventID.TeamFormationConfirmTimeOut, OnTeamFormationSetupTimeOut);
		m_listener.RegisterListener<BattleTeamPlayer>(EBattleEventID.TeamFormationSetupEnd, OnTeamFormationSetupEnd);
		m_listener.RegisterListener(EBattleEventID.FormationSetupEnd, OnFormationSetupEnd);
		m_listener.RegisterListener<BattleTeamPlayer>(EBattleEventID.BattleTeamCancelFormationConfirm, OnBattleTeamCancelFormationConfirm);
		m_listener.RegisterListener<BattleActorBase, Grid2D>(EBattleEventID.ActorFormationSetup, OnActorFormationAdd);
		m_listener.RegisterListener<BattleActorBase>(EBattleEventID.ActorFormationRemove, OnActorFormationRemove);
		m_listener.RegisterListener<BattleActorBase, Grid2D>(EBattleEventID.ActorFormationMove, OnActorFormationMove);
		m_listener.RegisterListener<BattleActorBase, BattleActorBase, Grid2D, Grid2D>(EBattleEventID.ActorFormationExchangePose, OnActorFormationExchangePos);
		m_listener.RegisterListener<int, SkillTypeEnum, int, bool>(EBattleEventID.FormationActorSkillChange, OnActorSkillChange);
		m_listener.RegisterListener<ControllerId, int>(EBattleEventID.BattleSetAssist, BattleSetAssist);
		m_listener.RegisterListener<BattleActorFaBao>(EBattleEventID.FaBaoActorFormationSetup, OnFaBaoActorFormationSetup);
		m_listener.RegisterListener<BattleActorFaBao>(EBattleEventID.FaBaoActorFormationRemove, OnFaBaoActorFormationRemove);
		m_listener.RegisterListener<ControllerId, int, int, int>(EBattleEventID.ReInforceActorFormationSetup, OnReinforceActorFormationSetup);
		m_listener.RegisterListener<ControllerId, int, int, int>(EBattleEventID.ReInforceActorFormationRemove, OnReinforceActorFormationRemove);
		m_listener.RegisterListener<ControllerId, int, int, int, int>(EBattleEventID.ReInforceActorFormationMove, OnReinforceActorFormationMove);
	}

	protected override void OnLoadEnd()
	{
		base.OnLoadEnd();
		if (battleSceneConfig != null && battleSceneConfig._0024rub() && UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask { State: Task.TaskState.Running } loadingUITask && loadingUITask.IsLayerInStack())
		{
			Debug.LogError($"loadUI is open when formation start, battleId = {battleSceneConfig.ID.ToString()}");
		}
		Singleton<EventManager>.Instance._0024RNb(EventID.BeforeBattlePrepareEnd);
		if (!IsStateMachinePaused)
		{
			OnTick(0.3f);
		}
	}

	private void OnTeamFormationSetupStart(BattleTeamPlayer _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.Formation_OnTeamFormationStart, _1);
	}

	private void OnTeamFormationSetupTimeOut(ControllerId _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.Formation_OnTeamFormationTimeOut, _1);
	}

	private void OnTeamFormationSetupEnd(BattleTeamPlayer _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.Formation_OnTeamFormationEnd, _1);
	}

	private void OnBattleTeamCancelFormationConfirm(BattleTeamPlayer _1)
	{
		Singleton<EventManager>.Instance._0024sNb(EventID.Formation_OnTeamCancelFormationConfirm, _1);
	}

	private void OnFormationSetupEnd()
	{
		Singleton<EventManager>.Instance._0024RNb(EventID.Formation_OnFormationSetupEnd);
	}

	private void OnActorFormationAdd(BattleActorBase _1, Grid2D _1)
	{
		if (!IsIgnore(_1))
		{
			BattleActorInfo battleActorInfo = UpdateBattleActorInfo(_1);
			Singleton<EventManager>.Instance._0024sNb(EventID.Formation_SceneActorAdd, battleActorInfo);
		}
	}

	private void OnActorFormationRemove(BattleActorBase _1)
	{
		if (!IsIgnore(_1))
		{
			Singleton<EventManager>.Instance._0024sNb(EventID.Formation_SceneActorRemove, _1._0024EbC());
		}
	}

	private void OnActorFormationMove(BattleActorBase _1, Grid2D _1)
	{
		if (!IsIgnore(_1))
		{
			BattleActorInfo battleActorInfo = UpdateBattleActorInfo(_1);
			Singleton<EventManager>.Instance._0024SNb(EventID.Formation_SceneActorMove, battleActorInfo, _1);
		}
	}

	private void OnActorFormationExchangePos(BattleActorBase _1, BattleActorBase _1, Grid2D _1, Grid2D _1)
	{
		if (!IsIgnore(_1))
		{
			BattleActorInfo battleActorInfo = UpdateBattleActorInfo(_1);
			BattleActorInfo battleActorInfo2 = UpdateBattleActorInfo(_1);
			Singleton<EventManager>.Instance._0024TNb(EventID.Formation_SceneActorExchangePos, battleActorInfo, battleActorInfo2, _1, _1);
		}
	}

	private bool IsIgnore(BattleActorBase _1)
	{
		if (BattleStaticVar.isOnlineBattle && BattleHelper._0024iUb())
		{
			if (!(_1 is BattleActorChar battleActorChar))
			{
				return true;
			}
			if (battleActorChar._0024yfC() != BattleStaticVar.hostTeamControllerId)
			{
				return true;
			}
		}
		return false;
	}

	private void OnActorSkillChange(int _1, SkillTypeEnum _1, int _1, bool _1)
	{
		Singleton<EventManager>.Instance._0024TNb(EventID.Formation_OnActorSkillChange, _1, _1, _1, _1);
		Singleton<EventManager>.Instance._0024TNb(EventID.Formation_UpdateActorSkill, _1, _1, _1, _1);
	}

	private void BattleSetAssist(ControllerId _1, int _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Formation_OnBattleAssistChange, _1, _1);
	}

	private void OnFaBaoActorFormationSetup(BattleActorFaBao _1)
	{
		BattleActorInfo battleActorInfo = UpdateBattleActorInfo(_1);
		Singleton<EventManager>.Instance._0024sNb(EventID.Formation_FaBaoActorAdd, battleActorInfo);
	}

	private void OnFaBaoActorFormationRemove(BattleActorFaBao _1)
	{
		BattleActorInfo battleActorInfo = UpdateBattleActorInfo(_1);
		Singleton<EventManager>.Instance._0024sNb(EventID.Formation_FaBaoActorRemove, battleActorInfo);
	}

	private void OnReinforceActorFormationSetup(ControllerId _1, int _1, int _1, int _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Formation_ReinforceActorChange, _1, EBattleEventID.ReInforceActorFormationSetup);
	}

	private void OnReinforceActorFormationRemove(ControllerId _1, int _1, int _1, int _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Formation_ReinforceActorChange, _1, EBattleEventID.ReInforceActorFormationRemove);
	}

	private void OnReinforceActorFormationMove(ControllerId _1, int _1, int _1, int _1, int _1)
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.Formation_ReinforceActorChange, _1, EBattleEventID.ReInforceActorFormationMove);
	}

	private BattleActorInfo UpdateBattleActorInfo(BattleActorBase _1)
	{
		if (!(_1 is BattleActorChar battleActorChar))
		{
			Debug.LogError("Convert BattleActorBase to BattleActorChar Fail");
			return null;
		}
		return BattleActorInfoManager.Instance.UpdateBattleActorInfo(battleActorChar);
	}

	private void SendMsgFormationStart()
	{
		if (BattleLocalManager.Instance.IsReplaying || BattleStaticVar.isReviewBattle() || BattleCardGameHelper.IsCardGame())
		{
			return;
		}
		FormationStartReqNetTask formationStartReqNetTask = new FormationStartReqNetTask();
		formationStartReqNetTask.SetAutoRetry();
		formationStartReqNetTask.EventOnStop += (Task task) =>
		{
			if (!(task is FormationStartReqNetTask formationStartReqNetTask2))
			{
				Debug.LogError("recordTask == null");
			}
			else if (formationStartReqNetTask2.IsNetworkError)
			{
				Debug.LogError("FormationStartReqNetTask.IsNetworkError");
			}
			else if (formationStartReqNetTask2.Result != 0)
			{
				Debug.LogError("上阵阵容上传失败.ErrorCode: " + formationStartReqNetTask2.Result);
			}
		};
		formationStartReqNetTask.Start();
	}

	protected override void OnTick(float _1)
	{
		base.OnTick(_1);
		m_loader.OnTick(_1);
	}
}
