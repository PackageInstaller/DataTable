using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RiftReviewDataContainer : RiftReviewDataContainerBase, IRiftReviewDataContainer, IRiftReviewDataContainerBase
{
	private RiftReviewDataSection _0024Heb;

	public override void _0024YZd(RiftReviewDataSectionBase _1)
	{
		base._0024YZd(_1);
		_0024Heb = _1 as RiftReviewDataSection;
	}
}
