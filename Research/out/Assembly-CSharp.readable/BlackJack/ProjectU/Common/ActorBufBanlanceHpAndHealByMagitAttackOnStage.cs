using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanlanceHpAndHealByMagitAttackOnStage : ActorBufBanlanceHpOnStage
{
	public ActorBufBanlanceHpAndHealByMagitAttackOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		base._0024FlC();
		List<BattleActorBase> list = new List<BattleActorBase>();
		list.Add(m_owner);
		foreach (BattleActorBase item in _0024hlC())
		{
			list.Add(item);
		}
		ActorSkillBase actorSkillBase = m_owner._0024RJC(8051, this);
		actorSkillBase._0024nCA(_0024TK());
		actorSkillBase._0024LdA(0);
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_Attack, 0);
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)new Fix64(_0024tK()));
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, 0);
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, 0);
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, 0);
		actorSkillBase._0024ndA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, 0);
		actorSkillBase._0024sTC(null, list);
	}

	private int _0024tK()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024TK()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
