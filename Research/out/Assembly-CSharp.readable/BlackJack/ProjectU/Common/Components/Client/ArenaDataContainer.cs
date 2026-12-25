using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ArenaDataContainer : ArenaDataContainerBase, IArenaDataContainer, IArenaDataContainerBase
{
	public void _0024wfD(ArenaBattleReportInfo p1)
	{
		int value = m_dsBase.m_report._0024GNb(p1);
		m_dsBase.m_instanceId2CacheIndex.Add(p1.InstanceId, value);
	}

	public void _0024WfD(ArenaPlayerInfo p1)
	{
		m_dsBase.m_arenaPlayerInfo = p1;
		m_dsBase._0024wHd();
	}
}
