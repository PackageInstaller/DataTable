using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufActiveCondHaveHandCards : SouShenBufActiveCondBase
{
	public SouShenBufActiveCondHaveHandCards(ConfigDataSouShenActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024RQC(SouShenBufBase _1)
	{
		return _1._0024iJA()._0024EsC(m_conf.P1) >= m_conf.P2;
	}
}
