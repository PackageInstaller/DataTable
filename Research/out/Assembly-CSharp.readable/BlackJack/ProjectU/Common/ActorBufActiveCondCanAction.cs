using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondCanAction : ActorBufActiveCondWithActionCtx
{
	private readonly bool _0024yg;

	public ActorBufActiveCondCanAction(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024yg = p1.CondParam1 > 0;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		return !p1._0024al()._0024XhC(!_0024yg);
	}
}
