using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnSPLandSet : ActorBufActiveCondStandOnSPLandformBase
{
	private readonly GroundBufCategory _0024Ph;

	public ActorBufActiveCondStandOnSPLandSet(ConfigDataActorBufActiveCondInfo p1)
		: base(p1, p2: false)
	{
		_0024Ph = (GroundBufCategory)p1.CondParam2;
	}

	protected override bool _0024elC(BattleActorGroundBuf p1)
	{
		return p1.Config.Categories.Contains(_0024Ph);
	}

	protected override BattleActorBase _0024ElC(ActorBufBase p1)
	{
		return p1._0024al();
	}
}
