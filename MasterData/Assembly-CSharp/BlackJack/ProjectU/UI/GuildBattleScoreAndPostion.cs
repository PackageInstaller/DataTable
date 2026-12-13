using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleScoreAndPostion
{
	public Vector2 m_position;

	public int m_score;

	public int m_initIdx;

	public int m_rank;

	public void SetScore(int _1, int _1, int _1)
	{
		m_score = _1;
		m_initIdx = _1;
		m_rank = _1;
		m_position = Vector2.zero;
	}

	public void Reset()
	{
		m_score = -1;
		m_initIdx = -1;
		m_rank = -1;
	}
}
