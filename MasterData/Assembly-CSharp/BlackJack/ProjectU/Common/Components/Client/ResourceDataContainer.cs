using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ResourceDataContainer : ResourceDataContainerBase, IResourceDataContainer, IResourceDataContainerBase
{
	private ResourceDataSection _0024heb;

	public override void _0024yZd(ResourceDataSectionBase _1)
	{
		base._0024yZd(_1);
		_0024heb = _1 as ResourceDataSection;
	}
}
