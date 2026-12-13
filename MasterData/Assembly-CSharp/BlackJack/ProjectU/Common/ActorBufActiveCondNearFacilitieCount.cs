using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondNearFacilitieCount : ActorBufActiveCondFacilitieCount
{
	private readonly int _0024VG;

	public ActorBufActiveCondNearFacilitieCount(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024VG = _1.CondParam5;
	}

	public override int _0024JFC(ActorBufBase _1)
	{
		int num = 0;
		List<BattleGrid> list = SkillFormHelper._0024Ay(_1._0024El(), _1._0024al()._0024WbC(), _1._0024al()._0024PbC(), _0024VG) as List<BattleGrid>;
		foreach (BattleActorChar item in _1._0024El()._0024oqC())
		{
			if (list == null)
			{
				break;
			}
			if (!list.Contains(item._0024WbC()) || item == null || !item._0024oeC() || item._0024QeC() != m_cfgCharId)
			{
				continue;
			}
			if (m_cfgRelationship == 0)
			{
				if (!BattleTeamTypeRelationship._0024FyA(_1._0024al(), item))
				{
					continue;
				}
			}
			else if (m_cfgRelationship == 1 && BattleTeamTypeRelationship._0024FyA(_1._0024al(), item))
			{
				continue;
			}
			num++;
		}
		return num;
	}
}
