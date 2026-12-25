using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondProbability : ActorBufActiveCondBase
{
	private readonly int _0024Ch;

	public ActorBufActiveCondProbability(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Ch = p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (((IBattleActorCompOwner)p1._0024al())._0024OtC()._0024Rgd(10000) < _0024Ch)
		{
			return true;
		}
		return false;
	}
}
