using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ProgressRewardDataContainer : ProgressRewardDataContainerBase, IProgressRewardDataContainer, IProgressRewardDataContainerBase
{
	private ProgressRewardDataSection _0024Feb;

	public override void _0024WZd(ProgressRewardDataSectionBase _1)
	{
		base._0024WZd(_1);
		_0024Feb = _1 as ProgressRewardDataSection;
	}
}
