namespace BlackJack.ProjectU.Battle;

public class SouShenBattleParam
{
	public int m_battleFrom;

	public int m_param1;

	public int m_param2;

	public int m_monsterRefinerId;

	public bool m_isReviewBattle;

	public bool IsFromHall => m_battleFrom == 1;
}
