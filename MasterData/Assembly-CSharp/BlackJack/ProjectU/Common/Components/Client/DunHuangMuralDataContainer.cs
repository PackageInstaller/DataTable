using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class DunHuangMuralDataContainer : DunHuangMuralDataContainerBase, IDunHuangMuralDataContainer, IDunHuangMuralDataContainerBase
{
	private DunHuangMuralDataSection _0024uFb;

	public override void _0024EED(DunHuangMuralDataSectionBase _1)
	{
		base._0024EED(_1);
		_0024uFb = _1 as DunHuangMuralDataSection;
	}
}
