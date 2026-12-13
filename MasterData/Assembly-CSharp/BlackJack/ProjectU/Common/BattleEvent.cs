namespace BlackJack.ProjectU.Common;

public abstract class BattleEvent
{
	protected BattleEventType m_type;

	protected object[] m_params = new object[8];

	public BattleEventType _0024FYA()
	{
		return m_type;
	}
}
