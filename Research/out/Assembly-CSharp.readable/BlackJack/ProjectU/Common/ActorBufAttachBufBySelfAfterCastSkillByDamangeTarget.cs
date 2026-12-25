using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelfAfterCastSkillByDamangeTarget : ActorBufAttachBufBySelf
{
	private readonly int _0024EH;

	public ActorBufAttachBufBySelfAfterCastSkillByDamangeTarget(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		_0024EH = p2.FuncParams.get_Item(5);
	}

	protected override bool _0024GlC()
	{
		return _0024LlC() >= 1;
	}

	protected override int _0024LlC()
	{
		FightCtx fightCtx = _0024El()._0024Wed();
		if (fightCtx.ActiveSkillAttackInfo == null || fightCtx.ActiveSkill == null)
		{
			return 0;
		}
		if (fightCtx.ActiveSkill._0024WtC() != m_owner)
		{
			return 0;
		}
		int num = 0;
		foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024qYA())
		{
			if (item.m_damageInfo != null && (item.m_damageInfo.m_damageFlag & _0024EH) == _0024EH)
			{
				num++;
			}
		}
		return num * m_confInfo.FuncParams.get_Item(4);
	}
}
