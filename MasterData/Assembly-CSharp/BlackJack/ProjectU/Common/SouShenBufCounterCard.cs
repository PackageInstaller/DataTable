using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufCounterCard : SouShenBufBase
{
	public SouShenBufCounterCard(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	public override void _0024wvC()
	{
		m_env._0024IWC((ControllerId controllerId, BattleSouShenCard battleSouShenCard) =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (m_env._0024iWC() != controllerId && battleSouShenCard._0024SLA() == _0024sJA())
			{
				m_env._0024jWC(_0024RJA);
				return true;
			}
			return false;
		});
	}

	public bool _0024RJA(ControllerId _1, BattleSouShenCard _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (m_env._0024iWC() != _1 && _1._0024SLA() == _0024sJA())
		{
			m_env._0024jWC(_0024RJA);
			return true;
		}
		return false;
	}

	private SouShenCardType _0024sJA()
	{
		return (SouShenCardType)m_conf.P1;
	}
}
