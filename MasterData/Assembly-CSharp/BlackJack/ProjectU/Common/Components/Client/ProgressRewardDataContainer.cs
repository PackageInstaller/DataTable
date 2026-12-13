using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ProgressRewardDataContainer : ProgressRewardDataContainerBase, IProgressRewardDataContainer, IProgressRewardDataContainerBase
{
	private ProgressRewardDataSection _0024Dgb;

	public override void _0024uED(ProgressRewardDataSectionBase _1)
	{
		base._0024uED(_1);
		_0024Dgb = _1 as ProgressRewardDataSection;
	}
}
