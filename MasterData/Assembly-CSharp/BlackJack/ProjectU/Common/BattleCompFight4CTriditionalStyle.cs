namespace BlackJack.ProjectU.Common;

public class BattleCompFight4CTriditionalStyle : BattleCompFight4PVE
{
	public BattleCompFight4CTriditionalStyle(IBattleCompOwner p1, uint p2)
		: base(p1, p2)
	{
	}

	public override bool _0024TzC(ControllerId p1, GiveUpType p2, out int p3)
	{
		if (_0024wOA())
		{
			p3 = 1116;
			return false;
		}
		return base._0024TzC(p1, p2, out p3);
	}

	protected bool _0024wOA()
	{
		if (m_isWaitForViewProcessEnd)
		{
			return true;
		}
		if (m_compCutscene._0024MzC())
		{
			return true;
		}
		if (m_compProcessQueue._0024SEC())
		{
			return true;
		}
		if (m_compSceneActionHandler._0024VBd())
		{
			return true;
		}
		if (m_compEventPipe._0024ozC())
		{
			return true;
		}
		return false;
	}
}
