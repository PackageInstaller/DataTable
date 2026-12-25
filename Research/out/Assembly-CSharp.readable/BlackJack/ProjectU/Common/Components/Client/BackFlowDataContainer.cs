using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BackFlowDataContainer : BackFlowDataContainerBase, IBackFlowDataContainer, IBackFlowDataContainerBase
{
	private BackFlowDataSection _0024Lgb;

	public override void _0024xfD(BackFlowDataSectionBase p1)
	{
		base._0024xfD(p1);
		_0024Lgb = p1 as BackFlowDataSection;
	}
}
