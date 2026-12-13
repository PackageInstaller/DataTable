using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamage4ActionInitiator : ActorBufDamage2Targets
{
	public ActorBufDamage4ActionInitiator(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(4));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(5));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(6));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(7));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024XGA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(10));
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificActionInitActor(this);
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override SkillDamageType _0024XKC()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(0);
	}

	protected override ActorSign _0024yKC()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(1);
	}

	public override bool _0024ykC()
	{
		return m_confInfo.FuncParams.get_Item(2) == 1;
	}

	protected override int _0024YKC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024zKC()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}

	protected override int _0024ZKC()
	{
		return m_confInfo.FuncParams.get_Item(12);
	}
}
