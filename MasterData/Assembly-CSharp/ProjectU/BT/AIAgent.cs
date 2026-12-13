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
		return m_impl._0024lzc(_1);
	}

	public BattleGrid GetRandomBattleGridFromMaxCostBattleGrids()
	{
		return m_impl._0024Kzc();
	}

	public void UpdateTargetActors()
	{
		m_impl._0024mzc();
	}

	public void UpdateTeamHatredActors()
	{
		m_impl._0024Lzc();
	}

	public BattleGrid Get3By3Grid()
	{
		return m_impl._0024lZc();
	}

	public BattleGrid GetSafeGrid()
	{
		return m_impl._0024Mzc();
	}

	public int GetDependentHealthPercentByTeamMember()
	{
		return m_impl._0024nzc();
	}

	public BattleTeamType GetDependentBattleTeamTypeByTeamMember()
	{
		return m_impl._0024Nzc();
	}

	public BattleActorChar GetTeamMemberFollowActor()
	{
		return m_impl._0024Xzc();
	}

	public List<BattleGrid> GetDestZoneGridsByTeamMember()
	{
		return m_impl._0024EZc();
	}

	public BattleGrid GetCurrGrid()
	{
		return m_impl._0024Vzc();
	}

	public BattleActorChar GetRushActor()
	{
		return m_impl._0024wzc();
	}

	public BattleGrid GetGuardGrid()
	{
		return m_impl._0024tzc();
	}

	public List<BattleActorChar> GetTargetActors()
	{
		return m_impl._0024Pzc();
	}

	public int GetEscapeHealthPercent()
	{
		return m_impl._0024Tzc();
	}

	public bool GetNextSkillByExtra(ref ActorSkillBase _1)
	{
		return m_impl._0024Ozc(ref _1);
	}

	public bool GetNextSkillByAll(ref ActorSkillBase _1)
	{
		return m_impl._0024ozc(ref _1);
	}

	public List<BattleActorChar> GetTeamHatredActors()
	{
		return m_impl._0024pzc();
	}

	public int GetDependentBufIdByTeam()
	{
		return m_impl._0024rzc();
	}

	public BattleTeamType GetDependentBufBattleTeamTypeByTeam()
	{
		return m_impl._0024Qzc();
	}

	public BattleTeamType GetDependentBattleTeamTypeByTeam()
	{
		return m_impl._0024qzc();
	}

	public BattleActorChar GetTeamFollowActor()
	{
		return m_impl._0024FZc();
	}

	public List<BattleGrid> GetDestZoneGridsByTeam()
	{
		return m_impl._0024gZc();
	}

	public int GetDependentHealthPercentByTeam()
	{
		return m_impl._0024GZc();
	}

	public List<BattleActorChar> GetTeamFirstAttackActors()
	{
		return m_impl._0024hZc();
	}

	public BattleActorChar GetDependentBufByTeamActor()
	{
		return m_impl._0024szc();
	}

	public BattleActorChar GetNearestEnemyActor()
	{
		return m_impl._0024HZc();
	}

	public BattleActorChar GetNearestFriendlyActor()
	{
		return m_impl._0024iZc();
	}

	public BattleActorChar GetNearestActorByTeam(BattleTeamType _1)
	{
		return m_impl._0024IZc(_1);
	}

	public void GenerateWaitCmd(BattleGrid _1)
	{
		m_impl._0024vzc(_1);
	}

	public bool ExistsEnemyActor()
	{
		return m_impl._0024jZc();
	}

	public bool ExistsTeammateActor()
	{
		return m_impl._0024JZc();
	}

	public bool ExistsFriendlyActor()
	{
		return m_impl._0024kZc();
	}

	public bool IsFollowFirst()
	{
		return m_impl._0024yzc();
	}

	public bool IsFreedomFireWhenFollow()
	{
		return m_impl._0024zzc();
	}

	public bool IsAttackFirst()
	{
		return m_impl._0024Yzc();
	}

	public bool IsFreedomFireWhenRush()
	{
		return m_impl._0024Wzc();
	}

	public bool IsEnterAlterRange()
	{
		return m_impl._0024xzc();
	}

	public bool CanCastSkill(ActorSkillBase _1, BattleGrid _1, BattleActorChar _1, List<BattleActorChar> _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024fZc(_1, _1, _1, _1, ref _1);
	}

	public bool IsMoveFirst()
	{
		return m_impl._0024Zzc();
	}

	public bool IsFreedomFireWhenMove()
	{
		return m_impl._0024aZc();
	}

	public bool HasSelectedActor()
	{
		return _get_m_selectActor() != null;
	}

	public bool HasDependentBufByTeam()
	{
		return m_impl._0024Rzc();
	}

	public bool IsExtraMove()
	{
		return m_impl._0024uzc();
	}

	public bool IsFreedomFire()
	{
		return m_impl._0024AZc();
	}

	public bool IsAttackInEscape()
	{
		return m_impl._0024Uzc();
	}

	public BattleGrid Move2EnemyActor()
	{
		return m_impl._0024CZc();
	}

	public BattleGrid Move2MostFriendlyActor()
	{
		return m_impl._0024DZc();
	}

	public BattleGrid Move2DestActor(BattleActorChar _1)
	{
		return m_impl._0024eZc(_1);
	}

	public BattleGrid Move2DestZone(List<BattleGrid> _1)
	{
		return m_impl._0024dZc(_1);
	}

	public BattleGrid Move2DestGrid(BattleGrid _1)
	{
		return m_impl._0024bZc(_1);
	}

	public BattleGrid Move2TeammateActor()
	{
		return m_impl._0024BZc();
	}

	public BattleGrid Move2FriendlyActor()
	{
		return m_impl._0024cZc();
	}

	public bool HasAttackActorInTeamNormalAttackRange()
	{
		return m_impl._0024KZc();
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
