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

	protected override void OnPostExit(object[] p1)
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
		if (battleSceneConfig != null && battleSceneConfig._0024dvb() && UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask { State: Task.TaskState.Running } loadingUITask && loadingUITask.IsLayerInStack())
		{
			Debug.LogError($"loadUI is open when formation start, battleId = {battleSceneConfig.ID.ToString()}");
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.BeforeBattlePrepareEnd);
		if (!IsStateMachinePaused)
		{
			OnTick(0.3f);
		}
	}

	private void OnTeamFormationSetupStart(BattleTeamPlayer p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.Formation_OnTeamFormationStart, p1);
	}

	private void OnTeamFormationSetupTimeOut(ControllerId p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.Formation_OnTeamFormationTimeOut, p1);
	}

	private void OnTeamFormationSetupEnd(BattleTeamPlayer p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.Formation_OnTeamFormationEnd, p1);
	}

	private void OnBattleTeamCancelFormationConfirm(BattleTeamPlayer p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.Formation_OnTeamCancelFormationConfirm, p1);
	}

	private void OnFormationSetupEnd()
	{
		Singleton<EventManager>.Instance._0024bOb(EventID.Formation_OnFormationSetupEnd);
	}

	private void OnActorFormationAdd(BattleActorBase p1, Grid2D p2)
	{
		if (!IsIgnore(p1))
		{
			BattleActorInfo p3 = UpdateBattleActorInfo(p1);
			Singleton<EventManager>.Instance._0024BOb(EventID.Formation_SceneActorAdd, p3);
		}
	}

	private void OnActorFormationRemove(BattleActorBase p1)
	{
		if (!IsIgnore(p1))
		{
			Singleton<EventManager>.Instance._0024BOb(EventID.Formation_SceneActorRemove, p1._0024wgC());
		}
	}

	private void OnActorFormationMove(BattleActorBase p1, Grid2D p2)
	{
		if (!IsIgnore(p1))
		{
			BattleActorInfo p3 = UpdateBattleActorInfo(p1);
			Singleton<EventManager>.Instance._0024cOb(EventID.Formation_SceneActorMove, p3, p2);
		}
	}

	private void OnActorFormationExchangePos(BattleActorBase p1, BattleActorBase p2, Grid2D p3, Grid2D p4)
	{
		if (!IsIgnore(p1))
		{
			BattleActorInfo p5 = UpdateBattleActorInfo(p1);
			BattleActorInfo p6 = UpdateBattleActorInfo(p2);
			Singleton<EventManager>.Instance._0024dOb(EventID.Formation_SceneActorExchangePos, p5, p6, p3, p4);
		}
	}

	private bool IsIgnore(BattleActorBase p1)
	{
		if (BattleStaticVar.isOnlineBattle && BattleHelper._0024uvb())
		{
			if (!(p1 is BattleActorChar battleActorChar))
			{
				return true;
			}
			if (battleActorChar._0024sKC() != BattleStaticVar.hostTeamControllerId)
			{
				return true;
			}
		}
		return false;
	}

	private void OnActorSkillChange(int p1, SkillTypeEnum p2, int p3, bool p4)
	{
		Singleton<EventManager>.Instance._0024dOb(EventID.Formation_OnActorSkillChange, p1, p2, p3, p4);
		Singleton<EventManager>.Instance._0024dOb(EventID.Formation_UpdateActorSkill, p1, p2, p3, p4);
	}

	private void BattleSetAssist(ControllerId p1, int p2)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.Formation_OnBattleAssistChange, p1, p2);
	}

	private void OnFaBaoActorFormationSetup(BattleActorFaBao p1)
	{
		BattleActorInfo p2 = UpdateBattleActorInfo(p1);
		Singleton<EventManager>.Instance._0024BOb(EventID.Formation_FaBaoActorAdd, p2);
	}

	private void OnFaBaoActorFormationRemove(BattleActorFaBao p1)
	{
		BattleActorInfo p2 = UpdateBattleActorInfo(p1);
		Singleton<EventManager>.Instance._0024BOb(EventID.Formation_FaBaoActorRemove, p2);
	}

	private void OnReinforceActorFormationSetup(ControllerId p1, int p2, int p3, int p4)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.Formation_ReinforceActorChange, p1, EBattleEventID.ReInforceActorFormationSetup);
	}

	private void OnReinforceActorFormationRemove(ControllerId p1, int p2, int p3, int p4)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.Formation_ReinforceActorChange, p1, EBattleEventID.ReInforceActorFormationRemove);
	}

	private void OnReinforceActorFormationMove(ControllerId p1, int p2, int p3, int p4, int p5)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.Formation_ReinforceActorChange, p1, EBattleEventID.ReInforceActorFormationMove);
	}

	private BattleActorInfo UpdateBattleActorInfo(BattleActorBase p1)
	{
		if (!(p1 is BattleActorChar p2))
		{
			Debug.LogError("Convert BattleActorBase to BattleActorChar Fail");
			return null;
		}
		return BattleActorInfoManager.Instance.UpdateBattleActorInfo(p2);
	}

	private void SendMsgFormationStart()
	{
		if (BattleLocalManager.Instance.IsReplaying || BattleStaticVar.isReviewBattle() || BattleCardGameHelper.IsCardGame())
		{
			return;
		}
		FormationStartReqNetTask formationStartReqNetTask = new FormationStartReqNetTask();
		formationStartReqNetTask.SetAutoRetry();
		formationStartReqNetTask.EventOnStop += (Task p1) =>
		{
			if (!(p1 is FormationStartReqNetTask formationStartReqNetTask2))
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

	protected override void OnTick(float p1)
	{
		base.OnTick(p1);
		m_loader.OnTick(p1);
	}
}
