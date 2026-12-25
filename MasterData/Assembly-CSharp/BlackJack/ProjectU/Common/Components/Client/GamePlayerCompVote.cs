using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompVote : GamePlayerCompVoteBase, IGamePlayerCompVote, IGamePlayerCompVoteBase, IGamePlayerComp, IGamePlayerVoteBase, IGamePlayerVote
{
	private IVoteDataContainer _0024dgb;

	public GamePlayerCompVote(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024dgb = _0024NrB()._0024TRd() as IVoteDataContainer;
		return true;
	}
}
