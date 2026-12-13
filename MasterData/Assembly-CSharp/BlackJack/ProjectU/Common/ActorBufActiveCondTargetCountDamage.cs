using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetCountDamage : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024Uh;

	public ActorBufActiveCondTargetCountDamage(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Uh = _1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		FightCtx fightCtx = _0024tj();
		if (fightCtx.ActiveSkillAttackInfo == null)
		{
			return false;
		}
		int num = 0;
		foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024UyA())
		{
			if (item.m_damageInfo != null && item.m_damageInfo.AllDamage != 0)
			{
				num++;
			}
		}
		return num >= _0024Uh;
	}
}
