using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ResourceDataContainer : ResourceDataContainerBase, IResourceDataContainer, IResourceDataContainerBase
{
	private ResourceDataSection _0024fgb;

	public override void _0024VED(ResourceDataSectionBase _1)
	{
		base._0024VED(_1);
		_0024fgb = _1 as ResourceDataSection;
	}
}
