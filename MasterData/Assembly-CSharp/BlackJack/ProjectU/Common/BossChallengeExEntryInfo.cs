using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExEntryInfo
{
	[CompilerGenerated]
	private int _0024saA;

	[CompilerGenerated]
	private int _0024SaA;

	public Dictionary<int, BossChallengeExLevelInfo> LevelInfos = new Dictionary<int, BossChallengeExLevelInfo>();

	public BossChallengeExResultInfo NormalBestResult = new BossChallengeExResultInfo();

	public BossChallengeExResultInfo ChallengeBestResult = new BossChallengeExResultInfo();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024saA;
		}
		[CompilerGenerated]
		set
		{
			_0024saA = value;
		}
	}

	public int SweepTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024SaA;
		}
		[CompilerGenerated]
		set
		{
			_0024SaA = value;
		}
	}
}
