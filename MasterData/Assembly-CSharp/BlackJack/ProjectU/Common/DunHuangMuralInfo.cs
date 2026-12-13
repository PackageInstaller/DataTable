using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class DunHuangMuralInfo
{
	public List<int> UnlockedColors = new List<int>();

	public List<DunHuangMuralRegionInfo> PaintRegionInfos = new List<DunHuangMuralRegionInfo>();

	public List<int> SharedMuralIds = new List<int>();
}
