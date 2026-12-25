using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class TeamDataSection : TeamDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		TeamDataSectionNtf teamDataSectionNtf = p1 as TeamDataSectionNtf;
		ClearInitedData();
		m_stayAtTeamFlag = teamDataSectionNtf.StayAtTeamFlag;
		_0024PCb((ushort)teamDataSectionNtf.Version, (ushort)teamDataSectionNtf.Version);
	}
}
