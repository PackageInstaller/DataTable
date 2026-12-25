using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufHealSpecialActorByHurtBase : ActorBufHealBySpecialActor
{
	public ActorBufHealSpecialActorByHurtBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override int _0024cMC()
	{
		int num = 0;
		List<AttackInfo> list = new List<AttackInfo>();
		FightCtx fightCtx = m_owner._0024ghC();
		list.AddRange(fightCtx.ActiveSkillAttackInfoList);
		list.AddRange(fightCtx.PassiveSkillAttackInfoList);
		foreach (AttackInfo item in list)
		{
			foreach (AttackEffectInfo item2 in item._0024qYA())
			{
				DamageInfo damageInfo = item2.m_damageInfo;
				if (damageInfo != null && damageInfo.m_destActor != null && damageInfo.m_destActor == m_owner)
				{
					num += item2.m_damageInfo.AllDamageOverFlow;
				}
			}
		}
		DebugUtility._0024VDb("ActorBufHealSpecialActorByHurtBase id:{0}, GetBaseDamage:{1}", _0024wK(), num);
		return num;
	}

	protected override Fix64 _0024gMC()
	{
		return new Fix64(m_confInfo.FuncParams.get_Item(12)) / Formula.Fix64_10000;
	}
}
