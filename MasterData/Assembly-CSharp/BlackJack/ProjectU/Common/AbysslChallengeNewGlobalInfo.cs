using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeNewGlobalInfo : CacheObject
{
	[CompilerGenerated]
	private bool _0024TX;

	[CompilerGenerated]
	private int _0024uX;

	[CompilerGenerated]
	private int _0024UX;

	[CompilerGenerated]
	private DateTime _0024vX;

	[CompilerGenerated]
	private int _0024VX;

	[CompilerGenerated]
	private AbyssChallengeRoundGlobalInfo _0024wX;

	[CompilerGenerated]
	private List<AbyssChallengeRoundGlobalInfo> _0024WX;

	public bool IsLoopReset
	{
		[CompilerGenerated]
		get
		{
			return _0024TX;
		}
		[CompilerGenerated]
		set
		{
			_0024TX = value;
		}
	}

	public int RoundSeedId
	{
		[CompilerGenerated]
		get
		{
			return _0024uX;
		}
		[CompilerGenerated]
		set
		{
			_0024uX = value;
		}
	}

	public int RankIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024UX;
		}
		[CompilerGenerated]
		set
		{
			_0024UX = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vX;
		}
		[CompilerGenerated]
		set
		{
			_0024vX = value;
		}
	}

	public int RankTypeP1
	{
		[CompilerGenerated]
		get
		{
			return _0024VX;
		}
		[CompilerGenerated]
		set
		{
			_0024VX = value;
		}
	}

	public AbyssChallengeRoundGlobalInfo CurRoundInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024wX;
		}
		[CompilerGenerated]
		set
		{
			_0024wX = value;
		}
	}

	public List<AbyssChallengeRoundGlobalInfo> RoundHistory
	{
		[CompilerGenerated]
		get
		{
			return _0024WX;
		}
		[CompilerGenerated]
		set
		{
			_0024WX = value;
		}
	}

	public AbysslChallengeNewGlobalInfo()
	{
		RoundHistory = new List<AbyssChallengeRoundGlobalInfo>();
	}

	public int _0024Zdb()
	{
		int roundSeedId = RoundSeedId + 1;
		RoundSeedId = roundSeedId;
		Dirty = true;
		return RoundSeedId;
	}

	public int _0024aDb()
	{
		int rankTypeP = RankTypeP1 + 1;
		RankTypeP1 = rankTypeP;
		Dirty = true;
		return RankTypeP1;
	}
}
