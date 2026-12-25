using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using behaviac;

namespace ProjectU.BT;

public class CastSkillAIAgent : Agent
{
	private ActorSkillBase m_skill;

	private List<SkillCastPreview> m_skillCastPreviews;

	private BattleActorChar m_selectActor;

	private readonly ICastSkillAIAgent m_impl;

	public void _set_m_skill(ActorSkillBase p1)
	{
		m_skill = p1;
	}

	public ActorSkillBase _get_m_skill()
	{
		return m_skill;
	}

	public void _set_m_skillCastPreviews(List<SkillCastPreview> p1)
	{
		m_skillCastPreviews = p1;
	}

	public List<SkillCastPreview> _get_m_skillCastPreviews()
	{
		return m_skillCastPreviews;
	}

	public void _set_m_selectActor(BattleActorChar p1)
	{
		m_selectActor = p1;
	}

	public BattleActorChar _get_m_selectActor()
	{
		return m_selectActor;
	}

	public bool FilterSkillCastPreviewsByConvertibleSummon(ActorSkillBase p1, ref List<SkillCastPreview> p2)
	{
		return m_impl.FilterSkillCastPreviewsByConvertibleSummon(p1, ref p2);
	}

	public void FilterSkillCastPreviewsByActorHealthPercentLowest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorHealthPercentLowest(ref p1);
	}

	public void FilterSkillCastPreviewsByHealthPercentHighest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByHealthPercentHighest(ref p1);
	}

	public void FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax(ref List<SkillCastPreview> p1)
	{
		m_impl._0024HbC(ref p1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(ref p1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(ref p1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsCountMax(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByEffectableActorsCountMax(ref p1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(int p1, ref List<SkillCastPreview> p2)
	{
		m_impl.FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(p1, ref p2);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(ref p1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsCountMin(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByEffectableActorsCountMin(ref p1);
	}

	public void FilterSkillCastPreviewsByActorHpValueMin(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorHpValueMin(ref p1);
	}

	public void FilterSkillCastPreviewsByActorHpValueMax(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorHpValueMax(ref p1);
	}

	public void FilterSkillCastPreviewsByActorSpiritAttackHighest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorSpiritAttackHighest(ref p1);
	}

	public void FilterSkillCastPreviewsByActorArmorLowest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorArmorLowest(ref p1);
	}

	public void FilterSkillCastPreviewsByActorArmorHighest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorArmorHighest(ref p1);
	}

	public void FilterSkillCastPreviewsByActorAttackHighest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorAttackHighest(ref p1);
	}

	public void FilterSkillCastPreviewsByActorDistanceShortest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorDistanceShortest(ref p1);
	}

	public void FilterSkillCastPreviewsByActorDistanceLongest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorDistanceLongest(ref p1);
	}

	public void FilterSkillCastPreviewsByActorPhysicAttackHighest(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorPhysicAttackHighest(ref p1);
	}

	public void FilterSkillCastPreviewsByActorDebuffCountMax(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorDebuffCountMax(ref p1);
	}

	public void FilterSkillCastPreviewsByActorBuffCountMax(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorBuffCountMax(ref p1);
	}

	public void FilterSkillCastPreviewsByActorRestraint(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByActorRestraint(ref p1);
	}

	public void FilterSkillCastPreviewsNotSelf(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsNotSelf(ref p1);
	}

	public void FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(ref p1);
	}

	public void FilterSkillCastPreviewsByExceptSelf(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByExceptSelf(ref p1);
	}

	public void FilterSkillCastPreviewsBySpecialRestraint(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsBySpecialRestraint(ref p1);
	}

	public void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(ref p1);
	}

	public void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(ref p1);
	}

	public void FilterSkillCastPreviewsByStayGridExistsFacilitie(int p1, ref List<SkillCastPreview> p2)
	{
		m_impl.FilterSkillCastPreviewsByStayGridExistsFacilitie(p1, ref p2);
	}

	public void FilterSkillCastPreviewsByStayGridMoveGridCountMax(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByStayGridMoveGridCountMax(ref p1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(ref p1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(ref p1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(ref p1);
	}

	public void FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(ref p1);
	}

	public void FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(ref p1);
	}

	public void FilterSkillCastPreviewsByNonFightBack(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByNonFightBack(ref p1);
	}

	public void FilterSkillCastPreviewsByNonActorRestraint(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsByNonActorRestraint(ref p1);
	}

	public void FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(ref List<SkillCastPreview> p1)
	{
		m_impl.FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(ref p1);
	}

	public bool FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(ref List<SkillCastPreview> p1)
	{
		return m_impl.FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(ref p1);
	}

	public bool FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(ref List<SkillCastPreview> p1)
	{
		return m_impl.FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(ref p1);
	}

	public void FilterSkillCastPreviewsByCareerTypes(List<CareerType> p1, ref List<SkillCastPreview> p2)
	{
		m_impl.FilterSkillCastPreviewsByCareerTypes(p1, ref p2);
	}

	public string GetCurrentBtName()
	{
		return m_impl.GetCurrentBtName();
	}

	public int GetCurrHealthPercent()
	{
		return m_impl.GetCurrHealthPercent();
	}

	public int GetSkillId(ActorSkillBase p1)
	{
		return m_impl.GetSkillId(p1);
	}

	public AITargetFlag GetSkillAITargetFlag(ActorSkillBase p1)
	{
		return m_impl.GetSkillAITargetFlag(p1);
	}

	public TeamAIType GetTeamAIType()
	{
		return m_impl.GetTeamAIType();
	}

	public TeamMemberAIType GetTeamMemberAIType()
	{
		return m_impl.GetTeamMemberAIType();
	}

	public bool FilterSkillCastPreviewsByKillActor(bool p1, ref List<SkillCastPreview> p2)
	{
		return m_impl.FilterSkillCastPreviewsByKillActor(p1, ref p2);
	}

	public bool FilterSkillCastPreviewsByActorExistsCoolDownSkill(bool p1, ref List<SkillCastPreview> p2)
	{
		return m_impl.FilterSkillCastPreviewsByActorExistsCoolDownSkill(p1, ref p2);
	}

	public bool FilterSkillCastPreviewsByActorExistsDebuff(bool p1, ref List<SkillCastPreview> p2)
	{
		return m_impl.FilterSkillCastPreviewsByActorExistsDebuff(p1, ref p2);
	}

	public bool FilterSkillCastPreviewsByActorExistsBuff(bool p1, ref List<SkillCastPreview> p2)
	{
		return m_impl.FilterSkillCastPreviewsByActorExistsBuff(p1, ref p2);
	}

	public bool FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		return m_impl.FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(p1, p2, ref p3);
	}

	public bool FilterSkillCastPreviewsByEffectableActorCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		return m_impl.FilterSkillCastPreviewsByEffectableActorCountGreaterThan(p1, p2, ref p3);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		return m_impl.FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(p1, p2, ref p3);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		return m_impl.FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(p1, p2, ref p3);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		return m_impl.FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(p1, p2, ref p3);
	}

	public bool FilterSkillCastPreviewsByEffectableActorsCountLess(bool p1, int p2, ref List<SkillCastPreview> p3)
	{
		return m_impl.FilterSkillCastPreviewsByEffectableActorsCountLess(p1, p2, ref p3);
	}

	public bool GenerateSkillCastCmd(List<SkillCastPreview> p1)
	{
		return m_impl.GenerateSkillCastCmd(p1);
	}

	public bool IsSkillGroup(ActorSkillBase p1, SkillGroup p2)
	{
		return m_impl.IsSkillGroup(p1, p2);
	}

	public bool FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(int p1, int p2, bool p3, ref List<SkillCastPreview> p4)
	{
		return m_impl.FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(p1, p2, p3, ref p4);
	}

	public bool FilterSkillCastPreviewsByActorHealthPercentLess(int p1, bool p2, ref List<SkillCastPreview> p3)
	{
		return m_impl.FilterSkillCastPreviewsByActorHealthPercentLess(p1, p2, ref p3);
	}

	public bool FilterSkillCastPreviewsByHealAndConvertSummonFriendlyTargets(ActorSkillBase p1, ref List<SkillCastPreview> p2)
	{
		return m_impl.FilterSkillCastPreviewsByHealAndConvertSummonFriendlyTargets(p1, ref p2);
	}

	public void ResetSkillForEach()
	{
		m_impl.ResetSkillForEach();
	}

	protected CastSkillAIAgent(string p1, ICastSkillAIAgent p2)
		: base(p1)
	{
		m_impl = p2;
	}

	public virtual void ResetState()
	{
		_set_m_skill(null);
		_set_m_skillCastPreviews(null);
		_set_m_selectActor(null);
	}
}
