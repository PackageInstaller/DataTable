using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class PreviewLevelDataContainer : PreviewLevelDataContainerBase, IPreviewLevelDataContainer, IPreviewLevelDataContainerBase
{
	private PreviewLevelDataSection _0024feb;

	public override void _0024wZd(PreviewLevelDataSectionBase _1)
	{
		base._0024wZd(_1);
		_0024feb = _1 as PreviewLevelDataSection;
	}
}
