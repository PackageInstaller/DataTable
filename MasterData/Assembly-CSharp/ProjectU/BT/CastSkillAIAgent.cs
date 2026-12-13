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

	public void _set_m_skill(ActorSkillBase _1)
	{
		m_skill = _1;
	}

	public ActorSkillBase _get_m_skill()
	{
		return m_skill;
	}

	public void _set_m_skillCastPreviews(List<SkillCastPreview> _1)
	{
		m_skillCastPreviews = _1;
	}

	public List<SkillCastPreview> _get_m_skillCastPreviews()
	{
		return m_skillCastPreviews;
	}

	public void _set_m_selectActor(BattleActorChar _1)
	{
		m_selectActor = _1;
	}

	public BattleActorChar _get_m_selectActor()
	{
		return m_selectActor;
	}

	public void FilterSkillCastPreviewsByActorHealthPercentLowest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024gaC(ref _1);
	}

	public void FilterSkillCastPreviewsByHealthPercentHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024LZc(ref _1);
	}

	public void FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024MaC(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024mZc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024MZc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024nZc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(int _1, ref List<SkillCastPreview> _1)
	{
		m_impl._0024NZc(_1, ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024oZc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsCountMin(ref List<SkillCastPreview> _1)
	{
		m_impl._0024OZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorHpValueMin(ref List<SkillCastPreview> _1)
	{
		m_impl._0024uZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorHpValueMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024UZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorSpiritAttackHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024rZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorArmorLowest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024pZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorArmorHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024PZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorAttackHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024qZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorDistanceShortest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024RZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorDistanceLongest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024sZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorPhysicAttackHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024QZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorDebuffCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024SZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorBuffCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024tZc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorRestraint(ref List<SkillCastPreview> _1)
	{
		m_impl._0024TZc(ref _1);
	}

	public void FilterSkillCastPreviewsNotSelf(ref List<SkillCastPreview> _1)
	{
		m_impl._0024naC(ref _1);
	}

	public void FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(ref List<SkillCastPreview> _1)
	{
		m_impl._0024NaC(ref _1);
	}

	public void FilterSkillCastPreviewsByExceptSelf(ref List<SkillCastPreview> _1)
	{
		m_impl._0024vZc(ref _1);
	}

	public void FilterSkillCastPreviewsBySpecialRestraint(ref List<SkillCastPreview> _1)
	{
		m_impl._0024yZc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(ref List<SkillCastPreview> _1)
	{
		m_impl._0024YZc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(ref List<SkillCastPreview> _1)
	{
		m_impl._0024zZc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridExistsFacilitie(int _1, ref List<SkillCastPreview> _1)
	{
		m_impl._0024ZZc(_1, ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridMoveGridCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024aaC(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024AaC(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024baC(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024BaC(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024caC(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024CaC(ref _1);
	}

	public void FilterSkillCastPreviewsByNonFightBack(ref List<SkillCastPreview> _1)
	{
		m_impl._0024daC(ref _1);
	}

	public void FilterSkillCastPreviewsByNonActorRestraint(ref List<SkillCastPreview> _1)
	{
		m_impl._0024DaC(ref _1);
	}

	public void FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024VZc(ref _1);
	}

	public bool FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(ref List<SkillCastPreview> _1)
	{
		return m_impl._0024wZc(ref _1);
	}

	public bool FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(ref List<SkillCastPreview> _1)
	{
		return m_impl._0024WZc(ref _1);
	}

	public void FilterSkillCastPreviewsByCareerTypes(List<CareerType> _1, ref List<SkillCastPreview> _1)
	{
		m_impl._0024xZc(_1, ref _1);
	}

	public string GetCurrentBtName()
	{
		return m_impl._0024XZc();
	}

	public int GetCurrHealthPercent()
	{
		return m_impl._0024eaC();
	}

	public int GetSkillId(ActorSkillBase _1)
	{
		return m_impl._0024EaC(_1);
	}

	public AITargetFlag GetSkillAITargetFlag(ActorSkillBase _1)
	{
		return m_impl._0024faC(_1);
	}

	public TeamAIType GetTeamAIType()
	{
		return m_impl._0024OaC();
	}

	public TeamMemberAIType GetTeamMemberAIType()
	{
		return m_impl._0024paC();
	}

	public bool FilterSkillCastPreviewsByKillActor(bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024FaC(_1, ref _1);
	}

	public bool FilterSkillCastPreviewsByActorExistsCoolDownSkill(bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024GaC(_1, ref _1);
	}

	public bool FilterSkillCastPreviewsByActorExistsDebuff(bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024haC(_1, ref _1);
	}

	public bool FilterSkillCastPreviewsByActorExistsBuff(bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024HaC(_1, ref _1);
	}

	public bool FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024maC(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024iaC(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024IaC(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024jaC(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024JaC(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorsCountLess(bool _1, int _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024kaC(_1, _1, ref _1);
	}

	public bool GenerateSkillCastCmd(List<SkillCastPreview> _1)
	{
		return m_impl._0024PaC(_1);
	}

	public bool IsSkillGroup(ActorSkillBase _1, SkillGroup _1)
	{
		return m_impl._0024KaC(_1, _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(int _1, int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024laC(_1, _1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByActorHealthPercentLess(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024LaC(_1, _1, ref _1);
	}

	public void ResetSkillForEach()
	{
		m_impl._0024oaC();
	}

	protected CastSkillAIAgent(string _1, ICastSkillAIAgent _1)
		: base(_1)
	{
		m_impl = _1;
	}

	public virtual void ResetState()
	{
		_set_m_skill(null);
		_set_m_skillCastPreviews(null);
		_set_m_selectActor(null);
	}
}
