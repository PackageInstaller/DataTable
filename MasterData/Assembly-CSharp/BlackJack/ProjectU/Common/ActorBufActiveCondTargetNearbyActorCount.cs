using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetNearbyActorCount : ActorBufActiveCondWithActionCtx
{
	protected readonly int m_operator;

	protected readonly int m_range;

	protected readonly int m_condCount;

	protected readonly int m_isFriend;

	public ActorBufActiveCondTargetNearbyActorCount(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		m_range = p1.CondParam1;
		m_operator = p1.CondParam2;
		m_condCount = p1.CondParam3;
		m_isFriend = p1.CondParam4;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = p1._0024al();
		foreach (BattleActorBase item in activeSkill._0024cEA())
		{
			if (item != battleActorChar && PropertyCompare._0024mf(p2: (m_isFriend != 1) ? item._0024tGC(m_range) : item._0024SGC(m_range), p1: m_operator, p3: m_condCount))
			{
				return true;
			}
		}
		return false;
	}
}
