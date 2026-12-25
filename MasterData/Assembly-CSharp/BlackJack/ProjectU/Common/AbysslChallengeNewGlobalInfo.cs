using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeNewGlobalInfo : CacheObject
{
	[CompilerGenerated]
	private bool _0024ky;

	[CompilerGenerated]
	private int _0024Ky;

	[CompilerGenerated]
	private int _0024ly;

	[CompilerGenerated]
	private DateTime _0024Ly;

	[CompilerGenerated]
	private int _0024my;

	[CompilerGenerated]
	private AbyssChallengeRoundGlobalInfo _0024My;

	[CompilerGenerated]
	private List<AbyssChallengeRoundGlobalInfo> _0024ny;

	public bool IsLoopReset
	{
		[CompilerGenerated]
		get
		{
			return _0024ky;
		}
		[CompilerGenerated]
		set
		{
			_0024ky = value;
		}
	}

	public int RoundSeedId
	{
		[CompilerGenerated]
		get
		{
			return _0024Ky;
		}
		[CompilerGenerated]
		set
		{
			_0024Ky = value;
		}
	}

	public int RankIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024ly;
		}
		[CompilerGenerated]
		set
		{
			_0024ly = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024Ly;
		}
		[CompilerGenerated]
		set
		{
			_0024Ly = value;
		}
	}

	public int RankTypeP1
	{
		[CompilerGenerated]
		get
		{
			return _0024my;
		}
		[CompilerGenerated]
		set
		{
			_0024my = value;
		}
	}

	public AbyssChallengeRoundGlobalInfo CurRoundInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024My;
		}
		[CompilerGenerated]
		set
		{
			_0024My = value;
		}
	}

	public List<AbyssChallengeRoundGlobalInfo> RoundHistory
	{
		[CompilerGenerated]
		get
		{
			return _0024ny;
		}
		[CompilerGenerated]
		set
		{
			_0024ny = value;
		}
	}

	public AbysslChallengeNewGlobalInfo()
	{
		RoundHistory = new List<AbyssChallengeRoundGlobalInfo>();
	}

	public int _0024feb()
	{
		int roundSeedId = RoundSeedId + 1;
		RoundSeedId = roundSeedId;
		Dirty = true;
		return RoundSeedId;
	}

	public int _0024Feb()
	{
		int rankTypeP = RankTypeP1 + 1;
		RankTypeP1 = rankTypeP;
		Dirty = true;
		return RankTypeP1;
	}
}
