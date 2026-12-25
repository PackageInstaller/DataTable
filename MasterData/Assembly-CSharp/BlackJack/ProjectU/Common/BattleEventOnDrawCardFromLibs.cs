namespace BlackJack.ProjectU.Common;

public class BattleEventOnDrawCardFromLibs : BattleEvent
{
	public int LibCardNum => (int)m_params[0];

	public BattleEventOnDrawCardFromLibs(int p1)
	{
		m_type = BattleEventType.BattleEventType_SouShen_OnDrawCardFromLibs;
		m_params[0] = p1;
	}
}
