using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelfAfterCastSkillByKillTarget : ActorBufAttachBufBySelf
{
	public ActorBufAttachBufBySelfAfterCastSkillByKillTarget(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024GlC()
	{
		return _0024LlC() >= 1;
	}

	protected override int _0024LlC()
	{
		FightCtx fightCtx = _0024El()._0024Wed();
		if (fightCtx.ActionInitiatorActiveSkill == null)
		{
			return 0;
		}
		if (fightCtx.ActionInitiatorActiveSkill._0024WtC() != m_owner)
		{
			return 0;
		}
		int num = 0;
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (DamageInfo item in fightCtx.ListDeadDamageInfo)
		{
			if (!BattleTeamTypeRelationship._0024bYA(m_owner, item.m_destActor) && (item.m_destActor._0024Ji() == m_owner || item.m_destActor._0024ki() == m_owner) && !list.Contains(item.m_destActor))
			{
				list.Add(item.m_destActor);
				num++;
			}
		}
		return num * m_confInfo.FuncParams.get_Item(4);
	}
}
