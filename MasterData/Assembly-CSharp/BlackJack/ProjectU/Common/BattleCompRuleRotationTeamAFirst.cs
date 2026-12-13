namespace BlackJack.ProjectU.Common;

public class BattleCompRuleRotationTeamAFirst : BattleCompRuleRotationBase
{
	public BattleCompRuleRotationTeamAFirst(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024uad(BattleCamp.Attack);
		return true;
	}
}
