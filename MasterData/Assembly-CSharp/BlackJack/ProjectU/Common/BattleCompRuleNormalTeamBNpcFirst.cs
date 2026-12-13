namespace BlackJack.ProjectU.Common;

public class BattleCompRuleNormalTeamBNpcFirst : BattleCompRuleNormalBase
{
	private static readonly int[] _0024xu = new int[8] { -1, 3, 2, 1, 0, 5, 4, 6 };

	public BattleCompRuleNormalTeamBNpcFirst(IBattleCompOwner _1)
		: base(_1)
	{
	}

	protected override void _0024yad()
	{
		m_priority = _0024xu;
	}
}
