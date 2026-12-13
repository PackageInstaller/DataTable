using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufBanlanceHpAndHealByMagitAttackOnStage : ActorBufBanlanceHpOnStage
{
	public ActorBufBanlanceHpAndHealByMagitAttackOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		base._0024LFC();
		List<BattleActorBase> list = new List<BattleActorBase>();
		list.Add(m_owner);
		foreach (BattleActorBase item in _0024nFC())
		{
			list.Add(item);
		}
		ActorSkillBase actorSkillBase = m_owner._0024ZeC(8051, this);
		actorSkillBase._0024KCA(_0024TK());
		actorSkillBase._0024jdA(0);
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_Attack, 0);
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_Spirit, (int)(long)new Fix64(_0024tK()));
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_PhysicDefend, 0);
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_MagicDefend, 0);
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestHpMax, 0);
		actorSkillBase._0024KdA(SkillDamageFactorType.SkillDamageFactorType_DestCurHp, 0);
		actorSkillBase._0024VoC(null, list);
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
