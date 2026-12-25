using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FaBaoChallengeDataContainer : FaBaoChallengeDataContainerBase, IFaBaoChallengeDataContainer, IFaBaoChallengeDataContainerBase
{
	private FaBaoChallengeDataSection _0024Tgb;

	public override void _0024kFD(FaBaoChallengeDataSectionBase p1)
	{
		base._0024kFD(p1);
		_0024Tgb = p1 as FaBaoChallengeDataSection;
	}
}
