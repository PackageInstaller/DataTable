using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class RiftReviewDataContainer : RiftReviewDataContainerBase, IRiftReviewDataContainer, IRiftReviewDataContainerBase
{
	private RiftReviewDataSection _0024dGb;

	public override void _0024yFD(RiftReviewDataSectionBase p1)
	{
		base._0024yFD(p1);
		_0024dGb = p1 as RiftReviewDataSection;
	}
}
