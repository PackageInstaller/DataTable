using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

internal class NankeDreamLocalData
{
	public RiftChapterDifficult m_difficulty = RiftChapterDifficult.RiftChapterDifficult_Hard;

	public bool m_isFirstEnter = true;

	public Dictionary<int, bool> m_dic4IsUnlockedSectionVisited = new Dictionary<int, bool>();
}
