using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnSPLandSet : ActorBufActiveCondStandOnSPLandformBase
{
	private readonly GroundBufCategory _0024Ph;

	public ActorBufActiveCondStandOnSPLandSet(ConfigDataActorBufActiveCondInfo _1)
		: base(_1, _1: false)
	{
		_0024Ph = (GroundBufCategory)_1.CondParam2;
	}

	protected override bool _0024kFC(BattleActorGroundBuf _1)
	{
		return _1.Config.Categories.Contains(_0024Ph);
	}

	protected override BattleActorBase _0024KFC(ActorBufBase _1)
	{
		return _1._0024al();
	}
}
