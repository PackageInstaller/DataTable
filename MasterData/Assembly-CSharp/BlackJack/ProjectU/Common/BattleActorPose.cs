using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public struct BattleActorPose
{
	public Grid2D m_location;

	public BattleDir m_battleDir;

	public BattleActorPose(ConfActorPose _1)
	{
		m_location.m_x = _1.X;
		m_location.m_y = _1.Y;
		m_battleDir = BattleDir.BattleDir_Up;
	}

	public BattleActorPose(int _1, int _1, BattleDir _1)
	{
		m_location.m_x = _1;
		m_location.m_y = _1;
		m_battleDir = _1;
	}
}
