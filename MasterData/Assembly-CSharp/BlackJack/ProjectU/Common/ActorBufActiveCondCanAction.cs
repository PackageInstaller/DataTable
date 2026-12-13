using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondCanAction : ActorBufActiveCondWithActionCtx
{
	private readonly bool _0024yg;

	public ActorBufActiveCondCanAction(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024yg = _1.CondParam1 > 0;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		return !_1._0024al()._0024gcC(!_0024yg);
	}
}
