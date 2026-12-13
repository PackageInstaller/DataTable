using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ArenaDataContainer : ArenaDataContainerBase, IArenaDataContainer, IArenaDataContainerBase
{
	public void _0024Wzd(ArenaBattleReportInfo _1)
	{
		int value = m_dsBase.m_report._0024xMb(_1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
	}

	public void _0024xzd(ArenaPlayerInfo _1)
	{
		m_dsBase.m_arenaPlayerInfo = _1;
		m_dsBase._0024scd();
	}
}
