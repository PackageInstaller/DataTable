using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class OperationalActivityDataSection : OperationalActivityDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		OperationalActivityDataSectionNtf operationalActivityDataSectionNtf = p1 as OperationalActivityDataSectionNtf;
		foreach (ProOperationalActivityInfo info in operationalActivityDataSectionNtf.Infos)
		{
			OperationalActivityInfoBase operationalActivityInfoBase = PBTransformer._0024OCB(info);
			if (operationalActivityInfoBase != null)
			{
				m_operationalActivityInfos.Add(operationalActivityInfoBase);
			}
		}
		m_isBackFlowClosed = operationalActivityDataSectionNtf.IsBackFlowClosed;
		_0024PCb((ushort)operationalActivityDataSectionNtf.Version, (ushort)operationalActivityDataSectionNtf.Version);
	}
}
