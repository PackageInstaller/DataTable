using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufActiveCondWithActionCtx : ActorBufActiveCondBase
{
	private FightCtx _0024Og;

	protected ActorBufActiveCondWithActionCtx(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		FightCtx fightCtx = _1._0024al()._0024kgC();
		if (fightCtx.CurStage == BattleActionStage.None)
		{
			return false;
		}
		_0024Og = fightCtx;
		return true;
	}

	protected FightCtx _0024tj()
	{
		return _0024Og;
	}
}
