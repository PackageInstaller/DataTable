using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelfAfterCastSkillByDamangeTarget : ActorBufAttachBufBySelf
{
	private readonly int _0024eH;

	public ActorBufAttachBufBySelfAfterCastSkillByDamangeTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		_0024eH = _1.FuncParams.get_Item(5);
	}

	protected override bool _0024jkC()
	{
		return _0024okC() >= 1;
	}

	protected override int _0024okC()
	{
		FightCtx fightCtx = _0024El()._0024Udd();
		if (fightCtx.ActiveSkillAttackInfo == null || fightCtx.ActiveSkill == null)
		{
			return 0;
		}
		if (fightCtx.ActiveSkill._0024ysC() != m_owner)
		{
			return 0;
		}
		int num = 0;
		foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024wyA())
		{
			if (item.m_damageInfo != null && (item.m_damageInfo.m_damageFlag & _0024eH) == _0024eH)
			{
				num++;
			}
		}
		return num * m_confInfo.FuncParams.get_Item(4);
	}
}
