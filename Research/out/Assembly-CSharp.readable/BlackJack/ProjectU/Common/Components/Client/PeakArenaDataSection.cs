using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PeakArenaDataSection : PeakArenaDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		PeakArenaDataSectionNtf peakArenaDataSectionNtf = p1 as PeakArenaDataSectionNtf;
		_0024PCb((ushort)peakArenaDataSectionNtf.Version, (ushort)peakArenaDataSectionNtf.Version);
		m_PeakArenaPlayerInfo = PBTransformer._0024kdB(peakArenaDataSectionNtf.PeakArenaPlayerData);
		m_PeakArenaSeasonInfo = PBTransformer._0024jdB(peakArenaDataSectionNtf.PeakArenaSeaonData);
		foreach (ProPeakArenaInfo peakArenaInfo in peakArenaDataSectionNtf.PeakArenaInfos)
		{
			int seasonId = peakArenaInfo.SeasonId;
			m_peakArenaInfos.Add(seasonId, PBTransformer._0024ZaB(peakArenaInfo));
		}
		foreach (ProPeakArenaPlayerSeasonInfo peakArenaHisInfo in peakArenaDataSectionNtf.PeakArenaHisInfos)
		{
			int seasonId2 = peakArenaHisInfo.SeasonId;
			m_peakArenaHisInfos.Add(seasonId2, PBTransformer._0024GDB(peakArenaHisInfo));
		}
		foreach (ProPeakArenaCharacterTotalInfo charTotalInfo in peakArenaDataSectionNtf.CharTotalInfos)
		{
			PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = PBTransformer._0024JDB(charTotalInfo);
			if (peakArenaCharacterTotalInfo != null)
			{
				m_charTotalInfos.set_Item(peakArenaCharacterTotalInfo.CharId, peakArenaCharacterTotalInfo);
			}
		}
		if (peakArenaDataSectionNtf.AchieveInfo != null)
		{
			m_achieveInfo = PBTransformer._0024KDB(peakArenaDataSectionNtf.AchieveInfo);
		}
		if (peakArenaDataSectionNtf.PVPLobbyInfo != null)
		{
			m_pvpLobbyInfo = PBTransformer._0024EdB(peakArenaDataSectionNtf.PVPLobbyInfo);
		}
		SelectedPeakArenaIndex = peakArenaDataSectionNtf.SelectedPeakArenaIndex;
		foreach (ProPeakArenaBattleReportInfo peakArenaReport in peakArenaDataSectionNtf.PeakArenaReports)
		{
			int value = m_report._0024HNb(PBTransformer._0024ndB(peakArenaReport));
			m_instanceId2CacheIndex.Add(peakArenaReport.InstanceId, value);
		}
		SelectedPVPLobbyIndex = peakArenaDataSectionNtf.SelectedPVPLobbyIndex;
		foreach (ProPVPLobbyBattleReportInfo pVPLobbyReport in peakArenaDataSectionNtf.PVPLobbyReports)
		{
			int value2 = m_pvpLobbyReport._0024HNb(PBTransformer._0024zCB(pVPLobbyReport));
			m_pvpLobbyInstanceId2CacheIndex.Add(pVPLobbyReport.InstanceId, value2);
		}
		m_nextPVPLobbyBattleReportIndex = (byte)peakArenaDataSectionNtf.NextPVPBattleReportIndex;
	}
}
