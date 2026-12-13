using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FaBaoChallengeDataContainer : FaBaoChallengeDataContainerBase, IFaBaoChallengeDataContainer, IFaBaoChallengeDataContainerBase
{
	private FaBaoChallengeDataSection _0024wFb;

	public override void _0024iED(FaBaoChallengeDataSectionBase _1)
	{
		base._0024iED(_1);
		_0024wFb = _1 as FaBaoChallengeDataSection;
	}
}
