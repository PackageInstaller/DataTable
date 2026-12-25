using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufShieldHeal4Targets : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufShieldHeal4Targets(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024RJC(8056, this);
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024LdA((int)(long)(new Fix64(_0024LnC()) * fix * _0024qnC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024mnC()) * fix * _0024qnC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024MnC()) * fix * _0024qnC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024nnC()) * fix * _0024qnC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024NnC()) * fix * _0024qnC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024onC()) * fix * _0024qnC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024OnC()) * fix * _0024qnC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, (int)(long)(new Fix64(_0024pnC()) * fix * _0024qnC()));
		actorSkillBase._0024sTC(null, _0024hlC());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected abstract int _0024LnC();

	protected abstract int _0024mnC();

	protected abstract int _0024MnC();

	protected abstract int _0024nnC();

	protected abstract int _0024NnC();

	protected abstract int _0024onC();

	protected abstract int _0024OnC();

	protected abstract int _0024pnC();

	protected virtual Fix64 _0024qnC()
	{
		return Fix64.One;
	}
}
