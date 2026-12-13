using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class ArenaDataSectionBase : DataSection
{
	public ArenaPlayerInfo m_arenaPlayerInfo;

	public ArenaBattleInfo m_curBattleInfo;

	public Dictionary<ulong, int> m_instanceId2CacheIndex = new Dictionary<ulong, int>();

	public UpdateCacheList<ArenaBattleReportInfo> m_report = new UpdateCacheList<ArenaBattleReportInfo>();

	public byte m_nextBattleReportIndex;

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Arena;
	}
}
