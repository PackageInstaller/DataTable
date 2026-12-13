using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeOpenLevelInfo
{
	[CompilerGenerated]
	private int _0024HX;

	public List<int> AffixIds = new List<int>();

	[CompilerGenerated]
	private DateTime _0024iX;

	[CompilerGenerated]
	private DateTime _0024IX;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024HX;
		}
		[CompilerGenerated]
		set
		{
			_0024HX = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024iX;
		}
		[CompilerGenerated]
		set
		{
			_0024iX = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024IX;
		}
		[CompilerGenerated]
		set
		{
			_0024IX = value;
		}
	}

	public AbysslChallengeOpenLevelInfo _0024Xdb()
	{
		AbysslChallengeOpenLevelInfo abysslChallengeOpenLevelInfo = new AbysslChallengeOpenLevelInfo();
		abysslChallengeOpenLevelInfo.LevelId = LevelId;
		abysslChallengeOpenLevelInfo.StartTime = StartTime;
		abysslChallengeOpenLevelInfo.EndTime = EndTime;
		abysslChallengeOpenLevelInfo.AffixIds.AddRange(AffixIds);
		return abysslChallengeOpenLevelInfo;
	}
}
