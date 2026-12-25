using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class DunHuangMuralDataContainer : DunHuangMuralDataContainerBase, IDunHuangMuralDataContainer, IDunHuangMuralDataContainerBase
{
	private DunHuangMuralDataSection _0024Rgb;

	public override void _0024GFD(DunHuangMuralDataSectionBase p1)
	{
		base._0024GFD(p1);
		_0024Rgb = p1 as DunHuangMuralDataSection;
	}
}
