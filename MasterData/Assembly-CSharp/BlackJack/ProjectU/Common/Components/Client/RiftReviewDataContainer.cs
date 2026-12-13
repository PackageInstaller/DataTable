using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RiftReviewDataContainer : RiftReviewDataContainerBase, IRiftReviewDataContainer, IRiftReviewDataContainerBase
{
	private RiftReviewDataSection _0024Fgb;

	public override void _0024wED(RiftReviewDataSectionBase _1)
	{
		base._0024wED(_1);
		_0024Fgb = _1 as RiftReviewDataSection;
	}
}
