using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public struct BattleActorPose
{
	public Grid2D m_location;

	public BattleDir m_battleDir;

	public BattleActorPose(ConfActorPose p1)
	{
		m_location.m_x = p1.X;
		m_location.m_y = p1.Y;
		m_battleDir = BattleDir.BattleDir_Up;
	}

	public BattleActorPose(int p1, int p2, BattleDir p3)
	{
		m_location.m_x = p1;
		m_location.m_y = p2;
		m_battleDir = p3;
	}
}
