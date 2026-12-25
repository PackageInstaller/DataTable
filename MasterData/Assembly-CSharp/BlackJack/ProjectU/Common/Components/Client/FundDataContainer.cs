using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FundDataContainer : FundDataContainerBase, IFundDataContainer, IFundDataContainerBase
{
	private FundDataSection _0024Vgb;

	public override void _0024mFD(FundDataSectionBase p1)
	{
		base._0024mFD(p1);
		_0024Vgb = p1 as FundDataSection;
	}
}
