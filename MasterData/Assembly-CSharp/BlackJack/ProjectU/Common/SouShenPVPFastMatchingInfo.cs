using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPFastMatchingInfo
{
	[CompilerGenerated]
	private string _0024iRA;

	[CompilerGenerated]
	private BattleType _0024IRA;

	[CompilerGenerated]
	private DateTime _0024jRA;

	[CompilerGenerated]
	private DateTime _0024JRA;

	[CompilerGenerated]
	private SouShenPVPFastMatchingStatus _0024kRA;

	[CompilerGenerated]
	private FormationPlayerInfo _0024KRA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024lRA;

	[CompilerGenerated]
	private int _0024LRA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024iRA;
		}
		[CompilerGenerated]
		set
		{
			_0024iRA = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024IRA;
		}
		[CompilerGenerated]
		set
		{
			_0024IRA = value;
		}
	}

	public DateTime StartMatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024jRA;
		}
		[CompilerGenerated]
		set
		{
			_0024jRA = value;
		}
	}

	public DateTime MatchedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JRA;
		}
		[CompilerGenerated]
		set
		{
			_0024JRA = value;
		}
	}

	public SouShenPVPFastMatchingStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024kRA;
		}
		[CompilerGenerated]
		set
		{
			_0024kRA = value;
		}
	}

	public FormationPlayerInfo PlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024KRA;
		}
		[CompilerGenerated]
		set
		{
			_0024KRA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024lRA;
		}
		[CompilerGenerated]
		set
		{
			_0024lRA = value;
		}
	}

	public int UsedAlterEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024LRA;
		}
		[CompilerGenerated]
		set
		{
			_0024LRA = value;
		}
	}

	public bool _0024XLb(DateTime _1, int _1)
	{
		if (Status != SouShenPVPFastMatchingStatus.Waiting)
		{
			return false;
		}
		return _1 > StartMatchTime.AddSeconds(_1);
	}

	public bool _0024yLb(DateTime _1, int _1)
	{
		if (Status != SouShenPVPFastMatchingStatus.Matched)
		{
			return false;
		}
		return _1 > MatchedTime.AddSeconds(_1);
	}
}
