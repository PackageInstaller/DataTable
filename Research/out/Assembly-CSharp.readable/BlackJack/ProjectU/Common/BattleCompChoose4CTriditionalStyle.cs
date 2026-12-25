namespace BlackJack.ProjectU.Common;

public class BattleCompChoose4CTriditionalStyle : BattleCompChoose
{
	public BattleCompChoose4CTriditionalStyle(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024hGd(int p1, int p2, int p3)
	{
		if (m_chooseAction == null)
		{
			return false;
		}
		if (p3 == 1)
		{
			if (!m_chooseAction(p1, p2))
			{
				return false;
			}
			m_chooseAction = null;
			return true;
		}
		return base._0024hGd(p1, p2, p3);
	}
}
