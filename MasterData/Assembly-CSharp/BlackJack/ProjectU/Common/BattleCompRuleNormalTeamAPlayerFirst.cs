namespace BlackJack.ProjectU.Common;

public class BattleCompRuleNormalTeamAPlayerFirst : BattleCompRuleNormalBase
{
	private static readonly int[] _0024uu = new int[8] { -1, 0, 1, 2, 3, 4, 5, 6 };

	public BattleCompRuleNormalTeamAPlayerFirst(IBattleCompOwner _1)
		: base(_1)
	{
	}

	protected override void _0024wVC()
	{
		m_priority = _0024uu;
	}
}
