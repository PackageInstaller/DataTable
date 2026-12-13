using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeOpenLevelInfo
{
	[CompilerGenerated]
	private int _0024EX;

	public List<int> AffixIds = new List<int>();

	[CompilerGenerated]
	private DateTime _0024fX;

	[CompilerGenerated]
	private DateTime _0024FX;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024EX;
		}
		[CompilerGenerated]
		set
		{
			_0024EX = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fX;
		}
		[CompilerGenerated]
		set
		{
			_0024fX = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024FX;
		}
		[CompilerGenerated]
		set
		{
			_0024FX = value;
		}
	}

	public AbysslChallengeOpenLevelInfo _0024wdb()
	{
		AbysslChallengeOpenLevelInfo abysslChallengeOpenLevelInfo = new AbysslChallengeOpenLevelInfo();
		abysslChallengeOpenLevelInfo.LevelId = LevelId;
		abysslChallengeOpenLevelInfo.StartTime = StartTime;
		abysslChallengeOpenLevelInfo.EndTime = EndTime;
		abysslChallengeOpenLevelInfo.AffixIds.AddRange(AffixIds);
		return abysslChallengeOpenLevelInfo;
	}
}
