using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class MainBattleState : ProcessHandlerState
{
	public enum ETurnBlockType
	{
		Guide
	}

	private readonly List<int> m_teamActiveBlockTypeList = new List<int>();

	private bool m_isShowConditionNeedWait4ViewProcessEnd;

	private bool m_needShowCondition;

	private BattleRecord m_record;

	protected override bool needShowLoadViewOnExit => BattleHelper._0024PUb(m_battleInstance._0024gdd(), m_record);

	public override EBattleStateType battleStateType => EBattleStateType.MainBattleScene;

	public bool isBlockedByTeamActive => m_teamActiveBlockTypeList.Count > 0;

	protected override BattleStateLoader CreateLoader()
	{
		return new MainBattleLoader();
	}

	protected override void OnSetListener()
	{
		base.OnSetListener();
		m_listener.RegisterListener<BattleCamp, bool>(EBattleEventID.BattleCampActionStarting, OnBattleCampActionStarting);
		m_listener.RegisterListener<bool>(EBattleEventID.BattleTurnStarting, OnBattleTurnStarting);
		m_listener.RegisterListener<bool>(EBattleEventID.BattleTurnEnding, OnBattleTurnEnding);
		m_listener.RegisterListener<BattleRecord, bool>(EBattleEventID.BattleEnding, OnBattleEnding);
		m_listener.RegisterListener<List<ActionProcess>>(EBattleEventID.ActorAction, OnActorAction);
		m_listener.RegisterListener(EBattleEventID.BattleRebuildEnd, OnBattleRebuildEnd);
		m_listener.RegisterListener(EBattleEventID.BattleRebuildBegin, OnBattleRebuildBegin);
		m_listener.RegisterListener(EBattleEventID.BattleRebuildFail, OnBattleRebuildFail);
		m_listener.RegisterListener<int, int>(EBattleEventID.BattleCtxParamChange, OnBattleCtxParamChange);
		m_listener.RegisterListener<int, SkillTypeEnum, int, int, int>(EBattleEventID.BattleActorSwapSkill, OnActorSwapSkill);
		m_listener.RegisterListener<ControllerId>(EBattleEventID.StartTeamVote, EventOnStartTeamQuitVote);
		m_listener.RegisterListener<ControllerId, TeamVoteStatus>(EBattleEventID.JoinTeamVote, EventOnJoinTeamQuitVote);
		m_listener.RegisterListener<bool, TeamQuitVoteInfo>(EBattleEventID.NotifyTeamVoteResult, EventOnNotifyTeamQuitVoteResult);
	}

	protected override void OnInit()
	{
		base.OnInit();
		Singleton<EventManager>.Instance._0024QNb<ETurnBlockType>(EventID.Battle_StartWaitAfterTeamActive, OnStartWaitAfterTeamActive);
		Singleton<EventManager>.Instance._0024QNb<ETurnBlockType>(EventID.Battle_EndWaitAfterTeamActive, OnEndWaitAfterTeamActive);
	}

	protected override void OnUninit()
	{
		base.OnUninit();
		Singleton<EventManager>.Instance._0024tNb<ETurnBlockType>(EventID.Battle_StartWaitAfterTeamActive, OnStartWaitAfterTeamActive);
		Singleton<EventManager>.Instance._0024tNb<ETurnBlockType>(EventID.Battle_EndWaitAfterTeamActive, OnEndWaitAfterTeamActive);
	}

	private void OnStartWaitAfterTeamActive(ETurnBlockType _1)
	{
		if (!m_teamActiveBlockTypeList.Contains((int)_1))
		{
			m_teamActiveBlockTypeList.Add((int)_1);
		}
	}

	private void OnEndWaitAfterTeamActive(ETurnBlockType _1)
	{
		if (m_teamActiveBlockTypeList.Contains((int)_1))
		{
			m_teamActiveBlockTypeList.Remove((int)_1);
		}
	}

	private void OnActorAction(List<ActionProcess> _1)
	{
		HandleProcessList(_1);
	}

	private void OnBattleCampActionStarting(BattleCamp _1, bool _1)
	{
	}

	public void TryShowConditionView(Action _1 = null)
	{
		if (!m_needShowCondition || Singleton<BattleManager>.Instance.isSkipBattle)
		{
			if (m_isShowConditionNeedWait4ViewProcessEnd)
			{
				m_battleInstance._0024eWA(BattleViewProcessType.Starting);
			}
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		m_needShowCondition = false;
		Singleton<EventManager>.Instance._0024VNb<Action>(EventID.BattleMessage_ShowBattleCondition, () =>
		{
			if (m_isShowConditionNeedWait4ViewProcessEnd)
			{
				m_battleInstance._0024eWA(BattleViewProcessType.Starting);
			}
			if (_1 != null)
			{
				_1();
			}
		});
	}

	protected override void OnEnter(object[] _1)
	{
		base.OnEnter(_1);
		m_isShowConditionNeedWait4ViewProcessEnd = (bool)_1[1];
		m_needShowCondition = !BattleStaticVar.isSkippingBattlePerformance;
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
	}

	protected override void OnPostEnter(object[] _1)
	{
		base.OnPostEnter(_1);
		Singleton<EventManager>.Instance._0024vNb(EventID.BattleMessage_MainBattleStart);
	}

	protected override void OnExit(object[] _1)
	{
		if (_1 != null && _1.Length != 0)
		{
			m_record = _1[0] as BattleRecord;
		}
		base.OnExit(_1);
	}

	private void OnBattleRebuildEnd()
	{
		AddEndClip(ReplayStateProcessClip.Create(_1: false));
	}

	private void OnBattleTurnStarting(bool _1)
	{
		BattleStaticVar.isPlayerTurnEnd = false;
		Singleton<EventManager>.Instance._0024vNb(EventID.BattleMessage_BattleTurnStarting);
		SendEndProcessEnd(BattleViewProcessType.BattleTurnStarting, _1);
	}

	private void OnBattleTurnEnding(bool _1)
	{
		SendEndProcessEnd(BattleViewProcessType.BattleTurnEnding, _1);
	}

	private void OnBattleEnding(BattleRecord _1, bool _1)
	{
		SendEndProcessEnd(BattleViewProcessType.BattleEnding, _1);
	}

	private void OnBattleRebuildBegin()
	{
	}

	private void OnBattleRebuildFail()
	{
	}

	private void OnBattleCtxParamChange(int _1, int _1)
	{
	}

	private void SendEndProcessEnd(BattleViewProcessType _1, bool _1)
	{
		if (_1)
		{
			m_battleInstance._0024eWA(_1);
		}
	}

	private void OnActorSwapSkill(int _1, SkillTypeEnum _1, int _1, int _1, int _1)
	{
		Singleton<EventManager>.Instance._0024xNb(EventID.CombatFlow_OnActorSwapSkill, _1, _1, _1, _1);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(_1);
		if (actor == null || actor.NormalSkillId == _1 || (actor != null && actor.BattleActor._0024MFC()))
		{
			return;
		}
		if (actor.NormalSkill != null)
		{
			int normalSkillId = actor.NormalSkillId;
			if (normalSkillId == _1 || normalSkillId == _1)
			{
				return;
			}
		}
		bool flag = false;
		int num = -1;
		int num2 = -1;
		switch (_1)
		{
		case SkillTypeEnum.PassiveSkill:
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			if (configDataPassiveSkillInfo != null)
			{
				num = configDataPassiveSkillInfo.GetAngerPoint();
			}
			ActorPassiveSkill actorPassiveSkill = actor.BattleActor._0024vHC(_1);
			if (actorPassiveSkill != null)
			{
				flag = actorPassiveSkill._0024BSC();
				num2 = actorPassiveSkill._0024vcA();
			}
			break;
		}
		case SkillTypeEnum.PositiveSkill:
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo != null)
			{
				num = configDataSkillInfo.GetAngerPoint();
			}
			ActorSkillBase actorSkillBase = actor.BattleActor._0024thC(_1);
			if (actorSkillBase != null)
			{
				flag = actorSkillBase._0024BSC();
				num2 = actorSkillBase._0024VGA();
			}
			break;
		}
		}
		if (flag)
		{
			if (num2 != -1 && num != -1 && num2 > num)
			{
				AddEndClip(ActorAngerSkillPointChangeProcessClip.Create(_1, _1, _1));
			}
		}
		else
		{
			AddEndClip(ActorHeadAnnounceProcessClip.Create(_1, _1, _1, _1, _1: false, _1));
		}
	}

	public void EventOnStartTeamQuitVote(ControllerId _1)
	{
		Singleton<EventManager>.Instance._0024VNb(EventID.BattleMessage_OnStartTeamQuitVote, _1);
	}

	public void EventOnJoinTeamQuitVote(ControllerId _1, TeamVoteStatus _1)
	{
		Singleton<EventManager>.Instance._0024wNb(EventID.BattleMessage_OnJoinTeamQuitVote, _1, _1);
	}

	public void EventOnNotifyTeamQuitVoteResult(bool _1, TeamQuitVoteInfo _1)
	{
		Singleton<EventManager>.Instance._0024wNb(EventID.BattleMessage_OnNotifyTeamQuitVoteResult, _1, _1);
	}

	protected override void OnLoadingViewCloseEnd()
	{
		TryShowConditionView();
	}
}
