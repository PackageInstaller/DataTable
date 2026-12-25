using System.Collections.Generic;

namespace ProjectU.LogicComp.DataStruct;

public class RiftChapterBehavieInfo
{
	public int m_id;

	public int m_gradeSCount;

	public int m_gradeACount;

	public int m_gradeBCount;

	public int m_gotStarCount;

	public List<int> m_gainedAchievements = new List<int>();

	public List<int> m_levelTreaurseIds = new List<int>();

	public List<int> m_gainedRewardIdxes = new List<int>();

	public List<RiftSectionBehavieInfo> m_sectionInfos = new List<RiftSectionBehavieInfo>();
}
