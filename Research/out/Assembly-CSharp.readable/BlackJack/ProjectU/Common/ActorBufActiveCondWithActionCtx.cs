using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufActiveCondWithActionCtx : ActorBufActiveCondBase
{
	private FightCtx _0024Og;

	protected ActorBufActiveCondWithActionCtx(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		FightCtx fightCtx = p1._0024al()._0024ghC();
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
