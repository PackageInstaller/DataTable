using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FundDataContainer : FundDataContainerBase, IFundDataContainer, IFundDataContainerBase
{
	private FundDataSection _0024yFb;

	public override void _0024kED(FundDataSectionBase _1)
	{
		base._0024kED(_1);
		_0024yFb = _1 as FundDataSection;
	}
}
