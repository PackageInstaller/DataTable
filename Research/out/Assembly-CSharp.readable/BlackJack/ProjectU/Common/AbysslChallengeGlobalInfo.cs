using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeGlobalInfo : CacheObject
{
	public AbysslChallengeOpenLevelInfo CurOpenLevelInfo;

	public List<AbysslChallengeOpenLevelInfo> HardLevelOpenHistory = new List<AbysslChallengeOpenLevelInfo>();
}
