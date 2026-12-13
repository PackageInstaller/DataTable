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

	public override bool _0024BgC()
	{
		return false;
	}

	protected override void _0024LFC()
	{
		if (m_srcActorChar != null)
		{
			ActorSkillBase actorSkillBase = m_srcActorChar._0024ZeC(8051, this);
			Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
			actorSkillBase._0024jdA((int)(long)(new Fix64(_0024ihC()) * fix * _0024mhC()));
			actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024IhC()) * fix * _0024mhC()));
			actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024jhC()) * fix * _0024mhC()));
			actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024JhC()) * fix * _0024mhC()));
			actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024khC()) * fix * _0024mhC()));
			actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024KhC()) * fix * _0024mhC()));
			actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024lhC()) * fix * _0024mhC()));
			actorSkillBase._0024VoC(null, _0024nFC());
		}
	}
}
