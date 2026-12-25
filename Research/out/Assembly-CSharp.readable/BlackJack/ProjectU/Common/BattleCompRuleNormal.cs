namespace BlackJack.ProjectU.Common;

public class BattleCompRuleNormal : BattleCompRuleNormalBase
{
	public BattleCompRuleNormal(IBattleCompOwner p1)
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
