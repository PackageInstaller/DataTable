using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ShilipoGameDataSection : ShilipoGameDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ShilipoGameDataSectionNtf shilipoGameDataSectionNtf = p1 as ShilipoGameDataSectionNtf;
		_0024PCb((ushort)shilipoGameDataSectionNtf.Version, (ushort)shilipoGameDataSectionNtf.Version);
		m_gameInfoId = shilipoGameDataSectionNtf.GameInfoId;
		m_level = shilipoGameDataSectionNtf.Level;
		m_exp = shilipoGameDataSectionNtf.Exp;
		m_highestKillCount = shilipoGameDataSectionNtf.HighestKillCount;
		m_gameCountToday = shilipoGameDataSectionNtf.GameCountToday;
	}
}
