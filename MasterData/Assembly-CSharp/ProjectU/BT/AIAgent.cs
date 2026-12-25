using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.BT;

public class AIAgent : CastSkillAIAgent
{
	private List<BattleActorChar> m_skillSelectActors;

	private List<BattleGrid> m_targetZoneGrids;

	private BattleGrid m_targetGrid;

	private BattleGrid m_stayGrid;

	private BattleTeamType m_dependentTeam;

	private IAIAgent m_impl;

	public void _set_m_skillSelectActors(List<BattleActorChar> p1)
	{
		m_skillSelectActors = p1;
	}

	public List<BattleActorChar> _get_m_skillSelectActors()
	{
		return m_skillSelectActors;
	}

	public void _set_m_targetZoneGrids(List<BattleGrid> p1)
	{
		m_targetZoneGrids = p1;
	}

	public List<BattleGrid> _get_m_targetZoneGrids()
	{
		return m_targetZoneGrids;
	}

	public void _set_m_targetGrid(BattleGrid p1)
	{
		m_targetGrid = p1;
	}

	public BattleGrid _get_m_targetGrid()
	{
		return m_targetGrid;
	}

	public void _set_m_stayGrid(BattleGrid p1)
	{
		m_stayGrid = p1;
	}

	public BattleGrid _get_m_stayGrid()
	{
		return m_stayGrid;
	}

	public void _set_m_dependentTeam(BattleTeamType p1)
	{
		m_dependentTeam = p1;
	}

	public BattleTeamType _get_m_dependentTeam()
	{
		return m_dependentTeam;
	}

	public BattleActorChar FindNearestActor(List<BattleActorChar> p1)
	{
		return m_impl.FindNearestActor(p1);
	}

	public BattleGrid GetRandomBattleGridFromMaxCostBattleGrids()
	{
		return m_impl.GetRandomBattleGridFromMaxCostBattleGrids();
	}

	public void UpdateTargetActors()
	{
		m_impl.UpdateTargetActors();
	}

	public void UpdateTeamHatredActors()
	{
		m_impl.UpdateTeamHatredActors();
	}

	public BattleGrid Get3By3Grid()
	{
		return m_impl.Get3By3Grid();
	}

	public BattleGrid GetSafeGrid()
	{
		return m_impl.GetSafeGrid();
	}

	public int GetDependentHealthPercentByTeamMember()
	{
		return m_impl.GetDependentHealthPercentByTeamMember();
	}

	public BattleTeamType GetDependentBattleTeamTypeByTeamMember()
	{
		return m_impl.GetDependentBattleTeamTypeByTeamMember();
	}

	public BattleActorChar GetTeamMemberFollowActor()
	{
		return m_impl.GetTeamMemberFollowActor();
	}

	public List<BattleGrid> GetDestZoneGridsByTeamMember()
	{
		return m_impl.GetDestZoneGridsByTeamMember();
	}

	public BattleGrid GetCurrGrid()
	{
		return m_impl.GetCurrGrid();
	}

	public BattleActorChar GetRushActor()
	{
		return m_impl.GetRushActor();
	}

	public BattleGrid GetGuardGrid()
	{
		return m_impl.GetGuardGrid();
	}

	public List<BattleActorChar> GetTargetActors()
	{
		return m_impl.GetTargetActors();
	}

	public int GetEscapeHealthPercent()
	{
		return m_impl.GetEscapeHealthPercent();
	}

	public bool GetNextSkillByExtra(ref ActorSkillBase p1)
	{
		return m_impl.GetNextSkillByExtra(ref p1);
	}

	public bool GetNextSkillByAll(ref ActorSkillBase p1)
	{
		return m_impl.GetNextSkillByAll(ref p1);
	}

	public List<BattleActorChar> GetTeamHatredActors()
	{
		return m_impl.GetTeamHatredActors();
	}

	public int GetDependentBufIdByTeam()
	{
		return m_impl.GetDependentBufIdByTeam();
	}

	public BattleTeamType GetDependentBufBattleTeamTypeByTeam()
	{
		return m_impl.GetDependentBufBattleTeamTypeByTeam();
	}

	public BattleTeamType GetDependentBattleTeamTypeByTeam()
	{
		return m_impl.GetDependentBattleTeamTypeByTeam();
	}

	public BattleActorChar GetTeamFollowActor()
	{
		return m_impl.GetTeamFollowActor();
	}

