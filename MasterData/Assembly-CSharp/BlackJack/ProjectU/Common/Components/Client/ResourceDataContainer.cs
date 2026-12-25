using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ResourceDataContainer : ResourceDataContainerBase, IResourceDataContainer, IResourceDataContainerBase
{
	private ResourceDataSection _0024CGb;

	public override void _0024XFD(ResourceDataSectionBase p1)
	{
		base._0024XFD(p1);
		_0024CGb = p1 as ResourceDataSection;
	}
}
