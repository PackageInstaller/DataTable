namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompClientFuncEntryBase : GamePlayerCompBase, IGamePlayerCompClientFuncEntryBase, IGamePlayerComp, IGamePlayerClientFuncEntryBase
{
	protected GamePlayerCompClientFuncEntryBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "ClientFuncEntry";
	}
}
