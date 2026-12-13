using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BackFlowDataContainer : BackFlowDataContainerBase, IBackFlowDataContainer, IBackFlowDataContainerBase
{
	private BackFlowDataSection _0024oFb;

	public override void _0024veD(BackFlowDataSectionBase _1)
	{
		base._0024veD(_1);
		_0024oFb = _1 as BackFlowDataSection;
	}
}
