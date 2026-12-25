namespace BlackJack.ProjectU.Common;

public class BattleCompRuleRotation : BattleCompRuleRotationBase
{
	public BattleCompRuleRotation(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024nsA();
		return true;
	}

	private void _0024nsA()
	{
		BattleCamp battleCamp = ((!BattleCompRuleBase._0024gsA(m_compBasicCtx._0024CEC())) ? BattleCamp.Defend : BattleCamp.Attack);
		_0024vbd(battleCamp);
		DebugUtility._0024VDb("toss, first action user id:{0}, camp:{1}, seed:{2}", _0024ubd(), battleCamp, m_compBasicCtx._0024CEC());
	}
}
