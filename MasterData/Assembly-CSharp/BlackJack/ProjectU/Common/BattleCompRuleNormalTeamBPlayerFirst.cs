namespace BlackJack.ProjectU.Common;

public class BattleCompRuleNormalTeamBPlayerFirst : BattleCompRuleNormalBase
{
	private static readonly int[] _0024Tu = new int[8] { -1, 2, 3, 0, 1, 4, 5, 6 };

	public BattleCompRuleNormalTeamBPlayerFirst(IBattleCompOwner _1)
		: base(_1)
	{
	}

	protected override void _0024wVC()
	{
		m_priority = _0024Tu;
	}
}
