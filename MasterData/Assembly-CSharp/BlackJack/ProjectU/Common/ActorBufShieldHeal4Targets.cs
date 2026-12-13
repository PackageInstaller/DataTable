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

	protected override void _0024LFC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024ZeC(8056, this);
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024jdA((int)(long)(new Fix64(_0024RHC()) * fix * _0024wHC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024sHC()) * fix * _0024wHC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024SHC()) * fix * _0024wHC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024tHC()) * fix * _0024wHC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024THC()) * fix * _0024wHC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024uHC()) * fix * _0024wHC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024UHC()) * fix * _0024wHC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, (int)(long)(new Fix64(_0024vHC()) * fix * _0024wHC()));
		actorSkillBase._0024VoC(null, _0024nFC());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected abstract int _0024RHC();

	protected abstract int _0024sHC();

	protected abstract int _0024SHC();

	protected abstract int _0024tHC();

	protected abstract int _0024THC();

	protected abstract int _0024uHC();

	protected abstract int _0024UHC();

	protected abstract int _0024vHC();

	protected virtual Fix64 _0024wHC()
	{
		return Fix64.One;
	}
}
