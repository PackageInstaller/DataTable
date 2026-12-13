using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FaBaoChallengeDataContainer : FaBaoChallengeDataContainerBase, IFaBaoChallengeDataContainer, IFaBaoChallengeDataContainerBase
{
	private FaBaoChallengeDataSection _0024yDb;

	public override void _0024KZd(FaBaoChallengeDataSectionBase _1)
	{
		base._0024KZd(_1);
		_0024yDb = _1 as FaBaoChallengeDataSection;
	}
}
