namespace BlackJack.ProjectU.Common;

public class BattleCompRuleRotation : BattleCompRuleRotationBase
{
	public BattleCompRuleRotation(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024uRA();
		return true;
	}

	private void _0024uRA()
	{
		BattleCamp battleCamp = ((!BattleCompRuleBase._0024nRA(m_compBasicCtx._0024HDC())) ? BattleCamp.Defend : BattleCamp.Attack);
		_0024uad(battleCamp);
		DebugUtility._0024qdb("toss, first action user id:{0}, camp:{1}, seed:{2}", _0024tad(), battleCamp, m_compBasicCtx._0024HDC());
	}
}
