using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondInOpenSpace : ActorBufActiveCondBase
{
	private readonly int _0024oG;

	private readonly bool _0024OG;

	private readonly int _0024pG;

	public ActorBufActiveCondInOpenSpace(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024oG = _1.CondParam1;
		_0024OG = _1.CondParam2 > 0;
		_0024pG = _1.CondParam3;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		BattleGrid battleGrid = battleActorChar._0024WbC();
		IEnumerable<BattleGrid> enumerable = SkillFormHelper._0024Ay(_1._0024El(), battleGrid, null, _0024oG);
		if (_0024pG > 0 && _0024pG != enumerable.Count())
		{
			return false;
		}
		foreach (BattleGrid item in enumerable)
		{
			BattleActorChar battleActorChar2 = item._0024jH();
			if (battleActorChar2 != null && battleActorChar2 != battleActorChar)
			{
				return false;
			}
			if (item._0024BH() == GridType.GridType_Invalid)
			{
				return false;
			}
			if (_0024OG)
			{
				battleActorChar2 = item._0024NH();
				if (battleActorChar2 != null && battleActorChar2 != battleActorChar)
				{
					return false;
				}
			}
		}
		return true;
	}
}
