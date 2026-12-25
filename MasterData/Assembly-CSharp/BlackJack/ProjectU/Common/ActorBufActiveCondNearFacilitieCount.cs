using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondNearFacilitieCount : ActorBufActiveCondFacilitieCount
{
	private readonly int _0024VG;

	public ActorBufActiveCondNearFacilitieCount(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024VG = p1.CondParam5;
	}

	public override int _0024DlC(ActorBufBase p1)
	{
		int num = 0;
		List<BattleGrid> list = SkillFormHelper._0024Cy(p1._0024El(), p1._0024al()._0024oGC(), p1._0024al()._0024hGC(), _0024VG) as List<BattleGrid>;
		foreach (BattleActorChar item in p1._0024El()._0024rVC())
		{
			if (list == null)
			{
				break;
			}
			if (!list.Contains(item._0024oGC()) || item == null || !item._0024FJC() || item._0024IJC() != m_cfgCharId)
			{
				continue;
			}
			if (m_cfgRelationship == 0)
			{
				if (!BattleTeamTypeRelationship._0024bYA(p1._0024al(), item))
				{
					continue;
				}
			}
			else if (m_cfgRelationship == 1 && BattleTeamTypeRelationship._0024bYA(p1._0024al(), item))
			{
				continue;
			}
			num++;
		}
		return num;
	}
}
