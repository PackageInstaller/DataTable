namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicGrowWithBattleWinBase : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicGrowWithBattleWinBase(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024lHd(XiyouEvent _1)
	{
		if (_1 is XiyouEventBattleWin)
		{
			_0024trc(_0024Src() + 1);
			_0024mre();
			_0024irc();
		}
	}

	protected int _0024Src()
	{
		return m_info._0024Snb(0);
	}

	protected void _0024trc(int _1)
	{
		m_info._0024tnb(0, _1);
	}

	protected virtual void _0024mre()
	{
	}
}
