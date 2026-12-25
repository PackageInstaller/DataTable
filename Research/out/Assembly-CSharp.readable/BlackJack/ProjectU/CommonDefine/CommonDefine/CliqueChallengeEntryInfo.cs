using System.Collections.Generic;

namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeEntryInfo
{
	public Dictionary<int, CliqueChallengeLevelInfo> LevelInfos = new Dictionary<int, CliqueChallengeLevelInfo>();

	public CliqueChallengeScoreInfoFacade BestResult = new CliqueChallengeScoreInfoFacade();

	public CliqueChallengeScoreInfoFacade EnergyBestResult = new CliqueChallengeScoreInfoFacade();

	public int Id { get; set; }
}
