using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeScoreInfoFacade
{
	public CliqueChallengeScoreInfoSummary Summary = new CliqueChallengeScoreInfoSummary();

	public List<CliqueChallengeLevelInfo> ChallengeHighestScoreLevelInfos = new List<CliqueChallengeLevelInfo>();

	public void ShadowCopyFromBase(CliqueChallengeScoreInfoFacade _1)
	{
		if (!(_1.GetType() != typeof(CliqueChallengeScoreInfoFacade)))
		{
			Summary = _1.Summary;
			ChallengeHighestScoreLevelInfos = _1.ChallengeHighestScoreLevelInfos;
		}
	}
}
