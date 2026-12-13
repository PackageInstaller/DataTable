namespace BlackJack.ProjectU.Common;

public class BattleCompRuleRotation : BattleCompRuleRotationBase
{
	public BattleCompRuleRotation(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024RRA();
		return true;
	}

	private void _0024RRA()
	{
		BattleCamp battleCamp = ((!BattleCompRuleBase._0024KRA(m_compBasicCtx._0024Lzc())) ? BattleCamp.Defend : BattleCamp.Attack);
		_0024sVC(battleCamp);
		DebugUtility._0024Odb("toss, first action user id:{0}, camp:{1}, seed:{2}", _0024rVC(), battleCamp, m_compBasicCtx._0024Lzc());
	}
}
