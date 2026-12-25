namespace BlackJack.ProjectU.Common;

public class BattleCompRuleRotationTeamAFirst : BattleCompRuleRotationBase
{
	public BattleCompRuleRotationTeamAFirst(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024vbd(BattleCamp.Attack);
		return true;
	}
}
