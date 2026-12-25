using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class PreviewLevelDataContainer : PreviewLevelDataContainerBase, IPreviewLevelDataContainer, IPreviewLevelDataContainerBase
{
	private PreviewLevelDataSection _0024AGb;

	public override void _0024VFD(PreviewLevelDataSectionBase p1)
	{
		base._0024VFD(p1);
		_0024AGb = p1 as PreviewLevelDataSection;
	}
}
