namespace BlackJack.ProjectU.Common;

public class BattleCompRuleNormalTeamBNpcFirst : BattleCompRuleNormalBase
{
	private static readonly int[] _0024iU = new int[8] { -1, 3, 2, 1, 0, 5, 4, 6 };

	public BattleCompRuleNormalTeamBNpcFirst(IBattleCompOwner p1)
		: base(p1)
	{
	}

	protected override void _0024zbd()
	{
		m_priority = _0024iU;
	}
}
