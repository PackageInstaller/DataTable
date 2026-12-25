using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PeakArenaAchieveInfo
{
	public List<int> UnlockAchIds = new List<int>();

	public List<int> AchieveTagIds = new List<int>();

	public Dictionary<int, PeakArenaAchieveGradeDataInfo> GradeDatInfos = new Dictionary<int, PeakArenaAchieveGradeDataInfo>();
}
