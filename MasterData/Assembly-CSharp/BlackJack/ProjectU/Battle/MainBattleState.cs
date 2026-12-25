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

	protected override bool needShowLoadViewOnExit => BattleHelper._0024xvb(m_battleInstance._0024ied(), m_record);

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
		Singleton<EventManager>.Instance._0024Wob<ETurnBlockType>(EventID.Battle_StartWaitAfterTeamActive, OnStartWaitAfterTeamActive);
		Singleton<EventManager>.Instance._0024Wob<ETurnBlockType>(EventID.Battle_EndWaitAfterTeamActive, OnEndWaitAfterTeamActive);
	}

	protected override void OnUninit()
	{
		base.OnUninit();
		Singleton<EventManager>.Instance._0024zob<ETurnBlockType>(EventID.Battle_StartWaitAfterTeamActive, OnStartWaitAfterTeamActive);
		Singleton<EventManager>.Instance._0024zob<ETurnBlockType>(EventID.Battle_EndWaitAfterTeamActive, OnEndWaitAfterTeamActive);
	}

	private void OnStartWaitAfterTeamActive(ETurnBlockType p1)
	{
		if (!m_teamActiveBlockTypeList.Contains((int)p1))
		{
			m_teamActiveBlockTypeList.Add((int)p1);
		}
	}

	private void OnEndWaitAfterTeamActive(ETurnBlockType p1)
	{
		if (m_teamActiveBlockTypeList.Contains((int)p1))
		{
			m_teamActiveBlockTypeList.Remove((int)p1);
		}
	}

	private void OnActorAction(List<ActionProcess> p1)
	{
		HandleProcessList(p1);
	}

	private void OnBattleCampActionStarting(BattleCamp p1, bool p2)
	{
	}

	public void TryShowConditionView(Action p1 = null)
	{
		if (!m_needShowCondition || Singleton<BattleManager>.Instance.isSkipBattle)
		{
			if (m_isShowConditionNeedWait4ViewProcessEnd)
			{
				m_battleInstance._0024yWA(BattleViewProcessType.Starting);
			}
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		m_needShowCondition = false;
		Singleton<EventManager>.Instance._0024BOb<Action>(EventID.BattleMessage_ShowBattleCondition, () =>
		{
			if (m_isShowConditionNeedWait4ViewProcessEnd)
			{
				m_battleInstance._0024yWA(BattleViewProcessType.Starting);
			}
			if (p1 != null)
			{
				p1();
			}
		});
	}

	protected override void OnEnter(object[] p1)
	{
		base.OnEnter(p1);
		m_isShowConditionNeedWait4ViewProcessEnd = (bool)p1[1];
		m_needShowCondition = !BattleStaticVar.isSkippingBattlePerformance;
		if (!BattleLocalManager.Instance.IsReplaying && !BattleStaticVar.isOnlineBattle)
		{
			BattleLocalManager.Instance.Save2Local();
		}
	}

	protected override void OnPostEnter(object[] p1)
	{
		base.OnPostEnter(p1);
		Singleton<EventManager>.Instance._0024bOb(EventID.BattleMessage_MainBattleStart);
	}

	protected override void OnExit(object[] p1)
	{
		if (p1 != null && p1.Length != 0)
		{
			m_record = p1[0] as BattleRecord;
		}
		base.OnExit(p1);
	}

	private void OnBattleRebuildEnd()
	{
		AddEndClip(ReplayStateProcessClip.Create(p1: false));
	}

	private void OnBattleTurnStarting(bool p1)
	{
		BattleStaticVar.isPlayerTurnEnd = false;
		Singleton<EventManager>.Instance._0024bOb(EventID.BattleMessage_BattleTurnStarting);
		SendEndProcessEnd(BattleViewProcessType.BattleTurnStarting, p1);
	}

	private void OnBattleTurnEnding(bool p1)
	{
		SendEndProcessEnd(BattleViewProcessType.BattleTurnEnding, p1);
	}

	private void OnBattleEnding(BattleRecord p1, bool p2)
	{
		SendEndProcessEnd(BattleViewProcessType.BattleEnding, p2);
	}

	private void OnBattleRebuildBegin()
	{
	}

	private void OnBattleRebuildFail()
	{
	}

	private void OnBattleCtxParamChange(int p1, int p2)
	{
	}

	private void SendEndProcessEnd(BattleViewProcessType p1, bool p2)
	{
		if (p2)
		{
			m_battleInstance._0024yWA(p1);
		}
	}

	private void OnActorSwapSkill(int p1, SkillTypeEnum p2, int p3, int p4, int p5)
	{
		Singleton<EventManager>.Instance._0024dOb(EventID.CombatFlow_OnActorSwapSkill, p1, p2, p3, p4);
		BattleActorInfo actor = BattleActorInfoManager.Instance.GetActor(p1);
		if (actor == null || actor.NormalSkillId == p4 || (actor != null && actor.BattleActor._0024iGC()))
		{
			return;
		}
		if (actor.NormalSkill != null)
		{
			int normalSkillId = actor.NormalSkillId;
			if (normalSkillId == p3 || normalSkillId == p4)
			{
				return;
			}
		}
		bool flag = false;
		int num = -1;
		int num2 = -1;
		switch (p2)
		{
		case SkillTypeEnum.PassiveSkill:
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p3);
			if (configDataPassiveSkillInfo != null)
			{
				num = configDataPassiveSkillInfo.GetAngerPoint();
			}
			ActorPassiveSkill actorPassiveSkill = actor.BattleActor._0024rIC(p4);
			if (actorPassiveSkill != null)
			{
				flag = actorPassiveSkill._0024aTC();
				num2 = actorPassiveSkill._0024aCA();
			}
			break;
		}
		case SkillTypeEnum.PositiveSkill:
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3);
			if (configDataSkillInfo != null)
			{
				num = configDataSkillInfo.GetAngerPoint();
			}
			ActorSkillBase actorSkillBase = actor.BattleActor._0024piC(p4);
			if (actorSkillBase != null)
			{
				flag = actorSkillBase._0024aTC();
				num2 = actorSkillBase._0024khA();
			}
			break;
		}
		}
		if (flag)
		{
			if (num2 != -1 && num != -1 && num2 > num)
			{
				AddEndClip(ActorAngerSkillPointChangeProcessClip.Create(p1, p3, p2));
			}
		}
		else
		{
			AddEndClip(ActorHeadAnnounceProcessClip.Create(p1, p3, p4, p5, p5: false, p2));
		}
	}

	public void EventOnStartTeamQuitVote(ControllerId p1)
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.BattleMessage_OnStartTeamQuitVote, p1);
	}

	public void EventOnJoinTeamQuitVote(ControllerId p1, TeamVoteStatus p2)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.BattleMessage_OnJoinTeamQuitVote, p1, p2);
	}

	public void EventOnNotifyTeamQuitVoteResult(bool p1, TeamQuitVoteInfo p2)
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.BattleMessage_OnNotifyTeamQuitVoteResult, p1, p2);
	}

	protected override void OnLoadingViewCloseEnd()
	{
		TryShowConditionView();
	}
}
