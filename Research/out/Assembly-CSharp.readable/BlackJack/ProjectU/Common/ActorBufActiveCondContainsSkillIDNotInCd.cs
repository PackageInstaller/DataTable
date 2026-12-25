using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondContainsSkillIDNotInCd : ActorBufActiveCondBase
{
	private List<int> _0024JG = new List<int>();

	public ActorBufActiveCondContainsSkillIDNotInCd(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		if (p1.CondParam1 > 0)
		{
			_0024JG.Add(p1.CondParam1);
		}
		if (p1.CondParam2 > 0)
		{
			_0024JG.Add(p1.CondParam2);
		}
		if (p1.CondParam3 > 0)
		{
			_0024JG.Add(p1.CondParam3);
		}
		if (p1.CondParam4 > 0)
		{
			_0024JG.Add(p1.CondParam4);
		}
		if (p1.CondParam5 > 0)
		{
			_0024JG.Add(p1.CondParam5);
		}
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1._0024al() == null || p1._0024al()._0024biC() == null)
		{
			return false;
		}
		foreach (ActorSkillBase item in p1._0024al()._0024biC())
		{
			if (!item._0024eCA() && _0024JG.Contains(item._0024wtC()))
			{
				return true;
			}
		}
		return false;
	}
}
