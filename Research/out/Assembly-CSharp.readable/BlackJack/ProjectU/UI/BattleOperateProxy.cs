using System.Collections.Generic;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class BattleOperateProxy : IBattleOperateProxy
{
	private readonly IClientGameSession m_clientGameSession;

	public BattleOperateProxy(IClientGameSession p1)
	{
		m_clientGameSession = p1;
	}

	public bool SetPlayerActorInFormation(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4)
	{
		RawBattleCommandSetPlayerActorInFormation p5 = new RawBattleCommandSetPlayerActorInFormation(p1, p2, p3);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}

	public bool SetBattleAssist(ControllerId p1, int p2, out int p3)
	{
		RawBattleCommandSetBattleAssist p4 = new RawBattleCommandSetBattleAssist(p1, p2);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p4).Start();
		p3 = 0;
		return true;
	}

	public bool MovePlayerActorInFormation(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		RawBattleCommandMovePlayerActorInFormation p5 = new RawBattleCommandMovePlayerActorInFormation(p1, p2, p3);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}

	public bool RemovePlayerActorInFormation(ControllerId p1, int p2, out int p3)
	{
		RawBattleCommandRemovePlayerActorInFormation p4 = new RawBattleCommandRemovePlayerActorInFormation(p1, p2);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p4).Start();
		p3 = 0;
		return true;
	}

	public bool FormationConfirm(ControllerId p1, out int p2)
	{
		RawBattleCommandFormationConfirm p3 = new RawBattleCommandFormationConfirm(p1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p3).Start();
		p2 = 0;
		return true;
	}

	public bool CancelFormationConfirm(ControllerId p1, out int p2)
	{
		RawBattleCommandCancelFormationConfirm p3 = new RawBattleCommandCancelFormationConfirm(p1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p3).Start();
		p2 = 0;
		return true;
	}

	public bool ManualActionCtxMakeSetTrusteeship(ControllerId p1, bool p2, out int p3)
	{
		RawBattleCommandSetTrusteeship p4 = new RawBattleCommandSetTrusteeship(p1, p2);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p4).Start();
		p3 = 0;
		return true;
	}

	public bool ManualActionCtxMakeCastSkill(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, Grid2D p6, out int p7)
	{
		int p8 = m_clientGameSession._0024eJd()._0024Jad();
		RawBattleCommandActorCastSkill p9 = new RawBattleCommandActorCastSkill(p1, p8, p2, p3, p4, p5, p6, 0u);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p9).Start();
		p7 = 0;
		return true;
	}

	public bool ManualActionCtxMakeWait(ControllerId p1, int p2, Grid2D p3, out int p4, uint p5 = 0u)
	{
		int p6 = m_clientGameSession._0024eJd()._0024Jad();
		RawBattleCommandActorWait p7 = new RawBattleCommandActorWait(p1, p6, p2, p3, p5);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p7).Start();
		p4 = 0;
		return true;
	}

	public bool ManualActionCtxSelectSkill(ControllerId p1, int p2, int p3, out int p4)
	{
		RawBattleCommandActorSelectSkill p5 = new RawBattleCommandActorSelectSkill(p1, p2, SkillTypeEnum.PositiveSkill, p3, p5: true);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}

	public bool ManualActionCtxUnSelectSkill(ControllerId p1, int p2, int p3, out int p4)
	{
		RawBattleCommandActorSelectSkill p5 = new RawBattleCommandActorSelectSkill(p1, p2, SkillTypeEnum.PositiveSkill, p3, p5: false);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}

	public bool ManualActionCtxSelectPassiveSkill(ControllerId p1, int p2, int p3, out int p4)
	{
		RawBattleCommandActorSelectSkill p5 = new RawBattleCommandActorSelectSkill(p1, p2, SkillTypeEnum.PassiveSkill, p3, p5: true);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}

	public bool ManualActionCtxUnSelectPassiveSkill(ControllerId p1, int p2, int p3, out int p4)
	{
		RawBattleCommandActorSelectSkill p5 = new RawBattleCommandActorSelectSkill(p1, p2, SkillTypeEnum.PassiveSkill, p3, p5: false);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}

	public bool GiveUp(ControllerId p1, out int p2)
	{
		RawBattleCommandGiveUp p3 = new RawBattleCommandGiveUp(p1, GiveUpType.GiveUp);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p3).Start();
		p2 = 0;
		return true;
	}

	public bool StartTeamQuitVote(ControllerId p1, out int p2)
	{
		RawBattleCommandStartTeamQuitVote p3 = new RawBattleCommandStartTeamQuitVote(p1);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p3).Start();
		p2 = 0;
		return true;
	}

	public bool JoinTeamQuitVote(ControllerId p1, TeamVoteStatus p2, out int p3)
	{
		RawBattleCommandJoinTeamQuitVote p4 = new RawBattleCommandJoinTeamQuitVote(p1, p2);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p4).Start();
		p3 = 0;
		return true;
	}

	public bool ManualActionCtxBanPick(ControllerId p1, int p2, List<int> p3, out int p4)
	{
		RawBattleCommandBanPick p5 = new RawBattleCommandBanPick(p1, p2, p3, 0u);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}

	public bool SetFirstAction(ControllerId p1, bool p2, out int p3)
	{
		RawBattleCommandSetFirstAction p4 = new RawBattleCommandSetFirstAction(p1, p2);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p4).Start();
		p3 = 0;
		return true;
	}

	public bool UpdatePrepareTeam(ControllerId p1, List<int> p2, out int p3)
	{
		RawBattleCommandUpdatePrepareTeam p4 = new RawBattleCommandUpdatePrepareTeam(p1, p2);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p4).Start();
		p3 = 0;
		return true;
	}

	public bool ManualActionCtxExchangeHandCard(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		RawBattleCommandCardExchangeHandCard rawBattleCommandCardExchangeHandCard = new RawBattleCommandCardExchangeHandCard(p1, p2);
		rawBattleCommandCardExchangeHandCard.ExecuteTime = p3;
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), rawBattleCommandCardExchangeHandCard).Start();
		p4 = 0;
		return true;
	}

	public bool ManualActionCtxMakePlayCard(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6)
	{
		int p7 = m_clientGameSession._0024eJd()._0024Jad();
		RawBattleCommandCardPlayCard p8 = new RawBattleCommandCardPlayCard(p1, p7, p4, p5, p2, p3);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p8).Start();
		p6 = 0;
		return true;
	}

	public bool ManualActionCtxMakeEndTurn(ControllerId p1, int p2, out int p3)
	{
		int p4 = m_clientGameSession._0024eJd()._0024Jad();
		RawBattleCommandCardEndTurn p5 = new RawBattleCommandCardEndTurn(p1, p4, p2, 0);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p3 = 0;
		return true;
	}

	public bool ManualActionCtxMakeCastMonsterRefinerSpell(ControllerId p1, Grid2D p2, Grid2D p3, int p4, out int p5)
	{
		int p6 = m_clientGameSession._0024eJd()._0024Jad();
		RawBattleCommandCardCastMonsterRefinerSpell p7 = new RawBattleCommandCardCastMonsterRefinerSpell(p1, p6, p2, p3, p4);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p7).Start();
		p5 = 0;
		return true;
	}

	public bool ManualActionCtxMakeGMCmd(ControllerId p1, string p2, out int p3)
	{
		int p4 = m_clientGameSession._0024eJd()._0024Jad();
		RawBattleCommandGMCmd p5 = new RawBattleCommandGMCmd(p1, p4, p2);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p3 = 0;
		return true;
	}

	public bool SetReInforceActorInFormation(ControllerId p1, int p2, int p3, int p4, int p5, out int p6)
	{
		RawBattleCommandSetReInforceActorInFormation p7 = new RawBattleCommandSetReInforceActorInFormation(p1, p2, p3, p4, p5);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p7).Start();
		p6 = 0;
		return true;
	}

	public bool RemoveReInforceActorInFormation(ControllerId p1, int p2, int p3, out int p4)
	{
		RawBattleCommandRemoveReInforceActorInFormation p5 = new RawBattleCommandRemoveReInforceActorInFormation(p1, p2, p3);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}

	public bool MoveReInforceActorInFormation(ControllerId p1, int p2, int p3, out int p4)
	{
		RawBattleCommandMoveReInforceActorInFormation p5 = new RawBattleCommandMoveReInforceActorInFormation(p1, p2, p3);
		new BattleCommandCommitReqNetTask(m_clientGameSession._0024dJd(), p5).Start();
		p4 = 0;
		return true;
	}
}
