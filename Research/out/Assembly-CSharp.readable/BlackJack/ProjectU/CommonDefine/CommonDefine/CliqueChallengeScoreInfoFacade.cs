using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeScoreInfoFacade
{
	public CliqueChallengeScoreInfoSummary Summary = new CliqueChallengeScoreInfoSummary();

	public List<CliqueChallengeLevelInfo> ChallengeHighestScoreLevelInfos = new List<CliqueChallengeLevelInfo>();

	public void ShadowCopyFromBase(CliqueChallengeScoreInfoFacade p1)
	{
		if (!(p1.GetType() != typeof(CliqueChallengeScoreInfoFacade)))
		{
			Summary = p1.Summary;
			ChallengeHighestScoreLevelInfos = p1.ChallengeHighestScoreLevelInfos;
		}
	}
}
