using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExEntryInfo
{
	[CompilerGenerated]
	private int _0024vaA;

	[CompilerGenerated]
	private int _0024VaA;

	public Dictionary<int, BossChallengeExLevelInfo> LevelInfos = new Dictionary<int, BossChallengeExLevelInfo>();

	public BossChallengeExResultInfo NormalBestResult = new BossChallengeExResultInfo();

	public BossChallengeExResultInfo ChallengeBestResult = new BossChallengeExResultInfo();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024vaA;
		}
		[CompilerGenerated]
		set
		{
			_0024vaA = value;
		}
	}

	public int SweepTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024VaA;
		}
		[CompilerGenerated]
		set
		{
			_0024VaA = value;
		}
	}
}
