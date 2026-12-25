namespace BlackJack.ProjectU.Common;

public class SouShenBufAttachCardBufToSelf : SouShenBufBase
{
	public SouShenBufAttachCardBufToSelf(int p1, ISouShenBufEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024wwC(BattleEvent p1)
	{
		_0024CkA()?._0024GXC(m_conf.P1, _0024ckA());
	}
}
