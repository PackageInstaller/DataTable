using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class VoteDataContainer : VoteDataContainerBase, IVoteDataContainer, IVoteDataContainerBase
{
	private VoteDataSection _0024NGb;

	public override void _0024SgD(VoteDataSectionBase p1)
	{
		base._0024SgD(p1);
		_0024NGb = p1 as VoteDataSection;
	}
}
