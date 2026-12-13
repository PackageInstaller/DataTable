namespace BlackJack.ProjectU.Common;

public class SouShenBufAttachCardBufToSelf : SouShenBufBase
{
	public SouShenBufAttachCardBufToSelf(int _1, ISouShenBufEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024VvC(BattleEvent _1)
	{
		_0024MJA()?._0024gWC(m_conf.P1, _0024mJA());
	}
}
