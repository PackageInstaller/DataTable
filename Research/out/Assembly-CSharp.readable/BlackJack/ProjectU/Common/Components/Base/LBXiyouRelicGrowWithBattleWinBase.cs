namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicGrowWithBattleWinBase : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicGrowWithBattleWinBase(XiyouRelicInfo p1, IXiyouGameEnv p2)
		: base(p1, p2)
	{
	}

	public void _0024nId(XiyouEvent p1)
	{
		if (p1 is XiyouEventBattleWin)
		{
			_0024nsc(_0024Msc() + 1);
			_0024bSe();
			_0024csc();
		}
	}

	protected int _0024Msc()
	{
		return m_info._0024YNb(0);
	}

	protected void _0024nsc(int p1)
	{
		m_info._0024zNb(0, p1);
	}

	protected virtual void _0024bSe()
	{
	}
}
