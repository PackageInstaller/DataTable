using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BackFlowDataSection : BackFlowDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		BackFlowDataSectionNtf backFlowDataSectionNtf = _1 as BackFlowDataSectionNtf;
		_0024Kcb((ushort)backFlowDataSectionNtf.Version, (ushort)backFlowDataSectionNtf.Version);
		m_headlinesInfo = PBTransformer._0024qVb(backFlowDataSectionNtf.HeadlinesInfo);
	}
}
