using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class CloudGalleryDataContainer : CloudGalleryDataContainerBase, ICloudGalleryDataContainer, ICloudGalleryDataContainerBase
{
	private CloudGalleryDataSection _0024SFb;

	public override void _0024dED(CloudGalleryDataSectionBase _1)
	{
		base._0024dED(_1);
		_0024SFb = _1 as CloudGalleryDataSection;
	}
}
