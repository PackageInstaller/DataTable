using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamageBySelfBase : ActorBufDamage2Targets
{
	protected ActorBufDamageBySelfBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Attack, m_confInfo.FuncParams.get_Item(7));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_Spirit, m_confInfo.FuncParams.get_Item(8));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, m_confInfo.FuncParams.get_Item(9));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, m_confInfo.FuncParams.get_Item(10));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, m_confInfo.FuncParams.get_Item(11));
		m_skillDamageFactorProvider._0024AhA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, m_confInfo.FuncParams.get_Item(12));
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024YM(), _0024zM(), _0024ZM());
	}

	protected int _0024YM()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024zM()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024ZM()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override SkillDamageType _0024bGC()
	{
		return (SkillDamageType)m_confInfo.FuncParams.get_Item(3);
	}

	protected override ActorSign _0024BGC()
	{
		return (ActorSign)m_confInfo.FuncParams.get_Item(4);
	}

	public override bool _0024BgC()
	{
		return m_confInfo.FuncParams.get_Item(5) == 1;
	}

	protected override int _0024cGC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024CGC()
	{
		return m_confInfo.FuncParams.get_Item(13);
	}

	protected override int _0024dGC()
	{
		return m_confInfo.FuncParams.get_Item(14);
	}

	protected override bool _0024FGC()
	{
		if (m_confInfo.FuncParams.Count >= 16)
		{
			return m_confInfo.FuncParams.get_Item(15) > 0;
		}
		return false;
	}
}
