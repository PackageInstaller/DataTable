namespace BlackJack.ProjectU.Common;

public class BattleStatWithCondForActorInfo : BattleStatWithCondBaseInfo
{
	public int m_characterId;

	public int m_actorId;

	public int m_turn;

	public Grid2D m_location;

	public int m_facilitieState;

	public BattleStatWithCondForActorInfo(int _1)
		: base(_1)
	{
	}

	public override string ToString()
	{
		return $"condId:{m_conditionId},charId:{m_characterId},actorId:{m_actorId},turn:{m_turn},location:{m_location.ToString()},facilitieState:{m_facilitieState}";
	}
}
