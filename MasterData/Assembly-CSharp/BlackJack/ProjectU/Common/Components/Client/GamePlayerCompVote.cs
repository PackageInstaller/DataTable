using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompVote : GamePlayerCompVoteBase, IGamePlayerCompVote, IGamePlayerCompVoteBase, IGamePlayerComp, IGamePlayerVoteBase, IGamePlayerVote
{
	private IVoteDataContainer _0024FFb;

	public GamePlayerCompVote(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024FFb = _0024fQB()._0024RQd() as IVoteDataContainer;
		return true;
	}
}
