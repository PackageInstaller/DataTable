using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class ArenaDataContainer : ArenaDataContainerBase, IArenaDataContainer, IArenaDataContainerBase
{
	public void _0024ueD(ArenaBattleReportInfo _1)
	{
		int value = m_dsBase.m_report._0024Anb(_1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
	}

	public void _0024UeD(ArenaPlayerInfo _1)
	{
		m_dsBase.m_arenaPlayerInfo = _1;
		m_dsBase._0024uGd();
	}
}
