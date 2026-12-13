using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufCounterCard : SouShenBufBase
{
	public SouShenBufCounterCard(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	public override void _0024TQC()
	{
		m_env._0024gsC((ControllerId controllerId, BattleSouShenCard battleSouShenCard) =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (m_env._0024FsC() != controllerId && battleSouShenCard._0024oLA() == _0024NJA())
			{
				m_env._0024GsC(_0024nJA);
				return true;
			}
			return false;
		});
	}

	public bool _0024nJA(ControllerId _1, BattleSouShenCard _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (m_env._0024FsC() != _1 && _1._0024oLA() == _0024NJA())
		{
			m_env._0024GsC(_0024nJA);
			return true;
		}
		return false;
	}

	private SouShenCardType _0024NJA()
	{
		return (SouShenCardType)m_conf.P1;
	}
}
