using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufActiveCondHaveHandCards : SouShenBufActiveCondBase
{
	public SouShenBufActiveCondHaveHandCards(ConfigDataSouShenActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024UwC(SouShenBufBase p1)
	{
		return p1._0024CkA()._0024HXC(m_conf.P1) >= m_conf.P2;
	}
}
