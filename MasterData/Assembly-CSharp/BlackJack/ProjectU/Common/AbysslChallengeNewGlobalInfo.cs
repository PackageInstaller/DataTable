using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AbysslChallengeNewGlobalInfo : CacheObject
{
	[CompilerGenerated]
	private bool _0024QX;

	[CompilerGenerated]
	private int _0024rX;

	[CompilerGenerated]
	private int _0024RX;

	[CompilerGenerated]
	private DateTime _0024sX;

	[CompilerGenerated]
	private int _0024SX;

	[CompilerGenerated]
	private AbyssChallengeRoundGlobalInfo _0024tX;

	[CompilerGenerated]
	private List<AbyssChallengeRoundGlobalInfo> _0024TX;

	public bool IsLoopReset
	{
		[CompilerGenerated]
		get
		{
			return _0024QX;
		}
		[CompilerGenerated]
		set
		{
			_0024QX = value;
		}
	}

	public int RoundSeedId
	{
		[CompilerGenerated]
		get
		{
			return _0024rX;
		}
		[CompilerGenerated]
		set
		{
			_0024rX = value;
		}
	}

	public int RankIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024RX;
		}
		[CompilerGenerated]
		set
		{
			_0024RX = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024sX;
		}
		[CompilerGenerated]
		set
		{
			_0024sX = value;
		}
	}

	public int RankTypeP1
	{
		[CompilerGenerated]
		get
		{
			return _0024SX;
		}
		[CompilerGenerated]
		set
		{
			_0024SX = value;
		}
	}

	public AbyssChallengeRoundGlobalInfo CurRoundInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024tX;
		}
		[CompilerGenerated]
		set
		{
			_0024tX = value;
		}
	}

	public List<AbyssChallengeRoundGlobalInfo> RoundHistory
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

	public AbysslChallengeNewGlobalInfo()
	{
		RoundHistory = new List<AbyssChallengeRoundGlobalInfo>();
	}

	public int _0024ydb()
	{
		int roundSeedId = RoundSeedId + 1;
		RoundSeedId = roundSeedId;
		Dirty = true;
		return RoundSeedId;
	}

	public int _0024Ydb()
	{
		int rankTypeP = RankTypeP1 + 1;
		RankTypeP1 = rankTypeP;
		Dirty = true;
		return RankTypeP1;
	}
}
