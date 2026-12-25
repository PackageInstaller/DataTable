using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.BT;

public interface IAIAgent : ICastSkillAIAgent
{
	BattleGrid GetRandomBattleGridFromMaxCostBattleGrids();

	BattleActorChar FindNearestActor(List<BattleActorChar> p1);

	void UpdateTeamHatredActors();

	void UpdateTargetActors();

	BattleGrid GetSafeGrid();

	int GetDependentHealthPercentByTeamMember();

	BattleTeamType GetDependentBattleTeamTypeByTeamMember();

	bool GetNextSkillByAll(ref ActorSkillBase p1);

	bool GetNextSkillByExtra(ref ActorSkillBase p1);

	List<BattleActorChar> GetTeamHatredActors();

	List<BattleActorChar> GetTargetActors();

	BattleTeamType GetDependentBattleTeamTypeByTeam();

	BattleTeamType GetDependentBufBattleTeamTypeByTeam();

	int GetDependentBufIdByTeam();

	bool HasDependentBufByTeam();

	BattleActorChar GetDependentBufByTeamActor();

	bool _0024NaC();

	BattleGrid GetGuardGrid();

	int GetEscapeHealthPercent();

	bool IsExtraMove();

	bool IsAttackInEscape();

	void GenerateWaitCmd(BattleGrid p1);

	BattleGrid GetCurrGrid();

	BattleActorChar GetRushActor();

	bool IsFreedomFireWhenRush();

	bool IsEnterAlterRange();

	BattleActorChar GetTeamMemberFollowActor();

	bool IsFollowFirst();

	bool IsAttackFirst();

	bool IsFreedomFireWhenFollow();

	bool IsMoveFirst();

	bool IsFreedomFireWhenMove();

	bool IsFreedomFire();

	BattleGrid Move2DestGrid(BattleGrid p1);

	BattleGrid Move2TeammateActor();

	BattleGrid Move2FriendlyActor();

	BattleGrid Move2EnemyActor();

	BattleGrid Move2DestZone(List<BattleGrid> p1);

	BattleGrid Move2MostFriendlyActor();

	BattleGrid Move2DestActor(BattleActorChar p1);

	List<BattleGrid> GetDestZoneGridsByTeamMember();

	bool CanCastSkill(ActorSkillBase p1, BattleGrid p2, BattleActorChar p3, List<BattleActorChar> p4, ref List<SkillCastPreview> p5);

	BattleActorChar GetTeamFollowActor();

	List<BattleGrid> GetDestZoneGridsByTeam();

	int GetDependentHealthPercentByTeam();

	List<BattleActorChar> GetTeamFirstAttackActors();

	BattleActorChar GetNearestEnemyActor();

	BattleActorChar GetNearestFriendlyActor();

	BattleActorChar GetNearestActorByTeam(BattleTeamType p1);

	bool ExistsEnemyActor();

	bool ExistsTeammateActor();

	bool ExistsFriendlyActor();

	bool HasAttackActorInTeamNormalAttackRange();

	BattleGrid Get3By3Grid();
}
