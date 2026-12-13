using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufActiveCondHaveHandCards : SouShenBufActiveCondBase
{
	public SouShenBufActiveCondHaveHandCards(ConfigDataSouShenActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024uvC(SouShenBufBase _1)
	{
		return _1._0024MJA()._0024hWC(m_conf.P1) >= m_conf.P2;
	}
}
