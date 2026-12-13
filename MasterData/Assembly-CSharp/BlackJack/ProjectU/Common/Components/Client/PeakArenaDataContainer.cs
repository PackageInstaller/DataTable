using _0024A;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PeakArenaDataContainer : PeakArenaDataContainerBase, _0024E, IPeakArenaDataContainerBase
{
	public void _0024mjB(PeakArenaPlayerInfo _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo = _1;
		m_dsBase._0024scd();
	}

	public void _0024VZd(PeakArenaBattleReportInfo _1)
	{
		int value = m_dsBase.m_report._0024xMb(_1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
	}
}
