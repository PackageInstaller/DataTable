using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufHeal4SelfBySrcActorAfterCastSkill : ActorBufHeal4Self
{
	public ActorBufHeal4SelfBySrcActorAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024VlC()
	{
		return false;
	}

	protected override void _0024FlC()
	{
		if (m_srcActorChar != null)
		{
			ActorSkillBase actorSkillBase = m_srcActorChar._0024RJC(8051, this);
			Fix64 fix = (Formula.Fix64_10000 + new Fix64(m_confInfo.LevelPropertiesMulti * (m_level - 1))) / Formula.Fix64_10000;
			actorSkillBase._0024LdA((int)(long)(new Fix64(_0024cMC()) * fix * _0024gMC()));
			actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_Attack, (int)(long)(new Fix64(_0024CMC()) * fix * _0024gMC()));
			actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)(new Fix64(_0024dMC()) * fix * _0024gMC()));
			actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, (int)(long)(new Fix64(_0024DMC()) * fix * _0024gMC()));
			actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, (int)(long)(new Fix64(_0024eMC()) * fix * _0024gMC()));
			actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, (int)(long)(new Fix64(_0024EMC()) * fix * _0024gMC()));
			actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, (int)(long)(new Fix64(_0024fMC()) * fix * _0024gMC()));
			actorSkillBase._0024sTC(null, _0024hlC());
		}
	}
}
