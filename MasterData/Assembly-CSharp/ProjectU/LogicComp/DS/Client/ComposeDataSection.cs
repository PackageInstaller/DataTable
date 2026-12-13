using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class ComposeDataSection : ComposeDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ComposeDataSectionNtf composeDataSectionNtf = _1 as ComposeDataSectionNtf;
		m_energyConsumeCount4Wakan = composeDataSectionNtf.EnergyConsumeCount4Wakan;
		m_selectTimes = composeDataSectionNtf.SelectTimes;
		_0024Kcb((ushort)composeDataSectionNtf.Version, (ushort)composeDataSectionNtf.Version);
	}
}
