using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BackFlowDataContainer : BackFlowDataContainerBase, IBackFlowDataContainer, IBackFlowDataContainerBase
{
	private BackFlowDataSection _0024qDb;

	public override void _0024Xzd(BackFlowDataSectionBase _1)
	{
		base._0024Xzd(_1);
		_0024qDb = _1 as BackFlowDataSection;
	}
}
