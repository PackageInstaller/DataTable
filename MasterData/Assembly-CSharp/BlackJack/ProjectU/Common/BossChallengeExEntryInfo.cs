using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BossChallengeExEntryInfo
{
	[CompilerGenerated]
	private int _0024nAA;

	[CompilerGenerated]
	private int _0024NAA;

	public Dictionary<int, BossChallengeExLevelInfo> LevelInfos = new Dictionary<int, BossChallengeExLevelInfo>();

	public BossChallengeExResultInfo NormalBestResult = new BossChallengeExResultInfo();

	public BossChallengeExResultInfo ChallengeBestResult = new BossChallengeExResultInfo();

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024nAA;
		}
		[CompilerGenerated]
		set
		{
			_0024nAA = value;
		}
	}

	public int SweepTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024NAA;
		}
		[CompilerGenerated]
		set
		{
			_0024NAA = value;
		}
	}
}
