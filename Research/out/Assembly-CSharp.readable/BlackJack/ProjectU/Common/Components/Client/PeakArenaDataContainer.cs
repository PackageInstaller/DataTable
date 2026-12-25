using _0024A;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PeakArenaDataContainer : PeakArenaDataContainerBase, _0024E, IPeakArenaDataContainerBase
{
	public void _0024TKB(PeakArenaPlayerInfo p1)
	{
		m_dsBase.m_PeakArenaPlayerInfo = p1;
		m_dsBase._0024wHd();
	}

	public void _0024vFD(PeakArenaBattleReportInfo p1)
	{
		int value = m_dsBase.m_report._0024GNb(p1);
		m_dsBase.m_instanceId2CacheIndex.Add(p1.InstanceId, value);
	}
}
