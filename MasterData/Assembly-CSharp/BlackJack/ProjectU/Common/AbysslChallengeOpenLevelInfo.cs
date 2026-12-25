using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeOpenLevelInfo
{
	[CompilerGenerated]
	private int _0024yX;

	public List<int> AffixIds = new List<int>();

	[CompilerGenerated]
	private DateTime _0024YX;

	[CompilerGenerated]
	private DateTime _0024zX;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024yX;
		}
		[CompilerGenerated]
		set
		{
			_0024yX = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024YX;
		}
		[CompilerGenerated]
		set
		{
			_0024YX = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024zX;
		}
		[CompilerGenerated]
		set
		{
			_0024zX = value;
		}
	}

	public AbysslChallengeOpenLevelInfo _0024deb()
	{
		AbysslChallengeOpenLevelInfo abysslChallengeOpenLevelInfo = new AbysslChallengeOpenLevelInfo();
		abysslChallengeOpenLevelInfo.LevelId = LevelId;
		abysslChallengeOpenLevelInfo.StartTime = StartTime;
		abysslChallengeOpenLevelInfo.EndTime = EndTime;
		abysslChallengeOpenLevelInfo.AffixIds.AddRange(AffixIds);
		return abysslChallengeOpenLevelInfo;
	}
}
