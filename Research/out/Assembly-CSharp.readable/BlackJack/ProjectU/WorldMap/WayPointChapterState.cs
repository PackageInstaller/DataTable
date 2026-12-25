using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.WorldMap;

public class WayPointChapterState
{
	public int m_chapterId;

	public WorldChapterState m_state;

	public WorldChapterState m_preState;

	public WayPointChapterState(int p1, WorldChapterState p2, WorldChapterState p3)
	{
		m_chapterId = p1;
		m_state = p3;
		m_preState = p2;
	}
}
