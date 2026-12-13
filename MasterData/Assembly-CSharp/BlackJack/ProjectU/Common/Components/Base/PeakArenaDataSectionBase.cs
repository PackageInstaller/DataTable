using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public class PeakArenaDataSectionBase : DataSection
{
	public PeakArenaPlayerInfo m_PeakArenaPlayerInfo;

	public PeakArenaSeasonInfo m_PeakArenaSeasonInfo;

	public Dictionary<ulong, int> m_instanceId2CacheIndex = new Dictionary<ulong, int>();

	public UpdateCacheList<PeakArenaBattleReportInfo> m_report = new UpdateCacheList<PeakArenaBattleReportInfo>();

	public byte m_nextBattleReportIndex;

	public Dictionary<int, PeakArenaInfo> m_peakArenaInfos = new Dictionary<int, PeakArenaInfo>();

	public Dictionary<int, PeakArenaPlayerSeasonInfo> m_peakArenaHisInfos = new Dictionary<int, PeakArenaPlayerSeasonInfo>();

	public Dictionary<int, PeakArenaCharacterTotalInfo> m_charTotalInfos = new Dictionary<int, PeakArenaCharacterTotalInfo>();

	public PeakArenaAchieveInfo m_achieveInfo = new PeakArenaAchieveInfo();

	[CompilerGenerated]
	private int _0024Rtb;

	public GSPVPLobbyInfo m_pvpLobbyInfo = new GSPVPLobbyInfo();

	public UpdateCacheList<PVPLobbyBattleReportInfo> m_pvpLobbyReport = new UpdateCacheList<PVPLobbyBattleReportInfo>();

	public byte m_nextPVPLobbyBattleReportIndex;

	public Dictionary<ulong, int> m_pvpLobbyInstanceId2CacheIndex = new Dictionary<ulong, int>();

	[CompilerGenerated]
	private int _0024stb;

	public int SelectedPeakArenaIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024Rtb;
		}
		[CompilerGenerated]
		set
		{
			_0024Rtb = value;
		}
	}

	public int SelectedPVPLobbyIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024stb;
		}
		[CompilerGenerated]
		set
		{
			_0024stb = value;
		}
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_PeakArena;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_instanceId2CacheIndex.Clear();
		m_report._0024Enb();
		m_peakArenaInfos.Clear();
		m_peakArenaHisInfos.Clear();
		m_charTotalInfos.Clear();
		m_achieveInfo = new PeakArenaAchieveInfo();
		m_pvpLobbyInfo = new GSPVPLobbyInfo();
		m_pvpLobbyReport._0024Enb();
		m_pvpLobbyInstanceId2CacheIndex.Clear();
	}
}