	public List<BattleGrid> GetDestZoneGridsByTeam()
	{
		return m_impl.GetDestZoneGridsByTeam();
	}

	public int GetDependentHealthPercentByTeam()
	{
		return m_impl.GetDependentHealthPercentByTeam();
	}

	public List<BattleActorChar> GetTeamFirstAttackActors()
	{
		return m_impl.GetTeamFirstAttackActors();
	}

	public BattleActorChar GetDependentBufByTeamActor()
	{
		return m_impl.GetDependentBufByTeamActor();
	}

	public BattleActorChar GetNearestEnemyActor()
	{
		return m_impl.GetNearestEnemyActor();
	}

	public BattleActorChar GetNearestFriendlyActor()
	{
		return m_impl.GetNearestFriendlyActor();
	}

	public BattleActorChar GetNearestActorByTeam(BattleTeamType p1)
	{
		return m_impl.GetNearestActorByTeam(p1);
	}

	public void GenerateWaitCmd(BattleGrid p1)
	{
		m_impl.GenerateWaitCmd(p1);
	}

	public bool ExistsEnemyActor()
	{
		return m_impl.ExistsEnemyActor();
	}

	public bool ExistsTeammateActor()
	{
		return m_impl.ExistsTeammateActor();
	}

	public bool ExistsFriendlyActor()
	{
		return m_impl.ExistsFriendlyActor();
	}

	public bool IsFollowFirst()
	{
		return m_impl.IsFollowFirst();
	}

	public bool IsFreedomFireWhenFollow()
	{
		return m_impl.IsFreedomFireWhenFollow();
	}

	public bool IsAttackFirst()
	{
		return m_impl.IsAttackFirst();
	}

	public bool IsFreedomFireWhenRush()
	{
		return m_impl.IsFreedomFireWhenRush();
	}

	public bool IsEnterAlterRange()
	{
		return m_impl.IsEnterAlterRange();
	}

	public bool CanCastSkill(ActorSkillBase p1, BattleGrid p2, BattleActorChar p3, List<BattleActorChar> p4, ref List<SkillCastPreview> p5)
	{
		return m_impl.CanCastSkill(p1, p2, p3, p4, ref p5);
	}

	public bool IsMoveFirst()
	{
		return m_impl.IsMoveFirst();
	}

	public bool IsFreedomFireWhenMove()
	{
		return m_impl.IsFreedomFireWhenMove();
	}

	public bool HasSelectedActor()
	{
		return _get_m_selectActor() != null;
	}

	public bool HasDependentBufByTeam()
	{
		return m_impl.HasDependentBufByTeam();
	}

	public bool IsExtraMove()
	{
		return m_impl.IsExtraMove();
	}

	public bool IsFreedomFire()
	{
		return m_impl.IsFreedomFire();
	}

	public bool IsAttackInEscape()
	{
		return m_impl.IsAttackInEscape();
	}

	public BattleGrid Move2EnemyActor()
	{
		return m_impl.Move2EnemyActor();
	}

	public BattleGrid Move2MostFriendlyActor()
	{
		return m_impl.Move2MostFriendlyActor();
	}

	public BattleGrid Move2DestActor(BattleActorChar p1)
	{
		return m_impl.Move2DestActor(p1);
	}

	public BattleGrid Move2DestZone(List<BattleGrid> p1)
	{
		return m_impl.Move2DestZone(p1);
	}

	public BattleGrid Move2DestGrid(BattleGrid p1)
	{
		return m_impl.Move2DestGrid(p1);
	}

	public BattleGrid Move2TeammateActor()
	{
		return m_impl.Move2TeammateActor();
	}

	public BattleGrid Move2FriendlyActor()
	{
		return m_impl.Move2FriendlyActor();
	}

	public bool HasAttackActorInTeamNormalAttackRange()
	{
		return m_impl.HasAttackActorInTeamNormalAttackRange();
	}

	public AIAgent(string p1, IAIAgent p2)
		: base(p1, p2)
	{
		m_impl = p2;
	}

	public override void ResetState()
	{
		base.ResetState();
		_set_m_skillSelectActors(null);
		_set_m_targetZoneGrids(null);
		_set_m_targetGrid(null);
		_set_m_stayGrid(null);
		_set_m_dependentTeam(BattleTeamType.Invalid);
	}
}
