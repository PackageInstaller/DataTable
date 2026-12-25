namespace BlackJack.ProjectU.Common;

public class BattleEventOnBattleCtxTempParamSet : BattleEvent
{
	public int Index => (int)m_params[0];

	public int Value => (int)m_params[1];

	public BattleEventOnBattleCtxTempParamSet(int p1, int p2)
	{
		m_type = BattleEventType.BattleEventType_OnBattleCtxTempParamSet;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
