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

	public override int _0024gkC(ActorBufBase _1)
	{
		int num = 0;
		List<BattleGrid> list = SkillFormHelper._0024ay(_1._0024El(), _1._0024al()._0024SFC(), _1._0024al()._0024LFC(), _0024VG) as List<BattleGrid>;
		foreach (BattleActorChar item in _1._0024El()._0024QUC())
		{
			if (list == null)
			{
				break;
			}
			if (!list.Contains(item._0024SFC()) || item == null || !item._0024JIC() || item._0024MIC() != m_cfgCharId)
			{
				continue;
			}
			if (m_cfgRelationship == 0)
			{
				if (!BattleTeamTypeRelationship._0024hyA(_1._0024al(), item))
				{
					continue;
				}
			}
			else if (m_cfgRelationship == 1 && BattleTeamTypeRelationship._0024hyA(_1._0024al(), item))
			{
				continue;
			}
			num++;
		}
		return num;
	}
}
