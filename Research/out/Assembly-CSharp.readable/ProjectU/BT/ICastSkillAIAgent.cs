using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace ProjectU.BT;

public interface ICastSkillAIAgent
{
	bool FilterSkillCastPreviewsByHealAndConvertSummonFriendlyTargets(ActorSkillBase p1, ref List<SkillCastPreview> p2);

	bool FilterSkillCastPreviewsByConvertibleSummon(ActorSkillBase p1, ref List<SkillCastPreview> p2);

	void FilterSkillCastPreviewsByHealthPercentHighest(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByEffectableActorsCountMax(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(int p1, ref List<SkillCastPreview> p2);

	void FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByEffectableActorsCountMin(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorArmorLowest(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorArmorHighest(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorAttackHighest(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorPhysicAttackHighest(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorSpiritAttackHighest(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorDistanceShortest(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorDistanceLongest(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorDebuffCountMax(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorBuffCountMax(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorRestraint(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorHpValueMin(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByActorHpValueMax(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByExceptSelf(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(ref List<SkillCastPreview> p1);

	bool FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(ref List<SkillCastPreview> p1);

	bool FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByCareerTypes(List<CareerType> p1, ref List<SkillCastPreview> p2);

	string GetCurrentBtName();

	void FilterSkillCastPreviewsBySpecialRestraint(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByStayGridExistsFacilitie(int p1, ref List<SkillCastPreview> p2);

	void FilterSkillCastPreviewsByStayGridMoveGridCountMax(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByNonFightBack(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsByNonActorRestraint(ref List<SkillCastPreview> p1);

	int GetCurrHealthPercent();

	int GetSkillId(ActorSkillBase p1);

	AITargetFlag GetSkillAITargetFlag(ActorSkillBase p1);

	bool FilterSkillCastPreviewsByKillActor(bool p1, ref List<SkillCastPreview> p2);

	void FilterSkillCastPreviewsByActorHealthPercentLowest(ref List<SkillCastPreview> p1);

	bool FilterSkillCastPreviewsByActorExistsCoolDownSkill(bool p1, ref List<SkillCastPreview> p2);

	bool FilterSkillCastPreviewsByActorExistsDebuff(bool p1, ref List<SkillCastPreview> p2);

	bool FilterSkillCastPreviewsByActorExistsBuff(bool p1, ref List<SkillCastPreview> p2);

	bool FilterSkillCastPreviewsByEffectableActorCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3);

	bool FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3);

	bool FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3);

	bool FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3);

	bool FilterSkillCastPreviewsByEffectableActorsCountLess(bool p1, int p2, ref List<SkillCastPreview> p3);

	bool IsSkillGroup(ActorSkillBase p1, SkillGroup p2);

	bool FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(int p1, int p2, bool p3, ref List<SkillCastPreview> p4);

	bool FilterSkillCastPreviewsByActorHealthPercentLess(int p1, bool p2, ref List<SkillCastPreview> p3);

	bool FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3);

	bool _0024HbC(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsNotSelf(ref List<SkillCastPreview> p1);

	void FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(ref List<SkillCastPreview> p1);

	void ResetSkillForEach();

	TeamAIType GetTeamAIType();

	TeamMemberAIType GetTeamMemberAIType();

	bool GenerateSkillCastCmd(List<SkillCastPreview> p1);
}
