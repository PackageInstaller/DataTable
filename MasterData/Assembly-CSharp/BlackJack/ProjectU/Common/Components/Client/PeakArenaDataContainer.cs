using _0024A;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class PeakArenaDataContainer : PeakArenaDataContainerBase, _0024E, IPeakArenaDataContainerBase
{
	public void _0024lkB(PeakArenaPlayerInfo _1)
	{
		m_dsBase.m_PeakArenaPlayerInfo = _1;
		m_dsBase._0024uGd();
	}

	public void _0024tED(PeakArenaBattleReportInfo _1)
	{
		int value = m_dsBase.m_report._0024Anb(_1);
		m_dsBase.m_instanceId2CacheIndex.Add(_1.InstanceId, value);
	}
}
