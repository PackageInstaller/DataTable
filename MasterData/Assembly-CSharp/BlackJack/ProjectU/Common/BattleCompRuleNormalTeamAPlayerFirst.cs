namespace BlackJack.ProjectU.Common;

public class BattleCompRuleNormalTeamAPlayerFirst : BattleCompRuleNormalBase
{
	private static readonly int[] _0024jU = new int[8] { -1, 0, 1, 2, 3, 4, 5, 6 };

	public BattleCompRuleNormalTeamAPlayerFirst(IBattleCompOwner p1)
		: base(p1)
	{
	}

	protected override void _0024zbd()
	{
		m_priority = _0024jU;
	}
}
