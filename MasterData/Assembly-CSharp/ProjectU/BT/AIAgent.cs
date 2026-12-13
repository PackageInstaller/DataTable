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

	public void _set_m_skillSelectActors(List<BattleActorChar> _1)
	{
		m_skillSelectActors = _1;
	}

	public List<BattleActorChar> _get_m_skillSelectActors()
	{
		return m_skillSelectActors;
	}

	public void _set_m_targetZoneGrids(List<BattleGrid> _1)
	{
		m_targetZoneGrids = _1;
	}

	public List<BattleGrid> _get_m_targetZoneGrids()
	{
		return m_targetZoneGrids;
	}

	public void _set_m_targetGrid(BattleGrid _1)
	{
		m_targetGrid = _1;
	}

	public BattleGrid _get_m_targetGrid()
	{
		return m_targetGrid;
	}

	public void _set_m_stayGrid(BattleGrid _1)
	{
		m_stayGrid = _1;
	}

	public BattleGrid _get_m_stayGrid()
	{
		return m_stayGrid;
	}

	public void _set_m_dependentTeam(BattleTeamType _1)
	{
		m_dependentTeam = _1;
	}

	public BattleTeamType _get_m_dependentTeam()
	{
		return m_dependentTeam;
	}

	public BattleActorChar FindNearestActor(List<BattleActorChar> _1)
	{
		return m_impl._0024pUc(_1);
	}

	public BattleGrid GetRandomBattleGridFromMaxCostBattleGrids()
	{
		return m_impl._0024OUc();
	}

	public void UpdateTargetActors()
	{
		m_impl._0024qUc();
	}

	public void UpdateTeamHatredActors()
	{
		m_impl._0024PUc();
	}

	public BattleGrid Get3By3Grid()
	{
		return m_impl._0024pvc();
	}

	public BattleGrid GetSafeGrid()
	{
		return m_impl._0024QUc();
	}

	public int GetDependentHealthPercentByTeamMember()
	{
		return m_impl._0024rUc();
	}

	public BattleTeamType GetDependentBattleTeamTypeByTeamMember()
	{
		return m_impl._0024RUc();
	}

	public BattleActorChar GetTeamMemberFollowActor()
	{
		return m_impl._0024Bvc();
	}

	public List<BattleGrid> GetDestZoneGridsByTeamMember()
	{
		return m_impl._0024Ivc();
	}

	public BattleGrid GetCurrGrid()
	{
		return m_impl._0024ZUc();
	}

	public BattleActorChar GetRushActor()
	{
		return m_impl._0024avc();
	}

	public BattleGrid GetGuardGrid()
	{
		return m_impl._0024xUc();
	}

	public List<BattleActorChar> GetTargetActors()
	{
		return m_impl._0024TUc();
	}

	public int GetEscapeHealthPercent()
	{
		return m_impl._0024XUc();
	}

	public bool GetNextSkillByExtra(ref ActorSkillBase _1)
	{
		return m_impl._0024SUc(ref _1);
	}

	public bool GetNextSkillByAll(ref ActorSkillBase _1)
	{
		return m_impl._0024sUc(ref _1);
	}

	public List<BattleActorChar> GetTeamHatredActors()
	{
		return m_impl._0024tUc();
	}

	public int GetDependentBufIdByTeam()
	{
		return m_impl._0024vUc();
	}

	public BattleTeamType GetDependentBufBattleTeamTypeByTeam()
	{
		return m_impl._0024UUc();
	}

	public BattleTeamType GetDependentBattleTeamTypeByTeam()
	{
		return m_impl._0024uUc();
	}

	public BattleActorChar GetTeamFollowActor()
	{
		return m_impl._0024Jvc();
	}

	public List<BattleGrid> GetDestZoneGridsByTeam()
	{
		return m_impl._0024kvc();
	}

	public int GetDependentHealthPercentByTeam()
	{
		return m_impl._0024Kvc();
	}

	public List<BattleActorChar> GetTeamFirstAttackActors()
	{
		return m_impl._0024lvc();
	}

	public BattleActorChar GetDependentBufByTeamActor()
	{
		return m_impl._0024wUc();
	}

	public BattleActorChar GetNearestEnemyActor()
	{
		return m_impl._0024Lvc();
	}

	public BattleActorChar GetNearestFriendlyActor()
	{
		return m_impl._0024mvc();
	}

	public BattleActorChar GetNearestActorByTeam(BattleTeamType _1)
	{
		return m_impl._0024Mvc(_1);
	}

	public void GenerateWaitCmd(BattleGrid _1)
	{
		m_impl._0024zUc(_1);
	}

	public bool ExistsEnemyActor()
	{
		return m_impl._0024nvc();
	}

	public bool ExistsTeammateActor()
	{
		return m_impl._0024Nvc();
	}

	public bool ExistsFriendlyActor()
	{
		return m_impl._0024ovc();
	}

	public bool IsFollowFirst()
	{
		return m_impl._0024cvc();
	}

	public bool IsFreedomFireWhenFollow()
	{
		return m_impl._0024dvc();
	}

	public bool IsAttackFirst()
	{
		return m_impl._0024Cvc();
	}

	public bool IsFreedomFireWhenRush()
	{
		return m_impl._0024Avc();
	}

	public bool IsEnterAlterRange()
	{
		return m_impl._0024bvc();
	}

	public bool CanCastSkill(ActorSkillBase _1, BattleGrid _1, BattleActorChar _1, List<BattleActorChar> _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024jvc(_1, _1, _1, _1, ref _1);
	}

	public bool IsMoveFirst()
	{
		return m_impl._0024Dvc();
	}

	public bool IsFreedomFireWhenMove()
	{
		return m_impl._0024evc();
	}

	public bool HasSelectedActor()
	{
		return _get_m_selectActor() != null;
	}

	public bool HasDependentBufByTeam()
	{
		return m_impl._0024VUc();
	}

	public bool IsExtraMove()
	{
		return m_impl._0024yUc();
	}

	public bool IsFreedomFire()
	{
		return m_impl._0024Evc();
	}

	public bool IsAttackInEscape()
	{
		return m_impl._0024YUc();
	}

	public BattleGrid Move2EnemyActor()
	{
		return m_impl._0024Gvc();
	}

	public BattleGrid Move2MostFriendlyActor()
	{
		return m_impl._0024Hvc();
	}

	public BattleGrid Move2DestActor(BattleActorChar _1)
	{
		return m_impl._0024ivc(_1);
	}

	public BattleGrid Move2DestZone(List<BattleGrid> _1)
	{
		return m_impl._0024hvc(_1);
	}

	public BattleGrid Move2DestGrid(BattleGrid _1)
	{
		return m_impl._0024fvc(_1);
	}

	public BattleGrid Move2TeammateActor()
	{
		return m_impl._0024Fvc();
	}

	public BattleGrid Move2FriendlyActor()
	{
		return m_impl._0024gvc();
	}

	public bool HasAttackActorInTeamNormalAttackRange()
	{
		return m_impl._0024Ovc();
	}

	public AIAgent(string _1, IAIAgent _1)
		: base(_1, _1)
	{
		m_impl = _1;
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
