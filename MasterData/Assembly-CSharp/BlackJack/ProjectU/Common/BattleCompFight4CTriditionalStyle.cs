namespace BlackJack.ProjectU.Common;

public class BattleCompFight4CTriditionalStyle : BattleCompFight4PVE
{
	public BattleCompFight4CTriditionalStyle(IBattleCompOwner _1, uint _1)
		: base(_1, _1)
	{
	}

	public override bool _0024SyC(ControllerId _1, GiveUpType _1, out int _1)
	{
		if (_0024eOA())
		{
			_1 = 1116;
			return false;
		}
		return base._0024SyC(_1, _1, out _1);
	}

	protected bool _0024eOA()
	{
		if (m_isWaitForViewProcessEnd)
		{
			return true;
		}
		if (m_compCutscene._0024myC())
		{
			return true;
		}
		if (m_compProcessQueue._0024XDC())
		{
			return true;
		}
		if (m_compSceneActionHandler._0024UAd())
		{
			return true;
		}
		if (m_compEventPipe._0024NyC())
		{
			return true;
		}
		return false;
	}
}
