using System.Collections.Generic;

namespace ProjectU.LogicComp.DataStruct;

public class RiftSectionBehavieInfo
{
	public int m_sectionId;

	public bool m_isCompleted;

	public bool m_isUnlock;

	public RiftBattleLevelInfo m_levelInfo;

	public List<int> m_achievements = new List<int>();

	public List<int> m_treasureBoxIds = new List<int>();
}
