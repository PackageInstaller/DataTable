namespace BlackJack.ProjectU.Common;

public class BattleCompFight4CTriditionalStyle : BattleCompFight4PVE
{
	public BattleCompFight4CTriditionalStyle(IBattleCompOwner _1, uint _1)
		: base(_1, _1)
	{
	}

	public override bool _0024QTC(ControllerId _1, GiveUpType _1, out int _1)
	{
		if (_0024BOA())
		{
			_1 = 1116;
			return false;
		}
		return base._0024QTC(_1, _1, out _1);
	}

	protected bool _0024BOA()
	{
		if (m_isWaitForViewProcessEnd)
		{
			return true;
		}
		if (m_compCutscene._0024JTC())
		{
			return true;
		}
		if (m_compProcessQueue._0024BZc())
		{
			return true;
		}
		if (m_compSceneActionHandler._0024SwC())
		{
			return true;
		}
		if (m_compEventPipe._0024lTC())
		{
			return true;
		}
		return false;
	}
}
