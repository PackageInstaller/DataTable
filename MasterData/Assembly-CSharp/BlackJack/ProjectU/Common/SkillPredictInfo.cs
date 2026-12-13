namespace BlackJack.ProjectU.Common;

public class SkillPredictInfo
{
	public long m_id;

	public int m_srcActorId;

	public int m_predictedSkillId;

	public int? m_lockedActorId;

	public Grid2D? m_lockedLocation;

	public int? m_lockedActorId2;

	public Grid2D? m_lockedLocation2;

	public bool m_isAll;

	public int m_castTurn;

	public SkillPredictInfo _0024LbA()
	{
		return new SkillPredictInfo
		{
			m_id = m_id,
			m_srcActorId = m_srcActorId,
			m_predictedSkillId = m_predictedSkillId,
			m_lockedActorId = m_lockedActorId,
			m_lockedLocation = m_lockedLocation,
			m_lockedActorId2 = m_lockedActorId2,
			m_lockedLocation2 = m_lockedLocation2,
			m_isAll = m_isAll,
			m_castTurn = m_castTurn
		};
	}
}
