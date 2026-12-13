namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompClientFuncEntryBase : GamePlayerCompBase, IGamePlayerCompClientFuncEntryBase, IGamePlayerComp, IGamePlayerClientFuncEntryBase
{
	protected GamePlayerCompClientFuncEntryBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "ClientFuncEntry";
	}
}
