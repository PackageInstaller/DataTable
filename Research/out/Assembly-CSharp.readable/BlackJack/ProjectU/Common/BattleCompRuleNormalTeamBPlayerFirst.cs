namespace BlackJack.ProjectU.Common;

public class BattleCompRuleNormalTeamBPlayerFirst : BattleCompRuleNormalBase
{
	private static readonly int[] _0024IU = new int[8] { -1, 2, 3, 0, 1, 4, 5, 6 };

	public BattleCompRuleNormalTeamBPlayerFirst(IBattleCompOwner p1)
		: base(p1)
	{
	}

	protected override void _0024zbd()
	{
		m_priority = _0024IU;
	}
}
