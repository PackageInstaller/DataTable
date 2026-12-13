namespace BlackJack.ProjectU.Common;

public class BattleCompRuleNormal : BattleCompRuleNormalBase
{
	public BattleCompRuleNormal(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024sVC(BattleCamp.Attack);
		return true;
	}
}
