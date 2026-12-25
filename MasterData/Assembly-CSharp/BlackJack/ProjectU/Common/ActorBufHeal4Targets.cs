using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufHeal4Targets : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufHeal4Targets(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actorSkillBase = m_owner._0024RJC(8051, this);
		Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
		actorSkillBase._0024LdA((int)(long)(new Fix64(_0024cMC()) * fix * _0024gMC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024CMC()) * fix * _0024gMC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024dMC()) * fix * _0024gMC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024DMC()) * fix * _0024gMC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024eMC()) * fix * _0024gMC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024EMC()) * fix * _0024gMC()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024fMC()) * fix * _0024gMC()));
		int num = _0024FMC();
		if (num > 0)
		{
			actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestLostHp, (int)(long)(new Fix64(num) * fix * _0024gMC()));
		}
		if (_0024GMC())
		{
			actorSkillBase._0024OdA(p1: true);
		}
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

	protected abstract int _0024cMC();

	protected abstract int _0024CMC();

	protected abstract int _0024dMC();

	protected abstract int _0024DMC();

	protected abstract int _0024eMC();

	protected abstract int _0024EMC();

	protected abstract int _0024fMC();

	protected virtual int _0024FMC()
	{
		return 0;
	}

	protected virtual Fix64 _0024gMC()
	{
		return Fix64.One;
	}

	protected virtual bool _0024GMC()
	{
		return false;
	}
}
