using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class ExploreLevelUpEvent
{
	public int m_level;

	public bool m_isLevelUp;

	public readonly List<int> m_bufGroupList = new List<int>();

	public readonly List<int> m_bufList = new List<int>();
}
