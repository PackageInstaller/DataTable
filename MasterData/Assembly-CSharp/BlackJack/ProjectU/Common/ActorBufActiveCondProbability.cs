using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondProbability : ActorBufActiveCondBase
{
	private readonly int _0024Ch;

	public ActorBufActiveCondProbability(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Ch = _1.CondParam1;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (((IBattleActorCompOwner)_1._0024al())._0024qsC()._0024Pfd(10000) < _0024Ch)
		{
			return true;
		}
		return false;
	}
}
