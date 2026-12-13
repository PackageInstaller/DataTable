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
		m_impl._0024kVc(ref _1);
	}

	public void FilterSkillCastPreviewsByHealthPercentHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Pvc(ref _1);
	}

	public void FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024QVc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExistsDebuffCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024qvc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExistsBuffCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Qvc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024rvc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsHealthPercentLessCountMax(int _1, ref List<SkillCastPreview> _1)
	{
		m_impl._0024Rvc(_1, ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsExceptSelfCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024svc(ref _1);
	}

	public void FilterSkillCastPreviewsByEffectableActorsCountMin(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Svc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorHpValueMin(ref List<SkillCastPreview> _1)
	{
		m_impl._0024yvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorHpValueMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Yvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorSpiritAttackHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024vvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorArmorLowest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024tvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorArmorHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Tvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorAttackHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024uvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorDistanceShortest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Vvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorDistanceLongest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024wvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorPhysicAttackHighest(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Uvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorDebuffCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Wvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorBuffCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024xvc(ref _1);
	}

	public void FilterSkillCastPreviewsByActorRestraint(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Xvc(ref _1);
	}

	public void FilterSkillCastPreviewsNotSelf(ref List<SkillCastPreview> _1)
	{
		m_impl._0024rVc(ref _1);
	}

	public void FilterSkillCastPreviewsBySelectGrid2MostFriendlyActorNearestEnemy(ref List<SkillCastPreview> _1)
	{
		m_impl._0024RVc(ref _1);
	}

	public void FilterSkillCastPreviewsByExceptSelf(ref List<SkillCastPreview> _1)
	{
		m_impl._0024zvc(ref _1);
	}

	public void FilterSkillCastPreviewsBySpecialRestraint(ref List<SkillCastPreview> _1)
	{
		m_impl._0024cVc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestEnemy(ref List<SkillCastPreview> _1)
	{
		m_impl._0024CVc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridMostFriendlyActorNearestFriendly(ref List<SkillCastPreview> _1)
	{
		m_impl._0024dVc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridExistsFacilitie(int _1, ref List<SkillCastPreview> _1)
	{
		m_impl._0024DVc(_1, ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridMoveGridCountMax(ref List<SkillCastPreview> _1)
	{
		m_impl._0024eVc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestTheNearestEnemyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024EVc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestTheNearestTeammateActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024fVc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridNearestThenNearestFriendlyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024FVc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridFarthestNormalAttack2EnemyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024gVc(ref _1);
	}

	public void FilterSkillCastPreviewsByStayGridFarthestTheNearestEnemyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024GVc(ref _1);
	}

	public void FilterSkillCastPreviewsByNonFightBack(ref List<SkillCastPreview> _1)
	{
		m_impl._0024hVc(ref _1);
	}

	public void FilterSkillCastPreviewsByNonActorRestraint(ref List<SkillCastPreview> _1)
	{
		m_impl._0024HVc(ref _1);
	}

	public void FilterSkillCastPreviewsBySelectGridNearestThenNearestEnemyActor(ref List<SkillCastPreview> _1)
	{
		m_impl._0024Zvc(ref _1);
	}

	public bool FilterSkillCastPreviewsBySelectGridMostEnemyNearestFriendlyActor(ref List<SkillCastPreview> _1)
	{
		return m_impl._0024aVc(ref _1);
	}

	public bool FilterSkillCastPreviewsBySelectGridMostFriendlyNearestEnemyActor(ref List<SkillCastPreview> _1)
	{
		return m_impl._0024AVc(ref _1);
	}

	public void FilterSkillCastPreviewsByCareerTypes(List<CareerType> _1, ref List<SkillCastPreview> _1)
	{
		m_impl._0024bVc(_1, ref _1);
	}

	public string GetCurrentBtName()
	{
		return m_impl._0024BVc();
	}

	public int GetCurrHealthPercent()
	{
		return m_impl._0024iVc();
	}

	public int GetSkillId(ActorSkillBase _1)
	{
		return m_impl._0024IVc(_1);
	}

	public AITargetFlag GetSkillAITargetFlag(ActorSkillBase _1)
	{
		return m_impl._0024jVc(_1);
	}

	public TeamAIType GetTeamAIType()
	{
		return m_impl._0024SVc();
	}

	public TeamMemberAIType GetTeamMemberAIType()
	{
		return m_impl._0024tVc();
	}

	public bool FilterSkillCastPreviewsByKillActor(bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024JVc(_1, ref _1);
	}

	public bool FilterSkillCastPreviewsByActorExistsCoolDownSkill(bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024KVc(_1, ref _1);
	}

	public bool FilterSkillCastPreviewsByActorExistsDebuff(bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024lVc(_1, ref _1);
	}

	public bool FilterSkillCastPreviewsByActorExistsBuff(bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024LVc(_1, ref _1);
	}

	public bool FilterSkillCastPreviewsByInEnemyNormalAttackRangeActorCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024qVc(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024mVc(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistSkillInCDCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024MVc(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistDebuffCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024nVc(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorExistBuffCountGreaterThan(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024NVc(_1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorsCountLess(bool _1, int _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024oVc(_1, _1, ref _1);
	}

	public bool GenerateSkillCastCmd(List<SkillCastPreview> _1)
	{
		return m_impl._0024TVc(_1);
	}

	public bool IsSkillGroup(ActorSkillBase _1, SkillGroup _1)
	{
		return m_impl._0024OVc(_1, _1);
	}

	public bool FilterSkillCastPreviewsByEffectableActorHealthPercentLessThanCountGreaterThan(int _1, int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024pVc(_1, _1, _1, ref _1);
	}

	public bool FilterSkillCastPreviewsByActorHealthPercentLess(int _1, bool _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024PVc(_1, _1, ref _1);
	}

	public void ResetSkillForEach()
	{
		m_impl._0024sVc();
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
