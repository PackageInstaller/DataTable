using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufShieldHeal4Targets : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufShieldHeal4Targets(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024VIC(8056, this);
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024GdA((int)(long)(new Fix64(_0024omC()) * fix * _0024SmC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024OmC()) * fix * _0024SmC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024pmC()) * fix * _0024SmC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024PmC()) * fix * _0024SmC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024qmC()) * fix * _0024SmC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024QmC()) * fix * _0024SmC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024rmC()) * fix * _0024SmC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, (int)(long)(new Fix64(_0024RmC()) * fix * _0024SmC()));
		actorSkillBase._0024SSC(null, _0024JkC());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected abstract int _0024omC();

	protected abstract int _0024OmC();

	protected abstract int _0024pmC();

	protected abstract int _0024PmC();

	protected abstract int _0024qmC();

	protected abstract int _0024QmC();

	protected abstract int _0024rmC();

	protected abstract int _0024RmC();

	protected virtual Fix64 _0024SmC()
	{
		return Fix64.One;
	}
}
