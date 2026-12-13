using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class DunHuangMuralDataContainer : DunHuangMuralDataContainerBase, IDunHuangMuralDataContainer, IDunHuangMuralDataContainerBase
{
	private DunHuangMuralDataSection _0024wDb;

	public override void _0024hZd(DunHuangMuralDataSectionBase _1)
	{
		base._0024hZd(_1);
		_0024wDb = _1 as DunHuangMuralDataSection;
	}
}
