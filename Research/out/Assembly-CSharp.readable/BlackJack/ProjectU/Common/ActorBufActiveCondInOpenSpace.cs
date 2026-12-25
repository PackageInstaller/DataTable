using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondInOpenSpace : ActorBufActiveCondBase
{
	private readonly int _0024oG;

	private readonly bool _0024OG;

	private readonly int _0024pG;

	public ActorBufActiveCondInOpenSpace(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024oG = p1.CondParam1;
		_0024OG = p1.CondParam2 > 0;
		_0024pG = p1.CondParam3;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		BattleGrid p2 = battleActorChar._0024oGC();
		IEnumerable<BattleGrid> enumerable = SkillFormHelper._0024Cy(p1._0024El(), p2, null, _0024oG);
		if (_0024pG > 0 && _0024pG != enumerable.Count())
		{
			return false;
		}
		foreach (BattleGrid item in enumerable)
		{
			BattleActorChar battleActorChar2 = item._0024JH();
			if (battleActorChar2 != null && battleActorChar2 != battleActorChar)
			{
				return false;
			}
			if (item._0024cH() == GridType.GridType_Invalid)
			{
				return false;
			}
			if (_0024OG)
			{
				battleActorChar2 = item._0024oH();
				if (battleActorChar2 != null && battleActorChar2 != battleActorChar)
				{
					return false;
				}
			}
		}
		return true;
	}
}
