using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class VoteDataContainer : VoteDataContainerBase, IVoteDataContainer, IVoteDataContainerBase
{
	private VoteDataSection _0024Reb;

	public override void _0024saD(VoteDataSectionBase _1)
	{
		base._0024saD(_1);
		_0024Reb = _1 as VoteDataSection;
	}
}
