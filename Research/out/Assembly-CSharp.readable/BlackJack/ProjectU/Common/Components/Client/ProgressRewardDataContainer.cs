using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ProgressRewardDataContainer : ProgressRewardDataContainerBase, IProgressRewardDataContainer, IProgressRewardDataContainerBase
{
	private ProgressRewardDataSection _0024bGb;

	public override void _0024wFD(ProgressRewardDataSectionBase p1)
	{
		base._0024wFD(p1);
		_0024bGb = p1 as ProgressRewardDataSection;
	}
}
