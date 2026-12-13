namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicGrowWithBattleWinBase : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicGrowWithBattleWinBase(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024jdd(XiyouEvent _1)
	{
		if (_1 is XiyouEventBattleWin)
		{
			_0024bNc(_0024ANc() + 1);
			_0024sKe();
			_0024qnc();
		}
	}

	protected int _0024ANc()
	{
		return m_info._0024pnb(0);
	}

	protected void _0024bNc(int _1)
	{
		m_info._0024Pnb(0, _1);
	}

	protected virtual void _0024sKe()
	{
	}
}
