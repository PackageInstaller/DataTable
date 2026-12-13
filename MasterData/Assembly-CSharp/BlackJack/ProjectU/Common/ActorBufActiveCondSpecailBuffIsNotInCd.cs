using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSpecailBuffIsNotInCd : ActorBufActiveCondBase
{
	private List<int> _0024Kh = new List<int>();

	public ActorBufActiveCondSpecailBuffIsNotInCd(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Kh.Add(_1.CondParam1);
		_0024Kh.Add(_1.CondParam2);
		_0024Kh.Add(_1.CondParam3);
		_0024Kh.Add(_1.CondParam4);
		_0024Kh.Add(_1.CondParam5);
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		foreach (int item in _0024Kh)
		{
			ActorBufBase actorBufBase = _1._0024al()._0024mgC(item);
			if (actorBufBase != null && actorBufBase._0024ml() > 0)
			{
				return false;
			}
		}
		return true;
	}
}
