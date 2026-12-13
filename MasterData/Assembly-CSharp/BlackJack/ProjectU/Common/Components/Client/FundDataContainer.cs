using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FundDataContainer : FundDataContainerBase, IFundDataContainer, IFundDataContainerBase
{
	private FundDataSection _0024aeb;

	public override void _0024MZd(FundDataSectionBase _1)
	{
		base._0024MZd(_1);
		_0024aeb = _1 as FundDataSection;
	}
}
