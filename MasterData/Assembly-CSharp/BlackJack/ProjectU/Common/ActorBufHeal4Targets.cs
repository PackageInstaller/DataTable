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

	protected override void _0024LFC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024ZeC(8051, this);
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024jdA((int)(long)(new Fix64(_0024ihC()) * fix * _0024mhC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024IhC()) * fix * _0024mhC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024jhC()) * fix * _0024mhC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024JhC()) * fix * _0024mhC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024khC()) * fix * _0024mhC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024KhC()) * fix * _0024mhC()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024lhC()) * fix * _0024mhC()));
		int num = _0024LhC();
		if (num > 0)
		{
			actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, (int)(long)(new Fix64(num) * fix * _0024mhC()));
		}
		if (_0024MhC())
		{
			actorSkillBase._0024mdA(_1: true);
		}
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

	protected abstract int _0024ihC();

	protected abstract int _0024IhC();

	protected abstract int _0024jhC();

	protected abstract int _0024JhC();

	protected abstract int _0024khC();

	protected abstract int _0024KhC();

	protected abstract int _0024lhC();

	protected virtual int _0024LhC()
	{
		return 0;
	}

	protected virtual Fix64 _0024mhC()
	{
		return Fix64.One;
	}

	protected virtual bool _0024MhC()
	{
		return false;
	}
}
