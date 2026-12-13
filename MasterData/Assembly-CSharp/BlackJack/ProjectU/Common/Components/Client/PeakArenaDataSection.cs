using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PeakArenaDataSection : PeakArenaDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		PeakArenaDataSectionNtf peakArenaDataSectionNtf = _1 as PeakArenaDataSectionNtf;
		_0024Kcb((ushort)peakArenaDataSectionNtf.Version, (ushort)peakArenaDataSectionNtf.Version);
		m_PeakArenaPlayerInfo = PBTransformer._0024CCB(peakArenaDataSectionNtf.PeakArenaPlayerData);
		m_PeakArenaSeasonInfo = PBTransformer._0024BCB(peakArenaDataSectionNtf.PeakArenaSeaonData);
		foreach (ProPeakArenaInfo peakArenaInfo in peakArenaDataSectionNtf.PeakArenaInfos)
		{
			int seasonId = peakArenaInfo.SeasonId;
			m_peakArenaInfos.Add(seasonId, PBTransformer._0024sZb(peakArenaInfo));
		}
		foreach (ProPeakArenaPlayerSeasonInfo peakArenaHisInfo in peakArenaDataSectionNtf.PeakArenaHisInfos)
		{
			int seasonId2 = peakArenaHisInfo.SeasonId;
			m_peakArenaHisInfos.Add(seasonId2, PBTransformer._0024zCB(peakArenaHisInfo));
		}
		foreach (ProPeakArenaCharacterTotalInfo charTotalInfo in peakArenaDataSectionNtf.CharTotalInfos)
		{
			PeakArenaCharacterTotalInfo peakArenaCharacterTotalInfo = PBTransformer._0024cdB(charTotalInfo);
			if (peakArenaCharacterTotalInfo != null)
			{
				m_charTotalInfos.set_Item(peakArenaCharacterTotalInfo.CharId, peakArenaCharacterTotalInfo);
			}
		}
		if (peakArenaDataSectionNtf.AchieveInfo != null)
		{
			m_achieveInfo = PBTransformer._0024ddB(peakArenaDataSectionNtf.AchieveInfo);
		}
		if (peakArenaDataSectionNtf.PVPLobbyInfo != null)
		{
			m_pvpLobbyInfo = PBTransformer._0024xcB(peakArenaDataSectionNtf.PVPLobbyInfo);
		}
		SelectedPeakArenaIndex = peakArenaDataSectionNtf.SelectedPeakArenaIndex;
		foreach (ProPeakArenaBattleReportInfo peakArenaReport in peakArenaDataSectionNtf.PeakArenaReports)
		{
			int value = m_report._0024Bnb(PBTransformer._0024FCB(peakArenaReport));
			m_instanceId2CacheIndex.Add(peakArenaReport.InstanceId, value);
		}
		SelectedPVPLobbyIndex = peakArenaDataSectionNtf.SelectedPVPLobbyIndex;
		foreach (ProPVPLobbyBattleReportInfo pVPLobbyReport in peakArenaDataSectionNtf.PVPLobbyReports)
		{
			int value2 = m_pvpLobbyReport._0024Bnb(PBTransformer._0024RcB(pVPLobbyReport));
			m_pvpLobbyInstanceId2CacheIndex.Add(pVPLobbyReport.InstanceId, value2);
		}
		m_nextPVPLobbyBattleReportIndex = (byte)peakArenaDataSectionNtf.NextPVPBattleReportIndex;
	}
}
