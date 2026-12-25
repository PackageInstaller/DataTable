using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CloudGalleryDataContainer : CloudGalleryDataContainerBase, ICloudGalleryDataContainer, ICloudGalleryDataContainerBase
{
	private CloudGalleryDataSection _0024qgb;

	public override void _0024fFD(CloudGalleryDataSectionBase p1)
	{
		base._0024fFD(p1);
		_0024qgb = p1 as CloudGalleryDataSection;
	}
}
