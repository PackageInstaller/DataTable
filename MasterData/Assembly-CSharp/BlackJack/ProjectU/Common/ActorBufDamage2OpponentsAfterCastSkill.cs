using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDamage2OpponentsAfterCastSkill : ActorBufDamage2Targets
{
	public ActorBufDamage2OpponentsAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(6));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(7));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(10));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(11));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, m_confInfo.FuncParams.get_Item(12));
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024NM(), _0024oM());
	}

	protected int _0024NM()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024oM()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override SkillDamageType _0024bGC()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(2);
	}

	protected override ActorSign _0024BGC()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(3);
	}

	public override bool _0024BgC()
	{
		return m_confInfo.FuncParams.get_Item(4) == 1;
	}

	protected override int _0024cGC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024CGC()
	{
		return m_confInfo.FuncParams.get_Item(13);
	}

	protected override int _0024dGC()
	{
		return m_confInfo.FuncParams.get_Item(14);
	}
}
