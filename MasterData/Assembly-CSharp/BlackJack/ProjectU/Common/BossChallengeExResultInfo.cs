using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExResultInfo
{
	public BossChallengeExResultScoreInfo ScoreInfo = new BossChallengeExResultScoreInfo();

	public List<BossChallengeExResultLevelInfo> LevelInfos = new List<BossChallengeExResultLevelInfo>();
}
