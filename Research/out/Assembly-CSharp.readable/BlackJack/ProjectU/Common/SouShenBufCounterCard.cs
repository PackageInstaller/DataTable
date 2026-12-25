using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenBufCounterCard : SouShenBufBase
{
	public SouShenBufCounterCard(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	public override void _0024WwC()
	{
		m_env._0024jXC((ControllerId p1, BattleSouShenCard p2) =>
		{
			// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
			if (m_env._0024IXC() != p1 && p2._0024ImA() == _0024ikA())
			{
				m_env._0024JXC(_0024HkA);
				return true;
			}
			return false;
		});
	}

	public bool _0024HkA(ControllerId p1, BattleSouShenCard p2)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (m_env._0024IXC() != p1 && p2._0024ImA() == _0024ikA())
		{
			m_env._0024JXC(_0024HkA);
			return true;
		}
		return false;
	}

	private SouShenCardType _0024ikA()
	{
		return (SouShenCardType)m_conf.P1;
	}
}
