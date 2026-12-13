namespace BlackJack.ProjectU.Common;

public class BattleCompChoose4CTriditionalStyle : BattleCompChoose
{
	public BattleCompChoose4CTriditionalStyle(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dbd(int _1, int _1, int _1)
	{
		if (m_chooseAction == null)
		{
			return false;
		}
		if (_1 == 1)
		{
			if (!m_chooseAction(_1, _1))
			{
				return false;
			}
			m_chooseAction = null;
			return true;
		}
		return base._0024dbd(_1, _1, _1);
	}
}
