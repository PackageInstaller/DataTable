using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class FundDataSection : FundDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		FundDataSectionNtf fundDataSectionNtf = p1 as FundDataSectionNtf;
		_0024PCb((ushort)fundDataSectionNtf.Version, (ushort)fundDataSectionNtf.Version);
		FundInfo = PBTransformer._0024hAB(fundDataSectionNtf.FundInfo);
	}
}
