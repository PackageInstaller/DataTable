using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class EveryDaySignDataContainer : EveryDaySignDataContainerBase, IEveryDaySignDataContainer, IEveryDaySignDataContainerBase
{
	public void _0024jFD(int p1)
	{
		m_dsBase.m_everyDaySignInfo.m_signedDays = p1;
		m_dsBase._0024wHd();
	}
}
