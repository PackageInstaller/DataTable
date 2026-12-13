using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufBySelfAfterCastSkillByKillTarget : ActorBufAttachBufBySelf
{
	public ActorBufAttachBufBySelfAfterCastSkillByKillTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024MFC()
	{
		return _0024RFC() >= 1;
	}

	protected override int _0024RFC()
	{
		FightCtx fightCtx = _0024El()._0024SYC();
		if (fightCtx.ActionInitiatorActiveSkill == null)
		{
			return 0;
		}
		if (fightCtx.ActionInitiatorActiveSkill._0024boC() != m_owner)
		{
			return 0;
		}
		int num = 0;
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (DamageInfo item in fightCtx.ListDeadDamageInfo)
		{
			if (!BattleTeamTypeRelationship._0024FyA(m_owner, item.m_destActor) && (item.m_destActor._0024Ji() == m_owner || item.m_destActor._0024ki() == m_owner) && !list.Contains(item.m_destActor))
			{
				list.Add(item.m_destActor);
				num++;
			}
		}
		return num * m_confInfo.FuncParams.get_Item(4);
	}
}
