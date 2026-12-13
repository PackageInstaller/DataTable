using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class TeamDataSection : TeamDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		TeamDataSectionNtf teamDataSectionNtf = _1 as TeamDataSectionNtf;
		ClearInitedData();
		m_stayAtTeamFlag = teamDataSectionNtf.StayAtTeamFlag;
		_0024Kcb((ushort)teamDataSectionNtf.Version, (ushort)teamDataSectionNtf.Version);
	}
}
