using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class PreviewLevelDataContainer : PreviewLevelDataContainerBase, IPreviewLevelDataContainer, IPreviewLevelDataContainerBase
{
	private PreviewLevelDataSection _0024dgb;

	public override void _0024TED(PreviewLevelDataSectionBase _1)
	{
		base._0024TED(_1);
		_0024dgb = _1 as PreviewLevelDataSection;
	}
}
