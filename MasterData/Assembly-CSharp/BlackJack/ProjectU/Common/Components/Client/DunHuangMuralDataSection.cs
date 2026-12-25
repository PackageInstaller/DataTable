using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class DunHuangMuralDataSection : DunHuangMuralDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		DunHuangMuralDataSectionNtf dunHuangMuralDataSectionNtf = p1 as DunHuangMuralDataSectionNtf;
		_0024PCb((ushort)dunHuangMuralDataSectionNtf.Version, (ushort)dunHuangMuralDataSectionNtf.Version);
		m_muralInfo = PBTransformer._0024NZb(dunHuangMuralDataSectionNtf.DunHuangMuralInfo);
	}
}
