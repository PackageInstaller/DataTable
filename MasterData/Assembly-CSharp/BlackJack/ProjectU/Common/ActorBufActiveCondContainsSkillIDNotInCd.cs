using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondContainsSkillIDNotInCd : ActorBufActiveCondBase
{
	private List<int> _0024JG = new List<int>();

	public ActorBufActiveCondContainsSkillIDNotInCd(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		if (_1.CondParam1 > 0)
		{
			_0024JG.Add(_1.CondParam1);
		}
		if (_1.CondParam2 > 0)
		{
			_0024JG.Add(_1.CondParam2);
		}
		if (_1.CondParam3 > 0)
		{
			_0024JG.Add(_1.CondParam3);
		}
		if (_1.CondParam4 > 0)
		{
			_0024JG.Add(_1.CondParam4);
		}
		if (_1.CondParam5 > 0)
		{
			_0024JG.Add(_1.CondParam5);
		}
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1._0024al() == null || _1._0024al()._0024fhC() == null)
		{
			return false;
		}
		foreach (ActorSkillBase item in _1._0024al()._0024fhC())
		{
			if (!item._0024zcA() && _0024JG.Contains(item._0024XsC()))
			{
				return true;
			}
		}
		return false;
	}
}
