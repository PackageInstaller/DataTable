using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FundDataSection : FundDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		FundDataSectionNtf fundDataSectionNtf = _1 as FundDataSectionNtf;
		_0024Kcb((ushort)fundDataSectionNtf.Version, (ushort)fundDataSectionNtf.Version);
		FundInfo = PBTransformer._0024ZZb(fundDataSectionNtf.FundInfo);
	}
}
