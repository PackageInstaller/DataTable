using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufHeal4Targets : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufHeal4Targets(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024VIC(8051, this);
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024GdA((int)(long)(new Fix64(_0024ELC()) * fix * _0024ILC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024fLC()) * fix * _0024ILC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024FLC()) * fix * _0024ILC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024gLC()) * fix * _0024ILC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024GLC()) * fix * _0024ILC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024hLC()) * fix * _0024ILC()));
		actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024HLC()) * fix * _0024ILC()));
		int num = _0024iLC();
		if (num > 0)
		{
			actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, (int)(long)(new Fix64(num) * fix * _0024ILC()));
		}
		if (_0024jLC())
		{
			actorSkillBase._0024JdA(_1: true);
		}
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

	protected abstract int _0024ELC();

	protected abstract int _0024fLC();

	protected abstract int _0024FLC();

	protected abstract int _0024gLC();

	protected abstract int _0024GLC();

	protected abstract int _0024hLC();

	protected abstract int _0024HLC();

	protected virtual int _0024iLC()
	{
		return 0;
	}

	protected virtual Fix64 _0024ILC()
	{
		return Fix64.One;
	}

	protected virtual bool _0024jLC()
	{
		return false;
	}
}
