using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompVote : GamePlayerCompVoteBase, IGamePlayerCompVote, IGamePlayerCompVoteBase, IGamePlayerComp, IGamePlayerVoteBase, IGamePlayerVote
{
	private IVoteDataContainer _0024HDb;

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
		_0024HDb = _0024kPB()._0024Omd() as IVoteDataContainer;
		return true;
	}
}
