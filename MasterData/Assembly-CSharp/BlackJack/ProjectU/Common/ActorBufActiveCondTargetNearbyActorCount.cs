using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetNearbyActorCount : ActorBufActiveCondWithActionCtx
{
	protected readonly int m_operator;

	protected readonly int m_range;

	protected readonly int m_condCount;

	protected readonly int m_isFriend;

	public ActorBufActiveCondTargetNearbyActorCount(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		m_range = _1.CondParam1;
		m_operator = _1.CondParam2;
		m_condCount = _1.CondParam3;
		m_isFriend = _1.CondParam4;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024al();
		foreach (BattleActorBase item in activeSkill._0024ZeA())
		{
			if (item != battleActorChar)
			{
				int num = ((m_isFriend != 1) ? item._0024BBC(m_range) : item._0024bBC(m_range));
				if (PropertyCompare._0024Lf(m_operator, num, m_condCount))
				{
					return true;
				}
			}
		}
		return false;
	}
}
