using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufHeal4SelfBySrcActorAfterCastSkill : ActorBufHeal4Self
{
	public ActorBufHeal4SelfBySrcActorAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024ykC()
	{
		return false;
	}

	protected override void _0024ikC()
	{
		if (m_srcActorChar != null)
		{
			ActorSkillBase actorSkillBase = m_srcActorChar._0024VIC(8051, this);
			Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
			actorSkillBase._0024GdA((int)(long)(new Fix64(_0024ELC()) * fix * _0024ILC()));
			actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024fLC()) * fix * _0024ILC()));
			actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024FLC()) * fix * _0024ILC()));
			actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024gLC()) * fix * _0024ILC()));
			actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024GLC()) * fix * _0024ILC()));
			actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024hLC()) * fix * _0024ILC()));
			actorSkillBase._0024idA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024HLC()) * fix * _0024ILC()));
			actorSkillBase._0024SSC(null, _0024JkC());
		}
	}
}
