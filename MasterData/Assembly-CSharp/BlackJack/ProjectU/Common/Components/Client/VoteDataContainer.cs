using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class VoteDataContainer : VoteDataContainerBase, IVoteDataContainer, IVoteDataContainerBase
{
	private VoteDataSection _0024qgb;

	public override void _0024QfD(VoteDataSectionBase _1)
	{
		base._0024QfD(_1);
		_0024qgb = _1 as VoteDataSection;
	}
}
