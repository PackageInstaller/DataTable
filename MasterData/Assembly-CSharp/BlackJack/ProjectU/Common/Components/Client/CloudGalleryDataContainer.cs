using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CloudGalleryDataContainer : CloudGalleryDataContainerBase, ICloudGalleryDataContainer, ICloudGalleryDataContainerBase
{
	private CloudGalleryDataSection _0024UDb;

	public override void _0024FZd(CloudGalleryDataSectionBase _1)
	{
		base._0024FZd(_1);
		_0024UDb = _1 as CloudGalleryDataSection;
	}
}
